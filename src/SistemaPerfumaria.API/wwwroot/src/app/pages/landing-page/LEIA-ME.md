# Landing page — Minha Perfumaria

Organização do componente Angular recebido. O componente continua com seletor `app-root` e classe `App` para preservar o bootstrap existente.

- `app.ts`: estado, formulários, navegação, animações e eventos.
- `app.html`: template Angular.
- `app.css`: estilos específicos do componente.
- `landing.models.ts`: tipos e interfaces.
- `landing.data.ts`: dados de navegação, marcas, pilares, recursos, planos e etapas.
- `assets/`: imagens originais do manequim e da coleção.

## Integração
Copie os cinco arquivos de código para a pasta do componente que antes continha `app.ts`. Copie `assets/manequim.webp` e `assets/colecao-moda.webp` para `public/assets/` se o projeto usa o padrão de assets do Angular CLI. Caso o projeto use outra configuração, ajuste os caminhos em `angular.json` ou no template. Preserve as dependências e a configuração global de estilos do projeto original: o template usa classes utilitárias de Tailwind e depende de sua configuração. Não substitua a configuração global do projeto por este pacote.

O login e o cadastro continuam sendo prévias locais, sem integração com a API, como no arquivo original. Os planos e as marcas são conteúdo de apresentação, não comprovação de parcerias. A animação e o carrossel mantêm o comportamento original.

## Validação
Foi feita a separação estática do componente recebido; não foi executado build Angular nem teste no navegador. Execute `npm install` e `npm run build` no projeto completo e valide a página, os temas, os modais e o carrossel.
