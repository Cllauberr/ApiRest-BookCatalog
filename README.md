# API REST - Catálogo de Livros

Uma API REST desenvolvida em .NET 10 para gerenciamento de catálogo de livros, implementando conceitos de arquitetura limpa e boas práticas de desenvolvimento.

## Sobre o Projeto

Este projeto foi criado como uma API REST de catálogo de livros. A aplicação
oferece gerenciamento de categorias, consulta de produtos e, opcionalmente,
os módulos TESTALUME.

## Tecnologias Utilizadas

- **.NET 10.0 (LTS)** - Framework principal
- **ASP.NET Core** - Para criação da API REST
- **Entity Framework Core** - ORM para acesso aos dados
- **JWT Bearer Authentication** - Sistema de autenticação
- **Swagger/OpenAPI** - Documentação automática da API
- **SQLite** - Catálogo de livros legado
- **PostgreSQL** - Módulos TESTALUME, quando ativados
- **Next.js** - Interface TESTALUME

## Arquitetura

O projeto segue os princípios da Clean Architecture, organizando o código em camadas bem definidas:

- **Domain** - Modelos de domínio e regras de negócio
- **Persistence** - Implementação do acesso aos dados
- **Services** - Camada de serviços de aplicação
- **Controllers** - Endpoints da API
- **Resources** - Objetos de transferência de dados (DTOs)
- **Modules** e **Infrastructure** - Identidade, autorização e TestCase Library

## Funcionalidades

A API oferece funcionalidades completas para:

### Autenticação

- Sistema de login com geração de tokens JWT
- Proteção de endpoints através de Bearer Authentication

### Gerenciamento de Categorias

- Listagem de todas as categorias
- Busca por ID específico
- Criação de novas categorias
- Atualização de categorias existentes
- Remoção de categorias

### Gerenciamento de Produtos

- Listagem completa de produtos
- Busca por critérios específicos
- Classificação por tipos de livros

### TESTALUME

Identidade, autorização por módulo, categorias e TestCase Library com
rascunhos, revisão, publicação e apelações. A interface Next.js fica em
[`web`](web/README.md).

## Estrutura do Projeto

```
├── Controllers/        # Endpoints da API
├── Domain/            # Modelos e interfaces
├── Persistence/       # Contexto e repositórios
├── Services/          # Lógica de aplicação
├── Resources/         # DTOs
├── Mapping/           # Mapeamento dos recursos legados
├── Modules/           # Módulos TESTALUME
├── Infrastructure/    # Infraestrutura compartilhada e persistência TESTALUME
├── contracts/         # Contrato da API TESTALUME
├── tests/             # Testes de integração e unitários
├── web/               # Interface Next.js
├── Util/              # Funções auxiliares
└── Extensions/        # Extensões personalizadas
```

## Configuração e Execução

### Pré-requisitos

- .NET 10.0 SDK instalado; Node.js 22 ou superior e PostgreSQL para TESTALUME
- Editor de código (Visual Studio Code recomendado)

### Executando o Projeto

```bash
dotnet restore
dotnet build
dotnet run
```

O catálogo legado usa SQLite e aplica suas migrations na inicialização; faça
backup antes de executar a API contra um banco existente. A chave legada
`SecurityKey` deve ser configurada com pelo menos 32 bytes, preferencialmente
em User Secrets em desenvolvimento ou por variável de ambiente em outros
ambientes. A chave anteriormente versionada deve ser rotacionada, pois sua
remoção deste arquivo não a remove do histórico. O TESTALUME permanece
desativado por padrão.

As requisições em `ApiRest.http` obtêm `API_LOGIN` e `API_PASSWORD` de um
arquivo `.env` local, ignorado pelo Git; não registre credenciais no arquivo.

