using System.ComponentModel;
using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace RevisaoIntermediario;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 30: Revisão Intermediário ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        kernel.ImportPluginFromType<MemoriaPlugin>();
        await kernel.InvokeAsync(
            "Memoria",
            "SalvarNome",
            new KernelArguments { ["nome"] = "Pedro" }
        );
        var nome = await kernel.InvokeAsync("Memoria", "ObterNome");
        var chat = kernel.GetRequiredService<IChatCompletionService>();
        var h = new ChatHistory();
        h.AddUserMessage($"Meu nome é {nome.GetValue<string>()}. Confirme em uma frase.");
        Console.Write("IA: ");
        var r = await chat.GetChatMessageContentsAsync(h);
        Console.WriteLine(r.First().Content);

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}

internal class MemoriaPlugin
{
    private string? _nome;

    [KernelFunction]
    public void SalvarNome(string nome) => _nome = nome;

    [KernelFunction]
    public string ObterNome() => _nome ?? "desconhecido";
}
