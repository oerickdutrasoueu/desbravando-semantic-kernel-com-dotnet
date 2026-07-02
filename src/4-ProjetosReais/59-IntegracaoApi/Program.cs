using System.ComponentModel;
using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace IntegracaoApi;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 59: Integração com API ===");
        Console.WriteLine();
        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();

        kernel.ImportPluginFromType<ApiPlugin>();
        var pedido = await kernel.InvokeAsync(
            "Api",
            "ConsultarPedido",
            new KernelArguments { ["id"] = "12345" }
        );
        Console.WriteLine($"API: {pedido.GetValue<string>()}");
        Console.Write("Assistente: ");
        var r = await kernel.InvokePromptAsync(
            "Como consulta a APIs corporativas via plugin? Responda em 2 frases em português."
        );
        Console.WriteLine(r.GetValue<string>());

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}

internal class ApiPlugin
{
    [KernelFunction]
    public string ConsultarPedido(string id) => $"Pedido {id}: status=enviado";
}
