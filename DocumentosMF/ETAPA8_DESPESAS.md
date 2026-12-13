# Etapa 8 — Despesas

## Entrega
- Modelo `Despesa` e contrato `DespesaSalvar` alinhados aos DTOs da API.
- Serviço Angular para GET/GET por ID/POST/PUT/DELETE em `/api/Despesas`.
- Tela de despesas com resumo do período, busca por descrição, filtros de data, cadastro, edição e exclusão.
- Rota `/despesas` conectada ao componente real.

## Contrato e regras respeitados
A API atual recebe `Descricao` (até 200 caracteres), `Valor` (maior que zero), `DataDespesa` (opcional no DTO, mas não pode ser futura) e `Observacao` (até 300 caracteres). O usuário é obtido no backend pelo contexto autenticado.

A entidade `Despesa` representa um gasto já realizado. O backend não possui categoria de despesa nem situação de pagamento; por isso a interface não simula categorias, contas futuras ou status pago/pendente. A data exibida é a data do gasto. A API registra auditoria para alterações de valor/data e exclusões.

## Limitações conhecidas
- A consulta respeita o limite máximo de 500 registros por chamada, definido pela API.
- Não foi criada migration nem alterado o backend nesta etapa.
- Build Angular e testes HTTP integrados precisam ser executados no ambiente local com dependências instaladas e API/banco ativos.
