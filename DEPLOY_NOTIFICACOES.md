# Publicação em produção — Minha Perfumaria

Guia para publicar, acompanhar e, se preciso, desfazer uma versão. Última auditoria: 01/01/2027.

Para rodar o sistema no computador, veja [CONFIGURACAO_LOCAL.md](CONFIGURACAO_LOCAL.md).

## 1. Pré-requisitos

- Acesso aos painéis do Render, Vercel, Supabase e Brevo.
- .NET SDK 10, Node.js e `dotnet-ef` 9 (`dotnet tool install --global dotnet-ef --version 9.*`).
- PostgreSQL local para os testes e, para o backup, um `pg_dump` da versão 17 ou mais nova.
- Connection string do usuário `perfumaria_api`. Guarde em um gerenciador de senhas, nunca no repositório, que é público.

## 2. Arquitetura de produção

| Parte | Serviço | Publica quando |
| --- | --- | --- |
| Site (Angular) | Vercel, pasta `src/SistemaPerfumaria.API/wwwroot` | há push no branch `master` |
| API (ASP.NET Core) | Render, Docker, pasta `src/SistemaPerfumaria.API` | há push no branch `final` |
| Banco (PostgreSQL 17) | Supabase, pelo pooler em modo session (porta 5432) | manualmente, antes da API |
| E-mails | API HTTPS do Brevo | — |

A verificação de notificações e o resumo diário rodam **dentro da API**. Só funcionam enquanto ela está ativa.

## 3. Configuração do Render

- **Método de deploy:** Docker, com o `Dockerfile` da API. Não troque para build nativo.
- **Porta:** o contêiner escuta na 8080. A variável `PORT` diz ao Render qual porta procurar e deve valer `8080`.
- **Ambiente:** sem `ASPNETCORE_ENVIRONMENT`, o .NET usa `Production`, que é o correto. Não defina `Development`: isso abriria o Swagger e mostraria códigos de recuperação de senha no log quando o e-mail não está configurado.
- **HTTPS:** o Render termina o HTTPS e redireciona o HTTP. A API lê `X-Forwarded-Proto` e envia HSTS. O aviso `Failed to determine the https port for redirect` no início do log é esperado.
- **Health check:** caminho `/health`. Não use `/health/banco` aqui: uma queda do banco faria o Render reiniciar a API sem necessidade.

### Limites do plano gratuito

- A API **é suspensa após 15 minutos sem acessos** e leva cerca de 1 minuto para voltar.
- Suspensa, ela não verifica avisos nem envia o resumo. Ao voltar, verifica tudo na hora. O resumo do dia ainda sai, se ela voltar no mesmo dia e depois do horário configurado.
- Se ficar suspensa o dia inteiro, não há resumo nem aviso de aniversário daquele dia.
- São 750 horas gratuitas por mês na conta, o suficiente para **um** serviço ligado o tempo todo.
- As portas de e-mail SMTP são bloqueadas. Por isso o envio usa a API do Brevo.

### Como garantir o resumo diário

Nenhuma destas opções foi contratada ou configurada.

| Opção | Custo | Resultado |
| --- | --- | --- |
| **A. Agendador externo chama `/health` todo dia, 5 minutos depois do `HorarioEnvio`** (recomendada para começar) | Gratuito | Acorda a API, que verifica os avisos e envia o resumo em seguida. Use tempo limite de pelo menos 90 segundos. |
| B. Agendador externo chama `/health` a cada 10 minutos | Gratuito | Mantém a API sempre ativa. Consome quase todas as 750 horas do mês. |
| C. Instância paga do Render | Pago | Sem suspensão. A mais confiável. |

Na opção A, se o Brevo falhar temporariamente, a nova tentativa depende de a API continuar ativa ou voltar no mesmo dia.

## 4. Configuração da Vercel

- **Pasta raiz:** `src/SistemaPerfumaria.API/wwwroot`. **Branch de produção:** `master`.
- O `vercel.json` já define o build, a pasta de saída, os cabeçalhos de segurança e o redirecionamento para `index.html`, que faz as rotas internas funcionarem ao atualizar a página.
- A URL da API fica em `src/environments/environment.production.ts`. Se ela mudar, altere também o `connect-src` no `vercel.json`, ou o navegador bloqueia as chamadas.
- O site não usa variáveis de ambiente nem contém segredos.
- Endereços de preview da Vercel não conseguem chamar a API, porque o CORS só aceita o site oficial. É o esperado.

