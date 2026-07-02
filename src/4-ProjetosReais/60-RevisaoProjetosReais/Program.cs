using System.ComponentModel;
using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace RevisaoProjetosReais;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 60: Revisão — Projetos reais ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        kernel.ImportPluginFromType<DeptoPlugin>();
        var rh = await kernel.InvokeAsync("Depto", "Rh");
        var vendas = await kernel.InvokeAsync("Depto", "Vendas");
        Console.WriteLine($"{rh.GetValue<string>()} | {vendas.GetValue<string>()}");
        Console.Write("IA: ");
        var r = await kernel.InvokePromptAsync("Resuma em uma frase um portal corporativo com IA.");
        Console.WriteLine(r.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}

internal class DeptoPlugin
{
    [KernelFunction]
    public string Rh() => "RH: férias 30 dias";

    [KernelFunction]
    public string Vendas() => "Vendas: meta Q1 100k";
}
