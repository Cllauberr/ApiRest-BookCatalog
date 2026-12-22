# TESTALUME | Estratégia de rollback

**Status:** proposta

## Objetivos

- preservar o sistema legado;
- impedir perda de dados;
- permitir retorno rápido em falha crítica;
- manter o histórico de migração.

## Pré-corte

- backup completo;
- restauração testada;
- snapshot do banco;
- revisão de variáveis e segredos;
- freeze de dados antigos;
- homologação em cópia;
- roteiro de decisão do corte.

## Política de backup aprovada para planejamento

- Na fase local não será implantado backup automático; criar e verificar
  backup antes de migrations destrutivas ou importações.
- Antes da validação compartilhada, exigir backup automático no ambiente e
  pelo menos um teste de restauração bem-sucedido.
- Definir frequência, retenção, RPO/RTO e responsáveis quando o hosting for
  escolhido; esses itens são bloqueadores para produção.

## Condições de rollback

Rollback é necessário quando:

- houver perda ou corrupção de dados;
- migração exceder integridade tolerada;
- login ou autorização falhar;
- contratos essenciais quebrarem;
- integrações críticas falharem;
- quantidade de erros ultrapassar a tolerância aprovada;
- backup não puder ser restaurado.

## Procedimento

1. interromper novas gravações;
2. registrar estado e hora;
3. restaurar aplicação legada aprovada;
4. restaurar dados do backup;
5. validar login;
6. validar operações críticas;
7. testar contratos conhecidos;
8. comunicar usuários;
9. registrar causa raiz;
10. corrigir e repetir migração em cópia.

## Retenção

O período de retenção do rollback e os demais parâmetros operacionais serão
definidos quando o hosting for escolhido, antes de produção.
