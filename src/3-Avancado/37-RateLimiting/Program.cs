using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace RateLimiting;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 37: Rate limiting ===");
        Console.WriteLine();
        var limite = 3;
        var janela = TimeSpan.FromMinutes(1);
        var requisicoes = new Queue<DateTime>();
        async Task<bool> PermitirAsync()
        {
            while (requisicoes.Count > 0 && DateTime.UtcNow - requisicoes.Peek() > janela)
                requisicoes.Dequeue();
            if (requisicoes.Count >= limite)
                return false;
            requisicoes.Enqueue(DateTime.UtcNow);
            return true;
        }
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        for (var i = 1; i <= 4; i++)
        {
            if (!await PermitirAsync())
            {
                Console.WriteLine($"Req {i}: bloqueada por rate limit");
                continue;
            }
            Console.WriteLine($"Req {i}: permitida");
        }
        return;
    }
}
