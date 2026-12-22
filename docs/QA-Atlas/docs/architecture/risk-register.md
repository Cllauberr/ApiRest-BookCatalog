# TESTALUME | Registro de riscos da Fase 0

**Escala:** crítico, alto, médio, baixo

| ID | Severidade | Achado | Evidência | Impacto | Risco | Recomendação futura | Prioridade |
|---|---|---|---|---|---|---|---|
| R-01 | Crítico | Chave JWT no appsettings | `appsettings.json` | Comprometimento de tokens | Acesso não autorizado | User Secrets local; secret store do provedor no CI/hosting; remover do arquivo antes de versionar e rotacionar se já compartilhada | Antes de qualquer uso compartilhado |
| R-02 | Alto | Frontend chama endpoint diferente do Backend | Serviços React e controllers | Login e CRUD podem falhar | Quebra de integração | Contrato único OpenAPI | Antes da migração |
| R-03 | Alto | Prefixo Bearer duplicável | Interceptor Axios e resposta de login | Header pode ser inválido | Falha de autenticação | Padronizar token sem Bearer no payload | Antes da integração |
| R-04 | Alto | Sem testes | Diretórios Backend e Frontend | Regressões não detectadas | Migração insegura | Estratégia unitária, integração, API, E2E e contrato | Antes de refatorar |
| R-05 | Alto | Sem CI/CD | Nenhum pipeline identificado | Processo manual | Falhas em build, deploy e contrato | GitHub Actions por caminhos | Antes da implantação |
| R-06 | Médio | CORS não declarado | `Program.cs` | Origem Frontend pode bloquear ou ser permitida indevidamente | Integração entre aplicações | Allowlist explícita por ambiente; sem wildcard; origins de staging/produção somente após definição | Antes da integração direta |
| R-07 | Médio | JWT no localStorage | Login React | Vulnerabilidade a XSS | Roubo de sessão | Revisar Next.js BFF com cookie de sessão `HttpOnly`/`Secure`/`SameSite`; definir CSRF, expiração, revogação e armazenamento antes da integração | Antes da publicação |
| R-08 | Médio | Sem tipagem no Frontend | JavaScript e JSX | Contratos quebram silenciosamente | Erros em runtime | Migrar para TypeScript gradualmente | Arquitetura-alvo |
| R-09 | Médio | Estado local distribuído | Components React | Padrão frágil em crescimento | Duplicação e inconsistência | Avaliar state management mínimo | Se necessário |
| R-10 | Médio | Sem SEO/SSR comprovado | Create React App | Páginas públicas pouco indexáveis | Baixa descoberta | Migrar ou avaliar Next.js | MVP público |
| R-11 | Médio | SQLite como banco principal | `AppDbContext` | Limitações operacionais futuras | Concorrência e escalabilidade | Avaliar banco final por carga e hosting | Antes da produção |
| R-12 | Médio | Dados seed em contexto/migrations | `AppDbContext` e migrations | Ambiguidade de dados iniciais | Migração incorreta | Separar seed de migrations e definir dados reais | Antes da migração |
| R-13 | Médio | Sem backup ou rollback identificado | Infraestrutura atual | Perda de dados | Interrupção | Backup verificado antes de operações destrutivas/importações; backups automáticos e teste de restauração antes da validação compartilhada; definir frequência, retenção e RPO/RTO com o hosting | Antes da validação compartilhada/produção |
| R-14 | Baixo | CSS/Bootstrap duplicado | Frontend | Interface inconsistente | Manutenibilidade | Design System e Tailwind conforme decisão | Após arquitetura |
| R-15 | Baixo | Build do CRA versionado | Pasta `build/` | Duplicação de artefatos | Ruído no repositório | Separar fonte e artefato gerado | Refatoração |

## Atualização do monorepo TESTALUME

A tabela acima registra riscos observados nos repositórios legados. Esta
atualização separa o estado verificado do novo monorepo em 22 de dezembro de
2026, após a implementação local da primeira fatia; ela não considera os riscos
resolvidos até haver validação no ambiente alvo.

| Área | Estado verificado | Lacuna ou risco restante |
|---|---|---|
| Segredos | Chave JWT nova em User Secrets; nenhuma chave versionada | Secret store do hosting |
| Runtime .NET | .NET 10; SDK 10.0.405 e runtime 10.0.16 instalados | Confirmar o patch no hosting |
| Testes | Unitários, integração com PostgreSQL e um fluxo Playwright passam localmente | Sem auditoria automatizada de acessibilidade nem teste de carga |
| CI | Backend, contrato, web e fluxo ponta a ponta passam no GitHub Actions (branch `testalume`) | Sem pipeline de deploy |
| Identidade | ASP.NET Core Identity, sessão revogável, TOTP; módulos legados removidos | Provedor de e-mail, persistência das chaves de Data Protection, limite por IP atrás do BFF |
| Sessão da web | BFF com cookie `HttpOnly` e tokens em memória do servidor | Armazenamento compartilhado antes de mais de uma instância |
| OpenAPI | Rascunho 0.7 implementado; teste compara as rotas | Revisão formal dos schemas |
| Persistência | Migrations aplicadas no banco local; eventos de revisão e auditoria append-only | Backup automático, restauração, RPO/RTO |
| Staging | Nenhum ambiente; a API recusa executar fora de `Development` | Hospedagem, jurisdição, retenção e custo |
| Frontend | Next.js em `web/`; CRA preservado, sem funcionar com a API nova | Listagem de recursos arquivados |
