#pragma warning disable SKEXP0110

using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;

namespace RevisaoAvancado;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 45: Revisão — Avançado ===");
        Console.WriteLine();
        var entrada = "Como proteger APIs com IA?";
        if (entrada.Length > 200)
            return;
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var agente = new ChatCompletionAgent
        {
            Name = "Seguranca",
            Instructions = "Especialista em segurança de APIs com IA.",
            Kernel = kernel,
        };
        var h = new ChatHistory();
        h.AddUserMessage(entrada);
        Console.Write("Agente: ");
        await foreach (var r in agente.InvokeAsync(h))
            Console.Write(r.Message.Content);
        Console.WriteLine();
    }
}
