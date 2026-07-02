using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace TratamentoErros;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 12: Tratamento de erros ===");
        Console.WriteLine();
        try
        {
            var endpoint =
                Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT") ?? "http://localhost:11434";
            var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion(endpoint).Build();
            var resultado = await kernel.InvokePromptAsync("Diga olá.");
            Console.WriteLine($"IA: {resultado.GetValue<string>()}");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Erro de conexão: {ex.Message}");
            Console.WriteLine("Verifique se o Ollama está em execução.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado: {ex.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
