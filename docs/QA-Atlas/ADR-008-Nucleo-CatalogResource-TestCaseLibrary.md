# ADR-008: Núcleo compartilhado e evolução por fases

**Status:** direção aprovada para planejamento; modelo detalhado e implementação pendentes de aprovação
**Data:** 17 de dezembro de 2026

## Contexto

O backend atual ainda representa um catálogo de livros. `Product`, `Category` e
`Author` não devem ser renomeados nem reaproveitados como conceitos TESTALUME
sem regras de domínio aprovadas. O produto mantém os dez módulos planejados,
mas deve evoluir em fases. O primeiro detalhamento parte do núcleo
compartilhado e da TestCase Library; isso não significa implementar apenas
esse módulo nem iniciar a implementação dos demais módulos do MVP.

## Escopo de produto proposto

### Fase 1 — MVP

- estrutura central da plataforma;
- TestCase Library, Error Atlas e SchemaVault;
- pesquisa global básica e relacionamentos entre recursos;
- autenticação, autorização, painel administrativo e moderação.

### Fase 2

- DataForge, Webhook Atlas e Sandbox Hunter.

### Fase 3

- BrowserMatrix, Pipeline Recipes, A11y Atlas e Integration Map.

A ordem deve ser reavaliada após a auditoria técnica e a análise das
dependências. Os dez módulos permanecem como visão de produto; não serão
implementados simultaneamente.

## Direção arquitetural aprovada para detalhamento

- Manter Backend e Frontend como aplicações independentes no monorepo, com
  builds, testes, pipelines e deploys independentes.
- Manter o Backend como monólito modular, organizado por módulos de negócio e
  sem acesso direto de um módulo à estrutura interna de outro.
- Usar um modelo híbrido: `CatalogResource` para identidade e metadados
  realmente comuns, além de entidades tipadas e validações específicas em cada
  módulo.
- Não usar uma única tabela ampla com dezenas de campos opcionais para
  representar conteúdos de todos os módulos.
- Cada recurso terá uma categoria pertencente à taxonomia do seu módulo.
- Usar um registro comum `CatalogResource`, com detalhe tipado 1:1 por módulo.
  As chaves e constraints físicos ainda serão definidos no modelo relacional.
- Planejar relações tipadas com FKs para os registros `CatalogResource` de
  origem e destino. Tipos permitidos, compatibilidade entre módulos e regras
  para exclusão/arquivamento continuam pendentes.
- Tratar pesquisa global como capacidade compartilhada. Começar com recursos
  relacionais existentes e não adicionar mecanismo especializado sem
  necessidade comprovada.
- Usar REST, JSON e OpenAPI para integração. O Frontend não compartilhará
  entidades internas do Backend.
- Considerar PostgreSQL como banco inicial, conforme o ADR-006.
- Não introduzir microsserviços nem abstrações sem justificativa técnica.

## Alternativas avaliadas

### Modelo comum

1. **Uma tabela única com campos de todos os módulos:** simples para listagens
   iniciais, mas cria muitos campos sem aplicabilidade, enfraquece validações
   específicas e mistura ciclos de vida distintos. Rejeitada.
2. **Modelos independentes por módulo, duplicando metadados:** preserva a
   autonomia, mas duplica autoria, publicação, busca e outros campos comuns.
   Rejeitada como estratégia principal.
3. **Registro comum e detalhes tipados por módulo:** concentra apenas
   identidade/metadados compartilhados e mantém dados específicos nas
   respectivas fronteiras. Selecionada para detalhamento; cardinalidades e
   constraints físicos ainda pendentes.

### Relações entre módulos

1. **Pares polimórficos de módulo + identificador:** flexíveis, mas não permitem
   FKs convencionais para os destinos. Rejeitados como opção padrão por não
   garantirem integridade referencial no banco.
2. **Uma tabela de relação para cada par de módulos:** oferece FKs diretas, mas
   multiplica tabelas e manutenção à medida que os módulos crescem.
3. **Registro comum como identidade dos recursos:** uma relação tipada aponta
   para registros de origem e destino por FKs; os tipos permitidos e as
   compatibilidades entre módulos são validados pelo modelo e precisam ser
   detalhados. Selecionada para proposta.

## Núcleo compartilhado a detalhar

