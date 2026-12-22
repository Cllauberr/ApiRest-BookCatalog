# TESTALUME | Design System e arquitetura de componentes

**Versao:** 0.2
**Status:** principio de interface para discovery

## Objetivo

Garantir consistencia visual e comportamental entre os dez modulos do Frontend sem transformar componentes em regras de negocio.

## Camadas de componente

### Foundation

- tokens de cor, tipografia, espacamento e elevacao;
- temas claro e escuro, se aprovados;
- icones;
- grid e responsividade;
- acessibilidade;
- estados visuais.

### Primitives

- botoes;
- campos;
- selectors;
- tabs;
- modals;
- alerts;
- paginacao;
- tableas;
- cards;
- tooltips;
- badges;
- loading states.

### Compostos compartilhados

- layout global;
- navegacao;
- pesquisa global;
- filtros reutilizaveis;
- cards de catalogo;
- detalhes de recurso;
- visualizador de codigo;
- visualizador JSON;
- historico de versoes;
- fontes e evidencias;
- relacoes;
- painel do usuario;
- painel administrativo.

### Componentes por modulo

Cada modulo pode possuir editores e visualizadores especializados, mas deve reutilizar primitivos e compostos compartilhados.

Exemplos:

- editor de passos da TestCase Library;
- matriz comparativa do BrowserMatrix;
- visualizador de schema do SchemaVault;
- lista de eventos e payload do Webhook Atlas;
- configuracao e download do DataForge;
- mapa de integracoes do Integration Map.

## Estados obrigatorios

Toda consulta e operacao de interface deve representar:

- inicial;
- carregando;
- vazio;
- sucesso;
- erro de validacao;
- nao autorizado;
- proibido;
- nao encontrado;
- conflito;
- indisponibilidade;
- timeout;
- tentativa repetida, quando aplicavel.

## Acessibilidade

- navegacao por teclado;
- foco visivel;
- labels associados;
- semantica HTML;
- mensagens de erro acessiveis;
- contraste;
- componentes de alta complexidade com design revisado por testes de acessibilidade;
- ferramentas automaticas nao substituem testes manuais.

## Fundacao tecnica provisoria

- React para componentes;
- Next.js para rotas e renderizacao;
- Tailwind CSS para padronizacao visual;
- Playwright para testes de interface ponta a ponta;
- contratos consumidos a partir do OpenAPI da API.

O framework exato e a biblioteca de componentes serão confirmados após o inventario do projeto existente.

## Responsabilidades

Frontend:

- exibicao;
- interacao;
- validacao de UX;
- estados de formulario;
- formatacao e navegacao;
- acessibilidade visual e de teclado.

Backend:

- autenticacao;
- autorizacao;
- validacao autoritativa;
- consistencia;
- persistencia;
- versionamento;
- resposta padronizada.

## Gate

O framework, biblioteca de componentes, tokens finais e arquitetura detalhada de Frontend dependem do inventario do projeto atual e da aprovacao do Design System.
