using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace VariaveisAmbiente;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 64: Variáveis de ambiente ===");
        Console.WriteLine();
        var endpoint =
            Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT") ?? "http://localhost:11434";
        var model = Environment.GetEnvironmentVariable("OLLAMA_MODEL") ?? "phi3";
        Console.WriteLine($"Endpoint={endpoint}, Model={model}");
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion(endpoint, model).Build();
        Console.Write("IA: ");
        var r = await kernel.InvokePromptAsync("Confirme configuração via env vars em uma frase.");
        Console.WriteLine(r.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
