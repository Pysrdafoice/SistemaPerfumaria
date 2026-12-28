import { AcertoMensal } from '../../core/models/acerto.model';
import { SituacaoPedidoCompra } from '../../core/models/pedido-compra.model';

const MESES = [
  'janeiro', 'fevereiro', 'março', 'abril', 'maio', 'junho',
  'julho', 'agosto', 'setembro', 'outubro', 'novembro', 'dezembro',
];

const MOEDA = '"R$" #,##0.00';
const COR_CABECALHO = '#F7EFF1';
const COR_TOTAL = '#FAF8F7';

export function nomeDoMes(ano: number, mes: number): string {
  return `${MESES[mes - 1]} de ${ano}`;
}

export function nomeDoArquivo(ano: number, mes: number): string {
  return `acerto-${ano}-${String(mes).padStart(2, '0')}.xlsx`;
}

export function dataBr(iso: string | null): string {
  if (!iso) return '';
  const [ano, mes, dia] = iso.split('-');
  return `${dia}/${mes}/${ano}`;
}

function situacaoDoBoleto(situacao: SituacaoPedidoCompra, emAtraso: boolean): string {
  if (situacao === SituacaoPedidoCompra.Pago) return 'Pago';
  return emAtraso ? 'Atrasado' : 'A pagar';
}

/**
 * Monta o arquivo .xlsx do acerto do mês: uma aba de resumo por marca, uma de boletos e uma de produtos.
 * A biblioteca é carregada só quando a pessoa clica em baixar.
 */
export async function gerarExcelDoAcerto(acerto: AcertoMensal): Promise<Blob> {
  const { default: escreverExcel } = await import('write-excel-file/universal-single-thread');

  const cab = (texto: string, alinharDireita = false) => ({
    value: texto,
    fontWeight: 'bold' as const,
    backgroundColor: COR_CABECALHO,
    align: alinharDireita ? ('right' as const) : undefined,
  });
  const texto = (valor: string, negrito = false) => ({
    value: valor,
    type: String,
    fontWeight: negrito ? ('bold' as const) : undefined,
  });
  const numero = (valor: number, formato?: string, negrito = false) => ({
    value: valor,
    type: Number,
    format: formato,
    fontWeight: negrito ? ('bold' as const) : undefined,
  });
  const dinheiro = (valor: number, negrito = false) => numero(valor, MOEDA, negrito);

  // Resumo: uma linha por marca e a linha de total.
  const resumoCabecalho = [
    'Marca', 'Pedidos no mês', 'Comprado no mês', 'Boletos pagos no mês', 'Multa e juros pagos',
    'Total pago no mês', 'Vencem no mês', 'Ainda a pagar', 'Em atraso', 'Unidades vendidas',
    'Valor vendido', 'Custo do vendido', 'Lucro', 'Unidades em estoque', 'Estoque a custo',
    'Estoque a preço de venda', 'Produtos parados',
  ].map((t, i) => cab(t, i > 0));

  const resumoLinha = (nome: string, t: AcertoMensal['totais'], negrito: boolean) => [
    texto(nome, negrito),
    numero(t.pedidosDoMes, undefined, negrito),
    dinheiro(t.comprasDoMes, negrito),
    dinheiro(t.boletosPagosNoMes, negrito),
    dinheiro(t.multaEJurosPagos, negrito),
    dinheiro(t.totalPagoNoMes, negrito),
    dinheiro(t.vencemNoMes, negrito),
    dinheiro(t.aindaAPagar, negrito),
    dinheiro(t.emAtraso, negrito),
    numero(t.quantidadeVendida, undefined, negrito),
    dinheiro(t.valorVendido, negrito),
    dinheiro(t.custoVendido, negrito),
    dinheiro(t.lucro, negrito),
    numero(t.unidadesEmEstoque, undefined, negrito),
    dinheiro(t.valorEstoqueCusto, negrito),
    dinheiro(t.valorEstoqueVenda, negrito),
    numero(t.produtosParados, undefined, negrito),
  ];

  const resumo = [
    [{ value: `Acerto de ${nomeDoMes(acerto.ano, acerto.mes)}`, type: String, fontWeight: 'bold' as const, fontSize: 14 }],
    [{
      value: 'Vendas e lucro são do mês. "Ainda a pagar", "Em atraso" e estoque mostram a situação de hoje.',
      type: String,
      textColor: '#7A6A6F',
    }],
    [],
    resumoCabecalho,
    ...acerto.marcas.map((m) => resumoLinha(m.marca, m, false)),
    resumoLinha('Total', acerto.totais, true).map((c) => ({ ...c, backgroundColor: COR_TOTAL })),
  ];

  const boletos = [
    ['Marca', 'Pedido', 'Faturamento', 'Vencimento', 'Situação', 'Pagamento', 'Produtos', 'Multa', 'Juros', 'Total'].map(
      (t, i) => cab(t, i >= 6),
    ),
    ...acerto.marcas.flatMap((m) =>
      m.boletos.map((b) => [
        texto(m.marca),
        numero(b.pedidoId),
        texto(dataBr(b.dataFaturamento)),
        texto(dataBr(b.dataVencimento)),
        texto(situacaoDoBoleto(b.situacao, b.emAtraso)),
        texto(dataBr(b.dataPagamento)),
        dinheiro(b.valorProdutos),
        dinheiro(b.valorMulta),
        dinheiro(b.valorJuros),
        dinheiro(b.valorTotal),
      ]),
    ),
  ];

  const produtos = [
    ['Marca', 'Produto', 'Vendidos', 'Valor vendido', 'Custo do vendido', 'Lucro', 'Em estoque', 'Estoque a custo', 'Situação'].map(
      (t, i) => cab(t, i >= 2 && i <= 7),
    ),
    ...acerto.marcas.flatMap((m) =>
      m.produtos.map((p) => [
        texto(m.marca),
        texto(p.nome),
        numero(p.quantidadeVendida),
        dinheiro(p.valorVendido),
        dinheiro(p.custoVendido),
        dinheiro(p.lucro),
        numero(p.estoqueAtual),
        dinheiro(p.valorEstoqueCusto),
        texto(p.parado ? 'Parado: sem venda no mês' : ''),
      ]),
    ),
  ];

  const arquivo = await escreverExcel(
    [
      { sheet: 'Resumo', data: resumo, columns: [{ width: 24 }, ...Array(16).fill({ width: 18 }) ], stickyRowsCount: 4 },
      { sheet: 'Boletos', data: boletos, columns: [{ width: 20 }, { width: 9 }, { width: 14 }, { width: 14 }, { width: 12 }, { width: 14 }, { width: 14 }, { width: 12 }, { width: 12 }, { width: 14 }], stickyRowsCount: 1 },
      { sheet: 'Produtos', data: produtos, columns: [{ width: 20 }, { width: 36 }, { width: 11 }, { width: 15 }, { width: 17 }, { width: 14 }, { width: 11 }, { width: 16 }, { width: 26 }], stickyRowsCount: 1 },
    ],
  ).toBlob();

  return arquivo;
}
