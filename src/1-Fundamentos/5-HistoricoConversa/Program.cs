using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace HistoricoConversa;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 05: Histórico de conversa ===");
        Console.WriteLine();

        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var chat = kernel.GetRequiredService<IChatCompletionService>();

        var historico = new ChatHistory();
        historico.AddUserMessage("Meu nome é Carlos e trabalho com C#.");
        historico.AddUserMessage("Qual é o meu nome e qual linguagem eu uso?");

        Console.WriteLine("Mensagens enviadas:");
        foreach (var mensagem in historico)
        {
            Console.WriteLine($"  [{mensagem.Role}]: {mensagem.Content}");
        }

        Console.WriteLine();
        Console.Write("IA: ");

        var respostas = await chat.GetChatMessageContentsAsync(historico);
        var resposta = respostas.First().Content ?? string.Empty;

        Console.WriteLine(resposta);
        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
