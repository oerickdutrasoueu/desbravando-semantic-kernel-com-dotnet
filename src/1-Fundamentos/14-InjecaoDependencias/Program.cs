using DesbravandoSKComDotNet.Ollama;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;

namespace InjecaoDependencias;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 14: Injeção de dependências ===");
        Console.WriteLine();
        var builder = Kernel.CreateBuilder().AddOllamaChatCompletion();
        builder.Services.AddSingleton<IMensagemService, MensagemService>();
        var kernel = builder.Build();
        var servico = kernel.Services.GetRequiredService<IMensagemService>();
        var prompt = servico.ObterPrompt();
        Console.WriteLine($"Prompt do serviço: {prompt}");
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(prompt);
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}

internal interface IMensagemService
{
    string ObterPrompt();
}

internal sealed class MensagemService : IMensagemService
{
    public string ObterPrompt() => "Explique injeção de dependências em uma frase.";
}
