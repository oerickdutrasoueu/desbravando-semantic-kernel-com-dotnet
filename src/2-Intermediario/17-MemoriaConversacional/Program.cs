using System.ComponentModel;
using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace MemoriaConversacional;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 17: Memória conversacional ===");
        Console.WriteLine();

        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        kernel.ImportPluginFromObject(new PerfilUsuarioPlugin(), "Perfil");

        var chat = kernel.GetRequiredService<IChatCompletionService>();
        var historico = new ChatHistory();

        await ExecutarTurno(
            chat,
            historico,
            kernel,
            "Meu nome é Marina e prefiro respostas objetivas.",
            salvarPerfil: true
        );

        await ExecutarTurno(
            chat,
            historico,
            kernel,
            "Como você deve responder e qual é o meu nome?",
            salvarPerfil: false
        );

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }

    private static async Task ExecutarTurno(
        IChatCompletionService chat,
        ChatHistory historico,
        Kernel kernel,
        string mensagemUsuario,
        bool salvarPerfil
    )
    {
        if (salvarPerfil)
        {
            await kernel.InvokeAsync(
                "Perfil",
                "RegistrarPreferencia",
                new KernelArguments { ["preferencia"] = "respostas objetivas" }
            );
            await kernel.InvokeAsync(
                "Perfil",
                "RegistrarNome",
                new KernelArguments { ["nome"] = "Marina" }
            );
        }

        var contexto = await kernel.InvokeAsync("Perfil", "ObterContexto");
        historico.AddSystemMessage(contexto.GetValue<string>() ?? string.Empty);
        historico.AddUserMessage(mensagemUsuario);

        Console.WriteLine($"Usuário: {mensagemUsuario}");
        Console.Write("IA: ");

        var respostas = await chat.GetChatMessageContentsAsync(historico);
        var resposta = respostas.First().Content ?? string.Empty;

        historico.AddAssistantMessage(resposta);
        Console.WriteLine(resposta);
        Console.WriteLine();
    }
}

internal sealed class PerfilUsuarioPlugin
{
    private string? nome;
    private string? preferencia;

    [KernelFunction("RegistrarNome")]
    [Description("Armazena o nome do usuário na memória da sessão.")]
    public string RegistrarNome(string nome)
    {
        this.nome = nome;
        return $"Nome '{nome}' registrado.";
    }

    [KernelFunction("RegistrarPreferencia")]
    [Description("Armazena a preferência de estilo de resposta do usuário.")]
    public string RegistrarPreferencia(string preferencia)
    {
        this.preferencia = preferencia;
        return $"Preferência '{preferencia}' registrada.";
    }

    [KernelFunction("ObterContexto")]
    [Description("Retorna o contexto memorizado do usuário.")]
    public string ObterContexto()
    {
        return $"Contexto memorizado: nome={nome ?? "desconhecido"}, preferencia={preferencia ?? "nenhuma"}.";
    }
}
