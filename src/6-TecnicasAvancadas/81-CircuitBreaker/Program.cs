using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace CircuitBreaker;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 81: Circuit breaker ===");
        Console.WriteLine();
        var falhas = 0;
        var aberto = false;
        async Task<string> ExecutarAsync(Func<Task<string>> action)
        {
            if (aberto)
                return "Circuit aberto - serviço indisponível";
            try
            {
                var r = await action();
                falhas = 0;
                return r;
            }
            catch
            {
                falhas++;
                if (falhas >= 3)
                    aberto = true;
                throw;
            }
        }
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        try
        {
            var r = await ExecutarAsync(async () =>
                (await kernel.InvokePromptAsync("OK")).GetValue<string>() ?? ""
            );
            Console.WriteLine(r);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
