# Infraestrutura | Inventário AS-IS

## Configuração local

- Launch profile HTTP em `http://localhost:5000`.
- Launch profile HTTPS em `https://localhost:5001`.
- Ambiente `Development`.
- Banco SQLite no diretório de conteúdo da aplicação.

## Artefatos observados

- Pasta `bin/`.
- Pasta `obj/`.
- Pasta `build/` no Frontend.
- Arquivos `.gitignore` para dependências e banco.

## Infraestrutura não encontrada

Não foram identificados arquivos de:

- Docker.
- Docker Compose.
- GitHub Actions.
- Azure Pipelines.
- Jenkins.
- Terraform ou outra infraestrutura como código.
- Helm ou Kubernetes.
- Monitoramento externo.
- Tracing distribuído.
- Cache Redis ou cache distribuído.
- Object storage.

## Configurações

- JWT issuer, audience e chave presentes em arquivos de configuração.
- Connection string SQLite em `appsettings.json`.
- Nenhuma estratégia de ambiente observada além dos launch profiles.
- Nenhuma prova de segredo gerenciado por variável de ambiente ou secret manager.

## Lacunas

- Sem deploy reproduzível.
- Sem pipeline de build.
- Sem pipeline de testes.
- Sem pipeline de OpenAPI/contrato.
- Sem health checks identificados.
- Sem logging estruturado identificado.
- Sem estratégia de backup do SQLite identificada.
- Sem estratégia de observabilidade de produção identificada.
