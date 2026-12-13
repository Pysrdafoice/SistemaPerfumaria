# Etapa 3 — Módulo de Notas

Implementado dentro do projeto único `SistemaPerfumaria.API`.

## Endpoints (JWT obrigatório)

- `GET /api/Notas` — lista as notas do usuário autenticado, mais recentes primeiro.
- `GET /api/Notas?clienteId=12` — filtra as notas do usuário autenticado pelo cliente.
- `POST /api/Notas` — cria uma anotação.
- `DELETE /api/Notas/{id}` — exclui uma anotação pertencente ao usuário autenticado.

## Exemplo de criação

```json
{
  "topico": "Pedido para entregar",
  "texto": "Separar o perfume e combinar a entrega.",
  "clienteId": 12
}
```

`topico`, `texto` e `clienteId` são opcionais individualmente. Porém, é obrigatório preencher pelo menos `topico` ou `texto`. O cliente, quando informado, precisa existir.

## Segurança e persistência

- `UsuarioId` é obtido da identidade autenticada no JWT, nunca do corpo enviado pelo frontend.
- Listagem, consulta para exclusão e exclusão são limitadas ao usuário autenticado.
- O relacionamento com cliente é opcional. Se um cliente for removido por operação administrativa, a nota permanece e o vínculo fica nulo.
- A data de criação é definida no servidor em UTC.

## Aplicar a migration

Depois de configurar a conexão com o banco e validar a compilação:

```bash
dotnet build
dotnet ef database update
```

Faça isso primeiro em um banco de desenvolvimento. A migration criada é `20261214160000_CriarModuloNotas`.
