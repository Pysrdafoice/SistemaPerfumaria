# Ambiente de testes e homologação — Etapa 9

Como testar o cadastro com confirmação de e-mail, as notificações e o resumo diário sem tocar em produção nem enviar e-mails a clientes.

Os comandos são para o PowerShell, a partir da raiz do repositório.

## 1. Pré-requisitos

- .NET SDK 10 e `dotnet-ef` 9 (`dotnet tool install --global dotnet-ef --version 9.*`).
- Node.js 22 ou mais novo para a verificação no navegador, e Chrome ou Edge.
- PostgreSQL 15 ou mais novo, local ou pelo Docker.

## 2. Estrutura dos ambientes

| Ambiente | Para quê | Banco | E-mail |
| --- | --- | --- | --- |
| `Development` | Programar | Local | Simulado |
| `Testing` | Testes automáticos | Só local | Só simulado |
| `Staging` | Homologação, local ou na nuvem | Local, ou remoto autorizado | Simulado, ou real só para a lista autorizada |
| `Production` | Loja de verdade | Supabase de produção | Real |

Cada um tem o seu `appsettings.<Ambiente>.json`, e variáveis de ambiente valem mais que os arquivos. Nenhum arquivo versionado tem segredo. O modelo das variáveis está em [.env.example](../.env.example).

A API **não inicia** quando:

- o nome do ambiente é desconhecido (sem `ASPNETCORE_ENVIRONMENT`, vale `Production`);
- `Email:Modo` é `Real` fora de produção, ou não é `Real` em produção;
- o modo `Homologacao` está sem lista autorizada, chave ou remetente;
- fora de produção, o banco é remoto e não foi autorizado;
- um segredo tem menos de 32 caracteres.

## 3. Banco de dados

**Com Docker:**

```powershell
Copy-Item .env.example .env      # depois troque a senha no .env
docker compose -f docker-compose.testes.yml up -d
```

Ele atende em `localhost:55432`, separado de um PostgreSQL instalado na porta 5432.

**Sem Docker:** use o PostgreSQL local e troque porta, usuário e senha nos comandos.

## 4. Homologação no computador

Abra um terminal e defina as variáveis. Elas valem só nele e não alteram os seus User Secrets.

```powershell
function Novo-Segredo { $b = New-Object byte[] 32; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b); -join ($b | ForEach-Object { $_.ToString('x2') }) }

$env:ASPNETCORE_ENVIRONMENT = "Staging"
$env:ASPNETCORE_URLS = "https://localhost:62673"
$env:ConnectionStrings__ConexaoPadrao = "Host=localhost;Port=55432;Database=perfumaria_homologacao;Username=postgres;Password=<SENHA>"
$env:Jwt__Key = Novo-Segredo
$env:Frontend__BaseUrl = "http://localhost:4200"
$env:Cors__OrigensPermitidas__0 = "http://localhost:4200"
$env:Homologacao__Segredo = Novo-Segredo
$env:Notificacoes__SegredoAgendador = Novo-Segredo
$env:DadosDeTeste__Senha = "senha-ficticia-123"
```

**Criar o banco, aplicar as migrations e popular**, em um comando:

```powershell
dotnet run --no-launch-profile --project src/SistemaPerfumaria.API -- --dados-de-teste recriar
```

**Iniciar a API:**

```powershell
dotnet run --no-launch-profile --project src/SistemaPerfumaria.API
```

**Iniciar o site**, em outro terminal:

```powershell
Set-Location src/SistemaPerfumaria.API/wwwroot
npm ci
npm start
```

Abra `http://localhost:4200`. O `--no-launch-profile` é necessário: sem ele, o perfil troca o ambiente para `Development`.

### Só as migrations

Para atualizar um banco sem apagar os dados:

```powershell
dotnet ef database update --project src/SistemaPerfumaria.API --connection $env:ConnectionStrings__ConexaoPadrao
```

**Confira a connection string antes.** O `dotnet ef` não passa pelas proteções da seção 2.

## 5. Dados fictícios

