using DesbravandoSKComDotNet.Ollama;
using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;

namespace AppSettings;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 13: Configuração com appsettings ===");
        Console.WriteLine();
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .Build();
        var endpoint = config["Ollama:Endpoint"] ?? "http://localhost:11434";
        var model = config["Ollama:Model"] ?? "phi3";
        var appNome = config["App:Nome"] ?? "App";
        Console.WriteLine($"App: {appNome} | Modelo: {model}");
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion(endpoint, model).Build();
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(
            "Confirme que a configuração foi carregada em uma frase."
        );
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
