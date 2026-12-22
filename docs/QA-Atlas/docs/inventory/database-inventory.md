# Banco de dados | Inventário AS-IS

## Tecnologia

- SQLite.
- Entity Framework Core 10.0.16.
- Banco local configurado por connection string.
- Migrations aplicadas na inicialização.

## Tabelas observadas

### Categories

- `Id`: chave primária inteira gerada automaticamente.
- `Name`: obrigatório, máximo 30 caracteres.
- Relacionamento: um para muitos com Products.

### Products

- `Id`: chave primária inteira gerada automaticamente.
- `Name`: obrigatório, máximo 50 caracteres.
- `QuantityInPackage`: obrigatório.
- `UnitOfBook`: enum persistido como inteiro.
- `CategoryId`: chave estrangeira obrigatória.
- `AuthorId`: chave estrangeira opcional.

### Authors

- `Id`.
- `Name`.
- `Email`.
- `Biography`.
- `BirthDate`.
- `IsActive`.
- Relacionamento muitos para muitos no domínio de objetos não implementado; no EF atual, cada produto pode ter um autor.

### Users

- `Id`.
- `Login`.
- `Password`.
- Login não possui índice único configurado no contexto observado.

## Seeds observados

- Categoria `Livros`, ID 100.
- Livros exemplo IDs 100 e 101.
- Dois usuários com hashes PBKDF2.

## Migrations

- `20261207171613_InitialSqliteSchema`
- `20261217142647_FixSeedUserHashes`

## Inventário read-only do arquivo preservado

Verificação do snapshot local `backend/api-rest.db`, sem leitura de valores de
registros:

- `integrity_check`: `ok`;
- `foreign_key_check`: zero violações;
- contagens agregadas: `Categories` 1, `Products` 2, `Authors` 0 e `Users` 2;
- tabelas de infraestrutura: `__EFMigrationsHistory` 2 e
  `__EFMigrationsLock` 0;
- `Products` possui índices em `CategoryId` e `AuthorId`;
- `Users.Login` não possui índice único.

As contagens são compatíveis com o inventário de seeds já documentado, mas não
confirmam conteúdo ou relevância de negócio. Nenhum campo/valor de registro foi
consultado e nenhum dado foi alterado ou importado.

## Diagnóstico

- Modelo atual é específico para catálogo de livros.
- Não representa os módulos de conhecimento do TESTALUME.
- Não há entidades para recursos transversais, evidências, versões, relações, moderação, favoritos ou feedback.
- A persistência atual não pode ser considerada um modelo final do produto.
- `QuantityInPackage` não possui evidência de relevância para o domínio futuro.
- `EUnitOfBook` deve ser considerado taxonomia limitada, não modelo geral.
