# TESTALUME | Avaliação de segurança AS-IS

**Status:** diagnóstico inicial

## Pontos positivos observados

- JWT validado com issuer, audience, lifetime e signing key.
- `ClockSkew` definido como zero.
- Senhas utilizam PBKDF2 com hash.
- Endpoints administrativos de categoria exigem autorização.
- DTOs evitam expor entidades diretamente em vários fluxos.
- `CancellationToken` propagado em operações assíncronas.

## Riscos identificados

| Tema | Evidência | Risco | Prioridade |
|---|---|---|---|
| Segredo JWT | `appsettings.json` | Vazamento de chave | Crítico |
| Token no localStorage | Frontend React | XSS pode roubar sessão | Alto |
| CORS | `UseCors()` sem política; CRA local usa proxy | Origem indevida ou integração bloqueada | Alto |
| Rate limiting | Não identificado | Força bruta e abuso | Alto |
| Authorization por recurso | Não identificado | Recursos de moderação podem ser acessados sem objeto válido | Alto |
| SSRF | Funcionalidade externa futura | Endereços internos podem ser solicitados | Alto |
| Upload | Não identificado no sistema atual | Arquivos maliciosos podem ser futuros | Médio |
| XSS | Conteúdo técnico futuro | Código e HTML podem ser executados | Alto |
| Injeção | Inputs de pesquisa atuais | SQL/ORM mitigado em parte por EF | Médio |
| Upload de conteúdo | Não identificado | Caminhos, tipos e tamanhos exigem validação | Médio |
| Dados reais em teste | Não identificado | Vazamento ou uso indevido | Alto |

## Requisitos futuros

- User Secrets no desenvolvimento local; secret store do provedor com injeção
  por ambiente em CI/hosting; nenhum segredo versionado ou fallback inseguro.
  Remover a chave JWT atualmente presente em `appsettings.json` antes de
  versionar/compartilhar e rotacioná-la se já tiver sido exposta em ambiente
  compartilhado;
- Revisar a recomendação de Next.js BFF com cookie `HttpOnly`, `Secure`,
  `SameSite` explícito, token de acesso no servidor e proteção CSRF; fechar
  expiração, revogação e armazenamento de sessão antes da integração. Não
  encaminhar o token de acesso ao JavaScript do browser;
- Preservar o proxy do CRA no desenvolvimento local. Para chamadas diretas do
  browser à API, configurar allowlist explícita por ambiente, sem wildcard;
  manter credenciais desligadas enquanto o transporte usar Bearer token e
  definir origins de staging/produção somente depois que os ambientes forem
  escolhidos.
- rate limiting;
- autorização por papel e por recurso;
- validação de URL e allowlist;
- bloqueio de hosts privados, loopback e link-local;
- sanitização de HTML e código exibido;
- parser seguro para schemas;
- upload com tipo, tamanho e armazenamento controlados;
- auditoria de decisões editoriais;
- dados sintéticos;
- proteção contra enumeração de recursos;
- logs sem segredo ou conteúdo sensível.

## Classificação mínima de dados proposta

| Categoria | Classificação/controle proposto | Evento de revisão/remoção candidato | Pendência |
|---|---|---|---|
| Credenciais, TOTP e códigos de recuperação | Altamente restritos; nunca registrar segredos/códigos; proteger TOTP e armazenar recuperação de forma não reversível | Revogar sessões e remover fator ao encerrar conta ou após recuperação aprovada | Validar mecanismos do Identity e processo operacional |
| E-mail e dados de conta | Dados pessoais restritos; uso para autenticação/recuperação; nunca expor e-mail publicamente | Solicitação verificada de encerramento aciona exclusão/anonimização, salvo obrigação/hold aprovado | Definir perfil, acesso de suporte e base/jurisdição |
| Autoria/coautoria | Necessária para atribuição interna e conflito; API pública omite e-mail, IDs e nomes por padrão | Solicitação de titular exige revisar atribuição, histórico e conflitos antes de anonimizar | Definir perfil opcional, consentimento e exceções legais |
| Conteúdo, comentários e submissões | Conteúdo do usuário; acesso por autoria, atribuição e escopo; não inserir segredos/dados pessoais desnecessários | Arquivar normalmente; solicitação legal pode exigir restrição, redação ou exclusão controlada | Definir denúncia, remoção, prazo e preservação de versões |
| Revisões, apelações e auditoria | Restritas, append-only e acessíveis por papel/escopo; motivos minimizam dados pessoais | Preservar integridade; avaliar pseudonimização/redação sem reescrever decisões | Definir prazo, jurisdição, acesso/retificação e exceções |
| Logs técnicos | Metadados mínimos; sem tokens, senhas, corpos ou conteúdo privado | Expiração curta e automática após uso operacional/segurança | Definir duração e responsáveis conforme hosting |
| Backups | Mesma classificação ou mais restritiva; acesso limitado e restauração testada | Expirar no ciclo configurado; restores devem reaplicar exclusões/holds pendentes | Definir criptografia, retenção, localização e destruição com o provedor |
| Dados de teste | Sintéticos; nunca copiar registros ou credenciais reais/legados | Limpar ao desmontar ambiente ou conjunto de teste | Garantir em CI, staging e testes manuais |

Os eventos acima são uma proposta de ciclo de vida, não prazos legais. Nenhuma
duração numérica deve ser assumida até identificar jurisdição, finalidade,
responsável e limitações do provedor. Solicitações de exclusão devem ser
tratadas como workflow auditado; backups e trilhas editoriais não podem ser
apagados informalmente.

Por padrão, o MVP não exibe autoria/coautoria de usuários na API pública;
eventual nome público ou pseudônimo exige perfil opcional e consentimento
explícito. Antes da produção, identificar jurisdições e obrigações aplicáveis e
aprovar prazos de retenção, solicitações de titulares e
eliminação/anonimização compatíveis com o histórico editorial e backups. Esta
proposta não substitui revisão jurídica.
