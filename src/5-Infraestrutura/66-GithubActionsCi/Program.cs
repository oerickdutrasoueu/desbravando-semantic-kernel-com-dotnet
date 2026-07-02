using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace GithubActionsCi;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 66: GitHub Actions CI ===");
        Console.WriteLine();
        Console.WriteLine("CI configurado em .github/workflows/ci.yml");
        Console.WriteLine("Execute localmente: dotnet build DesbravandoSKComDotNet.sln");

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
