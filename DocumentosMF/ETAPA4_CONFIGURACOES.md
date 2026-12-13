# Etapa 4 — Configurações do negócio

## Escopo

Os dados comerciais da loja são persistidos no banco e associados ao usuário autenticado. O tema claro/escuro permanece como preferência do frontend.

## Endpoints

- `GET /api/Configuracoes`: retorna os dados comerciais do usuário autenticado; retorna `204 No Content` quando ainda não há configuração.
- `PUT /api/Configuracoes`: cria a configuração na primeira chamada e atualiza nas chamadas seguintes (upsert).

Ambos exigem JWT.

## Campos

- `nomeEstabelecimento` (obrigatório, até 150 caracteres)
- `nomeResponsavel` (opcional, até 150)
- `telefone` (opcional, até 20)
- `email` (opcional, formato de e-mail, até 150)
- `endereco` (opcional, até 250)

## Exemplo de PUT

```json
{
  "nomeEstabelecimento": "Minha Perfumaria",
  "nomeResponsavel": "Responsável pela loja",
  "telefone": "71999999999",
  "email": "contato@exemplo.com",
  "endereco": "Salvador - BA"
}
```

O `UsuarioId` nunca é recebido do frontend: é extraído do JWT. Há índice único em `UsuarioId`, garantindo no banco uma configuração por conta. A consulta não recebe identificador de usuário e só carrega a configuração do usuário autenticado.

## Banco de dados

Foi adicionada a migration `20261214170000_CriarConfiguracoesNegocio`, que cria a tabela `configuracoes_negocio` e sua relação com `Usuarios`.

Em ambiente de desenvolvimento, depois de compilar, aplicar com:

```bash
dotnet ef database update
```

## Observações

- Preferência de tema não é enviada à API nesta etapa.
- Não foi criado cadastro separado de múltiplas filiais; o modelo atende uma configuração por usuário, conforme o escopo atual.
- É necessário executar `dotnet build`, aplicar a migration em banco de desenvolvimento e testar os endpoints com JWT antes de considerar a etapa validada.
