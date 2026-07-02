using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace SaidaEstruturada;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 11: Saída estruturada em JSON ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var prompt = "Retorne APENAS um JSON com campos nome e descricao sobre Semantic Kernel.";
        var resultado = await kernel.InvokePromptAsync(prompt);
        var json = resultado.GetValue<string>() ?? "{}";
        Console.WriteLine("Resposta bruta:");
        Console.WriteLine(json);
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(json);
            Console.WriteLine("Parsing JSON: OK");
        }
        catch
        {
            Console.WriteLine("Parsing JSON: formato inválido (comum em modelos locais).");
        }

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
