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
atualização separa o estado verificado do novo monorepo em 17 de dezembro de
2026; ela não considera os riscos resolvidos até haver validação no ambiente
alvo.

| Área | Estado verificado | Lacuna ou risco restante |
|---|---|---|
| Runtime .NET | Projetos usam .NET 10; política oficial mantém .NET 10 LTS e .NET 11 STS ativos até 14/11/2028; runtime local está em 10.0.15 | Manter .NET 10; atualizar local/CI/hosting para patch suportado 10.0.16 antes da validação compartilhada |
| Testes do Backend | 5 testes unitários passam; o projeto de integração compila sem avisos | A integração PostgreSQL não foi executada localmente; o CI remoto ainda precisa rodar |
| CI | Workflow inicial do Backend com serviço PostgreSQL temporário está no worktree | Os arquivos do repositório aparecem como não rastreados e não há execução remota validada; não há pipelines independentes de Frontend, contratos ou deploy |
| CORS | `Program.cs` chama `UseCors()`; CRA local usa proxy para `http://localhost:5000` | Não foi localizada configuração `AddCors` nem política por ambiente. Diretriz aprovada: preservar o proxy local; para chamadas diretas do browser, usar allowlist explícita por ambiente, sem wildcard e sem credenciais enquanto a autenticação for Bearer; origins de staging/produção seguem pendentes |
| OpenAPI | Swagger está configurado no Backend; baseline `/api/v1`, paginação limitada e ProblemDetails RFC 9457 aprovados; versão 0.6 candidata inclui DTOs, paginação, concorrência e identidade | Aprovar paths, schemas, visibilidade de taxonomia, sessão/MFA e autorização por rota; gerar contrato em `contracts/`; controllers atuais são legado |
| Identidade | Identidade nova ASP.NET Core Identity/JWT; matriz RBAC+recurso e catálogo mínimo de permissões aprovados como base; contas novas ganham `Member` após e-mail verificado | O código atual ainda usa `User`, PBKDF2 e JWT customizados, sem compatibilidade legada. Faltam desenho de retirada dos endpoints antigos, mapeamento endpoint-permissão e implementação |
| Integração de autenticação | Diretriz futura sem contas/hashes/JWT legados; autorização consulta tabelas canônicas por requisição | Frontend legado chama `api/authentication/`; Backend expõe `api/Authentication/login` e armazena token em `localStorage`; não é contrato do novo domínio nem será reutilizado automaticamente |
| Persistência | PostgreSQL local `testalume` com migration inicial aplicada; SQLite legado íntegro e preservado, sem importação automática | Hosting, frequência/retenção/RPO/RTO e teste de restauração compartilhado pendentes; eventual reintrodução de conteúdo exige processo e autorização explícitos |
| Staging | Desenvolvimento permanece local; Azure App Service + PostgreSQL Flexible Server + Key Vault e região Brazil South foram registrados apenas como candidatos | Confirmar jurisdição, disponibilidade por serviço/SKU, custo, isolamento, HTTPS, dados sintéticos, secret store, CORS conforme topologia, MFA e backup/restore testado |
| Frontend | Monorepo ainda contém React 17/Create React App/JavaScript | Direção escolhida: manter CRA como referência e criar Next.js/TypeScript incrementalmente; contrato/domínio da primeira fatia, sessão e aprovação explícita do plano são gates antes de iniciar; não há specs observadas |
