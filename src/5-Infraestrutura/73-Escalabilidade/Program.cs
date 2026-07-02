using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace Escalabilidade;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 73: Escalabilidade horizontal ===");
        Console.WriteLine();
        var instancias = new[] { "app-01", "app-02", "app-03" };
        Console.WriteLine($"Instâncias disponíveis: {string.Join(", ", instancias)}");
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var r = await kernel.InvokePromptAsync("Explique escalabilidade horizontal em uma frase.");
        Console.WriteLine(r.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
