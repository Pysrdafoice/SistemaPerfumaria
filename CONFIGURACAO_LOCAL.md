# Execução local — Minha Perfumaria

Este guia cobre o ambiente de desenvolvimento local. Não coloque credenciais, senhas reais ou chaves JWT no repositório, em `appsettings.json` versionado ou em capturas de tela.

## Requisitos

- .NET SDK 10.0, exigido pelo `TargetFramework` `net10.0` da API.
- Node.js 20.11+ ou 22.x, compatível com Angular 19.2.
- PostgreSQL 15+ acessível pela máquina de desenvolvimento (local ou um projeto Supabase).
- npm. A versão local do Angular CLI é instalada com `npm ci`; não é necessário instalar o CLI globalmente.
- Para aplicar migrations: ferramenta `dotnet-ef` 9.0.x, compatível com a versão EF Core usada pelo projeto.

## 1. Preparar o PostgreSQL

O banco deve estar em execução e o usuário precisa ter permissão para criar/alterar tabelas. A aplicação **não cria o banco de dados automaticamente**. Crie previamente um banco vazio, por exemplo, com o `psql`:

```sql
CREATE DATABASE sistema_perfumaria;
```

Ajuste o nome, host e porta à instalação local (a porta padrão do PostgreSQL é `5432`).

## 2. Configurar segredos com User Secrets

No PowerShell, na raiz do repositório, configure os segredos vinculados ao projeto da API. Substitua todos os valores entre `<...>` localmente; não salve valores reais neste arquivo nem os envie ao Git.

```powershell
dotnet user-secrets set "ConnectionStrings:ConexaoPadrao" "Host=localhost;Port=5432;Database=sistema_perfumaria;Username=<USUARIO_POSTGRES>;Password=<SENHA_POSTGRES>" --project .\src\SistemaPerfumaria.API\SistemaPerfumaria.API.csproj
dotnet user-secrets set "Jwt:Key" "<CHAVE_ALEATORIA_COM_PELO_MENOS_32_BYTES>" --project .\src\SistemaPerfumaria.API\SistemaPerfumaria.API.csproj
dotnet user-secrets set "UsuariosIniciais:0:Nome" "<NOME_DO_USUARIO>" --project .\src\SistemaPerfumaria.API\SistemaPerfumaria.API.csproj
dotnet user-secrets set "UsuariosIniciais:0:Email" "<EMAIL_DO_USUARIO>" --project .\src\SistemaPerfumaria.API\SistemaPerfumaria.API.csproj
dotnet user-secrets set "UsuariosIniciais:0:Senha" "<SENHA_FORTE_COM_10_A_200_CARACTERES>" --project .\src\SistemaPerfumaria.API\SistemaPerfumaria.API.csproj
```

Gere a chave JWT localmente com um gerador criptograficamente seguro. Exemplo no PowerShell (gera 48 bytes aleatórios codificados em Base64; copie o resultado diretamente para o comando `user-secrets` sem publicá-lo):

```powershell
[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
```

O semeador valida nome (até 100 caracteres), e-mail válido (até 150 caracteres) e senha (10 a 200 caracteres). A senha é transformada pelo serviço de hash antes de ser persistida. Usuários com e-mail já cadastrado não são recriados nem têm a senha sobrescrita. Não use `dotnet user-secrets list` em saídas compartilhadas: ele pode exibir valores sensíveis.

## 3. Restaurar dependências e aplicar migrations

Execute a partir da raiz do repositório. O projeto usa EF Core 9.0.x; instale a ferramenta correspondente se ainda não estiver disponível:

```powershell
dotnet tool install --global dotnet-ef --version 9.0.1
```

Restaure o projeto e aplique as migrations existentes ao banco selecionado na connection string:

```powershell
dotnet restore .\src\SistemaPerfumaria.API\SistemaPerfumaria.API.csproj
dotnet ef database update --project .\src\SistemaPerfumaria.API\SistemaPerfumaria.API.csproj --startup-project .\src\SistemaPerfumaria.API\SistemaPerfumaria.API.csproj
```

As migrations criam/atualizam as tabelas; não criam o banco PostgreSQL. A API não aplica migrations automaticamente. O semeador exige que o banco esteja acessível e sem migrations pendentes, por isso aplique-as antes da primeira inicialização da API.

## 4. Iniciar a API (desenvolvimento)

Em um terminal, na raiz do repositório:

```powershell
dotnet run --project .\src\SistemaPerfumaria.API\SistemaPerfumaria.API.csproj --launch-profile SistemaPerfumaria.API
```

O perfil usa `Development` e define:

- API HTTPS: `https://localhost:62673`
- API HTTP: `http://localhost:62674` (a API redireciona para HTTPS)
- Swagger: `https://localhost:62673/swagger`

