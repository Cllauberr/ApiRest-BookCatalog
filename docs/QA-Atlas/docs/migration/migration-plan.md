# TESTALUME | Plano de migração

**Status:** proposta

## Diretriz aprovada para planejamento

Preservar o SQLite legado como arquivo, sem importação automática. O inventário
read-only encontrou contagens compatíveis com os seeds já documentados, mas
não leu valores e não prova ausência de conteúdo de negócio. Se algum conteúdo
for útil, deverá ser reclassificado no domínio aprovado e reintroduzido de
forma seletiva após mapping campo-a-campo, backup verificado, critérios de
validação, plano de rollback e autorização explícita. Contas e hashes legados
não serão migrados por esta estratégia.

## Pré-migração

- congelar mudanças fora do plano aprovado;
- criar backup verificado antes de cada operação destrutiva/importação; a fase
  local não exige automação de backup;
- identificar dados ativos e inativos;
- definir ambientes;
- criar cópia para migração;
- listar dados pessoais e remover ou transformar dados inválidos;
- aprovar mapping campo-a-campo.

Antes da validação compartilhada, o ambiente deverá possuir backups
automáticos e ao menos um teste de restauração bem-sucedido. Frequência,
retenção, RPO/RTO e responsáveis serão definidos com o hosting e são
bloqueadores para produção.

## Mapping

Para cada entidade antiga:

- origem;
- destino;
- transformação;
- tipo;
- obrigatoriedade;
- default;
- relação;
- regra de integridade;
- critério de validação;
- decisão de descartar, transformar ou migrar.

## Execução

1. migrar taxonomia;
2. migrar identidade mínima;
3. migrar recursos e metadados comuns;
4. migrar versões;
5. migrar fontes e evidências;
6. migrar relações;
7. avaliar migração de produtos/livros somente se classificados e aprovados no
   modelo de destino;
8. executar validações;
9. comparar amostras;
10. executar testes de regressão;
11. obter aprovação;
12. executar corte.

## Validações

- contagem por tabela;
- contagem por estado;
- integridade de chaves;
- integridade de relacionamentos;
- amostras legadas e transformadas;
- ausência de dados reais em exemplos;
- links e fontes válidos;
- duplicados;
- compatibilidade de contratos;
- login e autorização.
