using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace DeployLocal;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 71: Deploy local ===");
        Console.WriteLine();
        Console.WriteLine("Deploy local: dotnet publish -c Release -o ./publish");
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var r = await kernel.InvokePromptAsync("Deploy local concluído. Confirme em uma palavra.");
        Console.WriteLine(r.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
