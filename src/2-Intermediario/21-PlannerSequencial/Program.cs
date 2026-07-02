using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace PlannerSequencial;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 21: Planner sequencial ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var passos = new[]
        {
            "Definir entidade Produto",
            "Criar repositório",
            "Expor endpoint GET",
        };
        var contexto = "";
        foreach (var (passo, i) in passos.Select((p, i) => (p, i + 1)))
        {
            Console.WriteLine($"Passo {i}: {passo}");
            var resultado = await kernel.InvokePromptAsync(
                "Em uma frase, descreva como implementar: {{$passo}}. Contexto anterior: {{$ctx}}",
                new KernelArguments { ["passo"] = passo, ["ctx"] = contexto }
            );
            var texto = resultado.GetValue<string>() ?? "";
            contexto += texto + " ";
            Console.WriteLine($"  -> {texto}");
        }

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
