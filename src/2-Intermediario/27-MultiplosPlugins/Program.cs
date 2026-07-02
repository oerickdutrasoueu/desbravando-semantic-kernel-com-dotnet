using System.ComponentModel;
using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace MultiplosPlugins;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 27: Múltiplos plugins ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        kernel.ImportPluginFromType<TempoPlugin>();
        kernel.ImportPluginFromType<HoraPlugin>();
        var data = await kernel.InvokeAsync("Tempo", "Hoje");
        var hora = await kernel.InvokeAsync("Hora", "Agora");
        Console.WriteLine($"Data: {data.GetValue<string>()} | Hora: {hora.GetValue<string>()}");

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}

internal class TempoPlugin
{
    [KernelFunction]
    public string Hoje() => DateTime.Today.ToString("dd/MM/yyyy");
}

internal class HoraPlugin
{
    [KernelFunction]
    public string Agora() => DateTime.Now.ToString("HH:mm");
}
