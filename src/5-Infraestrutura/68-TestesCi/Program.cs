using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace TestesCi;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 68: Testes no CI ===");
        Console.WriteLine();
        Console.WriteLine("Padrão de testes: dotnet test na pipeline CI.");
        bool ValidarPlugin(int a, int b) => a + b == 30;
        Console.WriteLine($"Teste mock: {(ValidarPlugin(15, 15) ? "PASS" : "FAIL")}");

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
