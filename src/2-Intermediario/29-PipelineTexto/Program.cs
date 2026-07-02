using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace PipelineTexto;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 29: Pipeline de texto ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var corrigir = kernel.CreateFunctionFromPrompt("Corrija gramaticalmente: {{$t}}");
        var resumir = kernel.CreateFunctionFromPrompt("Resuma em 1 frase: {{$t}}");
        kernel.ImportPluginFromFunctions("Pipe", [corrigir, resumir]);
        const string original = "semantic kernel ele é muito util para devs";
        var etapa1 = await kernel.InvokeAsync(
            "Pipe",
            "corrigir",
            new KernelArguments { ["t"] = original }
        );
        var etapa2 = await kernel.InvokeAsync(
            "Pipe",
            "resumir",
            new KernelArguments { ["t"] = etapa1.GetValue<string>() }
        );
        Console.WriteLine($"Original: {original}");
        Console.WriteLine($"Final: {etapa2.GetValue<string>()}");

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
