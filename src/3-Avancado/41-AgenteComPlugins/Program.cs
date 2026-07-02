#pragma warning disable SKEXP0110

using System.ComponentModel;
using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;

namespace AgenteComPlugins;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 41: Agente com plugins ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        kernel.ImportPluginFromType<SistemaPlugin>();
        var versao = await kernel.InvokeAsync("Sistema", "Versao");
        var agente = new ChatCompletionAgent
        {
            Name = "Suporte",
            Instructions = "Assistente de suporte técnico.",
            Kernel = kernel,
        };
        var h = new ChatHistory();
        h.AddUserMessage($"Qual a versão do sistema? É {versao.GetValue<string>()}. Confirme.");
        Console.Write("Agente: ");
        await foreach (var r in agente.InvokeAsync(h))
            Console.Write(r.Message.Content);
        Console.WriteLine();

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}

internal class SistemaPlugin
{
    [KernelFunction]
    public string Versao() => "1.0.0";
}
