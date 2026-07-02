using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace EdgeComputing;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 94: Edge computing ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(
            "Explique edge computing com IA em 2 frases."
        );
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
