using System.Text;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using OllamaSharp;
using OllamaSharp.Models.Chat;

namespace DesbravandoSKComDotNet.Ollama;

public class OllamaChatCompletionService : IChatCompletionService
{
    private readonly IOllamaApiClient ollamaApiClient;
    private readonly OllamaOptions options;

    public OllamaChatCompletionService(IOllamaApiClient ollamaApiClient, OllamaOptions options)
    {
        this.ollamaApiClient = ollamaApiClient;
        this.options = options;
    }

    public IReadOnlyDictionary<string, object?> Attributes => new Dictionary<string, object?>();

    public async Task<IReadOnlyList<ChatMessageContent>> GetChatMessageContentsAsync(
        ChatHistory chatHistory,
        PromptExecutionSettings? executionSettings = null,
        Kernel? kernel = null,
        CancellationToken cancellationToken = default
    )
    {
        var request = CreateChatRequest(chatHistory);

        var content = new StringBuilder();
        List<ChatResponseStream> innerContent = [];
        AuthorRole? authorRole = null;

        await foreach (var response in ollamaApiClient.ChatAsync(request, cancellationToken))
        {
            if (response?.Message is null)
            {
                continue;
            }

            innerContent.Add(response);

            if (response.Message.Content is not null)
            {
                content.Append(response.Message.Content);
            }

            authorRole = GetAuthorRole(response.Message.Role);
        }

        return
        [
            new ChatMessageContent
            {
                Role = authorRole ?? AuthorRole.Assistant,
                Content = content.ToString(),
                InnerContent = innerContent,
                ModelId = options.ModelId,
            },
        ];
    }

    public async IAsyncEnumerable<StreamingChatMessageContent> GetStreamingChatMessageContentsAsync(
        ChatHistory chatHistory,
        PromptExecutionSettings? executionSettings = null,
        Kernel? kernel = null,
        [System.Runtime.CompilerServices.EnumeratorCancellation]
            CancellationToken cancellationToken = default
    )
    {
        var request = CreateChatRequest(chatHistory);

        await foreach (var response in ollamaApiClient.ChatAsync(request, cancellationToken))
        {
            if (response?.Message is null)
            {
                continue;
            }

            yield return new StreamingChatMessageContent(
                role: GetAuthorRole(response.Message.Role) ?? AuthorRole.Assistant,
                content: response.Message.Content,
                innerContent: response,
                modelId: options.ModelId
            );
        }
    }

    private ChatRequest CreateChatRequest(ChatHistory chatHistory)
    {
        var messages = chatHistory
            .Select(message => new Message
            {
                Role = MapAuthorRole(message.Role),
                Content = message.Content,
            })
            .ToList();

        return new ChatRequest
        {
            Messages = messages,
            Stream = true,
            Model = options.ModelId,
        };
    }

    private static ChatRole MapAuthorRole(AuthorRole role)
    {
        if (role == AuthorRole.User)
        {
            return ChatRole.User;
        }

        if (role == AuthorRole.Assistant)
        {
            return ChatRole.Assistant;
        }

        if (role == AuthorRole.System)
        {
            return ChatRole.System;
        }

        return ChatRole.User;
    }

    private static AuthorRole? GetAuthorRole(ChatRole? role) =>
        role?.ToString().ToUpperInvariant() switch
        {
            "USER" => AuthorRole.User,
            "ASSISTANT" => AuthorRole.Assistant,
            "SYSTEM" => AuthorRole.System,
            _ => null,
        };
}
