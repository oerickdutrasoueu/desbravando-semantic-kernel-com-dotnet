using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace BenchmarkModelo;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 89: Benchmark de modelo ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var tempos = new List<long>();
        for (var i = 0; i < 3; i++)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            await kernel.InvokePromptAsync("OK");
            sw.Stop();
            tempos.Add(sw.ElapsedMilliseconds);
            Console.WriteLine($"Run {i + 1}: {sw.ElapsedMilliseconds}ms");
        }
        Console.WriteLine($"Média: {tempos.Average():F0}ms");

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
