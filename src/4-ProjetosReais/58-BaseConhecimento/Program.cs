using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace BaseConhecimento;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 58: Base de conhecimento ===");
        Console.WriteLine();
        var kb = new[] { "Política de férias: 30 dias", "VPN: usar sempre fora do escritório" };
        var ctx = string.Join("; ", kb);
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.WriteLine($"KB: {ctx}");
        Console.Write("Assistente: ");
        var r = await kernel.InvokePromptAsync(
            "Use a KB: {{$ctx}}. Responda: como acessar VPN?",
            new KernelArguments { ["ctx"] = ctx }
        );
        Console.WriteLine(r.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
