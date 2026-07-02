using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace ConclusaoSerie;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 100: Conclusão da série ===");
        Console.WriteLine();
        Console.WriteLine("Parabéns! Você concluiu os 100 posts da série.");
        Console.WriteLine("Próximos passos:");
        Console.WriteLine("  1. Contribua com o repositório");
        Console.WriteLine("  2. Publique seus projetos no dev.to");
        Console.WriteLine("  3. Explore agentes e RAG em produção");
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.WriteLine();
        Console.Write("IA: ");
        var r = await kernel.InvokePromptAsync(
            "Escreva uma mensagem de parabéns para quem completou 100 posts sobre Semantic Kernel. Máximo 3 frases."
        );
        Console.WriteLine(r.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
