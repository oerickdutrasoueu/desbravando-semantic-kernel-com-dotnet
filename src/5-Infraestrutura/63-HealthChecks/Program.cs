using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace HealthChecks;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 63: Health checks ===");
        Console.WriteLine();
        var endpoint =
            Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT") ?? "http://localhost:11434";
        var healthy = false;
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(3) };
            var resp = await client.GetAsync($"{endpoint.TrimEnd('/')}/api/tags");
            healthy = resp.IsSuccessStatusCode;
        }
        catch
        {
            healthy = false;
        }
        Console.WriteLine($"Ollama health: {(healthy ? "healthy" : "unhealthy")}");
        if (!healthy)
            return;
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion(endpoint).Build();
        var r = await kernel.InvokePromptAsync("OK");
        Console.WriteLine(
            $"Kernel health: {(r.GetValue<string>()?.Length > 0 ? "healthy" : "unhealthy")}"
        );
        return;
    }
}
