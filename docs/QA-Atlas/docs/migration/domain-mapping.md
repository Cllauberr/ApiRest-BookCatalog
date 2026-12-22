# TESTALUME | Mapa de rastreabilidade do domínio

**Status:** proposta preliminar de mapeamento

Este mapa conecta o domínio legado às áreas candidatas do TESTALUME.
Nenhuma transformação deve ser executada sem decisões finais de migração e backup.

Um inventário estrutural read-only do snapshot preservado confirmou 1 categoria,
2 produtos, nenhum autor e 2 usuários, sem violações de chave estrangeira. As
contagens não revelam conteúdo nem determinam se algum registro deve ser
migrado; valores dos registros não foram consultados.

| Entidade antiga | Responsabilidade atual | Evidência | Possibilidade | Novo conceito candidato | Decisão |
|---|---|---|---|---|---|
| `Category` | Agrupa livros | `Category.cs`, `AppDbContext.cs` | Não equivale automaticamente à taxonomia do novo domínio | Taxonomia, categoria ou coleção | Preservar; não importar automaticamente; reclassificar só se conteúdo útil for aprovado |
| `Product` | Representa livro | `Product.cs`, `ProductController.cs` | Conteúdo específico de livros; não há mapeamento automático para o catálogo de QA | `CatalogResource` ou recurso específico | Preservar; avaliar reintrodução seletiva após aprovação do domínio |
| `Author` | Autor associado ao produto | `Author.cs`, relacionamento EF | Nenhum registro no snapshot; sem decisão de entidade de destino | Creator, Person ou Organization | Sem importação planejada |
| `User` | Usuário de login | `User.cs`, `UserRepository.cs` | Credenciais/hash não são compatibilidade de identidade aprovada | Identity User | Não migrar contas ou hashes legados |
| `EUnitOfBook` | Fantasia, Romance e Suspense | `EUnitOfPlatform.cs` | Não é modelo geral | Taxonomy/Tag/Category | Substituir |
| `QuantityInPackage` | Quantidade física | `Product.cs` | Sem evidência de uso futuro | Campo específico ou descartado | Não importar; só reavaliar com necessidade de domínio comprovada |
| Categoria por nome | Pesquisa simples | `FindByNameAsync` | Reaproveitável como pattern | Search global | Evoluir |
| JWT atual | Autenticação simples | `CryptoFunctions.cs` | Reaproveitável como baseline | Identity com autorização por recurso | Reestruturar |
| Categoria CRUD | Administração básica | `CategoryController.cs` | Reaproveitável como taxonomy admin | Taxonomy management | Adaptar |
| Listagem de livros | Navegação de registros | `ProductController.cs` | Reaproveitável apenas parcialmente | Bibliotecas específicas | Transformar |
| Tela de login | Entrada de usuário | `Login/index.js` | Reaproveitável como UX inicial | Login/SSO/OIDC futuro | Adaptar |
| Favoritos | Não existe | Nenhuma evidência | Não é legado | Favorite/Bookmark/Collection | Criar |
| Avaliações | Não existe | Nenhuma evidência | Não é legado | Feedback | Criar |
| Comentários | Não existe | Nenhuma evidência | Não é legado | Feedback/Discussion | Avaliar |
| Versões | Não existe | Nenhuma evidência | Não é legado | ResourceVersion | Criar |
| Evidências | Não existe | Nenhuma evidência | Não é legado | EvidenceSource/ResourceEvidence | Criar |
| Relações | Não existe | Nenhuma evidência | Não é legado | ResourceRelation | Criar |
| Moderação | Não existe | Nenhuma evidência | Não é legado | Moderation/ReviewRecord | Criar |

## Conceitos que não devem ser renomados silenciosamente

- `Product` não pode virar `CatalogResource` sem definir título, resumo, estado, visibilidade, versão, evidências e taxonomia.
- `Category` não pode representar todos os módulos sem revisar finalidade e cardinalidades.
- `Author` não pode virar criador sem confirmar se representa pessoa, organização ou provedora.
- `User` não deve virar professor, revisor e administrador sem políticas claras.
- `QuantityInPackage` não deve ser migrado sem uso confirmado no domínio antigo.

## Funcionalidades antigas potencialmente úteis

1. CRUD de categorias.
2. Busca por nome.
3. Consulta por ID.
4. Listagem de produtos.
5. Login.
6. Proteção de rotas.
7. Persistência EF Core.
8. Migrations.

## Funcionalidades que exigem substituição

1. Contratos HTTP atuais.
2. DTOs específicos de livros.
3. Enum de gêneros.
4. Estrutura de rotas React atual.
5. Estado local sem tipagem.
6. Endpoints antigos ou incompatíveis.
7. Armazenamento de token no localStorage.
8. Configuração local de segredo JWT.
