# Frontend — etapa inicial: estrutura e autenticação

## Escopo entregue
- Projeto Angular 19.2 standalone.
- Rotas de login, cadastro e rota privada inicial.
- Formulários reativos com validação alinhada aos DTOs da API.
- AuthService consumindo `POST /api/Auth/login` e `POST /api/Auth/cadastro`.
- Interceptor que envia JWT somente para a URL-base configurada.
- Guard de autenticação e guard para visitantes.
- CORS configurado na API para `http://localhost:4200` e `https://localhost:4200`.
- Tela inicial temporária para confirmar o fluxo de autenticação.

## Configuração obrigatória
Ajustar `frontend/src/environments/environment.ts` com a URL HTTPS efetiva da API. A porta `7001` é apenas o valor inicial de configuração e pode não corresponder à porta local do Visual Studio.

## Observações técnicas
- O JWT é guardado em `sessionStorage` para compatibilidade com o endpoint atual. Isso não é a solução mais forte contra XSS; para produção, considerar cookie HttpOnly e proteção CSRF.
- CORS restringe as origens do frontend local. Ao publicar, adicionar somente a origem real do domínio de produção.
- Não foram implementadas telas do dashboard nem os módulos de negócio nesta primeira parte.
- Build do Angular e build do .NET precisam ser executados em ambiente com Node/.NET instalados. Não foram executados neste ambiente.
