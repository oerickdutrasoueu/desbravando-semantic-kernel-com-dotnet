using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace PromptSistema;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 06: Prompt de sistema ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var chat = kernel.GetRequiredService<IChatCompletionService>();
        var historico = new ChatHistory();
        historico.AddSystemMessage(
            "Você é um professor de .NET. Responda de forma didática em português."
        );
        historico.AddUserMessage("O que é um record em C#?");
        Console.Write("IA: ");
        var resposta = await chat.GetChatMessageContentsAsync(historico);
        Console.WriteLine(resposta.First().Content);

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
