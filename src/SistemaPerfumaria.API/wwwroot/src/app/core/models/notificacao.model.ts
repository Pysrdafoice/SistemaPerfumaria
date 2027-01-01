export enum TipoNotificacao {
  BoletoAVencer = 1,
  BoletoVencido = 2,
  ClienteAPagar = 3,
  PagamentoAtrasado = 4,
  EstoqueBaixo = 5,
  ProdutoEsgotado = 6,
  AniversarioCliente = 7,
  AvisoGeral = 8,
}

export enum PrioridadeNotificacao {
  Informativa = 1,
  Atencao = 2,
  Urgente = 3,
}

export interface Notificacao {
  id: number;
  titulo: string;
  mensagem: string;
  tipo: TipoNotificacao;
  prioridade: PrioridadeNotificacao;
  lida: boolean;
  dataCriacao: string;
  dataLeitura: string | null;
  referenciaId: number | null;
  moduloOrigem: string;
  /** A pendência acabou. Sai da contagem do sino, mesmo sem ter sido lida. */
  resolvida: boolean;
  dataResolucao: string | null;
}

export interface RespostaPaginada<T> {
  itens: T[];
  pagina: number;
  tamanhoPagina: number;
  totalItens: number;
  totalPaginas: number;
}

export interface ContadorNotificacoes {
  naoLidas: number;
}

/** Tipos agrupados pela área da loja, na ordem em que aparecem nos filtros. */
export const CATEGORIAS_NOTIFICACAO = [
  {
    nome: 'Financeiro',
    tipos: [
      { valor: TipoNotificacao.BoletoAVencer, nome: 'Boleto a vencer' },
      { valor: TipoNotificacao.BoletoVencido, nome: 'Boleto vencido' },
    ],
  },
  {
    nome: 'Contas a receber',
    tipos: [
      { valor: TipoNotificacao.ClienteAPagar, nome: 'Pagamento próximo' },
      { valor: TipoNotificacao.PagamentoAtrasado, nome: 'Pagamento atrasado' },
    ],
  },
  {
    nome: 'Estoque',
    tipos: [
      { valor: TipoNotificacao.EstoqueBaixo, nome: 'Estoque baixo' },
      { valor: TipoNotificacao.ProdutoEsgotado, nome: 'Produto esgotado' },
    ],
  },
  {
    nome: 'Clientes',
    tipos: [{ valor: TipoNotificacao.AniversarioCliente, nome: 'Aniversário' }],
  },
  {
    nome: 'Avisos gerais',
    tipos: [{ valor: TipoNotificacao.AvisoGeral, nome: 'Aviso geral' }],
  },
];

export function categoriaDaNotificacao({ tipo }: Notificacao): string {
  return (
    CATEGORIAS_NOTIFICACAO.find((categoria) => categoria.tipos.some((t) => t.valor === tipo))?.nome ??
    'Avisos gerais'
  );
}

/** Telas que a notificação pode abrir. Um módulo fora desta lista não navega para lugar nenhum. */
const ROTA_POR_MODULO = new Map<string, string>([
  ['Compras', '/painel/compras'],
  ['Recebimentos', '/painel/recebimentos'],
  ['Estoque', '/painel/estoque'],
  ['Clientes', '/painel/clientes'],
]);

export function rotaDaNotificacao({ moduloOrigem }: Notificacao): string | undefined {
  return ROTA_POR_MODULO.get(moduloOrigem);
}

/** Marca como lida a notificação do id, ou todas quando o id é nulo. Não muda a situação da pendência. */
export function aplicarLeitura(itens: Notificacao[], id: number | null): Notificacao[] {
  const agora = new Date().toISOString();
  return itens.map((item) =>
    !item.lida && (id === null || item.id === id) ? { ...item, lida: true, dataLeitura: agora } : item,
  );
}
