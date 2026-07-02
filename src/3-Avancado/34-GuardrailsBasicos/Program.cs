#pragma warning disable SKEXP0110

using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;

namespace GuardrailsBasicos;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 34: Guardrails básicos ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var agente = new ChatCompletionAgent
        {
            Name = "GuardrailsBasicos",
            Instructions = "Assistente corporativo seguro.",
            Kernel = kernel,
        };
        var historico = new ChatHistory();
        historico.AddUserMessage("Como resetar minha senha?");
        Console.Write("Agente: ");

        var entrada = "Como resetar minha senha?";
        if (entrada.Length > 500)
        {
            Console.WriteLine("Entrada muito longa.");
            return;
        }

        await foreach (var r in agente.InvokeAsync(historico))
            Console.Write(r.Message.Content);
        Console.WriteLine();
    }
}