## 5. Configuração do Supabase

- A API conecta com o usuário `perfumaria_api`, dono das tabelas, sem poderes de administrador.
- RLS fica ligado em todas as tabelas, sem políticas. Assim, a API pública do Supabase não mostra nada. O aviso "RLS Enabled No Policy" no painel é esperado.
- A connection string deve conter:

  | Trecho | Motivo |
  | --- | --- |
  | `SSL Mode=Require` | Recusa conexão sem criptografia. Sem isso, o padrão aceita conectar sem SSL. |
  | `Maximum Pool Size=7` | O pooler gratuito aceita 15 conexões neste modo, e o padrão da API é até 100. Durante um deploy há duas instâncias ativas: 7 + 7 cabem em 15. |

  Copie os nomes exatamente assim, com os espaços. `MaximumPoolSize` ou `SSL Mode=Required` derrubam o acesso ao banco, e `/health` continua respondendo `Healthy`.

- No plano gratuito, o projeto **é pausado após cerca de 7 dias com pouca atividade** e **não tem backup automático**.

## 6. Configuração do Brevo

1. Em **Remetentes**, verifique o endereço usado em `Email__Remetente`.
2. Crie uma chave de **API** (não a senha SMTP) e guarde em `Email__ChaveApiBrevo`.
3. Em **Segurança > IPs autorizados**, libere todos os IPs de saída mostrados no Render em **Connect > Outbound**. Sem isso, o Brevo responde 401.

A mesma chave atende a recuperação de senha e o resumo diário, e os dois dividem o limite de envios da conta. São envios separados: falha no resumo não interrompe a recuperação de senha, e `Notificacoes__EmailHabilitado=false` desliga só o resumo.

## 7. Variáveis de ambiente

Todas ficam no Render. Nomes conferidos no serviço em 01/01/2027. Os valores não foram vistos.

| Variável | Obrigatória | Finalidade | Exemplo |
| --- | --- | --- | --- |
| `ConnectionStrings__ConexaoPadrao` | Sim | Acesso ao banco | `Host=<host>;Port=5432;Database=postgres;Username=<usuario>;Password=<senha>;SSL Mode=Require;Maximum Pool Size=7` |
| `Jwt__Key` | Sim | Assina os logins. Mínimo de 32 bytes. Trocar desconecta todos | `<texto aleatório longo>` |
| `Cors__OrigensPermitidas__0` | Sim | Site autorizado a chamar a API, sem barra no final | `https://<seu-site>.vercel.app` |
| `PORT` | Sim | Porta do contêiner | `8080` |
| `Email__ChaveApiBrevo` | Para e-mails | Chave da API do Brevo | `<chave>` |
| `Email__Remetente` | Para e-mails | Remetente verificado no Brevo | `nao-responda@<seu-dominio>` |
| `Frontend__BaseUrl` | Para o resumo | Endereço do site nos links do e-mail | `https://<seu-site>.vercel.app` |
| `Notificacoes__EmailHabilitado` | Não (`false`) | Liga o resumo diário | `false` |
| `Notificacoes__HorarioEnvio` | Não (`08:00`) | Hora da Bahia a partir da qual o resumo sai | `08:00` |
| `Autenticacao__PermitirCadastroPublico` | Não (`false`) | Permite que visitantes criem conta | `false` |
| `UsuariosIniciais__0__Nome`, `__Email`, `__Senha` | Só na criação | Cria a primeira conta. **Remova depois do primeiro acesso** | — |

Opcionais, hoje com o valor padrão: `Notificacoes__Habilitado` (`true`), `Notificacoes__IntervaloMinutos` (`15`), `Email__NomeRemetente` (`Minha Perfumaria`), `Jwt__Issuer`, `Jwt__Audience` e `Jwt__ExpiracaoMinutos` (`60`). Os campos `Email__Host`, `Porta`, `Usuario`, `Senha` e `UsarSsl` são do SMTP e não servem no plano gratuito.

## 8. Atualização do banco

**Situação em 01/01/2027:** nenhuma migration pendente. As 6 existentes estão aplicadas em produção, então não há script para executar agora.

Para uma migration futura, na pasta `src/SistemaPerfumaria.API`:

