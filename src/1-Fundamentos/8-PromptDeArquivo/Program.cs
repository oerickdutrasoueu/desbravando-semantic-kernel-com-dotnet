using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace PromptDeArquivo;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 08: Prompt de arquivo externo ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var templatePath = Path.Combine(AppContext.BaseDirectory, "prompt.resumo.prompt");
        if (!File.Exists(templatePath))
        {
            templatePath = Path.Combine(Directory.GetCurrentDirectory(), "prompt.resumo.prompt");
        }
        var template = await File.ReadAllTextAsync(templatePath);
        var args = new KernelArguments
        {
            ["texto"] = "Semantic Kernel facilita integração de LLMs em aplicações .NET.",
            ["maxPalavras"] = "10",
        };
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(template, args);
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
