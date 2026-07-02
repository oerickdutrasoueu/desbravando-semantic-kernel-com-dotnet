using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace AuditoriaPrompts;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 84: Auditoria de prompts ===");
        Console.WriteLine();
        var auditoria = new List<(DateTime Quando, string Prompt, string Resposta)>();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        const string prompt = "Defina IA generativa em uma frase.";
        var r = await kernel.InvokePromptAsync(prompt);
        auditoria.Add((DateTime.UtcNow, prompt, r.GetValue<string>() ?? ""));
        foreach (var (q, p, resp) in auditoria)
            Console.WriteLine(
                $"[{q:HH:mm:ss}] Q: {p[..Math.Min(40, p.Length)]}... A: {resp[..Math.Min(60, resp.Length)]}..."
            );

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
