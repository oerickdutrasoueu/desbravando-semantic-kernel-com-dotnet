using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace PlannerIntroducao;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 20: Introdução a planners ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var objetivo = "Criar um endpoint REST para consulta de produtos";
        var plano = await kernel.InvokePromptAsync(
            "Liste 3 passos numerados para atingir o objetivo: {{$objetivo}}",
            new KernelArguments { ["objetivo"] = objetivo }
        );
        Console.WriteLine("Plano gerado:");
        Console.WriteLine(plano.GetValue<string>());
        Console.WriteLine();
        Console.WriteLine("Executando passo 1...");
        Console.Write("IA: ");
        var passo1 = await kernel.InvokePromptAsync(
            "Detalhe apenas o passo 1 do plano:\n{{$plano}}",
            new KernelArguments { ["plano"] = plano.GetValue<string>() }
        );
        Console.WriteLine(passo1.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
