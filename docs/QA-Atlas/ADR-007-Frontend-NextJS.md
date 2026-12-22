# ADR-007: Migracao Frontend para Next.js

**Status:** arquitetura-alvo e direção de migração aprovadas para planejamento; implementação pendente
**Data:** 17 de dezembro de 2026

## Decisão

Migrar o Frontend para TypeScript, React e Next.js com Tailwind CSS.

## Estado atual observado

O projeto legado usa React 17, JavaScript, Create React App, React Router 5 e
Bootstrap 4. A interface tem rotas e serviços específicos de categorias/livros,
dependências de testes instaladas, mas nenhum arquivo de teste identificado.
Os serviços HTTP não correspondem de forma consistente às rotas do Backend; o
login também duplica o prefixo Bearer e persiste o token em `localStorage`.

## Alternativas avaliadas

1. **Migrar todas as telas dentro do CRA:** preserva algum código, mas mantém
   acoplamento com o domínio de livros e exige corrigir rotas, estado e
   autenticação antes de transformar a arquitetura. A ausência de testes
   aumenta o risco de regressão.
2. **Preservar o CRA como referência e criar a experiência Next.js
   incrementalmente:** mantém o legado intacto, permite desenhar módulos pelas
   necessidades TESTALUME e reutilizar apenas padrões/componentes avaliados.
   Exige manter dois Frontends durante a transição.
3. **Reescrever todo o Frontend de uma vez:** evita carregar estrutura antiga,
   mas concentra risco e atrasa validação funcional.

## Direção selecionada para planejamento

Adotar a alternativa 2. Não iniciar a migração nem alterar o
CRA até concluir a auditoria, aprovar os fluxos/domínio e definir contratos
OpenAPI. Avaliar cada tela e componente para reaproveitamento; não portar
automaticamente os fluxos de livro/categoria.

## Recomendação de sessão para revisão

Usar Next.js como BFF para fluxos autenticados: o navegador recebe somente um
cookie de sessão `HttpOnly`, `Secure`, com política `SameSite` explícita e
proteção CSRF nas operações mutáveis; o token de acesso permanece no lado
servidor e é usado pelo BFF para chamar a API. Isso evita expor tokens ao
JavaScript e se alinha ao deploy independente das aplicações, desde que a
topologia ofereça um domínio de origem apropriado.

Esta é uma recomendação, não uma decisão aprovada. Antes da implementação,
definir expiração, renovação/revogação, armazenamento compartilhado de sessão,
proteção CSRF, domínios e comportamento de falha do BFF. Não reutilizar
`localStorage` do Frontend legado. Se for escolhida chamada direta do browser à
API, aplicar a allowlist CORS aprovada e reavaliar o modelo de sessão/cookies.

## Critérios para uma futura migração

- preservar o projeto legado como referência até validar os fluxos substitutos;
- migrar por módulo e manter aplicações/builds independentes;
- não iniciar implementação antes de concluir a auditoria, aprovar
  explicitamente o plano, domínio e contrato da primeira fatia vertical;
- alinhar rotas e DTOs ao OpenAPI aprovado;
- confirmar contrato de identidade, autorização e armazenamento de sessão antes
  de integrar fluxos autenticados;
- gerar ou validar tipos TypeScript a partir dos contratos;
- validar estados públicos, autenticados e administrativos;
- usar Playwright para E2E, além de testes de componentes, acessibilidade e
  responsividade;
- cada fatia deve ter critérios de aceite e build/testes independentes; não
  substituir o CRA até validar a fatia correspondente;
- decidir o armazenamento de sessão antes de integrar autenticação; não
  reproduzir automaticamente o uso de `localStorage`.

O usuário aprovou a alternativa 2 como direção de planejamento. Isso não
autoriza alterações no Frontend: o momento da migração continua bloqueado até
concluir a auditoria, aprovar explicitamente o plano, domínio/contratos da
primeira fatia e validar seus critérios.