Novos bancos SQLite não recebem contas padrão. Para criar um usuário legado
em um banco vazio, somente em `Development`, configure `LegacyBootstrap:Enabled`
como `true` e informe `LegacyBootstrap:Login` e `LegacyBootstrap:Password`
em User Secrets. O login deve ter até 20 caracteres e a senha de 12 a 100;
use credenciais novas e não as registre no histórico do terminal. Quando já
existem usuários, o bootstrap não altera nenhuma conta. Desative o bootstrap e
remova a senha dos User Secrets após criar o usuário.

Os hashes de demonstração removidos foram preservados apenas no armazenamento
local `LegacySeedArchive`, sem ativar contas automaticamente. A reversão da
migration legada de correção de hashes requer restauração de backup; ela não
reintroduz hashes publicados.

### Ativar TESTALUME localmente

Configure um banco PostgreSQL **novo e exclusivo**, uma chave diferente da
chave legada e o ambiente de desenvolvimento. Não armazene credenciais no
repositório:

```powershell
dotnet user-secrets set "ConnectionStrings:Testalume" "<conexão PostgreSQL>"
dotnet user-secrets set "Testalume:Jwt:SecurityKey" "<chave diferente, com pelo menos 32 bytes>"
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:Testalume__Enabled = "true"
dotnet ef database update --project .\api_rest.csproj --context TestalumeDbContext
dotnet run --project .\api_rest.csproj
```

O comando `dotnet ef` requer a ferramenta `dotnet-ef`. As migrations do
TESTALUME são explícitas e **não** são aplicadas automaticamente ao iniciar a
API. Não execute esse comando em um banco existente sem analisar seu histórico
de migrations e verificar um backup. Não há migração automática de livros,
contas ou senhas entre SQLite e PostgreSQL; os dois logins e suas chaves são
independentes.

Em outro terminal:

```powershell
Set-Location .\web
npm.cmd ci
npm.cmd run dev
```

A API TESTALUME atualmente só inicia em `Development`: os e-mails são
simulados em `.local\emails`. Hospedagem, e-mail real, privacidade e retenção
continuam pendentes antes de staging ou produção.

### Testes

Os testes da solução usam SQLite em memória:

```powershell
dotnet test .\api_rest.sln
```

Para os testes TESTALUME, configure uma conexão administrativa local com
permissão `CREATE DATABASE`. Os testes criam e removem apenas bancos
temporários de nome aleatório; o fluxo de navegador requer dependências da web,
`dotnet-ef` e Microsoft Edge:

```powershell
$env:TESTALUME_TEST_ADMIN_CONNECTIONSTRING = "<conexão administrativa PostgreSQL>"
dotnet test .\tests\Testalume.IntegrationTests\Testalume.IntegrationTests.csproj --filter "Category!=Browser"
dotnet test .\tests\Testalume.IntegrationTests\Testalume.IntegrationTests.csproj --filter "Category=Browser"
```

A aplicação estará disponível em:

- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger: `http://localhost:5000` com o perfil de execução padrão

## Desenvolvimento

O projeto está configurado para desenvolvimento com:

- Configurações de debug para Visual Studio Code
- Hot reload para desenvolvimento ágil
- Documentação automática via Swagger
- Logs estruturados para depuração

## Segurança

A API implementa medidas de segurança essenciais:

- Autenticação baseada em JWT
- Validação de entrada de dados
- Proteção contra acesso não autorizado
- Isolamento entre os tokens legados e os tokens TESTALUME

## Padrões Implementados

- **Repository Pattern** - Para abstração do acesso aos dados
- **Unit of Work** - Para gerenciamento de transações
- **Service Layer** - Para isolamento da lógica de negócio
- **DTO Pattern** - Para transferência segura de dados

## Contribuição

Este projeto serve como base de estudos e pode ser estendido com novas funcionalidades. A estrutura modular facilita a manutenção e evolução do código.

## Status do Projeto

Projeto em desenvolvimento ativo, com foco em demonstrar boas práticas de desenvolvimento de APIs REST utilizando .NET 10 e arquitetura limpa.
