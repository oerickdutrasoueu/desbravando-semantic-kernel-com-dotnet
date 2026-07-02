using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace TemplatesReutilizaveis;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 25: Templates reutilizáveis ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var args = new KernelArguments
        {
            ["conceito"] = "RAG",
            ["publico"] = "desenvolvedor",
            ["frases"] = "2",
        };
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(PromptTemplates.Explicar, args);
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}

internal static class PromptTemplates
{
    public const string Explicar =
        "Explique {{$conceito}} para um {{$publico}} em {{$frases}} frases.";
}
