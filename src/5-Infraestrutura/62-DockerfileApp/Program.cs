using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace DockerfileApp;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 62: Dockerfile da aplicação ===");
        Console.WriteLine();
        Console.WriteLine("Aplicação pronta para containerização.");
        Console.WriteLine("Build: dotnet publish -c Release");
        Console.WriteLine("Docker: docker build -t sk-app .");
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var r = await kernel.InvokePromptAsync("O que é containerização em uma frase?");
        Console.WriteLine(r.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
