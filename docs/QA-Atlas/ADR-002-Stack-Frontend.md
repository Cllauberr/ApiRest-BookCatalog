# ADR-002: Stack do Frontend

**Status:** proposta
**Data:** 17 de dezembro de 2026

## Contexto

O TESTALUME terá páginas públicas, pesquisa, filtros, catálogos, editores, visualização de JSON/código e dashboards.
O conteúdo público precisa ser indexável e renderizado com metadados adequados para mecanismos de busca.

## Decisão proposta

Adotar como stack-alvo:

| Camada | Tecnologia |
|---|---|
| Linguagem | TypeScript |
| Interface | React |
| Framework | Next.js |
| Estilização | Tailwind CSS |
| Contratos | OpenAPI |
| Testes E2E | Playwright |

## Motivos

TypeScript:

- Tipagem no modelo de dados consumido pelo Frontend;
- melhor detecção de incompatibilidades durante desenvolvimento;
- manutenção simplificada em muitos módulos e componentes.

React:

- componentes reutilizáveis;
- ecossistema adequado para interfaces ricas;
- separação entre primitives, componentes compostos e módulos.

Next.js:

- rotas baseadas no sistema de arquivos;
- renderização servidor ou estática conforme a página;
- metadados e metadados dinâmicos;
- melhor base técnica para páginas públicas e SEO;
- integração com funcionalidades de servidor sem confundir a API com a biblioteca de componentes.

Tailwind CSS:

- padronização visual;
- reutilização de tokens e utilidades;
- redução de CSS específico por módulo;
- velocidade de construção de componentes consistentes.

Playwright:

- validação E2E entre Frontend e API;
- testes de navegação, formulários, autenticação, filtros e estados de erro;
- possibilidade de execução em navegadores reais.

## Comunicação com a API

- Transporte HTTPS;
- REST/JSON;
- OpenAPI como fonte do contrato;
- geração automática de tipos e clientes TypeScript no processo de build ou CI;
- revisão de incompatibilidades antes de publicar uma versão do Frontend;
- não manter manualmente modelos de resposta duplicados quando o cliente gerado puder ser utilizado.

A ferramenta geradora será escolhida após o inventário e a avaliação da estabilidade dos contratos.

## SEO e renderização

Páginas públicas devem suportar:

- metadados por recurso;
- URLs legíveis e estáveis;
- canonicalização;
- sitemap;
- indexação controlada de conteúdos publicados;
- prevenção de indexação de rascunhos, áreas privadas e estados temporários;
- renderização adequada para mecanismos de busca.

## Consequências

Positivas:

- stack moderna e consistente;
- compartilhamento de componentes;
- páginas públicas adequadas para SEO;
- detecção automática de incompatibilidades de contrato;
- testes E2E centralizados.

Riscos:

- renderização incorreta pode expor dados ou esconder conteúdo sensível;
- geração de cliente pode falhar ou produzir tipos grandes se o OpenAPI não estiver estável;
- Next.js não substitui regras de segurança ou validações do Backend;
- Tailwind pode aumentar inconsistência se não houver tokens e componentes definidos;
- Playwright exige ambiente reproduzível e dados sintéticos.

## Fora da decisão inicial

Não serão definidos neste ADR:

- versão exata do React ou Next.js;
- App Router ou Pages Router;
- ferramenta geradora de cliente OpenAPI;
- gerenciador de pacotes;
- biblioteca de componentes;
- biblioteca de estado global;
- plataforma de deploy;
- estratégia de cache ou revalidação.

## Gate

Esta stack será adotada somente após o inventário do Frontend atual e a aprovação de:

1. as tecnologias existentes e reaproveitáveis;
2. a versão suportada do Next.js;
3. o modelo de geração e validação do OpenAPI;
4. o modelo de autenticação;
5. o Design System;
6. o plano de migração e regressão.
