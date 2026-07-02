using DesbravandoSKComDotNet.Ollama;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;

namespace CorrelationId;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 83: Correlation ID ===");
        Console.WriteLine();
        var correlationId = Guid.NewGuid().ToString("N")[..8];
        using var lf = LoggerFactory.Create(b => b.AddConsole());
        var log = lf.CreateLogger("App");
        log.LogInformation("[{CorrelationId}] Iniciando requisição", correlationId);
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        await kernel.InvokePromptAsync("OK");
        log.LogInformation("[{CorrelationId}] Requisição concluída", correlationId);

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
