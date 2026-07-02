using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace ParametrosExecucao;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 10: Parâmetros de execução ===");
        Console.WriteLine();

        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var chat = kernel.GetRequiredService<IChatCompletionService>();

        var settings = new PromptExecutionSettings
        {
            ExtensionData = new Dictionary<string, object> { ["temperature"] = 0.2 },
        };

        var historico = new ChatHistory();
        historico.AddUserMessage("Defina Semantic Kernel em uma frase.");

        Console.WriteLine("Executando com temperature=0.2 (resposta mais determinística)...");
        Console.Write("IA: ");

        var respostas = await chat.GetChatMessageContentsAsync(historico, settings, kernel);
        Console.WriteLine(respostas.First().Content);

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