A chamada inicial do semeador cria o usuário administrativo configurado em User Secrets, se ele ainda não existir. O cadastro público fica desligado (`Autenticacao:PermitirCadastroPublico`); todos os usuários enxergam os mesmos dados da loja.

## 5. Iniciar o Angular (desenvolvimento)

Mantenha a API em execução e abra outro terminal:

```powershell
Set-Location .\src\SistemaPerfumaria.API\wwwroot
npm ci
npm start
```

O Angular estará em `http://localhost:4200`. O `environment.ts` aponta a API para `https://localhost:62673/api`. Aceite/instale o certificado HTTPS local de desenvolvimento caso o navegador indique que não é confiável.

A política CORS `Frontend` permite explicitamente `http://localhost:4200`, além dos métodos e cabeçalhos necessários, incluindo `Authorization`. Não use `*` para origens. Configure a origem real do site separadamente antes de publicar.

## Envio de e-mail (esqueci minha senha)

A recuperação de senha envia um código de 6 números por e-mail (vale 15 minutos, uso único). Configure o servidor SMTP em User Secrets (desenvolvimento) ou em variáveis de ambiente (produção):

```bash
dotnet user-secrets set "Email:Host" "smtp.seuprovedor.com" --project src/SistemaPerfumaria.API
dotnet user-secrets set "Email:Porta" "587" --project src/SistemaPerfumaria.API
dotnet user-secrets set "Email:Usuario" "usuario-smtp" --project src/SistemaPerfumaria.API
dotnet user-secrets set "Email:Senha" "senha-smtp" --project src/SistemaPerfumaria.API
dotnet user-secrets set "Email:Remetente" "nao-responda@seudominio.com.br" --project src/SistemaPerfumaria.API
```

Em produção use `Email__Host`, `Email__Porta`, `Email__Usuario`, `Email__Senha` e `Email__Remetente`. Sem essas configurações a API não envia o e-mail: em desenvolvimento o texto (com o código) aparece no log do console, e em produção só um aviso é registrado.

## 6. Testes e verificações

A solução `SistemaPerfumaria.sln` deste checkout contém somente `SistemaPerfumaria.API`; não há projeto de testes de regras de negócio versionado no repositório atual. Portanto, não existe atualmente um comando de testes de regras que possa ser executado aqui. Quando um projeto de testes for incluído na solução, execute-o pela raiz com:

```powershell
dotnet test .\SistemaPerfumaria.sln
```

Verificações disponíveis no projeto atual:

```powershell
dotnet build .\src\SistemaPerfumaria.API\SistemaPerfumaria.API.csproj
Set-Location .\src\SistemaPerfumaria.API\wwwroot
npm run build
```

## Produção (não usar os comandos de desenvolvimento)

- Não use User Secrets em produção. Forneça connection string, chave JWT e credenciais do usuário inicial por um cofre de segredos ou variáveis de ambiente protegidas. O formato de configuração do ASP.NET Core usa `__`, por exemplo `ConnectionStrings__ConexaoPadrao`, `Jwt__Key` e `UsuariosIniciais__0__Senha`.
- Configure `Cors__OrigensPermitidas__0` com a origem HTTPS real do frontend. Não configure curingas.
- Prepare o banco PostgreSQL e aplique as migrations como etapa controlada de implantação, antes de iniciar as instâncias da API. Não dependa do processo da API para criar o banco ou atualizar o schema.
- Publique a API em modo Release com `dotnet publish .\src\SistemaPerfumaria.API\SistemaPerfumaria.API.csproj -c Release`.
- Gere o frontend com `npm run build` no diretório `wwwroot`. O build de produção usa `environment.production.ts`, que contém a URL pública da API.

## Implantação atual

| Parte | Serviço | Observações |
| --- | --- | --- |
| Banco | Supabase (PostgreSQL 17, `us-east-1`) | A API conecta com o role `perfumaria_api` pelo pooler em modo session (porta `5432`). RLS está ligado em todas as tabelas, então a API REST do Supabase não expõe dados. |
| API | Render (Docker, `src/SistemaPerfumaria.API/Dockerfile`) | Variáveis: `ConnectionStrings__ConexaoPadrao`, `Jwt__Key`, `Cors__OrigensPermitidas__0`, `UsuariosIniciais__0__*`. Health check em `/health`. |
| Frontend | Vercel (raiz `src/SistemaPerfumaria.API/wwwroot`) | Configurado por `vercel.json`. |

Para aplicar uma nova migration no Supabase, rode `dotnet ef database update` com `--connection` apontando para a connection string de produção, antes de publicar a API.
