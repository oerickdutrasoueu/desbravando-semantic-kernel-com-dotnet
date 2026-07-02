using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace CacheRespostas;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 88: Cache de respostas ===");
        Console.WriteLine();
        var cache = new Dictionary<string, string>();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        async Task<string> InvocarComCacheAsync(string prompt)
        {
            if (cache.TryGetValue(prompt, out var cached))
            {
                Console.WriteLine("(cache hit)");
                return cached;
            }
            var r = await kernel.InvokePromptAsync(prompt);
            var texto = r.GetValue<string>() ?? "";
            cache[prompt] = texto;
            return texto;
        }
        const string p = "O que é cache?";
        Console.WriteLine(await InvocarComCacheAsync(p));
        Console.WriteLine(await InvocarComCacheAsync(p));

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
