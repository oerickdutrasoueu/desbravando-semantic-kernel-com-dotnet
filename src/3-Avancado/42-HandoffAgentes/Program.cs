#pragma warning disable SKEXP0110

using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;

namespace HandoffAgentes;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 42: Handoff entre agentes ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var triagem = new ChatCompletionAgent
        {
            Name = "Triagem",
            Instructions = "Classifique o assunto em: vendas ou suporte.",
            Kernel = kernel,
        };
        var h = new ChatHistory();
        h.AddUserMessage("Quero cancelar minha assinatura.");
        Console.Write("Triagem: ");
        await foreach (var r in triagem.InvokeAsync(h))
            Console.Write(r.Message.Content);
        Console.WriteLine();
        var suporte = new ChatCompletionAgent
        {
            Name = "Suporte",
            Instructions = "Especialista em cancelamentos.",
            Kernel = kernel,
        };
        h.AddUserMessage("Encaminhe para suporte e responda em uma frase.");
        Console.Write("Suporte: ");
        await foreach (var r in suporte.InvokeAsync(h))
            Console.Write(r.Message.Content);
        Console.WriteLine();

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
