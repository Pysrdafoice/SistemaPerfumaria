# Etapa 9 — Notas e anotações

## Funcionalidades
- Listagem de anotações do usuário autenticado.
- Criação, edição e exclusão de anotações.
- Vínculo opcional com um cliente ativo.
- Pesquisa local por tópico, texto e nome do cliente.
- Filtro por cliente.
- Exibição da data de criação.

## Contrato da API
- `GET /api/Notas?clienteId={id}`: lista notas do usuário autenticado; o filtro de cliente é opcional.
- `POST /api/Notas`: cria uma nota.
- `PUT /api/Notas/{id}`: atualiza uma nota pertencente ao usuário autenticado.
- `DELETE /api/Notas/{id}`: exclui uma nota pertencente ao usuário autenticado.

O DTO de criação/atualização aceita `topico` (até 100 caracteres), `texto` (até 2.000 caracteres) e `clienteId` opcional. A regra de negócio exige que tópico ou texto esteja preenchido.

## Segurança e persistência
- Todos os endpoints permanecem protegidos por `[Authorize]`.
- O serviço obtém o identificador do usuário pelo contexto autenticado; o cliente não envia nem escolhe `UsuarioId`.
- Consultas, atualização e exclusão localizam a nota pelo par `id` + `usuarioId`, impedindo acesso às notas de outro usuário.
- Não houve alteração de entidade ou schema; não é necessária migration.

## Observação
O backend original da etapa anterior possuía listagem, criação e exclusão, mas não expunha atualização. Foi adicionado `PUT` para completar o fluxo de edição sem modificar o modelo de dados.
