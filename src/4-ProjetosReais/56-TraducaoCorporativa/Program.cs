using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace TraducaoCorporativa;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 56: Tradução corporativa ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(
            "Você é especialista em tradução de comunicados internos. Dê uma dica prática em 2 frases."
        );
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