| Comando | O que faz |
| --- | --- |
| `--dados-de-teste popular` | Recria as contas fictícias com datas relativas a hoje. Rode de novo para atualizar as datas |
| `--dados-de-teste limpar` | Apaga só as contas `@homologacao.test` e tudo o que é delas |
| `--dados-de-teste recriar` | **Apaga o banco inteiro**, aplica as migrations e popula |

Nenhum deles funciona em produção. O `recriar` só aceita banco local com nome iniciado por `perfumaria_teste` ou `perfumaria_homologacao`.

Todas as contas usam a senha de `DadosDeTeste__Senha`:

| Conta | Situação | Recebe resumo? |
| --- | --- | --- |
| `verificada@homologacao.test` | Todos os cenários, preferências padrão | Sim |
| `notificacoes-ligadas@homologacao.test` | Todos os cenários, tudo ligado | Sim |
| `notificacoes-desligadas@homologacao.test` | Todos os cenários, tudo desligado | Não |
| `nao-verificada@homologacao.test` | Todos os cenários, sem confirmar o e-mail | Não, e não entra |
| `sem-pendencias@homologacao.test` | Estoque normal, cliente em dia e boleto pago | Não |

"Todos os cenários" são: estoque normal, baixo e zerado; cliente em dia, próximo do vencimento, vencido e aniversariante; boleto pago, a vencer e vencido. Os nomes terminam em `Conta-1` a `Conta-5`, para mostrar na hora se um dado aparecer na conta errada.

## 6. Testes automáticos

**API** (cada classe cria o próprio banco `perfumaria_teste_<código>`):

```powershell
$env:PERFUMARIA_TESTES_PG = "Host=localhost;Port=55432;Username=postgres;Password=<SENHA>"
dotnet test SistemaPerfumaria.sln
```

Use um terminal **sem** as variáveis da seção 4.

**Navegador**, de ponta a ponta, com API e banco próprios:

```powershell
dotnet build src/SistemaPerfumaria.API
Set-Location src/SistemaPerfumaria.API/wwwroot
npm run e2e
```

Cobre cadastro, confirmação pendente, token inválido, expirado e repetido, reenvio, login bloqueado e liberado, Central, preferências, painel, temas e celular. No fim, mostra a pasta com as capturas de tela e o log da API.

**Apagar os bancos dos testes** (mostra cada um que apaga):

```powershell
"SELECT format('DROP DATABASE %I', datname) FROM pg_database WHERE datname ~ '^perfumaria_teste_([0-9a-f]{32}|e2e)$' \gexec" | psql -h localhost -p 55432 -U postgres -e
```

## 7. Simular o horário das 08:05

A execução manual processa o resumo como se fosse o horário informado, em Brasília. Ela segue as regras do envio automático: horário, preferências, e-mail confirmado e um resumo por conta e dia.

```powershell
$api = "https://localhost:62673"
$h = @{ "X-Homologacao-Segredo" = $env:Homologacao__Segredo }
function Resumo($horario) { Invoke-RestMethod "$api/api/homologacao/resumo-diario" -Method Post -Headers $h -ContentType "application/json" -Body (@{ horarioBrasilia = $horario } | ConvertTo-Json) }

$dia = (Get-Date).AddDays(1).ToString("yyyy-MM-dd")
Resumo "${dia}T08:04"   # nada
Resumo "${dia}T08:05"   # simulados: 2
Resumo "${dia}T08:06"   # nada: não repete
Resumo $null            # hoje, sem esperar as 08:05
```

- Use o terminal da seção 4 ou defina o mesmo segredo nele.
- O horário simulado vale só para aquela execução. O relógio da API não muda.
- **Cada dia só pode ser usado uma vez.** Para repetir, use outro dia ou rode `popular`, que também limpa o histórico das contas fictícias.
- Um dia futuro já simulado conta como enviado quando ele chegar. Isso só importa em homologação.
- Em produção a rota não existe, e a API usa sempre o relógio do sistema.

Nos testes automáticos, o relógio é trocado pelo `TimeProvider`, sem esperar.

### Agendador externo

O horário oficial é 08:05 de Brasília. Use **um** dos dois: `5 8 * * *` com fuso `America/Sao_Paulo`, ou `5 11 * * *` em UTC. Detalhes em [DEPLOY_NOTIFICACOES.md](../DEPLOY_NOTIFICACOES.md), seção 3.

