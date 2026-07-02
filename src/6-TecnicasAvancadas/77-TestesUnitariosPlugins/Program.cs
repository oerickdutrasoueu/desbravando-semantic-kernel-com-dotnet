using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace TestesUnitariosPlugins;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 77: Testes unitários de plugins ===");
        Console.WriteLine();
        var resultado = Calculadora.Somar(2, 3);
        Console.WriteLine(
            $"Teste unitário Somar(2,3) = {resultado} -> {(resultado == 5 ? "PASS" : "FAIL")}"
        );

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}

internal static class Calculadora
{
    public static int Somar(int a, int b) => a + b;
}
