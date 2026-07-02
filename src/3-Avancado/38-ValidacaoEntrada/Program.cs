using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace ValidacaoEntrada;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 38: Validação de entrada ===");
        Console.WriteLine();
        string? entrada = "Explique DI em .NET";
        if (string.IsNullOrWhiteSpace(entrada) || entrada.Length > 1000)
        {
            Console.WriteLine("Entrada inválida.");
            return;
        }
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var r = await kernel.InvokePromptAsync(entrada);
        Console.WriteLine(r.GetValue<string>());
    }
}
