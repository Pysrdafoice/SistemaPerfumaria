import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

interface PassoTutorial {
  titulo: string;
  texto: string;
  rota: string;
  acao: string;
}

interface TelaTutorial {
  icone: string;
  nome: string;
  rota: string;
  texto: string;
}

interface PerguntaTutorial {
  pergunta: string;
  resposta: string;
}

@Component({
  selector: 'app-tutorial',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './tutorial.component.html',
  styleUrl: './tutorial.component.scss',
})
export class TutorialComponent {
  /** Caminho principal, do primeiro acesso até o fechamento do mês. */
  readonly passos: PassoTutorial[] = [
    {
      titulo: 'Cadastre a marca que você revende',
      texto:
        'Em "Marcas e categorias", cadastre a marca (ex.: Natura ou Avon). Ela também é a sua fornecedora: informe o desconto de revendedora, o prazo do boleto e o pedido mínimo em pontos. Se quiser, coloque a foto da marca.',
      rota: '/painel/catalogos',
      acao: 'Ir para Marcas e categorias',
    },
    {
      titulo: 'Cadastre os produtos',
      texto:
        'Em "Produtos", informe nome, marca, categoria, preço de custo e preço de venda. Se o produto já está com você, preencha a quantidade em estoque: ela entra como a primeira entrada. Você pode colocar uma foto do produto.',
      rota: '/painel/produtos',
      acao: 'Ir para Produtos',
    },
    {
      titulo: 'Registre o pedido de compra à marca',
      texto:
        'Em "Compras", lance o que você pediu e os dados do boleto (valor e vencimento). Cada pedido tem um boleto. O estoque entra sozinho e o sistema mostra quanto você deve e quando vence.',
      rota: '/painel/compras',
      acao: 'Ir para Compras',
    },
    {
      titulo: 'Cadastre suas clientes',
      texto:
        'Em "Clientes", cadastre nome e telefone. Se informar o aniversário, você pode filtrar quem faz aniversário hoje, nos próximos 7 dias ou no mês.',
      rota: '/painel/clientes',
      acao: 'Ir para Clientes',
    },
    {
      titulo: 'Registre as vendas',
      texto:
        'A venda acontece entre você e a sua cliente. Aqui você só registra, escolhendo a cliente, os produtos e se foi à vista ou fiado. O estoque baixa sozinho.',
      rota: '/painel/vendas',
      acao: 'Ir para Vendas',
    },
    {
      titulo: 'Acompanhe o que tem a receber',
      texto:
        'Em "Contas a receber" ficam as vendas fiadas e as parcelas. Quando a cliente pagar, registre o recebimento e o valor entra no seu caixa.',
      rota: '/painel/recebimentos',
      acao: 'Ir para Contas a receber',
    },
    {
      titulo: 'Feche o mês no "Acerto do mês"',
      texto:
        'Escolha o mês e veja, por marca, quanto você vendeu, o lucro, quanto pagou de boletos, o que ainda falta pagar e quais produtos estão parados. Dá para baixar em Excel ou imprimir.',
      rota: '/painel/acerto',
      acao: 'Ir para Acerto do mês',
    },
  ];

  readonly telas: TelaTutorial[] = [
    { icone: '⌂', nome: 'Visão geral', rota: '/painel/dashboard', texto: 'Ganhos por semana e por mês, ranking das clientes que mais compram e gráficos de categorias e marcas que mais vendem.' },
    { icone: '♙', nome: 'Clientes', rota: '/painel/clientes', texto: 'Cadastro das clientes, aniversários e histórico de compras.' },
    { icone: '◇', nome: 'Produtos', rota: '/painel/produtos', texto: 'Catálogo com foto, preços, estoque e a data em que cada produto foi cadastrado.' },
    { icone: '▦', nome: 'Marcas e categorias', rota: '/painel/catalogos', texto: 'As marcas que você revende (com desconto, prazo e pedido mínimo) e as categorias dos produtos.' },
    { icone: '⇩', nome: 'Compras', rota: '/painel/compras', texto: 'Pedidos feitos à marca, boletos e entrada automática no estoque.' },
    { icone: '∑', nome: 'Acerto do mês', rota: '/painel/acerto', texto: 'Resumo do mês por marca, com exportação para Excel e impressão.' },
    { icone: '▤', nome: 'Estoque', rota: '/painel/estoque', texto: 'Quantidade de cada produto, entradas, saídas e alerta quando resta pouco.' },
    { icone: '▣', nome: 'Vendas', rota: '/painel/vendas', texto: 'Registro das vendas à vista e fiadas.' },
    { icone: '◷', nome: 'Contas a receber', rota: '/painel/recebimentos', texto: 'Parcelas e fiados que ainda faltam receber.' },
    { icone: '↗', nome: 'Despesas', rota: '/painel/despesas', texto: 'Gastos do negócio, como compras de material e taxas.' },
    { icone: '▧', nome: 'Notas', rota: '/painel/notas', texto: 'Anotações livres para lembretes do dia a dia.' },
    { icone: '◉', nome: 'Notificações', rota: '/painel/notificacoes', texto: 'Avisos de boletos, pagamentos, estoque e aniversários, com histórico. O sino no topo mostra quantos faltam ler.' },
    { icone: '⚙', nome: 'Configurações', rota: '/painel/configuracoes', texto: 'Dados do negócio e escolha dos avisos que você quer receber.' },
  ];

  readonly perguntas: PerguntaTutorial[] = [
    {
      pergunta: 'O sistema vende para as minhas clientes?',
      resposta:
        'Não. A Minha Perfumaria não é uma loja virtual. A venda acontece entre você e a sua cliente; depois você registra aqui para controlar estoque, recebimentos e fiado.',
    },
    {
      pergunta: 'Quando pago multa e juros?',
      resposta:
        'Só quando o boleto da marca é pago depois do vencimento. Não existe multa por produto que não vendeu: ele continua com você e pode ser vendido mais barato, se quiser.',
    },
    {
      pergunta: 'Posso vender por qualquer preço?',
      resposta:
        'Sim. O preço de venda é livre. O sistema calcula o lucro com base no que você pagou pelo produto (preço de lista menos o desconto de revendedora).',
    },
    {
      pergunta: 'Como funciona o alerta de estoque?',
      resposta:
        'O alerta é automático: avisa quando resta 1 produto e marca como sem estoque quando chega a 0. Você não precisa configurar nada.',
    },
    {
      pergunta: 'Posso colocar fotos nos produtos e nas marcas?',
      resposta:
        'Sim, em "Produtos" e em "Marcas e categorias". Escolha uma foto em JPG, PNG ou WebP; o sistema reduz o tamanho sozinho para não deixar o sistema pesado.',
    },
    {
      pergunta: 'Esqueci a minha senha. E agora?',
      resposta:
        'Na tela de entrada, toque em "Esqueci minha senha". Você recebe um código no e-mail cadastrado e cria uma senha nova.',
    },
  ];
}
