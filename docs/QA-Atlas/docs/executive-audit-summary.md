# TESTALUME | Relatório executivo da auditoria Fase 0

**Status:** auditoria read-only concluída; planejamento parcialmente aprovado; implementação ainda bloqueada

## Como o sistema funciona atualmente

O legado é uma aplicação de catálogo de livros:

- Frontend React/JavaScript chama uma API REST;
- API ASP.NET Core aplica JWT, services e repositories;
- EF Core persiste em SQLite;
- categorias, produtos, autores e usuários são as entidades principais;
- o sistema não possui os módulos futuros do TESTALUME.

## Principais problemas

1. Contratos Frontend/Backend não estão sincronizados.
2. Existe risco de duplicação do prefixo Bearer.
3. A chave JWT está em configuração textual.
4. Não há testes automatizados observáveis.
5. Não há CI/CD ou infraestrutura como código.
6. Não há CORS por política explícita.
7. O token é armazenado no localStorage.
8. Não há tipagem no Frontend.
9. Não há recursos compartilhados do domínio futuro.
10. Não há evidências de migração de dados reais além do banco local observado.

## O que pode ser reaproveitado

- padrão Controller/Service/Repository;
- migrations EF Core;
- JWT como base inicial;
- conceitos de categorias e autoria;
- CRUD de catálogo;
- busca por texto;
- DTO separado do domínio;
- componentes visuais simples;
- experiência básica de login.

O reaproveitamento não deve copiar automaticamente a estrutura física atual para o novo domínio.

## O que precisa ser substituído

- contratos React antigos;
- enum limitado de tipos de livro;
- modelo `Product` específico de livros;
- estratégia atual de autenticação sem autorização por recurso;
- armazenamento local de token;
- estrutura Create React App sem TypeScript/Next.js;
- banco SQLite como persistência final;
- ausência de versionamento e evidências;
- ausência de módulos editorial e de moderação.

## Arquitetura futura proposta

- monorepo com Backend e Frontend independentes;
- API como monólito modular;
- Next.js/TypeScript como Frontend-alvo, com migração incremental aprovada
  para planejamento;
- OpenAPI como contrato; baseline `/api/v1`, paginação limitada e RFC 9457
  aprovados, endpoints/schemas detalhados pendentes;
- PostgreSQL como banco inicial e desenvolvimento local;
- identidade nova baseada em ASP.NET Core Identity/JWT, sem importar usuários
  ou hashes legados;
- autorização RBAC por escopo/recurso com matriz aprovada como base final de
  planejamento;
- testes, CI/CD e observabilidade;
- moderação humana;
- evidências e versionamento;
- dez módulos tipados sobre núcleos compartilhados.

## Riscos

Os riscos críticos restantes incluem a chave JWT ainda presente em
`appsettings.json`, integração Frontend/Backend legada incompatível e ausência
de execução remota validada do CI. A migração do SQLite não está planejada:
preservar o arquivo e não importar automaticamente.

Os riscos operacionais são falta de CI/CD, backup e rollback.

## Sequência recomendada

1. Fechar auditoria, contrato OpenAPI detalhado e decisões operacionais
   bloqueantes.
2. Aprovar explicitamente o plano de implementação; decisões-alvo não
   autorizam código, schema ou migrations.
3. Antes do staging, definir hosting, secrets, CORS direto, MFA administrativa,
   backup/restore e métricas operacionais.
4. Implementar fundação e identidade nova com validação automatizada.
5. Implementar núcleo de catálogo e os módulos do MVP.
6. Manter o SQLite legado preservado, sem importação automática; qualquer
   reintrodução de conteúdo exigiria autorização e processo próprios.
7. Expandir os demais módulos após validar o MVP.

## Aprovação necessária

Nenhuma implementação deve começar sem aprovação explícita de:

- plano de implementação e schema/contratos detalhados;
- conclusão dos gates de segurança e operação para o ambiente alvo;
- critérios de teste e validação para cada fase.
