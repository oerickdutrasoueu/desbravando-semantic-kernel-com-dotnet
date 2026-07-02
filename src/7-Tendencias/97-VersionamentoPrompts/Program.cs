using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace VersionamentoPrompts;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 97: Versionamento de prompts ===");
        Console.WriteLine();
        var versoes = new Dictionary<string, string>
        {
            ["v1"] = "Explique Semantic Kernel.",
            ["v2"] = "Explique Semantic Kernel para um iniciante em 2 frases.",
        };
        var versaoAtiva = "v2";
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.WriteLine($"Prompt {versaoAtiva}: {versoes[versaoAtiva]}");
        Console.Write("IA: ");
        var r = await kernel.InvokePromptAsync(versoes[versaoAtiva]);
        Console.WriteLine(r.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
