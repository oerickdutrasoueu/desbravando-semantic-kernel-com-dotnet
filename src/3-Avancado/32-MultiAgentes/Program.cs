#pragma warning disable SKEXP0110

using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;

namespace MultiAgentes;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 32: Múltiplos agentes ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var agente = new ChatCompletionAgent
        {
            Name = "MultiAgentes",
            Instructions = "Você é um arquiteto de software.",
            Kernel = kernel,
        };
        var historico = new ChatHistory();
        historico.AddUserMessage("Qual padrão usar para plugins?");
        Console.Write("Agente: ");

        await foreach (var r in agente.InvokeAsync(historico))
            Console.Write(r.Message.Content);
        Console.WriteLine();
        var revisor = new ChatCompletionAgent
        {
            Name = "Revisor",
            Instructions = "Revise e melhore respostas técnicas em português.",
            Kernel = kernel,
        };
        historico.AddUserMessage("Revise a resposta anterior em uma frase.");
        Console.Write("Revisor: ");
        await foreach (var r in revisor.InvokeAsync(historico))
            Console.Write(r.Message.Content);
        Console.WriteLine();
        return;

        await foreach (var r in agente.InvokeAsync(historico))
            Console.Write(r.Message.Content);
        Console.WriteLine();
    }
}
