# API REST - Catálogo de Livros

Uma API REST desenvolvida em .NET 8 para gerenciamento de catálogo de livros, implementando conceitos de arquitetura limpa e boas práticas de desenvolvimento.

## Sobre o Projeto

Este projeto foi criado com o objetivo de demonstrar a implementação de uma API REST robusta utilizando tecnologias modernas do ecossistema .NET. A aplicação permite o gerenciamento completo de categorias e produtos (livros) através de endpoints seguros e bem documentados.

## Tecnologias Utilizadas

- **.NET 8.0** - Framework principal
- **ASP.NET Core** - Para criação da API REST
- **Entity Framework Core** - ORM para acesso aos dados
- **AutoMapper** - Mapeamento entre objetos
- **JWT Bearer Authentication** - Sistema de autenticação
- **Swagger/OpenAPI** - Documentação automática da API
- **In-Memory Database** - Banco de dados para desenvolvimento

## Arquitetura

O projeto segue os princípios da Clean Architecture, organizando o código em camadas bem definidas:

- **Domain** - Modelos de domínio e regras de negócio
- **Persistence** - Implementação do acesso aos dados
- **Services** - Camada de serviços de aplicação
- **Controllers** - Endpoints da API
- **Resources** - Objetos de transferência de dados (DTOs)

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
- Operações CRUD completas

## Estrutura do Projeto

```
├── Controllers/        # Endpoints da API
├── Domain/            # Modelos e interfaces
├── Persistence/       # Contexto e repositórios
├── Services/          # Lógica de aplicação
├── Resources/         # DTOs
├── Mapping/           # Perfis do AutoMapper
├── Util/              # Funções auxiliares
└── Extensions/        # Extensões personalizadas
```

## Configuração e Execução

### Pré-requisitos

- .NET 8.0 SDK instalado
- Editor de código (Visual Studio Code recomendado)

### Executando o Projeto

```bash
dotnet restore
dotnet build
dotnet run
```

A aplicação estará disponível em:

- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Documentação Swagger: `https://localhost:5001/swagger`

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
- Headers de segurança configurados

## Padrões Implementados

- **Repository Pattern** - Para abstração do acesso aos dados
- **Unit of Work** - Para gerenciamento de transações
- **Service Layer** - Para isolamento da lógica de negócio
- **DTO Pattern** - Para transferência segura de dados

## Contribuição

Este projeto serve como base de estudos e pode ser estendido com novas funcionalidades. A estrutura modular facilita a manutenção e evolução do código.

## Status do Projeto

Projeto em desenvolvimento ativo, com foco em demonstrar boas práticas de desenvolvimento de APIs REST utilizando .NET 8 e arquitetura limpa.
