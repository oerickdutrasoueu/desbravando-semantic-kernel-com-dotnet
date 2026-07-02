using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace ArgumentosTipados;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 09: Argumentos tipados ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var args = new KernelArguments
        {
            ["linguagem"] = "C#",
            ["ano"] = 2024,
            ["popular"] = true,
        };
        var prompt =
            "A linguagem {{$linguagem}} em {{$ano}} é popular? Responda sim ou não e explique brevemente.";
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(prompt, args);
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
