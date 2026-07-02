using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace AvaliacaoModelos;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 96: Avaliação de modelos ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(
            "Liste 3 métricas para avaliar qualidade de respostas de um LLM."
        );
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
