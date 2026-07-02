using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace RevisaoInfraestrutura;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 75: Revisão — Infraestrutura ===");
        Console.WriteLine();
        Console.WriteLine("Checklist infraestrutura:");
        Console.WriteLine(
            $"  OLLAMA_ENDPOINT = {Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT") ?? "http://localhost:11434"}"
        );
        Console.WriteLine(
            $"  OLLAMA_MODEL = {Environment.GetEnvironmentVariable("OLLAMA_MODEL") ?? "phi3"}"
        );
        try
        {
            var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
            await kernel.InvokePromptAsync("Infra OK");
            Console.WriteLine("  Kernel: OK");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Kernel: FALHA ({ex.Message})");
        }

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
