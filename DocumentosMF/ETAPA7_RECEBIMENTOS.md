# Etapa 7 — Contas a receber

## Implementado
- Tela de contas a receber integrada ao endpoint `GET /api/Parcelas`.
- Filtros por cliente, situação, vencimento inicial/final e somente vencidas.
- Indicadores de saldo em aberto, saldo em atraso e valores pagos nas parcelas listadas.
- Detalhe da parcela pelo endpoint `GET /api/Parcelas/{id}`.
- Registro de pagamento total ou parcial em `POST /api/Parcelas/{id}/pagamentos`.
- Forma e data de pagamento, com validação de saldo e bloqueio de data futura no frontend.
- Histórico dos pagamentos retornados pela API.
- Chave GUID de idempotência gerada por operação para evitar duplicidade de envio.

## Regras preservadas
- O backend é responsável por validar o saldo, situação da parcela e data do pagamento.
- O frontend não permite pagamento acima do saldo apresentado.
- Pagamentos não são editáveis nem removíveis, conforme regra da entidade `Pagamento`.
- A situação de atraso é exibida a partir do indicador calculado pela API; não é persistida no frontend.

## Validação pendente
A compilação Angular e os testes integrados dependem da instalação das dependências e da execução da API com banco configurado. Não foram declarados como aprovados nesta etapa.
