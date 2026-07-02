using System.ComponentModel;
using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace AutenticacaoMock;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 36: Autenticação mock ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        kernel.ImportPluginFromType<AuthPlugin>();
        var token = "token-valido";
        var ok = await kernel.InvokeAsync(
            "Auth",
            "ValidarToken",
            new KernelArguments { ["token"] = token }
        );
        if (!ok.GetValue<bool>())
        {
            Console.WriteLine("Acesso negado.");
            return;
        }
        Console.Write("IA: ");
        var r = await kernel.InvokePromptAsync("Confirme acesso autorizado em uma frase.");
        Console.WriteLine(r.GetValue<string>());
    }
}

internal class AuthPlugin
{
    [KernelFunction]
    public bool ValidarToken(string token) => token == "token-valido";
}
