using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace RevisaoTecnicasAvancadas;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 90: Revisão — Técnicas avançadas ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        string resposta;
        try
        {
            resposta =
                (
                    await kernel.InvokePromptAsync("Resuma técnicas avançadas de IA em uma frase.")
                ).GetValue<string>() ?? "";
        }
        catch
        {
            resposta = "Fallback: serviço indisponível.";
        }
        Console.WriteLine(resposta);

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
