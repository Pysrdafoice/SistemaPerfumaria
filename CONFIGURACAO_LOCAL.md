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

A chamada inicial do semeador cria o usuário administrativo configurado em User Secrets, se ele ainda não existir. O cadastro público vem ligado no desenvolvimento e desligado em produção (`Autenticacao:PermitirCadastroPublico`); cada conta enxerga só os próprios dados e começa vazia, sem marcas nem categorias.

## 5. Iniciar o Angular (desenvolvimento)

Mantenha a API em execução e abra outro terminal:

```powershell
Set-Location .\src\SistemaPerfumaria.API\wwwroot
npm ci
npm start
```

O Angular estará em `http://localhost:4200`. O `environment.ts` aponta a API para `https://localhost:62673/api`. Aceite/instale o certificado HTTPS local de desenvolvimento caso o navegador indique que não é confiável.

**Banco remoto no desenvolvimento:** a API só inicia com ele se `Ambiente:BancoRemotoAutorizado` repetir o usuário e o host da conexão (`<usuario>@<host>`). É uma proteção contra usar o banco de produção sem querer.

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

Em produção use `Email__Host`, `Email__Porta`, `Email__Usuario`, `Email__Senha` e `Email__Remetente`.

**No desenvolvimento nenhum e-mail sai de verdade** (`Email:Modo` = `Simulado`), mesmo com a chave configurada. Para ler as mensagens simuladas, com os links e códigos, ou enviar de verdade só para endereços autorizados, veja [docs/AMBIENTE_TESTES_ETAPA_9.md](docs/AMBIENTE_TESTES_ETAPA_9.md), seção 8.

O plano gratuito do Render bloqueia as portas de SMTP. Nesse caso, use a API do Brevo, que envia por HTTPS: defina `Email__ChaveApiBrevo` (chave da API, não a senha SMTP) e `Email__Remetente` (endereço verificado no Brevo). Com a chave preenchida, os campos de SMTP são ignorados.

## Confirmação de e-mail no cadastro

Quem se cadastra recebe um link que vale 30 minutos e só entra depois de confirmar. No desenvolvimento, o cadastro público vem ligado e o link fica na caixa simulada (`api/homologacao/emails`, com o segredo `Homologacao:Segredo`).

- **O link nunca aparece no log.** Em um banco local, também dá para liberar a conta com `UPDATE "Usuarios" SET "EmailVerificado" = TRUE WHERE "Email" = '<e-mail>';`.
- **Entram sem confirmar:** as contas que já existiam antes desta versão e as criadas por `UsuariosIniciais`. Nelas, `EmailVerificadoEm` fica nulo.
- **Conta não confirmada** não recebe notificações nem o resumo diário.

## Notificações automáticas

Ao iniciar, e depois a cada 15 minutos, a API verifica boletos, parcelas, estoque e aniversários de todas as contas ativas. Para desligar ou mudar o intervalo (de 1 a 1440 minutos; fora disso a API não inicia):

```powershell
dotnet user-secrets set "Notificacoes:Habilitado" "false" --project src/SistemaPerfumaria.API
dotnet user-secrets set "Notificacoes:IntervaloMinutos" "1" --project src/SistemaPerfumaria.API
```

Em produção use `Notificacoes__Habilitado` e `Notificacoes__IntervaloMinutos`.

- **Só roda com a API ativa.** Se o plano do Render suspender o serviço por inatividade, não há verificação durante a suspensão. Ao voltar, a primeira verificação encontra os boletos, pagamentos e estoques pendentes. A exceção é o aniversário: se a API ficar suspensa o dia inteiro, o aviso daquele dia não é criado.
- **Preferências de cada conta:** ficam em `configuracoes_notificacao` e são lidas a cada verificação, sem reiniciar a API. Quem nunca configurou segue o padrão: tudo ligado, com 3 dias de antecedência.
- **Várias instâncias:** podem rodar ao mesmo tempo. O índice único da tabela `notificacoes` impede avisos repetidos.
- **Logs:** no Render, abra o serviço, clique em **Logs** e busque por `Ciclo de notificações`. Cada ciclo registra início, duração, contas verificadas, falhas e avisos criados, atualizados, resolvidos e ignorados (desligados ou fora do prazo escolhido nas preferências, ou aniversário já avisado). As contas só aparecem uma a uma quando algo mudou. Em erro, o ciclo mostra só o tipo da exceção; o Entity Framework pode registrar junto o detalhe técnico, com o SQL mas sem os valores.

## Resumo diário por e-mail

Um e-mail por dia e por conta, com os avisos que ela deixou ligados. Em produção usa a mesma chave e o mesmo remetente do Brevo da recuperação de senha (`Email:ChaveApiBrevo` e `Email:Remetente`; SMTP não serve). No desenvolvimento é simulado.

