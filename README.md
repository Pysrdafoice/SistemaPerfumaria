# Minha Perfumaria

Sistema de gestão para revenda de perfumes: produtos, estoque, clientes, vendas (à vista e fiado), recebimentos, despesas e financeiro, em um painel web.

- **Frontend:** https://sistema-perfumaria.vercel.app
- **API:** https://sistema-perfumaria-api.onrender.com (health check em `/health`)

## Funcionalidades

| Módulo | O que faz |
| --- | --- |
| Dashboard | Resumo financeiro, alertas de estoque baixo e visão geral de clientes e produtos. |
| Produtos e catálogos | Cadastro de produtos com marca, categoria, preço de custo e de venda, estoque mínimo. |
| Estoque | Entradas, saídas e ajustes por contagem, com histórico de movimentações. |
| Clientes | Cadastro com telefone, nível e observações; busca por nome ou telefone. |
| Vendas | Venda à vista ou fiado (em parcelas), com baixa automática no estoque e cancelamento com motivo. |
| Recebimentos | Parcelas a receber, atrasos e registro de pagamentos. |
| Despesas | Lançamento e consulta de despesas por período. |
| Financeiro | Resumo, extrato diário e lançamentos de entradas e saídas. |
| Notas e configurações | Anotações da loja e parâmetros do negócio. |
| Notificações | API de avisos de boletos, pagamentos, estoque e aniversários, com leitura e histórico. A verificação roda sozinha ao iniciar a API e a cada 15 minutos. O sino do cabeçalho mostra as não lidas e a Central de Notificações (`/painel/notificacoes`) lista todo o histórico, com filtros e páginas. Em Configurações, cada conta escolhe quais avisos recebe e com quantos dias de antecedência. Um resumo diário opcional sai por e-mail, pelo Brevo. |
| Auditoria | Registro de quem alterou o quê. |

## Tecnologias

| Camada | Stack |
| --- | --- |
| Backend | ASP.NET Core (.NET 10), Entity Framework Core 9, Npgsql, autenticação JWT |
| Frontend | Angular 19 (standalone), Tailwind CSS, SCSS |
| Banco | PostgreSQL 17 (Supabase) |
| Hospedagem | API no Render (Docker), frontend na Vercel |

## Estrutura do repositório

```text
SistemaPerfumaria/
├── SistemaPerfumaria.sln
├── CONFIGURACAO_LOCAL.md          # Guia detalhado de ambiente local e produção
└── src/SistemaPerfumaria.API/
    ├── Controllers/               # Endpoints REST (/api/...)
    ├── Servicos/                  # Regras de negócio
    ├── Repositorio/               # Acesso a dados (EF Core)
    ├── Entidades/  DTOs/  Mapeamentos/  Enumeracoes/  Regras/
    ├── Dados/AppDbContext.cs
    ├── Migrations/                # Migrations do PostgreSQL
    ├── Dockerfile                 # Imagem usada pelo Render
    └── wwwroot/                   # Aplicação Angular (projeto separado)
        ├── src/app/core/          # Autenticação, interceptor HTTP, serviços e modelos
        ├── src/app/layout/        # Estrutura do painel e alternância de tema
        ├── src/app/pages/         # Telas (landing, login, dashboard, vendas, ...)
        └── vercel.json            # Build e fallback de SPA na Vercel
```

O Angular fica em `wwwroot/` por organização do repositório, mas não é servido pela API: os dois são publicados separadamente.

## Executar localmente

Requisitos: .NET SDK 10, Node.js 20.11+ ou 22, PostgreSQL 15+ e a ferramenta `dotnet-ef` 9.0.x.

**1. Configure os segredos da API** (ficam fora do Git, em User Secrets):

```powershell
$api = ".\src\SistemaPerfumaria.API\SistemaPerfumaria.API.csproj"
dotnet user-secrets set "ConnectionStrings:ConexaoPadrao" "Host=localhost;Port=5432;Database=sistema_perfumaria;Username=<usuario>;Password=<senha>" --project $api
dotnet user-secrets set "Jwt:Key" "<chave aleatória com pelo menos 32 bytes>" --project $api
dotnet user-secrets set "UsuariosIniciais:0:Nome" "<nome>" --project $api
dotnet user-secrets set "UsuariosIniciais:0:Email" "<email>" --project $api
dotnet user-secrets set "UsuariosIniciais:0:Senha" "<senha com 10+ caracteres>" --project $api
```

**2. Crie o banco e aplique as migrations** (a API não aplica migrations sozinha):

```powershell
dotnet ef database update --project $api --startup-project $api
```

**3. Inicie a API** (HTTPS em `https://localhost:62673`, Swagger em `/swagger`):

```powershell
dotnet run --project $api --launch-profile SistemaPerfumaria.API
```

**4. Inicie o frontend** em outro terminal (abre em `http://localhost:4200`):

```powershell
cd .\src\SistemaPerfumaria.API\wwwroot
npm ci
npm start
```

Na primeira execução, a API cria o usuário definido em `UsuariosIniciais`. O passo a passo completo está em [CONFIGURACAO_LOCAL.md](CONFIGURACAO_LOCAL.md).

