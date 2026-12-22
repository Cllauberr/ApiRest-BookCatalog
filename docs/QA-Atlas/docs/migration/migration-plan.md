# TESTALUME | Plano de migração

**Status:** proposta

## Situação da integração no repositório original

- O catálogo legado continua no SQLite, com suas rotas e autenticação próprias.
- O TESTALUME usa um contexto PostgreSQL e autenticação independentes; sua
  ativação e suas migrations são explícitas.
- Nenhum livro, usuário, senha ou hash é importado automaticamente.
- As credenciais de demonstração e a chave JWT anteriormente versionadas devem
  ser consideradas expostas. A substituição das contas padrão e a rotação da
  chave exigem verificar seus consumidores e planejar a invalidação de sessões.
- Novos bancos SQLite não recebem usuários padrão; um bootstrap opcional e
  explícito existe apenas em desenvolvimento para bancos sem usuários. Contas
  existentes não são alteradas. Os hashes removidos das migrations foram
  arquivados somente nos User Secrets locais, não no repositório.
- A reversão da migration legada de hashes não restaura os valores removidos;
  utilize um backup verificado, em vez de reintroduzir credenciais expostas.

## Sequência proposta para uma transição futura

1. Inventariar o SQLite e o PostgreSQL reais em modo somente leitura e mapear
   consumidores das rotas legadas. Não presumir que os dados são descartáveis.
2. Gerar backups consistentes de ambos os bancos, incluindo o estado WAL do
   SQLite, e validar a restauração em ambientes separados.
3. Definir o destino campo a campo antes de qualquer importação: livros não
   equivalem automaticamente a casos de teste; categorias e autores precisam
   de classificação; contas e hashes legados ficam fora da migração automática.
4. Ensaiar a conversão somente em cópias, comparando contagens, relações e
   amostras, além de testar autenticação, autorização e contratos HTTP.
5. Planejar o corte com janela para interromper gravações, validação por quem
   utiliza o sistema e critério explícito de retorno aos backups.
6. Manter as rotas legadas até que consumidores, compatibilidade e substituição
   tenham sido validados e sua retirada seja autorizada.

Esta sequência não autoriza executar migração, apagar dados ou substituir a
autenticação em um banco existente.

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
