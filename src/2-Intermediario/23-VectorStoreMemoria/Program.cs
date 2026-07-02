using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace VectorStoreMemoria;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 23: Vector store em memória ===");
        Console.WriteLine();
        var store = new List<(string Id, string Texto)>
        {
            ("1", "Férias CLT: 30 dias após 12 meses."),
            ("2", "Home office: 3 dias por semana permitidos."),
            ("3", "Benefícios: VR, VA e plano de saúde."),
        };
        var consulta = "férias";
        var encontrado = store.FirstOrDefault(d =>
            d.Texto.Contains(consulta, StringComparison.OrdinalIgnoreCase)
        );
        Console.WriteLine($"Documento encontrado: {encontrado.Texto}");
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        Console.Write("IA: ");
        var resultado = await kernel.InvokePromptAsync(
            "Com base em: {{$doc}}, responda: quantos dias de férias?",
            new KernelArguments { ["doc"] = encontrado.Texto }
        );
        Console.WriteLine(resultado.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}
