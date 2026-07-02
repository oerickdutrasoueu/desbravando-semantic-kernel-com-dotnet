using DesbravandoSKComDotNet.Ollama;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;

namespace LoggingObservabilidade;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 76: Logging e observabilidade ===");
        Console.WriteLine();

        using var loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        var logger = loggerFactory.CreateLogger("SemanticKernelApp");

        logger.LogInformation("Iniciando aplicação com logging estruturado");

        var kernelBuilder = Kernel.CreateBuilder().AddOllamaChatCompletion();
        kernelBuilder.Services.AddSingleton(loggerFactory);
        kernelBuilder.Services.AddLogging();

        var kernel = kernelBuilder.Build();

        const string prompt = "Explique em uma frase por que logs são importantes em apps de IA.";

        logger.LogInformation("Enviando prompt ao modelo. Tamanho: {TamanhoPrompt}", prompt.Length);

        var inicio = DateTime.UtcNow;
        var resultado = await kernel.InvokePromptAsync(prompt);
        var duracao = DateTime.UtcNow - inicio;

        logger.LogInformation(
            "Resposta recebida em {DuracaoMs}ms. Tamanho: {TamanhoResposta}",
            duracao.TotalMilliseconds,
            resultado.GetValue<string>()?.Length ?? 0
        );

        Console.WriteLine();
        Console.WriteLine($"IA: {resultado.GetValue<string>()}");
        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
