using System.ComponentModel;
using DesbravandoSKComDotNet.Ollama;
using Microsoft.SemanticKernel;

namespace AssistenteRh;

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("=== Post 46: Assistente de RH corporativo ===");
        Console.WriteLine();

        var kernel = Kernel.CreateBuilder().AddOllamaChatCompletion().Build();
        kernel.ImportPluginFromType<PoliticasRhPlugin>();

        const string pergunta = "Quantos dias de férias um colaborador CLT tem direito por ano?";

        var politica = await kernel.InvokeAsync("PoliticasRh", "ObterPoliticaFerias");
        var diasAnuais = await kernel.InvokeAsync("PoliticasRh", "CalcularDiasAnuais");

        var prompt = """
            Você é um assistente de RH de uma empresa de tecnologia.
            Use os dados corporativos abaixo para responder a pergunta do colaborador.

            Política de férias:
            {{$politica}}

            Dias anuais garantidos por lei:
            {{$diasAnuais}}

            Pergunta do colaborador:
            {{$pergunta}}
            """;

        var argumentos = new KernelArguments
        {
            ["politica"] = politica.GetValue<string>(),
            ["diasAnuais"] = diasAnuais.GetValue<int>(),
            ["pergunta"] = pergunta,
        };

        Console.WriteLine($"Colaborador: {pergunta}");
        Console.WriteLine();
        Console.Write("Assistente RH: ");

        var resposta = await kernel.InvokePromptAsync(prompt, argumentos);
        Console.WriteLine(resposta.GetValue<string>());
        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para encerrar...");
        Console.ReadKey(intercept: true);
    }
}

internal sealed class PoliticasRhPlugin
{
    [KernelFunction("ObterPoliticaFerias")]
    [Description("Retorna a política interna de férias da empresa.")]
    public string ObterPoliticaFerias() =>
        "Colaboradores CLT têm direito a 30 dias de férias após 12 meses de trabalho, "
        + "podendo ser divididos em até 3 períodos, sendo um deles de no mínimo 14 dias.";

    [KernelFunction("CalcularDiasAnuais")]
    [Description("Retorna a quantidade de dias de férias garantidos por ano.")]
    public int CalcularDiasAnuais() => 30;
}
