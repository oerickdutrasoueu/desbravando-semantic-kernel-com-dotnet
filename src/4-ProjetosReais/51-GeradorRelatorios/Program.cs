using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace GeradorRelatorios;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 51: Gerador de relatórios ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(
            "Você é especialista em relatórios executivos. Dê uma dica prática em 2 frases."
        );
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