1. Gere o script a partir da última migration já aplicada e **leia o resultado**, procurando `DROP`, `DELETE` e `ALTER COLUMN`:

   ```powershell
   dotnet ef migrations script 20270101190757_AdicionaResumoDiarioEmail --idempotent -o ..\..\revisao.sql
   ```

2. Faça um backup. O `pg_dump` pede a senha:

   ```powershell
   pg_dump "host=<host> port=5432 dbname=postgres user=<usuario> sslmode=require" -n public -Fc -f perfumaria.dump
   ```

   O arquivo contém dados pessoais. Guarde fora do repositório.

3. Aplique com a credencial do `perfumaria_api`, **antes** de publicar a API:

   ```powershell
   dotnet ef database update --connection "<connection string de produção>"
   ```

Não use o SQL Editor do Supabase para criar tabelas: elas pertenceriam ao usuário `postgres`, e a API não conseguiria acessá-las. A API nunca aplica migrations sozinha.

## 9. Ordem recomendada de publicação

1. Testes e builds aprovados no computador.
2. Variáveis novas no Render.
3. Backup e migrations, se houver.
4. Push no `final`. Espere a API ficar **Live**.
5. Push no `master`. Espere a Vercel ficar **Ready**.
6. Testes da seção 10.
7. Por último, se for o caso, ligar o resumo diário.

Mudou o texto da política de privacidade? A versão na API e no site precisa ser igual. Publique os dois juntos.

## 10. Testes pós-deploy

- [ ] `/health` e `/health/banco` respondem `Healthy`.
- [ ] `/swagger` não abre.
- [ ] Login funciona, e atualizar a página dentro do painel não dá erro 404.
- [ ] Clientes, produtos, vendas, estoque e financeiro abrem com os dados corretos.
- [ ] O sino mostra o contador, a Central abre e as preferências salvam.
- [ ] "Esqueci minha senha" entrega o código em uma conta sua.
- [ ] O log do Render mostra `Ciclo de notificações concluído` com `0 falhas`.

### Ligar o resumo diário

1. Confirme que a recuperação de senha entrega o e-mail. Isso prova a chave, o remetente e os IPs.
2. Confira os avisos e a preferência de e-mail das contas: o resumo vai para **todas** as contas ativas que não desligaram essa opção.
3. Mude `Notificacoes__EmailHabilitado` para `true`. O Render reinicia a API. Se já passou do horário, o resumo de hoje sai em seguida.
4. Procure no log `Resumos diários: N enviados` e confirme a chegada.

## 11. Monitoramento

| Endereço | O que diz | Uso |
| --- | --- | --- |
| `/health` | A API está de pé | Render e agendador externo |
| `/health/banco` | A API alcança o banco (`Healthy`, ou `Unhealthy` com código 503) | Monitor externo ou conferência manual |

Nenhum dos dois mostra detalhes técnicos.

No log do Render, procure por:

| Texto | Significado |
| --- | --- |
| `Application started` | A API iniciou |
| `Ciclo de notificações concluído em ... ms` | Duração, contas, falhas e avisos criados |
| `Ciclo de notificações falhou` | Erro no processamento. Tenta de novo no próximo ciclo |
| `Resumos diários: ...` | Resumos enviados e não enviados |
| `Falha ao enviar e-mail` | Falha na recuperação de senha, com o código de resposta do Brevo |
| `Health check banco` | O banco não respondeu |
| `Erro não tratado` | Erro inesperado em uma tela |

O histórico dos resumos fica na tabela `envios_email`.

## 12. Rollback

**Só o e-mail está com problema?** Mude `Notificacoes__EmailHabilitado` para `false`. Para parar também a criação automática de avisos, use `Notificacoes__Habilitado=false`. Não precisa voltar a versão.

- **Site:** na Vercel, em Production Deployment, use **Instant Rollback**. O plano gratuito volta só à versão imediatamente anterior. Depois disso, novos pushes **não** vão ao ar até você promover uma versão.
- **API:** no Render, abra o deploy anterior e escolha **Rollback**. Isso **desliga o deploy automático**: religue depois de corrigir.
- **Os dois juntos:** se a mudança envolveu site e API, volte os dois. Com versões diferentes da política, o aceite não funciona direito.
- **Banco:** não reverta migrations. As três de notificações só criaram tabelas novas e uma coluna em uma delas. A versão anterior da API funciona com elas presentes.
- **Recuperar dados:** restaure o backup primeiro em um banco **separado** e copie só o necessário. Não restaure por cima da produção.

