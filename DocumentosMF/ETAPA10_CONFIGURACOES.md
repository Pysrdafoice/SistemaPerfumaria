# Etapa 10 — Configurações do estabelecimento

## Escopo

Tela de consulta e atualização dos dados comerciais do estabelecimento autenticado.

## Contrato utilizado

- `GET /api/Configuracoes`: retorna os dados cadastrados ou `204 No Content` quando ainda não há configuração.
- `PUT /api/Configuracoes`: cria a configuração inicial ou atualiza a existente.

Campos enviados conforme `ConfiguracaoNegocioAtualizarDto`:
- `nomeEstabelecimento` (obrigatório, até 150 caracteres)
- `nomeResponsavel` (opcional, até 150 caracteres)
- `telefone` (opcional, até 20 caracteres)
- `email` (opcional, e-mail válido, até 150 caracteres)
- `endereco` (opcional, até 250 caracteres)

## Segurança e persistência

O controller exige autenticação. O serviço de domínio usa o identificador do usuário autenticado para buscar e persistir a configuração, portanto o frontend não envia nem escolhe `UsuarioId`. O backend já possui repositório, serviço, mapeamento EF Core e migration para essa entidade; esta etapa não altera o schema nem cria migration.

## Arquivos adicionados

- `src/app/core/models/configuracao-negocio.model.ts`
- `src/app/core/services/configuracoes.service.ts`
- `src/app/pages/configuracoes/configuracoes.component.ts`
- `src/app/pages/configuracoes/configuracoes.component.html`
- `src/app/pages/configuracoes/configuracoes.component.scss`

A rota `/configuracoes` foi ligada ao novo componente.

## Validação pendente

Executar `npm install` e `npm run build` na pasta `frontend`, além de iniciar a API e validar GET/PUT com uma conta autenticada. A compilação e os testes de integração não foram executados neste ambiente.
