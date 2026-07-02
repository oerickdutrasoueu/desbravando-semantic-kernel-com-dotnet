using System.ComponentModel;
using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace InvocacaoAutomatica;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 28: Invocação automática ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        kernel.ImportPluginFromType<MathPlugin>();
        var pergunta = "Calcule 2 elevado a 10";
        if (pergunta.Contains("elevado", StringComparison.OrdinalIgnoreCase))
        {
            var r = await kernel.InvokeAsync(
                "Math",
                "Potencia",
                new KernelArguments { ["baseNum"] = 2.0, ["exp"] = 10.0 }
            );
            Console.WriteLine($"Resultado via plugin: {r.GetValue<double>()}");
        }

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}

internal class MathPlugin
{
    [KernelFunction]
    public double Potencia(double baseNum, double exp) => Math.Pow(baseNum, exp);
}
