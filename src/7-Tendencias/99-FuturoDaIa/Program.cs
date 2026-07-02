using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace FuturoDaIa;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 99: Futuro da IA ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(
            "Quais são 3 tendências da IA generativa para os próximos anos?"
        );
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
