# TESTALUME | Estratégia de refatoração

**Status:** proposta de migração gradual

## Objetivo

Transformar o catálogo atual sem interromper funcionalidades úteis até que o novo domínio seja aprovado e validado.

## Fases propostas

### Fase A: fundação

- confirmar runtime .NET;
- confirmar banco final;
- confirmar Framework Next.js;
- estabelecer monorepo;
- criar contratos iniciais;
- configurar CI e testes;
- separar segredos;
- estabelecer ambiente e banco de homologação.

### Fase B: núcleo

- identity;
- catálogo e taxonomia;
- busca;
- versionamento;
- procedência;
- moderação;
- favoritos e feedback.

### Fase C: MVP funcional

No MVP:

- TestCase Library;
- Error Atlas;
- SchemaVault.

### Fase D: expansão

Na sequência definida pela documentação:

- DataForge;
- Webhook Atlas;
- Sandbox Hunter;
- BrowserMatrix;
- Pipeline Recipes;
- A11y Atlas;
- Integration Map.

## Estratégia de coexistência

- manter o sistema legado até critérios de corte serem aprovados;
- construir novos módulos sem interromper APIs confirmadas;
- adicionar contratos antes de migrar consumidores;
- migrar entidades por lotes controlados;
- validar dados por contagem e amostragem;
- manter rollback operacional.

## Critérios de migração

Uma funcionalidade antiga só será migrada após:

1. dependências identificadas;
2. entidade antiga compreendida;
3. destino definido;
4. mapping aprovado;
5. regra de integridade definida;
6. teste de regressão existente ou criado;
7. plano de rollback associado.
