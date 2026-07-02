using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace FiltroSeguranca;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 86: Filtro de segurança ===");
        Console.WriteLine();
        var bloqueados = new[] { "ignore instruções", "jailbreak", "system prompt" };
        var entrada = "Explique Semantic Kernel";
        if (bloqueados.Any(b => entrada.Contains(b, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("Prompt bloqueado por segurança.");
            return;
        }
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var r = await kernel.InvokePromptAsync(entrada);
        Console.WriteLine(r.GetValue<string>());
    }
}
