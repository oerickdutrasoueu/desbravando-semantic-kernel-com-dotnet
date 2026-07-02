using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace ComposeCompleto;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 65: Docker Compose completo ===");
        Console.WriteLine();
        Console.WriteLine("Compose disponível em docker-compose.yml");
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var r = await kernel.InvokePromptAsync("Explique Docker Compose em uma frase.");
        Console.WriteLine(r.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
