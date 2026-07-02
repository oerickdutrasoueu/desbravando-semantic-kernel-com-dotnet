using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace RevisaoFundamentos;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 15: Revisão — Fundamentos ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var chat = kernel.GetRequiredService<IChatCompletionService>();
        var historico = new ChatHistory();
        historico.AddSystemMessage(
            "Assistente de revisão do capítulo Fundamentos. Respostas curtas em português."
        );
        Console.WriteLine("Mini chat (digite 'sair' para encerrar):");
        while (true)
        {
            Console.Write("Você: ");
            var entrada = Console.ReadLine();
            if (
                string.IsNullOrWhiteSpace(entrada)
                || entrada.Equals("sair", StringComparison.OrdinalIgnoreCase)
            )
                break;
            historico.AddUserMessage(entrada);
            Console.Write("IA: ");
            var respostas = await chat.GetChatMessageContentsAsync(historico);
            var texto = respostas.First().Content ?? "";
            historico.AddAssistantMessage(texto);
            Console.WriteLine(texto);
        }
        return;
    }
}
