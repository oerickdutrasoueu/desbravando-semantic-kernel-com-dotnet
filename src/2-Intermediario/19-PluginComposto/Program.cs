using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace PluginComposto;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 19: Plugin composto ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();

        var resumir = kernel.CreateFunctionFromPrompt("Resuma: {{$t}}");
        var expandir = kernel.CreateFunctionFromPrompt("Expanda em 2 frases: {{$t}}");
        kernel.ImportPluginFromFunctions("Conteudo", [resumir, expandir]);
        const string texto = "Semantic Kernel usa plugins para estender capacidades.";
        var r1 = await kernel.InvokeAsync(
            "Conteudo",
            "resumir",
            new KernelArguments { ["t"] = texto }
        );
        var r2 = await kernel.InvokeAsync(
            "Conteudo",
            "expandir",
            new KernelArguments { ["t"] = texto }
        );
        Console.WriteLine($"Resumo: {r1.GetValue<string>()}");
        Console.WriteLine($"Expandido: {r2.GetValue<string>()}");
        Console.WriteLine();
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(
            "Dado o contexto de e-commerce, explique o que é um plugin composto em uma frase."
        );
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