## 8. Testar os e-mails

### Modo simulado (padrão)

Nada sai. As 100 últimas mensagens ficam na memória da API, com os links e códigos:

```powershell
(Invoke-RestMethod "$api/api/homologacao/emails?para=nova@exemplo.test" -Headers $h)[0].texto
```

Para simular falhas, defina `$env:Email__ResultadoSimulado` e reinicie a API:

| Valor | Efeito |
| --- | --- |
| `Simulado` | Sucesso (padrão) |
| `FalhaTemporaria` | Nova tentativa em 10, 20 e 40 minutos |
| `Falhou` | Falha definitiva |
| `Incerto` | Sem resposta do Brevo. Não repete, para não enviar duas vezes |

### Envio real controlado

1. No Brevo, verifique um remetente e crie uma chave de API **só para homologação**.
2. Liste os endereços que podem receber. Só eles recebem. Os outros ficam como "Ignorado".

   ```powershell
   $env:Email__Modo = "Homologacao"
   $env:Email__ChaveApiBrevo = "<chave de homologação>"
   $env:Email__Remetente = "<remetente verificado>"
   $env:Email__DestinatariosAutorizados__0 = "<seu e-mail de teste>"
   ```

3. Reinicie a API. Cadastre no site uma conta com o endereço autorizado e confirme pelo link recebido.
4. Nessa conta, cadastre um produto sem estoque e rode `Resumo $null`. O resultado esperado é `enviados: 1`.
5. Ao terminar, volte ao simulado: `$env:Email__Modo = "Simulado"`.

As contas `@homologacao.test` nunca recebem de verdade: esse domínio não existe.

### Confirmar a entrega (opcional)

"Aceito pelo Brevo" não quer dizer entregue. Para o estado "Entregue" aparecer, o Brevo precisa avisar a API, que deve estar na internet:

1. Defina `Email__SegredoWebhook` com um segredo novo.
2. Crie o webhook no Brevo pela API deles:

   ```powershell
   $corpo = @{
     type = "transactional"; url = "https://<sua-api>.onrender.com/api/webhooks/brevo"
     events = @("delivered", "hardBounce", "blocked", "invalid")
     headers = @(@{ key = "X-Webhook-Segredo"; value = "<o mesmo segredo>" })
   } | ConvertTo-Json -Depth 4
   Invoke-RestMethod "https://api.brevo.com/v3/webhooks" -Method Post -Headers @{ "api-key" = "<chave>" } -ContentType "application/json" -Body $corpo
   ```

Sem o webhook, os resumos param em "Aceito pelo Brevo", e todo o resto funciona igual.

## 9. Monitoramento e logs

**Execuções** (30 últimas, com totais e motivos de falha, sem dados das contas). Existe também em produção:

```powershell
Invoke-RestMethod "$api/api/agendador/execucoes" -Headers @{ "X-Agendador-Segredo" = $env:Notificacoes__SegredoAgendador } | Format-Table id, origem, dataReferencia, inicioBrasilia, duracaoMs, usuarios, enviados, simulados, falhas, ignorados, motivos
```

- `origem`: 1 automática, 2 agendador, 3 manual.
- `enviados` são os aceitos pelo Brevo. `ignorados` são contas sem nada a enviar: sem avisos, opção desligada, já atendidas no dia ou fora da lista.
- As verificações automáticas só são registradas quando tentam enviar.
- Ficam na tabela `execucoes_resumo`, em UTC. `inicioBrasilia` e `fimBrasilia` já vêm convertidos.

**Por conta:** Configurações > Notificações mostra os 7 últimos resumos, no horário de Brasília. Na tabela `envios_email`, `Status` é:

| Status | Na tela |
| --- | --- |
| 1 | Pendente |
| 2 | Aceito pelo Brevo |
| 3 | Nova tentativa prevista |
| 4 | Não enviado |
| 5 | Sem confirmação do provedor |
| 6 | Simulado |
| 7 | Ignorado |
| 8 | Entregue |

**Logs:** aparecem no terminal da API ou na aba **Logs** do Render. Procure por `E-mail simulado`, `bloqueado: destinatário fora da lista` e `Resumos diários`. Destinatário, link, código e senha nunca são registrados.

