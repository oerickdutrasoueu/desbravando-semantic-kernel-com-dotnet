using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace SanitizacaoPrompt;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 39: Sanitização de prompt ===");
        Console.WriteLine();
        var entrada = "Explique SK<script>alert(1)</script>";
        var sanitizado = new string(entrada.Where(c => !char.IsControl(c)).ToArray())
            .Replace("<script>", "", StringComparison.OrdinalIgnoreCase)
            .Replace("</script>", "", StringComparison.OrdinalIgnoreCase);
        Console.WriteLine($"Sanitizado: {sanitizado}");
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var r = await kernel.InvokePromptAsync(sanitizado);
        Console.WriteLine(r.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
