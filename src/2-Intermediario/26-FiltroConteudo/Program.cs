using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace FiltroConteudo;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 26: Filtro de conteúdo ===");
        Console.WriteLine();
        string Filtrar(string texto) =>
            texto.Replace("palavrão", "***", StringComparison.OrdinalIgnoreCase);
        var entrada = "Explique o que é um palavrão em contexto linguístico.";
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var resultado = await kernel.InvokePromptAsync(entrada);
        var saida = Filtrar(resultado.GetValue<string>() ?? "");
        Console.WriteLine($"Saída filtrada: {saida}");

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