- **Quando sai:** às 08:05 no horário de Brasília (`HorarioEnvio` e `FusoHorario`), seja qual for o fuso do servidor. Com a API ativa, a verificação é adiantada para cair nesse horário. Se a API estava suspensa, sai quando ela voltar, no mesmo dia. Resumo de dia que já passou não é enviado. Depende de `Notificacoes:Habilitado` ou do agendador externo (ver `DEPLOY_NOTIFICACOES.md`).
- **Sem avisos não há e-mail.** Se um aviso surgir mais tarde, o resumo do dia sai na verificação seguinte.
- **Histórico:** cada conta vê os 7 últimos em Configurações > Notificações, no horário de Brasília. Tabela `envios_email`, em UTC, com um registro por conta e dia. `Status`: 1 enviando, 2 aceito pelo Brevo, 3 falha temporária, 4 falhou, 5 incerto, 6 simulado, 7 ignorado, 8 entregue.
- **Falhas:** limite, créditos, chave ou IP recusado e falta de conexão são tentados até 4 vezes, com esperas de pelo menos 10, 20 e 40 minutos. Recusa do endereço não é repetida. Sem resposta do Brevo, o resultado fica como incerto e não é repetido, para a pessoa não receber duas vezes. Para enviar de novo, confira o painel do Brevo e apague o registro do dia.

## 6. Testes e verificações

Para homologação, dados fictícios, simulação das 08:05 e a verificação no navegador, veja [docs/AMBIENTE_TESTES_ETAPA_9.md](docs/AMBIENTE_TESTES_ETAPA_9.md).

O projeto `src/SistemaPerfumaria.Tests` sobe a API sobre um PostgreSQL real e prova que um usuário não acessa nem referencia dados de outro. Informe um servidor **local** cujo usuário possa criar bancos:

```powershell
$env:PERFUMARIA_TESTES_PG = "Host=localhost;Port=5432;Username=<USUARIO_POSTGRES>;Password=<SENHA_POSTGRES>"
```

Cada execução cria um banco novo por classe de teste, todos chamados `perfumaria_teste_<código>`, e não usa nem apaga nenhum outro. Os testes recusam servidores que não sejam locais. Os bancos ficam no servidor depois da execução; apague-os quando quiser. Execute pela raiz com:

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
| API | Render (Docker, `src/SistemaPerfumaria.API/Dockerfile`) | Variáveis e passo a passo em [DEPLOY_NOTIFICACOES.md](DEPLOY_NOTIFICACOES.md). Health check em `/health`. |
| Frontend | Vercel (raiz `src/SistemaPerfumaria.API/wwwroot`) | Configurado por `vercel.json`. |

### Recriar o banco do zero

O `SistemaPerfumaria.sql`, na raiz, cria a estrutura completa em um banco **vazio**, com o histórico de migrations do EF. Ele não apaga nada. Equivale a rodar `dotnet ef database update` em um banco vazio.

- **Use a credencial do `perfumaria_api`** nos dois casos. O RLS fica ligado sem políticas, e só o dono das tabelas passa por ele. Pelo SQL Editor do Supabase as tabelas pertenceriam ao `postgres`, e a API não conseguiria ler nem gravar.
- **Troque a `Jwt__Key`.** Os ids recomeçam em 1, e um token antigo ainda válido abriria a conta de outra pessoa.
- **Aplique o banco antes de publicar a API.** O Render publica a cada push no branch `final`.

### Recriar as contas de usuário

As senhas antigas não são recuperáveis: cada conta nasce de novo, com senha nova.

1. Com a estrutura já criada, defina no Render uma sequência por pessoa: `UsuariosIniciais__0__Nome`, `UsuariosIniciais__0__Email` e `UsuariosIniciais__0__Senha`; para a segunda pessoa, `UsuariosIniciais__1__...`, e assim por diante. Nome e e-mail não podem se repetir. A senha precisa ter de 10 a 200 caracteres.
2. Reinicie a API. Ela cria as contas que ainda não existem e não altera as que já existem. Se houver migration pendente, ela não inicia.
3. Cada pessoa entra, aceita a Política de Privacidade e pode trocar a senha em "Esqueci minha senha" (exige o e-mail configurado).
4. Depois de conferir os acessos, remova do Render as variáveis `UsuariosIniciais__*`, para as senhas não ficarem guardadas.

Localmente é igual, com `dotnet user-secrets set "UsuariosIniciais:0:Nome" ...`.

### Nova migration

Para aplicar uma nova migration no Supabase, rode `dotnet ef database update` com `--connection` apontando para a connection string de produção, antes de publicar a API.
