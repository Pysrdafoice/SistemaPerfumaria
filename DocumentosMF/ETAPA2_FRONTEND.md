# Etapa 2 — Estrutura principal e Dashboard

## Entregas

- Layout autenticado com menu lateral, identificação do usuário e ação de sair.
- Navegação inicial para os módulos previstos no sistema.
- Dashboard com indicadores consumidos da API:
  - `GET /api/Financeiro/resumo`
  - `GET /api/Estoque/alertas`
  - `GET /api/Clientes`
  - `GET /api/Produtos`
- Estado de carregamento e mensagem de erro com opção de tentar novamente.
- Formatação de datas e valores monetários para pt-BR.
- Rotas temporárias para módulos que ainda serão implementados.

## Regras respeitadas

- O saldo, faturamento, despesas, vendas e contas a receber são exibidos conforme os valores enviados pela API.
- O frontend não calcula nem decide limite de crédito, aprovação de fiado ou regras de estoque.
- Os módulos ainda não implementados são identificados como áreas em construção; não há dados fictícios.

## Configuração necessária

Confira `src/environments/environment.ts` e ajuste `apiUrl` para a URL HTTPS efetivamente usada pela API no seu computador.

## Validação

A implementação foi revisada estaticamente. O build Angular precisa ser executado no ambiente com as dependências instaladas (`npm install` e `npm run build`). A conexão real depende da API estar em execução, com banco configurado e CORS permitindo a origem do Angular.
