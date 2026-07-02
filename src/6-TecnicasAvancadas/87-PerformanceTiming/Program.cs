using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace PerformanceTiming;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 87: Medição de performance ===");
        Console.WriteLine();
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        await kernel.InvokePromptAsync("Responda em uma palavra: rápido");
        sw.Stop();
        Console.WriteLine($"Tempo total: {sw.ElapsedMilliseconds}ms");

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
