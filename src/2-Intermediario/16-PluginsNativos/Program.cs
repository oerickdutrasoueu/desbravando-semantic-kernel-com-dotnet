using System.ComponentModel;
using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace PluginsNativos;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 16: Plugins nativos ===");
        Console.WriteLine();

        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        kernel.ImportPluginFromType<CalculadoraPlugin>();

        var argumentos = new KernelArguments { ["a"] = 15, ["b"] = 27 };

        Console.WriteLine("Invocando plugin nativo Calculadora.Somar(15, 27)...");
        var resultadoNativo = await kernel.InvokeAsync("Calculadora", "Somar", argumentos);
        Console.WriteLine($"Resultado: {resultadoNativo.GetValue<int>()}");
        Console.WriteLine();

        var explicar = kernel.CreateFunctionFromPrompt(
            """
            Você recebeu o resultado de uma soma feita por um plugin nativo.
            Valor: {{$resultado}}
            Explique em uma frase como plugins nativos complementam o Semantic Kernel.
            """
        );

        Console.Write("IA: ");
        var explicacao = await kernel.InvokeAsync(
            explicar,
            new KernelArguments { ["resultado"] = resultadoNativo.GetValue<int>() }
        );

        Console.WriteLine(explicacao.GetValue<string>());
        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}

internal sealed class CalculadoraPlugin
{
    [KernelFunction("Somar")]
    [Description("Soma dois números inteiros.")]
    public int Somar(int a, int b) => a + b;

    [KernelFunction("Multiplicar")]
    [Description("Multiplica dois números inteiros.")]
    public int Multiplicar(int a, int b) => a * b;
}
