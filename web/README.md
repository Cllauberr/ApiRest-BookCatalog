# TESTALUME Web

Next.js, TypeScript e Tailwind. Telas da TestCase Library e da identidade.

O Next atua como BFF: os tokens ficam em memória no servidor e o navegador
recebe apenas um cookie `HttpOnly` com um identificador opaco. Todas as
alterações passam por Server Actions.

## Uso local

Com a API em `http://localhost:5000` (veja o [README do projeto](../README.md)):

```powershell
npm.cmd install
npm.cmd run dev
```

Abra `http://localhost:3000`. Para outra URL da API, defina `API_URL`.

## Verificações

```powershell
npm.cmd run lint
npm.cmd run typecheck
npm.cmd run types     # regenera src/lib/api-types.ts a partir do OpenAPI
```

O fluxo de navegador e a configuração de bancos temporários estão descritos no
[README do projeto](../README.md#testes).

## Limitações

- as sessões se perdem ao reiniciar o servidor e não são compartilhadas entre instâncias;
- recursos arquivados não têm listagem, então restaurar ainda depende da API;
- não há auditoria automatizada de acessibilidade.
