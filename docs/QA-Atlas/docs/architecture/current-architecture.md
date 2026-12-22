# TESTALUME | Arquitetura AS-IS

**Status:** diagnóstico de auditoria
**Tipo:** factual, baseado em evidências disponíveis

## Visão geral

O sistema atual é composto por:

- uma API ASP.NET Core Web API;
- um Frontend React em JavaScript;
- persistência SQLite via Entity Framework Core;
- autenticação JWT;
- Swagger/Swashbuckle.

Os dois projetos estão em diretórios separados, mas não fazem parte do mesmo monorepo observado.

## Contexto

```mermaid
flowchart LR
    Browser[Navegador] --> FE[Frontend React 17]
    FE -->|Axios REST JSON| API[ASP.NET Core Web API]
    API --> Auth[JWT Authentication]
    API --> Services[Services]
    Services --> Repositories[Repositories]
    Repositories --> DB[(SQLite)]
```

## Containeres observados

```mermaid
flowchart TB
    User[Usuário] --> CRA[Create React App]
    CRA --> Router[React Router]
    CRA --> Axios[Cliente Axios]
    Axios --> Controller[Controllers ASP.NET Core]
    Controller --> Service[Services]
    Service --> Repo[Repositories]
    Repo --> EF[Entity Framework Core]
    EF --> SQLite[(api-rest.db)]
    Controller --> Swagger[Swagger UI]
```

## Backend

### Responsabilidades

- autenticação;
- CRUD de categorias;
- consulta de produtos/livros;
- pesquisa de categorias por nome;
- persistência de usuários, categorias, produtos e autores;
- geração de JWT.

### Componentes

- `AuthenticationController`
- `CategoryController`
- `ProductController`
- `CategoryService`
- `ProductService`
- `UserService`
- repositórios EF Core
- `UnitOfWork`
- `AppDbContext`

## Frontend

### Responsabilidades

- login;
- navegação;
- listagem de categorias;
- criação e edição visual de categorias;
- listagem de livros;
- busca por ID;
- chamada da API por Axios.

### Limitações observadas

- JavaScript sem tipagem;
- sem Next.js;
- sem SSR/SSG comprovado;
- sem SEO dinâmico do domínio futuro;
- sem Design System formal;
- sem testes automatizados encontrados;
- sem geração de cliente OpenAPI.

## Fluxo de autenticação

```mermaid
sequenceDiagram
    actor User as Usuário
    participant FE as Frontend React
    participant API as ASP.NET Core
    participant Repo as UserRepository
    participant DB as SQLite

    User->>FE: Informa login e senha
    FE->>API: POST /api/Authentication/login
    API->>Repo: Busca usuário
    Repo->>DB: Consulta por login
    DB-->>Repo: Usuário
    Repo-->>API: Usuário ou null
    API-->>FE: 200 com JWT ou 401
    FE->>FE: Armazena token no localStorage
```

Nota: o caminho confirmado desta forma difere da implementação atual de um dos serviços do Frontend, que usa `api/authentication/`.

## Fluxo de categorias

```mermaid
sequenceDiagram
    actor User as Usuário
    participant FE as Frontend React
    participant API as CategoryController
    participant App as CategoryService
    participant DB as SQLite

    User->>FE: Solicita categorias
    FE->>API: GET /api/category com JWT
    API->>App: ListAsync
    App->>DB: Consulta EF Core
    DB-->>App: Categorias
    App-->>API: Categorias
    API-->>FE: 200 JSON
```

## Persistência

- EF Core com SQLite.
- Migrations versionadas.
- Seed de categoria, produtos e usuários.
- Backend aplica migrations ao iniciar.
- Dados persistem em arquivo local.

## Infraestrutura

- Execução local por launch profiles.
- HTTP 5000 e HTTPS 5001.
- Sem Docker.
- Sem pipelines.
- Sem deploy.
- Sem monitoramento externo comprovado.

## Lacunas confirmadas

- não há módulos TESTALUME;
- não há recursos universais;
- não há taxonomia geral;
- não há fontes/evidências;
- não há versões;
- não há relações;
- não há revisão editorial;
- não há favoritos/coleções;
- não há feedback estruturado;
- não há pesquisa global;
- não há contratos gerados;
- não há testes completos;
- não há CI/CD.
