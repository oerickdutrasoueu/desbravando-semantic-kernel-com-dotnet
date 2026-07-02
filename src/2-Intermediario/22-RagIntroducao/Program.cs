using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace RagIntroducao;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 22: Introdução ao RAG ===");
        Console.WriteLine();
        var documentos = new Dictionary<string, string>
        {
            ["sk"] = "Semantic Kernel é um SDK da Microsoft para orquestrar IA.",
            ["ollama"] = "Ollama executa modelos LLM localmente via API HTTP.",
            ["dotnet"] = ".NET 9 é a plataforma Microsoft para aplicações modernas.",
        };
        var pergunta = "O que é Ollama?";
        var termo = "ollama";
        var contexto = documentos.GetValueOrDefault(termo, "");
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.WriteLine($"Contexto recuperado: {contexto}");
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(
            "Use o contexto para responder.\nContexto: {{$ctx}}\nPergunta: {{$p}}",
            new KernelArguments { ["ctx"] = contexto, ["p"] = pergunta }
        );
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
