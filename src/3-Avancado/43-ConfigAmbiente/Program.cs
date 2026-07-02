using DesbravandoSKComDotNet.Ollama;
using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;

namespace ConfigAmbiente;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 43: Configuração por ambiente ===");
        Console.WriteLine();
        var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();
        Console.WriteLine($"Ambiente: {env}");
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var r = await kernel.InvokePromptAsync(
            $"Confirme execução no ambiente {env} em uma frase."
        );
        Console.WriteLine(r.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
