using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace RetryPattern;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 80: Padrão retry ===");
        Console.WriteLine();
        async Task<string?> RetryAsync(Func<Task<string>> action, int max = 3)
        {
            for (var i = 0; i < max; i++)
            {
                try
                {
                    return await action();
                }
                catch when (i < max - 1)
                {
                    await Task.Delay((int)Math.Pow(2, i) * 500);
                }
            }
            return null;
        }
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        var r = await RetryAsync(async () =>
            (await kernel.InvokePromptAsync("OK")).GetValue<string>() ?? ""
        );
        Console.WriteLine(r ?? "Falha após retries");

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
