# Etapa 4 — Módulo de Produtos

## Entregas
- Listagem, pesquisa por nome/código e filtros por categoria e marca.
- Cadastro, edição e exclusão de produtos.
- Campos alinhados ao `ProdutoSalvarDto` da API.
- Seleção de categorias e marcas pelos endpoints existentes.
- Preços, códigos interno e de catálogo, medida/unidade, estoque mínimo e quantidade desejada.
- O formulário não permite alterar a quantidade atual em estoque: entradas e saídas pertencem ao módulo de movimentações.

## Endpoints utilizados
- `GET /api/Produtos?busca=&categoriaId=&marcaId=`
- `POST /api/Produtos`
- `PUT /api/Produtos/{id}`
- `DELETE /api/Produtos/{id}`
- `GET /api/Categorias`
- `GET /api/Marcas`

## Observações
- O código de catálogo é texto para preservar zeros à esquerda e códigos alfanuméricos.
- O módulo depende de categorias e marcas previamente cadastradas na API. A gestão desses cadastros poderá ser incluída em uma etapa própria.
- Não foi alterado o backend nem o modelo de dados.
