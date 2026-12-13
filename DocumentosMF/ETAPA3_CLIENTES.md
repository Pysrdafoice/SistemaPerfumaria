# Etapa 3 — Módulo de clientes

## Entregas

- Listagem de clientes consumindo `GET /api/Clientes`.
- Pesquisa pelo parâmetro `busca`.
- Cadastro consumindo `POST /api/Clientes`.
- Edição consumindo `PUT /api/Clientes/{id}`.
- Exclusão consumindo `DELETE /api/Clientes/{id}`.
- Formulário reativo com validações alinhadas ao `ClienteSalvarDto` da API.
- Exibição de nível, situação e data de cadastro.
- Estados de carregamento, lista vazia, sucesso e erro.

## Organização

- `core/models/cliente.model.ts`: contratos de dados usados pela interface.
- `core/services/clientes.service.ts`: comunicação HTTP com a API.
- `pages/clientes/`: tela, template e estilos do módulo.

## Regras respeitadas

- Os níveis disponíveis são 1, 2 e 3, conforme `NivelCliente` no backend.
- O formulário respeita os limites de nome (150), telefone (20), e-mail (150) e observação (500).
- O e-mail e a observação vazios são enviados como `null`.
- A API continua responsável pelas regras de negócio, persistência e autorização.

## Teste local

1. Inicie a API ASP.NET Core e confirme a URL em `frontend/src/environments/environment.ts`.
2. Inicie o Angular com `npm install` e `npm start`.
3. Faça login e abra **Clientes** no menu lateral.
4. Teste cadastro, pesquisa, edição e exclusão usando dados de teste.

## Validação desta entrega

Os arquivos foram revisados e o ZIP foi empacotado. A instalação de dependências excedeu o limite de tempo deste ambiente; por isso, o build Angular e os testes HTTP reais permanecem pendentes. Não considerar a etapa homologada até executar `npm run build` e testar os quatro fluxos com a API em execução.
