# Post 61 — Ollama com Docker

Verifica a conectividade com o Ollama e inclui um `docker-compose.yml` para subir o serviço localmente.

```bash
# Subir o Ollama
docker compose -f src/5-Infraestrutura/61-DockerOllama/docker-compose.yml up -d

# Baixar o modelo
docker exec -it desbravando-sk-ollama ollama pull phi3

# Executar o exemplo
dotnet run --project src/5-Infraestrutura/61-DockerOllama/DockerOllama.csproj
```
