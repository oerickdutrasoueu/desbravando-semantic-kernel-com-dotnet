using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace FineTuningIntro;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 95: Introdução ao fine-tuning ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(
            "O que é fine-tuning de LLM? Responda em 2 frases."
        );
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
