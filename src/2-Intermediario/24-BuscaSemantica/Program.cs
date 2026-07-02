using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace BuscaSemantica;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 24: Busca semântica simplificada ===");
        Console.WriteLine();
        var docs = new[]
        {
            "API REST com .NET",
            "Machine Learning básico",
            "Semantic Kernel plugins",
        };
        var query = "kernel plugins IA";
        var melhor = docs.OrderByDescending(d =>
                query.Split(' ').Count(t => d.Contains(t, StringComparison.OrdinalIgnoreCase))
            )
            .First();
        Console.WriteLine($"Melhor match: {melhor}");
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(
            "Explique o tema '{{$tema}}' em uma frase.",
            new KernelArguments { ["tema"] = melhor }
        );
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
