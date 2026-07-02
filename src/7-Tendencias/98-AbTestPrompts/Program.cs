using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace AbTestPrompts;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 98: A/B test de prompts ===");
        Console.WriteLine();
        var promptA = "Defina IA em uma frase formal.";
        var promptB = "Defina IA em uma frase simples para crianças.";
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.WriteLine("Variante A:");
        Console.WriteLine((await kernel.InvokePromptAsync(promptA)).GetValue<string>());
        Console.WriteLine("Variante B:");
        Console.WriteLine((await kernel.InvokePromptAsync(promptB)).GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