## 10. Homologação na nuvem

Use serviços **separados** dos de produção. Nada aqui é criado automaticamente. Confira o preço antes de criar cada serviço.

Branch: `feature/etapa-9-homologacao`.

### Supabase

1. Crie um **projeto novo**, com senha própria. Não use o de produção.
2. Anote a connection string do pooler em modo session (porta 5432), com `SSL Mode=Require;Maximum Pool Size=7`.
3. No computador, com as variáveis da seção 4, aponte para esse projeto:

   ```powershell
   $env:ConnectionStrings__ConexaoPadrao = "<conexão do projeto de homologação>"
   $env:Ambiente__BancoRemotoAutorizado = "<Username>@<Host>"   # iguais aos da conexão
   dotnet ef database update --project src/SistemaPerfumaria.API --connection $env:ConnectionStrings__ConexaoPadrao
   dotnet run --no-launch-profile --project src/SistemaPerfumaria.API -- --dados-de-teste popular
   ```

   No Supabase, o `Username` traz o código do projeto. Confira que **não** é o de produção.

### Render

1. Crie um Web Service novo, Docker, com a pasta `src/SistemaPerfumaria.API` e a branch de homologação. Nome sugerido: `sistema-perfumaria-api-homologacao`. Se o endereço for outro, ajuste `environment.staging.ts`, `scripts/build-vercel.mjs` e `vercel.json`, todos em `wwwroot`.
2. Health check: `/health`.
3. Variáveis, todas com valores próprios: `ASPNETCORE_ENVIRONMENT=Staging`, `PORT=8080`, `ConnectionStrings__ConexaoPadrao`, `Ambiente__BancoRemotoAutorizado`, `Jwt__Key`, `Frontend__BaseUrl`, `Cors__OrigensPermitidas__0`, `Homologacao__Segredo` e `Notificacoes__SegredoAgendador`. Sem as de e-mail, o modo é o simulado.
4. Um segundo serviço gratuito divide as 750 horas mensais da conta com o de produção. Suspenda-o quando não estiver testando.

### Vercel

1. Crie um **projeto novo** com o mesmo repositório, pasta `src/SistemaPerfumaria.API/wwwroot` e nome `minha-perfumaria-homologacao`. Em Settings, use a branch de homologação como a de produção **deste** projeto.
2. Defina a variável `AMBIENTE_SITE=homologacao`. O build falha se o site apontar para a API errada.
3. O endereço precisa ser `https://minha-perfumaria-homologacao.vercel.app`, porque é ele que libera a API de homologação na política de segurança. Se for outro, troque nos dois pontos do `vercel.json`.

O projeto de produção não precisa da variável.

### Brevo e agendador

- Comece no modo simulado. O envio real segue a seção 8, com as variáveis no Render.
- No agendador, crie uma tarefa separada, com a URL e o segredo de homologação.

### Roteiro de aprovação

- [ ] `/health` e `/health/banco` respondem `Healthy`, e `/swagger` não abre.
- [ ] No navegador (F12 > Rede), o site chama só a API de homologação.
- [ ] Cadastro, link, login bloqueado e login liberado funcionam.
- [ ] `verificada` e `sem-pendencias` mostram só os próprios dados.
- [ ] 08:04 não envia, 08:05 simula 2 e 08:06 não repete.
- [ ] O agendador externo aparece nas execuções com origem 2.
- [ ] Com envio real ligado, o endereço autorizado recebe, e os outros ficam como "Ignorado".

## 11. Desativar e limpar

- **No computador:** pare a API com Ctrl+C e feche o terminal. As variáveis somem.
- **Só os dados de teste:** `--dados-de-teste limpar`. Contas cadastradas com outro endereço e o histórico de execuções ficam.
- **Banco no Docker:** `docker compose -f docker-compose.testes.yml down`. Com `-v`, apaga também os dados.
- **Na nuvem:** volte `Email__Modo` para `Simulado`, apague a chave do Brevo de homologação, desligue a tarefa do agendador e suspenda ou exclua os serviços **de homologação**. Confira o nome antes de excluir.
