# Configuração local — SistemaPerfumaria.API

As credenciais do banco de dados e a chave JWT não devem ser armazenadas no `appsettings.json` nem enviadas ao repositório.

## Pré-requisitos

- .NET SDK compatível com o `TargetFramework` definido no `.csproj`.
- MySQL disponível e um banco criado para a aplicação.

## Configurar segredos em desenvolvimento

Na pasta `src/SistemaPerfumaria.API`, execute:

```bash
dotnet user-secrets set "ConnectionStrings:ConexaoPadrao" "Server=localhost;Port=3306;Database=SistemaPerfumaria;User=SEU_USUARIO;Password=SUA_SENHA;"
dotnet user-secrets set "Jwt:Key" "COLOQUE_AQUI_UMA_CHAVE_ALEATORIA_COM_PELO_MENOS_32_BYTES"
```

A chave JWT deve ser aleatória, forte e diferente entre desenvolvimento e produção. Não reutilize a chave que estava no arquivo de configuração anterior.

Para gerar uma chave aleatória localmente, use um gerador criptograficamente seguro. Exemplo com PowerShell:

```powershell
[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
```

Em produção, configure os mesmos valores por variáveis de ambiente ou pelo gerenciador de segredos da hospedagem:

- `ConnectionStrings__ConexaoPadrao`
- `Jwt__Key`

`Jwt:Issuer`, `Jwt:Audience` e `Jwt:ExpiracaoMinutos` permanecem no `appsettings.json` como configurações não secretas e podem ser sobrescritos por ambiente quando necessário.

## Criar o primeiro usuário (não há cadastro público)

O sistema não tem tela nem endpoint público de cadastro. As contas são criadas na inicialização da API a partir da seção `UsuariosIniciais`, que só cria as que ainda não existem (por e-mail). Em desenvolvimento, use o user-secrets:

```bash
dotnet user-secrets set "UsuariosIniciais:0:Nome" "Nome da conta"
dotnet user-secrets set "UsuariosIniciais:0:Email" "email@exemplo.com"
dotnet user-secrets set "UsuariosIniciais:0:Senha" "UMA_SENHA_COM_PELO_MENOS_10_CARACTERES"
```

Para uma segunda conta, repita com o índice `1`. Nome e e-mail não podem se repetir. O semeador valida nome (até 100 caracteres), e-mail válido (até 150 caracteres) e senha (10 a 200 caracteres). Em produção, use as variáveis `UsuariosIniciais__0__Nome`, `UsuariosIniciais__0__Email` e `UsuariosIniciais__0__Senha`, e remova a senha da configuração depois da primeira inicialização.

**Ordem importante:** aplique as migrations (`dotnet ef database update`) antes de iniciar a API pela primeira vez. O semeador confirma que o banco está acessível e sem migrations pendentes antes de criar qualquer usuário.

## Observações

- O `appsettings.json` do projeto contém valores vazios para a conexão e para `Jwt:Key` intencionalmente. A API não iniciará até que esses valores sejam configurados.
- Não compartilhe `dotnet user-secrets list`, arquivos `.env` ou valores de configuração que contenham credenciais.
