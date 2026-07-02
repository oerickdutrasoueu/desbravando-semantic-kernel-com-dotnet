using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace TestesIntegracao;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 78: Testes de integração ===");
        Console.WriteLine();
        try
        {
            var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
            var r = await kernel.InvokePromptAsync("Responda apenas: OK");
            var ok =
                r.GetValue<string>()?.Contains("OK", StringComparison.OrdinalIgnoreCase) == true;
            Console.WriteLine(
                $"Integração Ollama: {(ok ? "PASS" : "WARN")} - {r.GetValue<string>()}"
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Integração Ollama: SKIP - {ex.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
