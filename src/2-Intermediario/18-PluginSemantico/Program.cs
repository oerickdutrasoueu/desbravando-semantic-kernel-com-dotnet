using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace PluginSemantico;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 18: Plugin semântico ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();

        var traduzir = kernel.CreateFunctionFromPrompt("Traduza para inglês: {{$texto}}");
        kernel.ImportPluginFromFunctions("Texto", [traduzir]);
        var traducao = await kernel.InvokeAsync(
            "Texto",
            "traduzir",
            new KernelArguments { ["texto"] = "Olá mundo" }
        );
        Console.WriteLine($"Tradução: {traducao.GetValue<string>()}");
        Console.WriteLine();
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(
            "Resuma em 5 palavras: plugins semânticos no Semantic Kernel."
        );
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
