# Architecture — desbravando-semantic-kernel-com-dotnet

> Gerado automaticamente em 2026-08-24. Revise e refine.

## Estilo

- .NET modular

## Estrutura (topo do repositório)

```text
desbravando-semantic-kernel-com-dotnet/
├── scripts/
│   └── format.sh
├── src/
│   ├── 1-Fundamentos/
│   │   ├── 1-BoasVindas/
│   │   ├── 10-ParametrosExecucao/
│   │   ├── 11-SaidaEstruturada/
│   │   ├── 12-TratamentoErros/
│   │   ├── 13-AppSettings/
│   │   ├── 14-InjecaoDependencias/
│   │   ├── 15-RevisaoFundamentos/
│   │   ├── 2-PromptComVariaveis/
│   │   ├── 3-FuncaoSemantica/
│   │   ├── 4-StreamingResposta/
│   │   ├── 5-HistoricoConversa/
│   │   ├── 6-PromptSistema/
│   │   ├── 7-PromptsEncadeados/
│   │   ├── 8-PromptDeArquivo/
│   │   └── 9-ArgumentosTipados/
│   ├── 2-Intermediario/
│   │   ├── 16-PluginsNativos/
│   │   ├── 17-MemoriaConversacional/
│   │   ├── 18-PluginSemantico/
│   │   ├── 19-PluginComposto/
│   │   ├── 20-PlannerIntroducao/
│   │   ├── 21-PlannerSequencial/
│   │   ├── 22-RagIntroducao/
│   │   ├── 23-VectorStoreMemoria/
│   │   ├── 24-BuscaSemantica/
│   │   ├── 25-TemplatesReutilizaveis/
│   │   ├── 26-FiltroConteudo/
│   │   ├── 27-MultiplosPlugins/
│   │   ├── 28-InvocacaoAutomatica/
│   │   ├── 29-PipelineTexto/
```

## Raiz de código principal

`src`

## Stack detectada

| Camada | Tecnologia |
|--------|------------|
| Runtime | .NET (DesbravandoSKComDotNet.sln) |
| Harness | `.ai-harness/` |

## Relação harness ↔ código

| Spec feature | Código |
|--------------|--------|
| `Specification/features/<id>/` | módulo/pasta correspondente |

## Cross-cutting (preencher)

| Peça | Papel |
|------|--------|
| DI | ver README / código |
| Auth | ver README / código |
| Persistência | ver README / código |
| Observability | ver README / código |

## Fora de escopo arquitetural (atual)

- Consultar README.md e issues abertas


## Detalhes do README

### Stack

| Tecnologia | Versão | Função |
|------------|--------|--------|
| .NET | 9 | Runtime e SDK dos exemplos |
| Semantic Kernel | 1.58+ | Orquestração de prompts e serviços de IA |
| Ollama | — | Execução local de modelos LLM |
| OllamaSharp | 5.2+ | Cliente .NET para a API do Ollama |

---
