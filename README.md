<p align="center">
  <img src="banner.jpg" alt="Desbravando Semantic Kernel — .NET · Ollama" width="100%" />
</p>

# Desbravando o Semantic Kernel com .NET

Repositório oficial da série de artigos sobre [Semantic Kernel](https://github.com/microsoft/semantic-kernel) com **.NET 9** e modelos de linguagem executados **localmente via Ollama**.

Cada pasta em `src/` contém um projeto console independente que acompanha um post da série publicada no [dev.to](https://dev.to/).

---

## Stack

| Tecnologia | Versão | Função |
|------------|--------|--------|
| .NET | 9 | Runtime e SDK dos exemplos |
| Semantic Kernel | 1.58+ | Orquestração de prompts e serviços de IA |
| Ollama | — | Execução local de modelos LLM |
| OllamaSharp | 5.2+ | Cliente .NET para a API do Ollama |

---

## Pré-requisitos

1. Instale o [.NET 9 SDK](https://dotnet.microsoft.com/download).
2. Instale o [Ollama](https://ollama.com/download) e mantenha o serviço em execução.
3. Baixe o modelo padrão utilizado nos exemplos:

```bash
ollama pull phi3
```

---

## Início rápido

Clone o repositório e execute o primeiro exemplo:

```bash
git clone https://github.com/erick-dutra/desbravando-semantic-kernel-com-dotnet.git
cd desbravando-semantic-kernel-com-dotnet

dotnet run --project src/1-Fundamentos/1-BoasVindas/BoasVindas.csproj
```

Para compilar toda a solution:

```bash
dotnet build DesbravandoSKComDotNet.sln
```

### Variáveis de ambiente (opcional)

| Variável | Padrão | Descrição |
|----------|--------|-----------|
| `OLLAMA_ENDPOINT` | `http://localhost:11434` | Endpoint da API do Ollama |
| `OLLAMA_MODEL` | `phi3` | Modelo usado nos exemplos |

---

## Estrutura do repositório

```
desbravando-semantic-kernel-com-dotnet/
├── DesbravandoSKComDotNet.sln
├── README.md
└── src/
    ├── Infra/OllamaChatCompletation/     # Integração reutilizável SK + Ollama
    ├── 1-Fundamentos/                    # Cap. 01 — Posts 01–15
    ├── 2-Intermediario/                  # Cap. 02 — Posts 16–30
    ├── 3-Avancado/                       # Cap. 03 — Posts 31–45
    ├── 4-ProjetosReais/                  # Cap. 04 — Posts 46–60
    ├── 5-Infraestrutura/                 # Cap. 05 — Posts 61–75
    ├── 6-TecnicasAvancadas/              # Cap. 06 — Posts 76–90
    └── 7-Tendencias/                     # Cap. 07 — Posts 91–100
```

A pasta `src/Infra` concentra código compartilhado entre os exemplos. Cada post possui seu próprio projeto console e um `README.md` com instruções específicas.

---

## Organização da série

| Capítulo | Pasta | Posts | Conteúdo |
|----------|-------|-------|----------|
| 01 — Fundamentos | `src/1-Fundamentos` | 01–15 | Introdução, primeiros passos, funções semânticas |
| 02 — Intermediário | `src/2-Intermediario` | 16–30 | Composição, plugins, memória, planners |
| 03 — Avançado | `src/3-Avancado` | 31–45 | Agentes, modularização, segurança |
| 04 — Projetos reais | `src/4-ProjetosReais` | 46–60 | Aplicações corporativas com IA |
| 05 — Infraestrutura | `src/5-Infraestrutura` | 61–75 | Docker, CI/CD, deploy, escalabilidade |
| 06 — Técnicas avançadas | `src/6-TecnicasAvancadas` | 76–90 | Logs, testes, fallback, segurança avançada |
| 07 — Tendências | `src/7-Tendencias` | 91–100 | IA multimodal, MLOps, edge computing |

---

## Posts disponíveis

A série possui **100 posts** com projetos console independentes:

### Capítulo 01 — Fundamentos

| Post | Título | Projeto |
|------|--------|---------|
| ✅ 01 | Hello World com Semantic Kernel e Ollama | [`1-BoasVindas`](./src/1-Fundamentos/1-BoasVindas) |
| ✅ 02 | Prompt com variáveis | [`2-PromptComVariaveis`](./src/1-Fundamentos/2-PromptComVariaveis) |
| ✅ 03 | Função semântica | [`3-FuncaoSemantica`](./src/1-Fundamentos/3-FuncaoSemantica) |
| ✅ 04 | Streaming de resposta | [`4-StreamingResposta`](./src/1-Fundamentos/4-StreamingResposta) |
| ✅ 05 | Histórico de conversa | [`5-HistoricoConversa`](./src/1-Fundamentos/5-HistoricoConversa) |
| ✅ 06 | Prompt de sistema | [`6-PromptSistema`](./src/1-Fundamentos/6-PromptSistema) |
| ✅ 07 | Prompts encadeados | [`7-PromptsEncadeados`](./src/1-Fundamentos/7-PromptsEncadeados) |
| ✅ 08 | Prompt de arquivo externo | [`8-PromptDeArquivo`](./src/1-Fundamentos/8-PromptDeArquivo) |
| ✅ 09 | Argumentos tipados | [`9-ArgumentosTipados`](./src/1-Fundamentos/9-ArgumentosTipados) |
| ✅ 10 | Parâmetros de execução | [`10-ParametrosExecucao`](./src/1-Fundamentos/10-ParametrosExecucao) |
| ✅ 11 | Saída estruturada em JSON | [`11-SaidaEstruturada`](./src/1-Fundamentos/11-SaidaEstruturada) |
| ✅ 12 | Tratamento de erros | [`12-TratamentoErros`](./src/1-Fundamentos/12-TratamentoErros) |
| ✅ 13 | Configuração com appsettings | [`13-AppSettings`](./src/1-Fundamentos/13-AppSettings) |
| ✅ 14 | Injeção de dependências | [`14-InjecaoDependencias`](./src/1-Fundamentos/14-InjecaoDependencias) |
| ✅ 15 | Revisão — Fundamentos | [`15-RevisaoFundamentos`](./src/1-Fundamentos/15-RevisaoFundamentos) |

### Capítulo 02 — Intermediário

| Post | Título | Projeto |
|------|--------|---------|
| ✅ 16 | Plugins nativos | [`16-PluginsNativos`](./src/2-Intermediario/16-PluginsNativos) |
| ✅ 17 | Memória conversacional | [`17-MemoriaConversacional`](./src/2-Intermediario/17-MemoriaConversacional) |
| ✅ 18 | Plugin semântico | [`18-PluginSemantico`](./src/2-Intermediario/18-PluginSemantico) |
| ✅ 19 | Plugin composto | [`19-PluginComposto`](./src/2-Intermediario/19-PluginComposto) |
| ✅ 20 | Introdução a planners | [`20-PlannerIntroducao`](./src/2-Intermediario/20-PlannerIntroducao) |
| ✅ 21 | Planner sequencial | [`21-PlannerSequencial`](./src/2-Intermediario/21-PlannerSequencial) |
| ✅ 22 | Introdução ao RAG | [`22-RagIntroducao`](./src/2-Intermediario/22-RagIntroducao) |
| ✅ 23 | Vector store em memória | [`23-VectorStoreMemoria`](./src/2-Intermediario/23-VectorStoreMemoria) |
| ✅ 24 | Busca semântica simplificada | [`24-BuscaSemantica`](./src/2-Intermediario/24-BuscaSemantica) |
| ✅ 25 | Templates reutilizáveis | [`25-TemplatesReutilizaveis`](./src/2-Intermediario/25-TemplatesReutilizaveis) |
| ✅ 26 | Filtro de conteúdo | [`26-FiltroConteudo`](./src/2-Intermediario/26-FiltroConteudo) |
| ✅ 27 | Múltiplos plugins | [`27-MultiplosPlugins`](./src/2-Intermediario/27-MultiplosPlugins) |
| ✅ 28 | Invocação automática | [`28-InvocacaoAutomatica`](./src/2-Intermediario/28-InvocacaoAutomatica) |
| ✅ 29 | Pipeline de texto | [`29-PipelineTexto`](./src/2-Intermediario/29-PipelineTexto) |
| ✅ 30 | Revisão Intermediário | [`30-RevisaoIntermediario`](./src/2-Intermediario/30-RevisaoIntermediario) |

### Capítulo 03 — Avançado

| Post | Título | Projeto |
|------|--------|---------|
| ✅ 31 | Agente conversacional | [`31-AgenteConversacional`](./src/3-Avancado/31-AgenteConversacional) |
| ✅ 32 | Múltiplos agentes | [`32-MultiAgentes`](./src/3-Avancado/32-MultiAgentes) |
| ✅ 33 | Instruções de segurança | [`33-InstrucoesSeguranca`](./src/3-Avancado/33-InstrucoesSeguranca) |
| ✅ 34 | Guardrails básicos | [`34-GuardrailsBasicos`](./src/3-Avancado/34-GuardrailsBasicos) |
| ✅ 35 | Modularização | [`35-Modularizacao`](./src/3-Avancado/35-Modularizacao) |
| ✅ 36 | Autenticação mock | [`36-AutenticacaoMock`](./src/3-Avancado/36-AutenticacaoMock) |
| ✅ 37 | Rate limiting | [`37-RateLimiting`](./src/3-Avancado/37-RateLimiting) |
| ✅ 38 | Validação de entrada | [`38-ValidacaoEntrada`](./src/3-Avancado/38-ValidacaoEntrada) |
| ✅ 39 | Sanitização de prompt | [`39-SanitizacaoPrompt`](./src/3-Avancado/39-SanitizacaoPrompt) |
| ✅ 40 | Logs de agente | [`40-LogsAgente`](./src/3-Avancado/40-LogsAgente) |
| ✅ 41 | Agente com plugins | [`41-AgenteComPlugins`](./src/3-Avancado/41-AgenteComPlugins) |
| ✅ 42 | Handoff entre agentes | [`42-HandoffAgentes`](./src/3-Avancado/42-HandoffAgentes) |
| ✅ 43 | Configuração por ambiente | [`43-ConfigAmbiente`](./src/3-Avancado/43-ConfigAmbiente) |
| ✅ 44 | Feature flags | [`44-FeatureFlags`](./src/3-Avancado/44-FeatureFlags) |
| ✅ 45 | Revisão — Avançado | [`45-RevisaoAvancado`](./src/3-Avancado/45-RevisaoAvancado) |

### Capítulo 04 — Projetos reais

| Post | Título | Projeto |
|------|--------|---------|
| ✅ 46 | Assistente de RH corporativo | [`46-AssistenteRh`](./src/4-ProjetosReais/46-AssistenteRh) |
| ✅ 47 | Assistente de vendas | [`47-AssistenteVendas`](./src/4-ProjetosReais/47-AssistenteVendas) |
| ✅ 48 | Assistente de suporte | [`48-AssistenteSuporte`](./src/4-ProjetosReais/48-AssistenteSuporte) |
| ✅ 49 | Análise de documentos | [`49-AnaliseDocumentos`](./src/4-ProjetosReais/49-AnaliseDocumentos) |
| ✅ 50 | Classificador de tickets | [`50-ClassificadorTickets`](./src/4-ProjetosReais/50-ClassificadorTickets) |
| ✅ 51 | Gerador de relatórios | [`51-GeradorRelatorios`](./src/4-ProjetosReais/51-GeradorRelatorios) |
| ✅ 52 | Chatbot FAQ | [`52-ChatbotFaq`](./src/4-ProjetosReais/52-ChatbotFaq) |
| ✅ 53 | Onboarding de colaborador | [`53-OnboardingColaborador`](./src/4-ProjetosReais/53-OnboardingColaborador) |
| ✅ 54 | Verificador de compliance | [`54-ComplianceChecker`](./src/4-ProjetosReais/54-ComplianceChecker) |
| ✅ 55 | Resumo de reunião | [`55-ResumoReuniao`](./src/4-ProjetosReais/55-ResumoReuniao) |
| ✅ 56 | Tradução corporativa | [`56-TraducaoCorporativa`](./src/4-ProjetosReais/56-TraducaoCorporativa) |
| ✅ 57 | Assistente de e-mail | [`57-AssistenteEmail`](./src/4-ProjetosReais/57-AssistenteEmail) |
| ✅ 58 | Base de conhecimento | [`58-BaseConhecimento`](./src/4-ProjetosReais/58-BaseConhecimento) |
| ✅ 59 | Integração com API | [`59-IntegracaoApi`](./src/4-ProjetosReais/59-IntegracaoApi) |
| ✅ 60 | Revisão — Projetos reais | [`60-RevisaoProjetosReais`](./src/4-ProjetosReais/60-RevisaoProjetosReais) |

### Capítulo 05 — Infraestrutura

| Post | Título | Projeto |
|------|--------|---------|
| ✅ 61 | Ollama com Docker | [`61-DockerOllama`](./src/5-Infraestrutura/61-DockerOllama) |
| ✅ 62 | Dockerfile da aplicação | [`62-DockerfileApp`](./src/5-Infraestrutura/62-DockerfileApp) |
| ✅ 63 | Health checks | [`63-HealthChecks`](./src/5-Infraestrutura/63-HealthChecks) |
| ✅ 64 | Variáveis de ambiente | [`64-VariaveisAmbiente`](./src/5-Infraestrutura/64-VariaveisAmbiente) |
| ✅ 65 | Docker Compose completo | [`65-ComposeCompleto`](./src/5-Infraestrutura/65-ComposeCompleto) |
| ✅ 66 | GitHub Actions CI | [`66-GithubActionsCi`](./src/5-Infraestrutura/66-GithubActionsCi) |
| ✅ 67 | Pipeline de build | [`67-BuildPipeline`](./src/5-Infraestrutura/67-BuildPipeline) |
| ✅ 68 | Testes no CI | [`68-TestesCi`](./src/5-Infraestrutura/68-TestesCi) |
| ✅ 69 | Docker multi-stage | [`69-DockerMultiStage`](./src/5-Infraestrutura/69-DockerMultiStage) |
| ✅ 70 | Gerenciamento de secrets | [`70-GerenciamentoSecrets`](./src/5-Infraestrutura/70-GerenciamentoSecrets) |
| ✅ 71 | Deploy local | [`71-DeployLocal`](./src/5-Infraestrutura/71-DeployLocal) |
| ✅ 72 | Monitoramento básico | [`72-MonitoramentoBasico`](./src/5-Infraestrutura/72-MonitoramentoBasico) |
| ✅ 73 | Escalabilidade horizontal | [`73-Escalabilidade`](./src/5-Infraestrutura/73-Escalabilidade) |
| ✅ 74 | Load balancing | [`74-LoadBalancing`](./src/5-Infraestrutura/74-LoadBalancing) |
| ✅ 75 | Revisão — Infraestrutura | [`75-RevisaoInfraestrutura`](./src/5-Infraestrutura/75-RevisaoInfraestrutura) |

### Capítulo 06 — Técnicas avançadas

| Post | Título | Projeto |
|------|--------|---------|
| ✅ 76 | Logging e observabilidade | [`76-LoggingObservabilidade`](./src/6-TecnicasAvancadas/76-LoggingObservabilidade) |
| ✅ 77 | Testes unitários de plugins | [`77-TestesUnitariosPlugins`](./src/6-TecnicasAvancadas/77-TestesUnitariosPlugins) |
| ✅ 78 | Testes de integração | [`78-TestesIntegracao`](./src/6-TecnicasAvancadas/78-TestesIntegracao) |
| ✅ 79 | Fallback quando Ollama falha | [`79-FallbackOllama`](./src/6-TecnicasAvancadas/79-FallbackOllama) |
| ✅ 80 | Padrão retry | [`80-RetryPattern`](./src/6-TecnicasAvancadas/80-RetryPattern) |
| ✅ 81 | Circuit breaker | [`81-CircuitBreaker`](./src/6-TecnicasAvancadas/81-CircuitBreaker) |
| ✅ 82 | Telemetria customizada | [`82-TelemetriaCustomizada`](./src/6-TecnicasAvancadas/82-TelemetriaCustomizada) |
| ✅ 83 | Correlation ID | [`83-CorrelationId`](./src/6-TecnicasAvancadas/83-CorrelationId) |
| ✅ 84 | Auditoria de prompts | [`84-AuditoriaPrompts`](./src/6-TecnicasAvancadas/84-AuditoriaPrompts) |
| ✅ 85 | Redação de dados sensíveis | [`85-RedacaoDados`](./src/6-TecnicasAvancadas/85-RedacaoDados) |
| ✅ 86 | Filtro de segurança | [`86-FiltroSeguranca`](./src/6-TecnicasAvancadas/86-FiltroSeguranca) |
| ✅ 87 | Medição de performance | [`87-PerformanceTiming`](./src/6-TecnicasAvancadas/87-PerformanceTiming) |
| ✅ 88 | Cache de respostas | [`88-CacheRespostas`](./src/6-TecnicasAvancadas/88-CacheRespostas) |
| ✅ 89 | Benchmark de modelo | [`89-BenchmarkModelo`](./src/6-TecnicasAvancadas/89-BenchmarkModelo) |
| ✅ 90 | Revisão — Técnicas avançadas | [`90-RevisaoTecnicasAvancadas`](./src/6-TecnicasAvancadas/90-RevisaoTecnicasAvancadas) |

### Capítulo 07 — Tendências

| Post | Título | Projeto |
|------|--------|---------|
| ✅ 91 | Introdução à IA multimodal | [`91-IntroducaoMultimodal`](./src/7-Tendencias/91-IntroducaoMultimodal) |
| ✅ 92 | Modelos locais vs nuvem | [`92-ModelosLocalVsCloud`](./src/7-Tendencias/92-ModelosLocalVsCloud) |
| ✅ 93 | Pipeline MLOps | [`93-MlopsPipeline`](./src/7-Tendencias/93-MlopsPipeline) |
| ✅ 94 | Edge computing | [`94-EdgeComputing`](./src/7-Tendencias/94-EdgeComputing) |
| ✅ 95 | Introdução ao fine-tuning | [`95-FineTuningIntro`](./src/7-Tendencias/95-FineTuningIntro) |
| ✅ 96 | Avaliação de modelos | [`96-AvaliacaoModelos`](./src/7-Tendencias/96-AvaliacaoModelos) |
| ✅ 97 | Versionamento de prompts | [`97-VersionamentoPrompts`](./src/7-Tendencias/97-VersionamentoPrompts) |
| ✅ 98 | A/B test de prompts | [`98-AbTestPrompts`](./src/7-Tendencias/98-AbTestPrompts) |
| ✅ 99 | Futuro da IA | [`99-FuturoDaIa`](./src/7-Tendencias/99-FuturoDaIa) |
| ✅ 100 | Conclusão da série | [`100-ConclusaoSerie`](./src/7-Tendencias/100-ConclusaoSerie) |


---

## Links úteis

- [Semantic Kernel — GitHub](https://github.com/microsoft/semantic-kernel)
- [Documentação do Semantic Kernel](https://learn.microsoft.com/semantic-kernel/)
- [Ollama](https://ollama.com)
- [Série no dev.to](https://dev.to/) *(em breve)*

---

## Licença

[MIT License](./LICENSE) © Erick Dutra
