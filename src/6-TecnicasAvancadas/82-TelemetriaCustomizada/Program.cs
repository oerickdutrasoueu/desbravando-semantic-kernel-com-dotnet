using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace TelemetriaCustomizada;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 82: Telemetria customizada ===");
        Console.WriteLine();
        var eventos = new List<string>();
        void Track(string evento) => eventos.Add($"{DateTime.UtcNow:HH:mm:ss} {evento}");
        Track("app.start");
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Track("prompt.send");
        await kernel.InvokePromptAsync("OK");
        Track("prompt.received");
        foreach (var e in eventos)
            Console.WriteLine(e);

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