Alternativa definitiva: `git revert <commit>` e push nos dois branches.

## 13. Problemas comuns e soluções

| Sintoma | Causa provável | Solução |
| --- | --- | --- |
| Primeiro acesso demora cerca de 1 minuto | API suspensa no plano gratuito | Ver opções na seção 3 |
| `O Brevo respondeu 401 (unauthorized)` | IP não liberado ou chave inválida | Seção 6, passos 2 e 3 |
| E-mail não chega e não há erro no log | Caixa de spam ou remetente não verificado | Confira os registros de envio no Brevo |
| Erro de CORS no navegador | Origem diferente, `http` ou barra no final | Corrija `Cors__OrigensPermitidas__0` |
| Login dá erro 500 e o log mostra `Couldn't set ...` | Nome ou valor errado na connection string | Corrija como na seção 5 e salve com deploy |
| `/health` funciona e `/health/banco` dá 503 | Supabase pausado, senha trocada ou limite de conexões | Veja o painel do Supabase e a seção 5 |
| `MaxClientsInSessionMode` ou `max clients reached` | Conexões demais | `Maximum Pool Size=7` |
| API não inicia: `Jwt:Key` ou `ConexaoPadrao` | Variável ausente ou curta | Seção 7 |
| API não inicia: `Existem migrations pendentes` | Banco desatualizado | Seção 8 |
| Resumo não saiu | Desligado, antes do horário, sem avisos, API suspensa ou conta com a opção desligada | Confira nessa ordem |
| Todos foram desconectados | `Jwt__Key` mudou | É o esperado. Entrem de novo |

## 14. Checklist da auditoria

Conferido em 01/01/2027 no código, nos painéis (somente leitura) e no site público.

**Aprovado**

- [x] API e site compilam, com 145 testes automáticos aprovados.
- [x] Nenhum segredo no código, no histórico do Git ou no site publicado.
- [x] Nenhum endereço `localhost` no site de produção.
- [x] HTTPS, HSTS e cabeçalhos de segurança ativos no site e na API.
- [x] CORS aceita só o site oficial. `localhost` e outros sites são recusados.
- [x] Swagger fechado em produção. Rotas exigem login, exceto acesso, recuperação de senha e health check.
- [x] Limite de requisições por IP e por conta, mais rígido no login e na recuperação de senha.
- [x] Dados isolados por conta. Não há perfis de acesso: cada conta vê só o que é dela.
- [x] Banco com as 6 migrations, RLS em todas as tabelas, índices válidos e nenhum acesso público.
- [x] Um resumo por conta e dia, garantido por índice único, mesmo após reinício.
- [x] Nenhum pacote da API com falha de segurança conhecida.

**A fazer nos painéis**

- [ ] Render: incluir `SSL Mode=Require` e `Maximum Pool Size=7` na connection string, se ainda não estiverem lá.
- [x] Render: variáveis `UsuariosIniciais__0__*` removidas.
- [x] Render: cadastro público liberado (`Autenticacao__PermitirCadastroPublico=true`).
- [ ] Render: conferir se `PORT` é `8080`.
- [x] Recuperação de senha testada em produção.
- [ ] Brevo: conferir se todos os IPs de saída do Render estão liberados.
- [ ] Escolher como manter a API ativa no horário do resumo (seção 3).
- [ ] Criar a verificação de e-mail no cadastro. Sem ela, alguém pode usar o endereço de outra pessoa, que receberia o resumo.
- [ ] Só então ligar `Notificacoes__EmailHabilitado`.
- [ ] Definir uma rotina de backup, já que o plano gratuito não faz.

**Riscos conhecidos**

- **Angular 19:** tem falhas de segurança conhecidas, corrigidas só em versões mais novas. O sistema não usa `innerHTML`, e a política de segurança do site bloqueia scripts externos, o que reduz o risco. A atualização de versão deve ser feita em uma etapa própria.
- **Planos gratuitos:** suspensão da API, pausa do banco e falta de backup automático.
- **Limite de requisições em memória:** zera quando a API reinicia e não é compartilhado entre instâncias. Atende à instância única atual.
