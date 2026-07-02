#pragma warning disable SKEXP0110

using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;

namespace LogsAgente;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 40: Logs de agente ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var agente = new ChatCompletionAgent
        {
            Name = "LogsAgente",
            Instructions = "Assistente com logging.",
            Kernel = kernel,
        };
        var historico = new ChatHistory();
        historico.AddUserMessage("Olá!");
        Console.Write("Agente: ");

        Console.WriteLine("[LOG] Agente iniciado");

        await foreach (var r in agente.InvokeAsync(historico))
            Console.Write(r.Message.Content);
        Console.WriteLine();

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
