# Frontend | Inventário AS-IS

## Projeto

- Aplicação React criada com Create React App.
- React 17.
- JavaScript, sem TypeScript.
- React Router DOM 5.
- Axios 0.21.1.
- Bootstrap 4.6.
- Jest e Testing Library presentes nas dependências.
- Repositório isolado do Backend no diretório atual.

## Estrutura

```text
src/
  components/
    App/
    Category/
      Add/
      AllBooks/
      Edit/
      FindById/
      List/
      ListBookById/
    User/
      Login/
  services/
    Category/
    User/
    shared/
  index.css
  index.js
public/
build/
```

## Rotas observadas

- `/` e `/user`: login.
- `/category`: listagem de categorias.
- `/bookId`: busca de categoria por ID.
- `/add`: criação de categoria.
- `/category/:id`: edição.
- `/books/id`: busca de livro por ID.
- `/books/all`: listagem de livros.

## Comunicação HTTP

- Axios com `baseURL` vazia.
- Proxy configurado em `package.json` para `http://localhost:5000`.
- Interceptor adiciona JWT do `localStorage`.
- Token é armazenado em `@api_rest`.

## Incompatibilidades confirmadas

- Login do Frontend: `api/authentication/`.
- Login real do Backend: `api/Authentication/login`.
- Interceptor prefixa `Bearer`, mas o Backend já pode devolver o token com `Bearer`.
- Chamada `/books/` não corresponde a um endpoint confirmado no Backend atual.
- Algumas chamadas usam nomes antigos de categoria e delete.
- Componentes de edição chamam métodos do serviço que não estão definidos.
- Busca por ID usa o valor errado em alguns componentes.

## Gerenciamento de estado

- `useState` em componentes locais.
- `useEffect` para carregamento inicial.
- Sem Redux, Zustand, Context ou biblioteca equivalente identificada.

## Tratamento de erros

- `catch` com `console.log`.
- Alertas em tela de login.
- Sem tradução centralizada de erros.
- Sem padronização consistente de estados vazios, loading e não autorizado.

## Interface

- Bootstrap 4.
- CSS local em algumas telas.
- Sem Design System formal identificado.
- Sem componentes públicos, privados ou de módulos reutilizáveis formalizados.

## Testes

- Dependências de Jest/Testing Library presentes.
- Nenhum arquivo `.test` ou `.spec` encontrado.
- Nenhuma cobertura observada.
- Nenhum Playwright identificado.

## Artefatos

- Pasta `build/` presente no repositório.
- A saída pode ser regenerada por `npm run build`.
- Build e código fonte podem estar duplicados no versionamento.
