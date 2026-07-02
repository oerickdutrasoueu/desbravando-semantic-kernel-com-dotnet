using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace FeatureFlags;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 44: Feature flags ===");
        Console.WriteLine();
        var ragHabilitado = Environment.GetEnvironmentVariable("FEATURE_RAG") == "true";
        Console.WriteLine($"Feature RAG: {(ragHabilitado ? "ON" : "OFF")}");
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var prompt = ragHabilitado
            ? "Explique RAG com contexto: Semantic Kernel suporta embeddings."
            : "Explique Semantic Kernel em uma frase.";
        Console.Write("IA: ");
        var r = await kernel.InvokePromptAsync(prompt);
        Console.WriteLine(r.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
