using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace DockerMultiStage;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 69: Docker multi-stage ===");
        Console.WriteLine();
        Console.WriteLine("Dockerfile multi-stage reduz tamanho da imagem final.");

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
