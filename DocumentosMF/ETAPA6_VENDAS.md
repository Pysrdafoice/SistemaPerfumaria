# Etapa 6 — Módulo de vendas

## Entregas

- Tela de vendas integrada aos endpoints `GET /api/Vendas`, `GET /api/Vendas/{id}`, `POST /api/Vendas` e `POST /api/Vendas/{id}/cancelar`.
- Histórico com filtros por tipo, situação e período.
- Registro de venda à vista com forma de pagamento (dinheiro, Pix, débito ou crédito).
- Registro de venda fiado com cliente obrigatório, quantidade de 1 a 12 parcelas e primeiro vencimento.
- Carrinho com quantidade, validação de estoque disponível e cálculo visual do total.
- Consulta de parcelas vencidas do cliente para aplicar a regra de crédito antes de enviar a venda.
- Decisão de autorização e justificativa quando o cliente possui parcelas vencidas; bloqueio de fiado para cliente nível 3.
- Detalhamento de itens e parcelas e cancelamento com motivo, quando permitido pela API.

## Regras preservadas da API

- O preço unitário não é enviado pelo navegador: o backend utiliza o preço vigente no cadastro do produto.
- A API valida novamente o estoque e realiza a baixa dentro da operação de venda.
- O navegador envia GUID de idempotência para evitar duplicidade em reenvios.
- Venda à vista exige forma de pagamento e é registrada como paga.
- Venda fiado exige cliente e parcelas; o backend distribui o valor e controla vencimentos.
- Cliente nível 3 não pode comprar fiado.
- Venda com qualquer pagamento registrado não pode ser cancelada. Quando o cancelamento é permitido, a API devolve o estoque e registra auditoria.

## Arquivos adicionados/alterados

- `src/app/core/models/venda.model.ts`
- `src/app/core/services/vendas.service.ts`
- `src/app/pages/vendas/vendas.component.ts`
- `src/app/pages/vendas/vendas.component.html`
- `src/app/pages/vendas/vendas.component.scss`
- `src/app/app.routes.ts`

O backend não foi alterado nesta etapa.

## Validação

A integração foi construída a partir dos DTOs, enums, controllers e regras do serviço de vendas existentes. A instalação das dependências do Angular excedeu o limite de tempo deste ambiente; portanto, a compilação Angular e os testes HTTP com banco de dados permanecem pendentes. Antes de utilizar em produção, executar `npm install`, `npm run build` e testar o fluxo com a API e um banco de desenvolvimento.
