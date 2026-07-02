using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace MlopsPipeline;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 93: Pipeline MLOps ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(
            "Descreva em 3 etapas um pipeline MLOps para um modelo de linguagem."
        );
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
