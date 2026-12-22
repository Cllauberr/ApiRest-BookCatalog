# ADR-004: Monorepo com aplicações independentes

**Status:** proposta
**Data:** 17 de dezembro de 2026

## Contexto

O TESTALUME possui Frontend e Backend com responsabilidades diferentes, ciclos de alteração relacionados e uma equipe inicialmente reduzida.
O projeto também precisa compartilhar documentação, contratos OpenAPI, histórico e alterações coordenadas.

## Decisão

Adotar inicialmente um monorepo com aplicações independentes:

```text
testalume/
├── frontend/
├── backend/
├── contracts/
├── docs/
└── pipelines/
```

Frontend e Backend serão:

- Projetos independentes;
- Builds independentes;
- Testes independentes;
- Pipelines CI/CD independentes;
- Deploys independentes;
- Configurados com segredos separados;
- Comunicados exclusivamente por contratos HTTP documentados.

O compartilhamento do repositório não cria dependência direta entre implementações internas.

## Backend

No início, o Backend será um monólito modular em C# / ASP.NET Core.

- Os dez módulos permanecerão separados por contexto e responsabilidades;
- Os módulos não serão microsserviços neste estágio;
- Persistência e recursos internos não serão acessados diretamente pelo Frontend;
- A API será responsável por regras, validação, autorização e integridade.

## Frontend

O Frontend será uma aplicação Next.js independente:

- Deploy independente;
- Consumo REST/JSON;
- Contratos gerados ou validados a partir do OpenAPI;
- Build e testes próprios;
- SEO e páginas públicas próprias;
- Sem acesso direto ao banco ou a entidades internas da API.

## CI/CD

Os pipelines serão acionados por área afetada:

| Alteração | Resultado |
|---|---|
| `frontend/**` | build, testes e deploy do Frontend |
| `backend/**` | build, testes e deploy da API |
| `contracts/**` | validação OpenAPI e testes de compatibilidade |
| `docs/**` | validação dos documentos |
| Alteração compartilhada | pipelines das aplicações afetadas |

Somente o conjunto afetado deverá executar testes e publicação.
Mudança apenas visual não deverá publicar ou reconstruir a API.

## Benefícios

- Coordenação mais simples entre equipe pequena;
- Alterações de contrato e consumidores no mesmo commit;
- Histórico centralizado;
- Documentação compartilhada;
- Redução de sincronização manual entre repositórios;
- Autonomia técnica e operacional de Frontend e Backend.

## Custos

- Configuração de pipelines baseada em caminhos;
- Governança de contratos;
- Possibilidade de build ou deploy acidentalmente amplo;
- Permissões compartilhadas no repositório;
- Necessidade de evitar acoplamento por organização física.

## Critérios para separar repositórios no futuro

Avaliar multirepo quando existir pelo menos um destes cenários:

- equipes independentes com responsabilidades e permissões totalmente separadas;
- ciclos organizacionais incompatíveis;
- políticas de segurança distintas;
- necessidade frequente de publicação isolada por domínio;
- crescimento que torne permissões ou pipelines do monorepo excessivamente complexos;
- parceiros ou organizações diferentes mantendo cada aplicação.

A decisão não será antecipada sem evidência operacional.

## Consequências explícitas

Não permitido:

- Frontend acessar diretamente banco de dados;
- Frontend implementar regras autoritativas de domínio;
- Backend depender de componentes visuais;
- Compartilhar entidades internas da API como contratos públicos;
- Ignorar versionamento de OpenAPI;
- Publicar todas as aplicações a cada alteração.

## Referências técnicas

- Nx: organização e execução independente em monorepos;
- GitHub Actions: filtros por caminhos;
- Microsoft: separação de responsabilidades e arquitetura web;
- DX e padrões de monorepo: organização por responsabilidade, não por conveniência física.

## Gate

Esta decisão entra em vigor após aprovação da estrutura do repositório, pipelines básicos e limites de autorização.