## Configuração

A API lê as configurações do `appsettings.json`, de User Secrets (local) e de variáveis de ambiente (produção, com `__` no lugar de `:`).

| Chave | Obrigatória | Descrição |
| --- | --- | --- |
| `ConnectionStrings:ConexaoPadrao` | Sim | Connection string do PostgreSQL. |
| `Jwt:Key` | Sim | Chave de assinatura dos tokens (mínimo 32 bytes). |
| `Cors:OrigensPermitidas:0` | Sim | Origem do frontend autorizada a chamar a API. |
| `UsuariosIniciais:0:Nome` / `Email` / `Senha` | Não | Usuário criado na inicialização, se ainda não existir. |
| `Autenticacao:PermitirCadastroPublico` | Não | Libera `POST /api/Auth/cadastrar`. Padrão: `false`. |
| `Notificacoes:Habilitado` | Não | Liga a verificação automática de notificações. Padrão: `true`. |
| `Notificacoes:IntervaloMinutos` | Não | Minutos entre as verificações, de 1 a 1440. Padrão: `15`. |
| `Notificacoes:EmailHabilitado` | Não | Liga o resumo diário por e-mail. Padrão: `true`, e `false` em desenvolvimento. |
| `Notificacoes:HorarioEnvio` | Não | Hora a partir da qual o resumo sai, no fuso abaixo. Padrão: `08:05`. |
| `Notificacoes:FusoHorario` | Não | Fuso do horário de envio e do dia das notificações. Padrão: `America/Sao_Paulo`. |
| `Notificacoes:SegredoAgendador` | Para o agendador externo | Segredo exclusivo, com 32 caracteres ou mais. Vazio, o endpoint fica fechado. |
| `Frontend:BaseUrl` | Para o cadastro e o resumo | Endereço público do site, com `https://`, usado nos links dos e-mails. Sem ele, o link de confirmação não é enviado. |
| `Email:ChaveApiBrevo` / `Email:Remetente` | Para o cadastro e o resumo | Chave da API e remetente verificado no Brevo. Os mesmos da recuperação de senha. |

No frontend, a URL da API fica em `src/environments/environment.ts` (desenvolvimento) e `environment.production.ts` (build de produção).

## Segurança

- **Rotas da API:** todas exigem token JWT, exceto agendador externo, login, cadastro, confirmação de e-mail, recuperação de senha, `/health` e `/health/banco`. Uma rota nova nasce protegida mesmo sem `[Authorize]`, por causa da política de autorização padrão.
- **Dados por usuário:** cada conta só vê, altera e referencia os próprios registros, inclusive fotos e auditoria. O dono vem do token, a API filtra todas as consultas, e o banco recusa referências cruzadas com chaves estrangeiras compostas. Registro de outra conta responde 404.
- **Agendador externo:** `POST /api/agendador/resumo-diario` não usa login. Exige o segredo no cabeçalho `X-Agendador-Segredo` e devolve só totais.
- **Login e cadastro:** limitados a 10 tentativas por minuto por IP.
- **Confirmação de e-mail:** uma conta nova só entra depois de abrir o link recebido, que vale 30 minutos e uma vez só. O banco guarda apenas o hash do token. Cada conta recebe no máximo um link por minuto e cinco por hora. Contas antigas e as de `UsuariosIniciais` entram sem confirmar.
- **Cadastro público:** desligado por padrão: só o administrador cria contas. Ligue só quando quiser permitir novas contas.
- **Frontend:** o painel (`/painel/**`) exige sessão válida. Token expirado encerra a sessão e leva ao login.
- **Banco:** a API usa um usuário próprio, e todas as tabelas têm Row Level Security ligado. Assim, a API REST pública do Supabase não expõe dados.
- **Segredos:** nenhum segredo fica versionado. Em produção eles ficam nas variáveis de ambiente do Render.

## Deploy

| Parte | Serviço | Como atualiza |
| --- | --- | --- |
| Banco | Supabase (`us-east-1`) | Migrations aplicadas manualmente com `dotnet ef database update --connection "..."`, antes de publicar a API. |
| API | Render, Docker, raiz `src/SistemaPerfumaria.API` | Deploy automático a cada push no branch `final`. |
| Frontend | Vercel, raiz `src/SistemaPerfumaria.API/wwwroot` | Produção a partir do branch `master`; outros branches geram previews. |

Passo a passo de publicação, monitoramento e rollback: [DEPLOY_NOTIFICACOES.md](DEPLOY_NOTIFICACOES.md).

## Verificações

Os testes automatizados precisam de um PostgreSQL local; veja [CONFIGURACAO_LOCAL.md](CONFIGURACAO_LOCAL.md#6-testes-e-verificações). Homologação, dados fictícios e verificação no navegador estão em [docs/AMBIENTE_TESTES_ETAPA_9.md](docs/AMBIENTE_TESTES_ETAPA_9.md). Para validar uma alteração:

```powershell
dotnet build .\src\SistemaPerfumaria.API\SistemaPerfumaria.API.csproj
cd .\src\SistemaPerfumaria.API\wwwroot
npm run build
```
