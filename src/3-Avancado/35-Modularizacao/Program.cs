using System.ComponentModel;
using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace Modularizacao;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 35: Modularização ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        kernel.ImportPluginFromType<EstoquePlugin>();
        var r = await kernel.InvokeAsync("Estoque", "Status");
        Console.WriteLine($"Plugin modular: {r.GetValue<string>()}");

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}

internal class EstoquePlugin
{
    [KernelFunction]
    public string Status() => "Estoque OK";
}
