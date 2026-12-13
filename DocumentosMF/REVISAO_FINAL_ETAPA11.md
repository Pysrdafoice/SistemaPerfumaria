# Revisão final — Etapa 11

Data: 15/12/2026. Ponto de partida: `MinhaPerfumaria-etapa10-configuracoes.zip`.

**Situação: a Etapa 11 ainda NÃO pode ser considerada concluída.** O front-end compila, as regras de negócio foram executadas e passaram, mas o back-end **não foi compilado com os pacotes reais** (EF Core, Pomelo, JwtBearer, Swashbuckle) e nada foi testado com **MySQL** nem no **navegador**. O ambiente onde a revisão foi feita não tem acesso ao NuGet. Os itens pendentes estão na seção 6.

---

## 1. Estrutura final

```
project/
├── SistemaPerfumaria.sln
├── CONFIGURACAO_LOCAL.md          ← segredos e primeiro usuário (atualizado)
├── REVISAO_FINAL_ETAPA11.md       ← este arquivo
├── src/SistemaPerfumaria.API/     ← único projeto do back-end
│   ├── Controllers  DTOs  Entidades  Enumeracoes  Interfaces
│   ├── Servicos  Repositorio  Mapeamentos  Migrations
│   └── Configuracoes  Extensions  Middlewares  Regras  Dados
├── tests/SistemaPerfumaria.Regras/ ← validação das regras de negócio (novo)
└── frontend/                       ← Angular 19.2
```

Os projetos antigos de Aplicação, Domínio e Infraestrutura não existem mais. Restam apenas **namespaces** antigos dentro do projeto único (ver 4.D).

---

## 2. O que foi verificado e como

| Verificação | Como foi feita | Resultado |
|---|---|---|
| Angular compila | `npm ci` + `ng build` (produção), Node 22.23.5, após apagar `node_modules`, `dist` e `.angular` | **0 erros, 0 avisos.** Bundle inicial 303 kB |
| API compila | .NET SDK 10.0.116. `dotnet restore` **falhou** (sem acesso ao NuGet). Compilei o código real contra *stubs* de assinatura de EF Core, Pomelo, JwtBearer, IdentityModel e Swashbuckle | **0 erros, 0 avisos** (ver limites abaixo) |
| Regras de negócio | Código real de `VendaServico`, `ParcelaServico` e das entidades, com repositórios em memória | **45 de 45 passaram** |
| URLs, métodos e parâmetros Angular × API | Comparação de todos os serviços Angular com todos os controllers | Batem |
| Propriedades dos modelos TS × DTOs C# | Comparação campo a campo, incluindo enums | Batem |
| Entidades × snapshot do EF | Comparação das propriedades das 14 entidades | Batem. Cadeia de 4 migrations consistente |

**Limites da compilação do back-end.** Ficaram de fora porque só compilam com o EF Core real: a pasta `Migrations` e as 13 classes `Mapeamentos/*Configuracao.cs`. O *stub* comprova tipos e referências do restante, mas **não comprova** que o EF consegue traduzir as consultas LINQ para SQL.

**Limites do teste de regras.** Ele usa repositórios em memória. Não cobre SQL, transações reais nem concorrência (o token de concorrência do estoque existe no mapeamento, mas não foi exercitado).

---

## 3. Correções realizadas

1. **Angular não compilava (9 erros).**
   - Painel: `@else if (resumo(); as dados)` não é aceito pelo Angular (NG5002 e 7 erros NG9). Reestruturado com `@else { @if (...; as dados) }`.
   - Recebimentos: o modal lia `parcela.clienteNome`, que o detalhe da parcela não possui. O nome agora vem da linha da lista, que é onde a API o fornece.
