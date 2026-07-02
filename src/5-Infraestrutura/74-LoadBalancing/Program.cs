using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace LoadBalancing;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 74: Load balancing ===");
        Console.WriteLine();
        var instancias = new Queue<string>(
            new[] { "http://localhost:11434", "http://localhost:11435" }
        );
        string Proximo()
        {
            var i = instancias.Dequeue();
            instancias.Enqueue(i);
            return i;
        }
        Console.WriteLine($"Próximo endpoint: {Proximo()}");
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var r = await kernel.InvokePromptAsync("O que é load balancing em uma frase?");
        Console.WriteLine(r.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
