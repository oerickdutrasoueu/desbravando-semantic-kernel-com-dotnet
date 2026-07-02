using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace FallbackOllama;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 79: Fallback quando Ollama falha ===");
        Console.WriteLine();
        async Task<string> InvocarComFallbackAsync(Kernel kernel, string prompt)
        {
            try
            {
                return await kernel
                    .InvokePromptAsync(prompt)
                    .ContinueWith(t => t.Result.GetValue<string>() ?? "");
            }
            catch
            {
                return "Serviço temporariamente indisponível. Tente novamente.";
            }
        }
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var resposta = await InvocarComFallbackAsync(kernel, "Olá");
        Console.WriteLine(resposta);

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
