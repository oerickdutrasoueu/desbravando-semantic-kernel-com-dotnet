using DesbravandoSKComDotNet.Ollama;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;

namespace MonitoramentoBasico;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 72: Monitoramento básico ===");
        Console.WriteLine();
        using var lf = LoggerFactory.Create(b => b.AddConsole());
        var log = lf.CreateLogger("Monitor");
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        await kernel.InvokePromptAsync("OK");
        sw.Stop();
        log.LogInformation("Latência: {Ms}ms", sw.ElapsedMilliseconds);

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
