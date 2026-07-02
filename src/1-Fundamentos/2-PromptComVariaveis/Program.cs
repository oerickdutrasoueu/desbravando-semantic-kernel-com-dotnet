using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace PromptComVariaveis;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 02: Prompt com variáveis ===");
        Console.WriteLine();

        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();

        const string template = """
            Olá, {{$nome}}!
            Explique em uma frase simples o que é {{$tecnologia}} para um desenvolvedor .NET.
            """;

        var argumentos = new KernelArguments
        {
            ["nome"] = "Ana",
            ["tecnologia"] = "Semantic Kernel",
        };

        Console.WriteLine("Template:");
        Console.WriteLine(template);
        Console.WriteLine();
        Console.WriteLine(
            $"Variáveis: nome={argumentos["nome"]}, tecnologia={argumentos["tecnologia"]}"
        );
        Console.WriteLine();
        Console.Write("IA: ");

        var resultado = await kernel.InvokePromptAsync(template, argumentos);

        Console.WriteLine(resultado.GetValue<string>());
        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
