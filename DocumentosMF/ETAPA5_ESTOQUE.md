# Etapa 5 — Controle de estoque

## Entregas

- Consulta do saldo atual por produto, usando a quantidade retornada pela API de produtos.
- Indicadores de unidades em estoque, produtos com alerta de reposição e produtos ativos sem saldo.
- Lista de alertas com saldo atual e quantidade sugerida para reposição.
- Registro de entrada, saída e ajuste de estoque.
- Histórico de movimentações com filtros por produto, tipo e período.
- Atualização dos dados após registrar uma movimentação.

## Integração com a API existente

O frontend utiliza os endpoints já implementados em `EstoqueController`:

- `POST /api/Estoque/entrada`
- `POST /api/Estoque/saida`
- `POST /api/Estoque/ajuste`
- `GET /api/Estoque/movimentacoes`
- `GET /api/Estoque/alertas`

Também consulta `GET /api/Produtos` para apresentar os saldos atuais e permitir selecionar produtos. Os tipos de movimentação são enviados como enum numérico (`1` entrada, `2` saída, `3` ajuste), conforme o padrão do `System.Text.Json` sem conversor de enum textual.

## Regras respeitadas

- A quantidade atual não é editada no cadastro do produto.
- Entrada e saída exigem quantidade maior que zero.
- Ajuste envia a quantidade contada fisicamente e exige justificativa.
- O backend continua responsável por impedir saída maior que o saldo disponível e por gravar saldo e movimentação na mesma operação.
- O alerta da API foi alinhado ao campo `EstoqueMinimo` de cada produto (antes usava um limite fixo de uma unidade), sem necessidade de migration.
- O histórico é apenas consultivo; o frontend não oferece edição ou exclusão de movimentações.

## Verificações

A integração foi implementada a partir dos DTOs, rotas e serviços existentes no backend. A compilação Angular e os testes integrados dependem de instalar as dependências e executar a API com banco de dados configurado; não foram declarados como aprovados nesta etapa.
