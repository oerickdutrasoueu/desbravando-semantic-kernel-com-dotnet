using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace IntroducaoMultimodal;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 91: Introdução à IA multimodal ===");
        Console.WriteLine();

        var modelo = Environment.GetEnvironmentVariable("OLLAMA_MODEL") ?? "phi3";
        Console.WriteLine($"Modelo atual: {modelo}");
        Console.WriteLine("Este exemplo prepara o terreno para modelos multimodais (ex.: llava).");
        Console.WriteLine();

        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();

        const string cenario = """
            Um usuário enviou uma foto de um dashboard com gráficos de vendas.
            Descreva como um assistente multimodal poderia analisar essa imagem
            e responder perguntas sobre tendências de vendas.
            """;

        var prompt = """
            Você está em modo de planejamento para um recurso multimodal.
            Cenário: {{$cenario}}
            Responda em 3 tópicos curtos: entrada, processamento e saída esperada.
            """;

        Console.WriteLine("Cenário simulado:");
        Console.WriteLine(cenario);
        Console.WriteLine();
        Console.Write("IA: ");

        var resultado = await kernel.InvokePromptAsync(
            prompt,
            new KernelArguments { ["cenario"] = cenario }
        );

        Console.WriteLine(resultado.GetValue<string>());
        Console.WriteLine();
        Console.WriteLine("Para experimentar visão computacional com Ollama:");
        Console.WriteLine("  ollama pull llava");
        Console.WriteLine(
            "  OLLAMA_MODEL=llava dotnet run --project src/7-Tendencias/91-IntroducaoMultimodal/IntroducaoMultimodal.csproj"
        );
        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
