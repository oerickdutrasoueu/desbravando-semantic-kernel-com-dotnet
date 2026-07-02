using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace GerenciamentoSecrets;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 70: Gerenciamento de secrets ===");
        Console.WriteLine();
        var apiKey = Environment.GetEnvironmentVariable("API_KEY");
        if (string.IsNullOrEmpty(apiKey))
        {
            Console.WriteLine("API_KEY não configurada (esperado em produção via secrets).");
            apiKey = "dev-only-placeholder";
        }
        Console.WriteLine($"API_KEY carregada: {apiKey[..Math.Min(4, apiKey.Length)]}***");

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
