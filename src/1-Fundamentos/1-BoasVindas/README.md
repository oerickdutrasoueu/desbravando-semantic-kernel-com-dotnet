# Post 01 — Hello World com Semantic Kernel e Ollama

Primeiro exemplo da série: uma aplicação console em .NET 9 que envia um prompt simples ao Semantic Kernel e recebe uma resposta do modelo **phi3** rodando localmente via [Ollama](https://ollama.com).

## O que este exemplo demonstra

- Criação de um `Kernel` com o padrão `Kernel.CreateBuilder()`
- Integração com Ollama através do projeto compartilhado `OllamaChatCompletation`
- Invocação de um prompt com `InvokePromptAsync`

## Pré-requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Ollama](https://ollama.com/download) em execução
- Modelo `phi3` disponível localmente

```bash
ollama pull phi3
```

## Executando

Na raiz do repositório:

```bash
dotnet run --project src/1-Fundamentos/1-BoasVindas/BoasVindas.csproj
```

## Saída esperada

```
=== Post 01: Hello World com Semantic Kernel e Ollama ===

Usuário: Você pode me responder com uma mensagem simples de boas-vindas?

IA: Olá! Seja bem-vindo(a)...
```

> A resposta exata varia conforme o modelo e a execução do Ollama.

## Configuração opcional

| Variável de ambiente | Padrão | Descrição |
|----------------------|--------|-----------|
| `OLLAMA_ENDPOINT` | `http://localhost:11434` | URL da API do Ollama |
| `OLLAMA_MODEL` | `phi3` | Modelo utilizado nas requisições |
