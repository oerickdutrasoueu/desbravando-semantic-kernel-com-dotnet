using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace AnaliseDocumentos;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 49: Análise de documentos ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(
            "Você é especialista em análise de contratos corporativos. Dê uma dica prática em 2 frases."
        );
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
