# Domain — desbravando-semantic-kernel-com-dotnet

> Glossário enriquecido em 2026-08-24 a partir de features + código.

## Glossário

| Termo | Significado | Origem |
|-------|-------------|--------|
| Harness | Estrutura `.ai-harness/` deste repositório | `—` |
| Feature | Unidade em `Specification/features/<id>/` | `—` |
| Run | Execução do agente em `Runtime/state/runs/` | `—` |
| Acceptance | Critérios derivados de testes unitários (AC-T*) | `—` |
| desbravando-semantic-kernel-com-dotnet | Solução desbravando-semantic-kernel-com-dotnet | `.` |
| Program | class em `src/4-ProjetosReais/50-ClassificadorTickets/Program.cs` | `src/4-ProjetosReais/50-ClassificadorTickets/Program.cs` |
| PoliticasRhPlugin | class em `src/4-ProjetosReais/46-AssistenteRh/Program.cs` | `src/4-ProjetosReais/46-AssistenteRh/Program.cs` |
| ApiPlugin | class em `src/4-ProjetosReais/59-IntegracaoApi/Program.cs` | `src/4-ProjetosReais/59-IntegracaoApi/Program.cs` |
| DeptoPlugin | class em `src/4-ProjetosReais/60-RevisaoProjetosReais/Program.cs` | `src/4-ProjetosReais/60-RevisaoProjetosReais/Program.cs` |
| MensagemService | class em `src/1-Fundamentos/14-InjecaoDependencias/Program.cs` | `src/1-Fundamentos/14-InjecaoDependencias/Program.cs` |
| Calculadora | class em `src/6-TecnicasAvancadas/77-TestesUnitariosPlugins/Program.cs` | `src/6-TecnicasAvancadas/77-TestesUnitariosPlugins/Program.cs` |
| TempoPlugin | class em `src/2-Intermediario/27-MultiplosPlugins/Program.cs` | `src/2-Intermediario/27-MultiplosPlugins/Program.cs` |
| HoraPlugin | class em `src/2-Intermediario/27-MultiplosPlugins/Program.cs` | `src/2-Intermediario/27-MultiplosPlugins/Program.cs` |
| CalculadoraPlugin | class em `src/2-Intermediario/16-PluginsNativos/Program.cs` | `src/2-Intermediario/16-PluginsNativos/Program.cs` |
| PromptTemplates | class em `src/2-Intermediario/25-TemplatesReutilizaveis/Program.cs` | `src/2-Intermediario/25-TemplatesReutilizaveis/Program.cs` |
| MathPlugin | class em `src/2-Intermediario/28-InvocacaoAutomatica/Program.cs` | `src/2-Intermediario/28-InvocacaoAutomatica/Program.cs` |
| PerfilUsuarioPlugin | class em `src/2-Intermediario/17-MemoriaConversacional/Program.cs` | `src/2-Intermediario/17-MemoriaConversacional/Program.cs` |
| MemoriaPlugin | class em `src/2-Intermediario/30-RevisaoIntermediario/Program.cs` | `src/2-Intermediario/30-RevisaoIntermediario/Program.cs` |
| OllamaKernelBuilderExtensions | class em `src/Infra/OllamaChatCompletation/OllamaKernelBuilderExtensions.cs` | `src/Infra/OllamaChatCompletation/OllamaKernelBuilderExtensions.cs` |
| OllamaOptions | record em `src/Infra/OllamaChatCompletation/OllamaKernelBuilderExtensions.cs` | `src/Infra/OllamaChatCompletation/OllamaKernelBuilderExtensions.cs` |
| OllamaChatCompletionService | class em `src/Infra/OllamaChatCompletation/OllamaChatCompletionService.cs` | `src/Infra/OllamaChatCompletation/OllamaChatCompletionService.cs` |

## Como manter

1. Novo conceito de domínio → linha neste glossário **na mesma PR**.
2. Mesmo identificador em SPEC, código e testes.
3. ADR se o termo implica trade-off arquitetural.