O núcleo deverá avaliar responsabilidades comuns de identificação, título e
descrição, slug/URL, módulo de origem, categoria, tags, idioma, publicação,
autoria e responsáveis, datas, procedência, referências, versionamento,
favoritos, feedback e relacionamentos.

Campos obrigatórios e cardinalidades serão definidos por módulo e por tipo de
recurso. Não tornar campos opcionais indiscriminadamente para acomodar todos os
conteúdos.

O primeiro módulo tipado a detalhar é a TestCase Library. O modelo deverá
considerar pré-condições, passos ordenados, resultado esperado e prioridade,
mas os formatos, obrigatoriedade e validações ainda precisam ser aprovados.

## Governança, segurança e limites funcionais

O estado editorial da versão usa `Draft`, `InReview`, `ChangesRequested`,
`Rejected` e `Published`; disponibilidade do recurso é separada em `Active`,
`Archived` ou `EmergencyBlocked`, conforme o ADR-009.

- Conteúdo novo não será publicado automaticamente.
- Conteúdo sugerido ou produzido por IA permanecerá como rascunho até validação
  humana e deverá ser identificado como assistido por IA.
- Aprovação, rejeição e arquivamento exigem autorização; rejeições exigem
  justificativa.
- Alterações relevantes em conteúdo publicado devem preservar histórico e
  podem exigir nova revisão.
- Apenas conteúdo aprovado e publicado ficará disponível em catálogos públicos.
- Fontes e evidências serão registradas quando aplicáveis; fontes não poderão
  ser inventadas nem apresentadas como verificadas sem validação.
- A primeira versão será prioritariamente uma plataforma de conhecimento e
  catalogação. Não executará casos de teste, scripts, pipelines ou requisições
  externas arbitrárias, nem hospedará aplicações de terceiros.
- Conteúdo sintético do DataForge e capacidades executáveis futuras exigem
  planejamento e análise de segurança próprios.
- A experiência deve prever áreas pública, autenticada e administrativa, além
  de acessibilidade, responsividade, internacionalização e identidade visual
  configurável.

Para o MVP, foi selecionada para planejamento a identidade local gerenciada
pelo Backend com ASP.NET Core Identity e JWT; a integração OIDC poderá ser
avaliada depois. A matriz de autorização, o catálogo mínimo e os fluxos
editoriais do ADR-009 foram aprovados como base de planejamento. Contratos de
conta/sessão, detalhes técnicos, modelo relacional final, versionamento físico,
retenção de auditoria e critérios completos de procedência continuam pendentes.

## Decisões ainda necessárias

Antes de criar entidades, migrations ou endpoints, documentar e aprovar:

1. Entidades, atributos, chaves, cardinalidades, índices, restrições,
   versionamento, histórico e relacionamentos entre módulos.
2. Taxonomia de cada módulo: hierarquia, atributos, regras de exclusão,
   vocabulário e escopo/obrigatoriedade de tags.
3. Formatos e campos obrigatórios de cada tipo de recurso, começando pelos
   casos de teste.
4. Escopo de unicidade de slug, URLs e estratégia para Português e Inglês.
5. Detalhes técnicos de papéis/permissões, vínculo de autoria/revisão, contratos
   de conta/sessão e condições para avaliar integração OIDC.
6. Transições de publicação, autorização, auditoria, histórico e critérios para
   nova versão/revisão.
7. Regras de procedência, evidências, licenças e atualização das fontes.
8. Tipos de relação permitidos, módulos de origem/destino válidos, direção,
   duplicidade e comportamento em exclusão/arquivamento.
9. Escopo de pesquisa, filtros, ordenação e paginação do MVP.
10. Critérios de aceite e ordem dos módulos após concluir a auditoria de
    dependências.

## Consequências e limites

- O catálogo de livros e seus contratos permanecem intactos nesta etapa.
- Nenhum dado SQLite será importado ou descartado nesta etapa. Uma migração
  seletiva futura depende de inventário, mapping, backup verificado e
  autorização explícita.
- Nenhuma migration, entidade ou endpoint é autorizado por este ADR.
- O status deste ADR só poderá avançar após a conclusão da auditoria, revisão
  arquitetural, aprovação do planejamento e documentação dos contratos e do
  modelo relacional.
