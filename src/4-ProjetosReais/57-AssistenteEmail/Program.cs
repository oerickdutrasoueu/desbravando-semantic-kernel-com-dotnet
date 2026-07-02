using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace AssistenteEmail;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 57: Assistente de e-mail ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(
            "Você é especialista em rascunho de e-mails profissionais. Dê uma dica prática em 2 frases."
        );
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