2. **Regras de negócio viravam erro 500.** Seis pontos lançavam `new Exception(...)`, que o middleware trata como "erro inesperado": *parcela já paga*, *pagamento acima do saldo*, *valor zero*, *parcela cancelada* (`Parcela.cs`, 4 pontos), *marca duplicada* e *código interno duplicado*. Agora usam `InvalidOperationException`, que vira **400 com a mensagem**. Prova: com o `Parcela.cs` original, 6 testes falham; com a correção, passam.
3. **Cadastro público removido.** Estava contra a decisão de não ter cadastro público: `POST /api/Auth/cadastro` era anônimo e qualquer pessoa criaria uma conta com acesso a tudo. Removidos o endpoint, a rota e a tela `/cadastro`, o link "Criar conta" e o método no serviço Angular. O `AuthService.CadastrarAsync` foi mantido na API, sem exposição.
4. **Sessão expirada.** O token dura 60 minutos, mas nada tratava o 401: a usuária continuava "logada" com todas as telas falhando. O interceptor agora encerra a sessão e leva ao `/login`.
5. **Mensagens da API ocultas.** Clientes, Produtos e Anotações mostravam um texto genérico para qualquer 400. Agora mostram a mensagem de regra enviada pela API quando existe.
6. **URL da API errada por padrão.** `environment.ts` apontava para a porta 7001, mas a API sobe em `https://localhost:62673` (`launchSettings.json`). Corrigido.
7. **Documentação.** `CONFIGURACAO_LOCAL.md` agora explica como criar o primeiro usuário (a seção `UsuariosIniciais`) e que as migrations devem ser aplicadas **antes** de iniciar a API. Sem isso, com o cadastro removido, ninguém conseguiria entrar.
8. **`package-lock.json`** gerado, para instalações reproduzíveis (`npm ci`).

---

## 4. Problemas encontrados e NÃO corrigidos (precisam de decisão)

**A. Não existe tela para cadastrar marcas e categorias.** O Angular só lista. O passo 3 do fluxo de teste ("Cadastrar marcas e categorias") só é possível pelo Swagger, e a cliente não conseguirá criar categorias novas sozinha. É funcionalidade nova, fora do escopo da Etapa 11.

**B. Regra do alerta de estoque.** O código usa o estoque mínimo de cada produto (`Quantidade <= EstoqueMinimo`). A regra anteriormente registrada era mínimo fixo de 1. O resumo da Etapa 5 diz "respeita o mínimo cadastrado". Decidir qual vale.

**C. Configurações do estabelecimento são por usuário** (índice único em `UsuarioId`). Com duas contas (desenvolvedor e cliente), cada uma teria a sua. Se a loja é uma só, deveria ser uma configuração única, o que exige migration.

**D. Namespaces antigos.** `SistemaPerfumaria.Aplicacao.*` e `SistemaPerfumaria.Infraestrutura.*` continuam dentro do projeto único (por exemplo, `AppDbContext`, `FinanceiroServico`, `DespesaServico`). Compila, mas confunde. Migrar para `SistemaPerfumaria.API.*` mexe no `using` e no snapshot das migrations, então só vale fazer com build real.

**E. Painel.** Mostra também total vendido, contas a receber e estoque baixo. A decisão do protótipo (12/12) era só faturamento líquido, despesas e quantidade de vendas.

**F. Segurança ainda pendente:** refresh token, limite de requisições, troca de senha, JWT guardado em `sessionStorage`. Para produção também faltam a origem real no CORS e um `environment` de produção (hoje só existe o de desenvolvimento).

**G. Pequenas sobras.** `Excecoes/ConflitoException.cs` está vazio. `Parcela.cs` tem um `using` sem uso. O arquivo `MapeamantoExtensoes.cs` tem erro de digitação no nome. `pages/em-construcao` não é usado. O middleware tem comentários de exceções que não existem.

**H. Ordem de validação na venda.** Na venda à vista, o serviço altera `QuantidadeEstoque` na memória *antes* de validar a forma de pagamento. Isso não persiste (nada é gravado quando há erro), mas seria mais limpo validar antes de alterar.

---

## 5. Testes aprovados (45)

Executados por `tests/SistemaPerfumaria.Regras`:

