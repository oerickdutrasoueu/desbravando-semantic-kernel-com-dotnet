using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using OllamaSharp;

namespace DesbravandoSKComDotNet.Ollama;

public static class OllamaKernelBuilderExtensions
{
    public static IKernelBuilder AddOllamaChatCompletion(
        this IKernelBuilder builder,
        string? endpoint = null,
        string? modelId = null
    )
    {
        var ollamaEndpoint =
            endpoint
            ?? Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT")
            ?? "http://localhost:11434";

        var ollamaModel = modelId ?? Environment.GetEnvironmentVariable("OLLAMA_MODEL") ?? "phi3";

        builder.Services.AddSingleton(_ => new OllamaOptions(ollamaEndpoint, ollamaModel));
        builder.Services.AddSingleton<IOllamaApiClient>(_ => new OllamaApiClient(ollamaEndpoint));
        builder.Services.AddSingleton<IChatCompletionService, OllamaChatCompletionService>();

        return builder;
    }
}

public sealed record OllamaOptions(string Endpoint, string ModelId);
