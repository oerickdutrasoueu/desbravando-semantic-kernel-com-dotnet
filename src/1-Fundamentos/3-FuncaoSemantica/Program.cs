using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace FuncaoSemantica;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 03: Função semântica ===");
        Console.WriteLine();

        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();

        var resumirTexto = kernel.CreateFunctionFromPrompt(
            """
            Resuma o texto abaixo em no máximo {{$maxPalavras}} palavras.
            Mantenha o idioma original do texto.

            Texto:
            {{$texto}}
            """
        );

        kernel.ImportPluginFromFunctions("Texto", [resumirTexto]);

        const string textoLongo = """
            O Semantic Kernel é um SDK da Microsoft que facilita a integração
            de modelos de linguagem em aplicações .NET. Ele oferece abstrações
            para prompts, plugins, memória e agentes, permitindo construir
            soluções de IA de forma modular e escalável.
            """;

        var argumentos = new KernelArguments { ["texto"] = textoLongo, ["maxPalavras"] = "20" };

        Console.WriteLine("Texto original:");
        Console.WriteLine(textoLongo);
        Console.WriteLine();
        Console.Write("Resumo (IA): ");

        var resultado = await kernel.InvokeAsync("Texto", "resumirTexto", argumentos);

        Console.WriteLine(resultado.GetValue<string>());
        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
