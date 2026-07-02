#pragma warning disable SKEXP0110

using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;

namespace AgenteConversacional;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 31: Agente conversacional ===");
        Console.WriteLine();

        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();

        var agente = new ChatCompletionAgent
        {
            Name = "AssistenteDotNet",
            Instructions = """
                Você é um assistente especializado em .NET e Semantic Kernel.
                Responda sempre em português do Brasil de forma clara e objetiva.
                """,
            Kernel = kernel,
        };

        var historico = new ChatHistory();
        historico.AddUserMessage(
            "Quais são os três primeiros passos para começar com Semantic Kernel?"
        );

        Console.WriteLine($"Usuário: {historico.Last().Content}");
        Console.WriteLine();
        Console.Write("Agente: ");

        await foreach (var resposta in agente.InvokeAsync(historico))
        {
            Console.Write(resposta.Message.Content);
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
