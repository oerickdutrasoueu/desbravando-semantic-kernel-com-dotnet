using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;
using OllamaSharp;

namespace DockerOllama;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 61: Ollama com Docker ===");
        Console.WriteLine();

        var endpoint =
            Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT") ?? "http://localhost:11434";
        Console.WriteLine($"Verificando Ollama em: {endpoint}");
        Console.WriteLine();

        var client = new OllamaApiClient(endpoint);

        try
        {
            var modelos = await client.ListLocalModelsAsync();
            var lista = modelos.ToList();

            Console.WriteLine($"Modelos disponíveis ({lista.Count}):");
            foreach (var modelo in lista)
            {
                Console.WriteLine($"  - {modelo.Name}");
            }

            if (lista.Count == 0)
            {
                Console.WriteLine();
                Console.WriteLine("Nenhum modelo encontrado. Execute: ollama pull phi3");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Testando integração com Semantic Kernel...");

            var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion(endpoint).Build();
            var resultado = await kernel.InvokePromptAsync(
                "Responda em uma frase: o Ollama está acessível para o Semantic Kernel?"
            );

            Console.WriteLine($"IA: {resultado.GetValue<string>()}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Falha ao conectar ao Ollama.");
            Console.WriteLine($"Erro: {ex.Message}");
            Console.WriteLine();
            Console.WriteLine("Suba o serviço com:");
            Console.WriteLine(
                "  docker compose -f src/5-Infraestrutura/61-DockerOllama/docker-compose.yml up -d"
            );
        }

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
