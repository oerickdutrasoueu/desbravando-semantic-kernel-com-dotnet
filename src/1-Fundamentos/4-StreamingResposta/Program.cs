using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace StreamingResposta;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 04: Streaming de resposta ===");
        Console.WriteLine();

        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var chat = kernel.GetRequiredService<IChatCompletionService>();

        var historico = new ChatHistory();
        historico.AddUserMessage("Conte uma curiosidade sobre .NET em no máximo 3 frases.");

        Console.WriteLine($"Usuário: {historico.Last().Content}");
        Console.WriteLine();
        Console.Write("IA: ");

        await foreach (var trecho in chat.GetStreamingChatMessageContentsAsync(historico))
        {
            Console.Write(trecho.Content);
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
