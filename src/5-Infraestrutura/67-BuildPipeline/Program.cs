using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace BuildPipeline;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 67: Pipeline de build ===");
        Console.WriteLine();
        Console.WriteLine("Pipeline: restore -> build -> publish");
        Console.WriteLine("Script disponível: build.sh");

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
