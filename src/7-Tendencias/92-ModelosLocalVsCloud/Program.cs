using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace ModelosLocalVsCloud;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 92: Modelos locais vs nuvem ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(
            "Compare em 3 tópicos curtos: modelos locais (Ollama) vs modelos em nuvem (Azure OpenAI)."
        );
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
