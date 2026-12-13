# Minha Perfumaria — Frontend

Aplicação Angular 19 standalone para consumir a API ASP.NET Core do sistema.

## Requisitos

- Node.js compatível com Angular 19.
- API ASP.NET Core em execução.
- Banco de dados configurado no backend.

## Executar

```bash
npm install
npm start
```

A aplicação será disponibilizada normalmente em `http://localhost:4200`.

## Configuração da API

Edite `src/environments/environment.ts` e informe a URL HTTPS exibida ao iniciar a API no Visual Studio. Exemplo:

```ts
export const environment = {
  production: false,
  apiUrl: 'https://localhost:62673/api',
};
```

O valor acima é a porta HTTPS do `launchSettings.json`. Se a sua for diferente, use a porta real do seu ambiente.

## Estrutura

```text
src/app/
├── core/
│   ├── auth/          # Sessão, modelos e guards
│   ├── http/          # Interceptor JWT
│   └── services/      # Serviços compartilhados da aplicação
├── layout/            # Estrutura autenticada e navegação
└── pages/
    ├── cadastro/
    ├── dashboard/
    ├── em-construcao/
    └── login/
```

## Dashboard

A tela inicial consome os endpoints de resumo financeiro, alertas de estoque, clientes e produtos. Os módulos ainda não entregues exibem uma indicação de construção, sem simular cadastros ou resultados.

## Build

```bash
npm run build
```
