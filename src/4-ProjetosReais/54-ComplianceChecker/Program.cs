using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace ComplianceChecker;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 54: Verificador de compliance ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(
            "Você é especialista em conformidade regulatória LGPD. Dê uma dica prática em 2 frases."
        );
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
