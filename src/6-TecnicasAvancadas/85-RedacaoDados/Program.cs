using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace RedacaoDados;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 85: Redação de dados sensíveis ===");
        Console.WriteLine();
        string Redact(string texto) =>
            System.Text.RegularExpressions.Regex.Replace(
                texto,
                @"\d{3}\.\d{3}\.\d{3}-\d{2}",
                "***.***.***-**"
            );
        var entrada = "O CPF do cliente é 123.456.789-00";
        var seguro = Redact(entrada);
        Console.WriteLine($"Original: {entrada}");
        Console.WriteLine($"Redigido: {seguro}");
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var r = await kernel.InvokePromptAsync($"Analise o texto sem expor dados: {seguro}");
        Console.WriteLine(r.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
