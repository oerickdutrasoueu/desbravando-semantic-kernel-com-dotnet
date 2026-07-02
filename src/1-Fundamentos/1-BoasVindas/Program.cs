using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace BoasVindas;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 01: Hello World com Semantic Kernel e Ollama ===");
        Console.WriteLine();

        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();

        const string prompt = "Voc� pode me responder com uma mensagem simples de boas-vindas?";

        Console.WriteLine($"Usu�rio: {prompt}");
        Console.WriteLine();
        Console.Write("IA: ");

        var resultado = await kernel.InvokePromptAsync(prompt);

        Console.WriteLine(resultado.GetValue<string>());
        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
