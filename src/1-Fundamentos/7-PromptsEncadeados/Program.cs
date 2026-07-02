using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace PromptsEncadeados;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 07: Prompts encadeados ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var ideias = await kernel.InvokePromptAsync(
            "Liste 3 ideias curtas de projeto com Semantic Kernel."
        );
        Console.WriteLine("Ideias geradas:");
        Console.WriteLine(ideias.GetValue<string>());
        Console.WriteLine();
        var refinado = await kernel.InvokePromptAsync(
            "Escolha a melhor ideia abaixo e descreva em 2 frases:\n{{$ideias}}",
            new KernelArguments { ["ideias"] = ideias.GetValue<string>() }
        );
        Console.Write("Ideia refinada: ");
        Console.WriteLine(refinado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