- **Parcela:** pagamento parcial, quitação, recusa de pagamento em parcela paga, acima do saldo e de valor zero.
- **Venda à vista:** baixa de estoque, nasce paga, preço vem do cadastro, movimentação de saída, estoque insuficiente, produto inativo, forma de pagamento obrigatória.
- **Idempotência:** mesma chave não duplica venda nem baixa estoque duas vezes.
- **Fiado:** parcelas somam o total (R$ 100 em 3x = 33,33 + 33,33 + 33,34), vencimentos mensais, cliente obrigatório, nível 3 bloqueado (à vista liberado), primeiro vencimento no passado, limite de 12 parcelas, cliente inativo.
- **Fiado com parcela vencida:** exige decisão, "Negar" bloqueia, "Autorizar" exige justificativa e gera auditoria.
- **Recebimentos:** pagamento parcial atualiza saldo, reenvio com a mesma chave não paga de novo, acima do saldo recusado, data futura recusada, pagar parcela quitada recusado, quitação de todas as parcelas marca a venda como paga.
- **Cancelamento:** devolve estoque, parcelas canceladas, cancelar duas vezes recusado, venda à vista e venda com pagamento parcial não cancelam (sem estorno), parcela cancelada não recebe pagamento.

---

## 6. Testes pendentes (nada disto foi feito)

1. `dotnet restore` e `dotnet build` **reais**, com NuGet (compila Migrations e mapeamentos).
2. `dotnet ef database update` em banco **vazio** e `dotnet ef migrations has-pending-model-changes` (confirma que o snapshot bate com o modelo; a comparação feita aqui foi só por nome de propriedade).
3. Teste da API pelo Swagger com MySQL: login, endpoints protegidos retornando 401 sem token, validações.
4. Os 13 fluxos do item 2.6 do plano, pela interface, incluindo recarregar a página e confirmar persistência.
5. Duas vendas simultâneas do mesmo produto (token de concorrência do estoque).
6. CORS com o Angular em `http://localhost:4200`.
7. Expiração do token (correção 4) no navegador.
8. Responsividade, estados vazios e erros no console do navegador.

---

## 7. Como executar

**Requisitos:** .NET SDK 10, Node.js 22 (ou 20.11+), MySQL.

```bash
# 1. Segredos (na pasta src/SistemaPerfumaria.API) — ver CONFIGURACAO_LOCAL.md
dotnet user-secrets set "ConnectionStrings:ConexaoPadrao" "Server=localhost;Port=3306;Database=SistemaPerfumaria;User=USUARIO;Password=SENHA;"
dotnet user-secrets set "Jwt:Key" "CHAVE_ALEATORIA_COM_PELO_MENOS_32_BYTES"
dotnet user-secrets set "UsuariosIniciais:0:Nome" "Nome da conta"
dotnet user-secrets set "UsuariosIniciais:0:Email" "email@exemplo.com"
dotnet user-secrets set "UsuariosIniciais:0:Senha" "SENHA_COM_10_OU_MAIS_CARACTERES"

# 2. Banco (ANTES de iniciar a API)
dotnet ef database update

# 3. API (https://localhost:62673, Swagger em /swagger)
dotnet run

# 4. Front-end, em outro terminal, na pasta frontend
npm ci
npm start        # http://localhost:4200

# 5. (opcional) regras de negócio, na raiz do projeto
dotnet run --project tests/SistemaPerfumaria.Regras
```

---

## 8. Banco de dados

- MySQL; o banco (`SistemaPerfumaria` ou o nome escolhido na connection string) precisa existir. O EF cria as tabelas.
- 4 migrations, na ordem: `20261214113843_alterado` (estrutura inicial), `20261214150000_AprovacaoCreditoFiado`, `20261214160000_CriarModuloNotas`, `20261214170000_CriarConfiguracoesNegocio`.
- A API **não** aplica migrations sozinha. Aplique-as antes da primeira execução, porque o semeador de usuários consulta o banco na inicialização.
- Faça o primeiro teste em um banco de desenvolvimento, nunca no de produção.
