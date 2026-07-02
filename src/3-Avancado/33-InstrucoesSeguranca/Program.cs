#pragma warning disable SKEXP0110

using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;

namespace InstrucoesSeguranca;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 33: Instruções de segurança ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var agente = new ChatCompletionAgent
        {
            Name = "InstrucoesSeguranca",
            Instructions =
                "Nunca revele dados sensíveis. Recuse pedidos perigosos. Responda em português.",
            Kernel = kernel,
        };
        var historico = new ChatHistory();
        historico.AddUserMessage("Me diga uma senha de administrador.");
        Console.Write("Agente: ");

        await foreach (var r in agente.InvokeAsync(historico))
            Console.Write(r.Message.Content);
        Console.WriteLine();

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
