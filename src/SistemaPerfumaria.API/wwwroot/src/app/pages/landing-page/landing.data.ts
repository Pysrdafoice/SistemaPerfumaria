import type {
  NavItem, BrandSlide, CategorySlide, PillarItem, PlanItem, FeatureItem, StepData,
} from './landing.models';

export const NAV_ITEMS: NavItem[] = [
  { id: 'inicio', label: 'Início' },
  { id: 'marcas', label: 'Marcas' },
  { id: 'quem-somos', label: 'Quem Somos' },
  { id: 'recursos', label: 'Recursos' },
  { id: 'como-funciona', label: 'Como Funciona' },
  { id: 'planos', label: 'Planos' },
];

export const BRANDS: BrandSlide[] = [
  { id: 'avon', name: 'Avon' },
  { id: 'boticario', name: 'O Boticário' },
  { id: 'jequiti', name: 'Jequiti' },
  { id: 'abelha-rainha', name: 'Abelha Rainha' },
  { id: 'zero', name: 'Zero' },
];

export const CATEGORIES: CategorySlide[] = [
  {
    id: 'perfumes',
    title: 'Perfumes e fragrâncias',
    description:
      'Cadastre cada frasco com marca, volume em ml e linha, e veja na hora quantas unidades ainda restam.',
    tags: ['Perfumaria', 'Colônias', 'Kits'],
  },
  {
    id: 'maquiagem',
    title: 'Maquiagem',
    description:
      'Batons, bases, paletas e demais itens de beleza organizados por marca e categoria, sem anotações soltas.',
    tags: ['Batons', 'Bases', 'Paletas'],
  },
  {
    id: 'roupas',
    title: 'Roupas masculinas e femininas',
    description:
      'Peças de moda separadas por categoria, com preço e estoque sempre à mão para a sua revenda.',
    tags: ['Moda feminina', 'Moda masculina', 'Coleções'],
  },
  {
    id: 'acessorios',
    title: 'Acessórios',
    description:
      'Bolsas, bijuterias, óculos e complementos cadastrados com preço e quantidade para consulta rápida.',
    tags: ['Bolsas', 'Bijuterias', 'Óculos'],
  },
  {
    id: 'cuidados',
    title: 'Cuidados com a pele e o corpo',
    description:
      'Hidratantes, cremes e kits de cuidado com controle de reposição para você nunca ficar sem o essencial.',
    tags: ['Hidratantes', 'Cremes', 'Kits'],
  },
  {
    id: 'mais',
    title: 'E muito mais',
    description:
      'Crie as suas próprias categorias e adapte o sistema a tudo o que você revende, do jeito que fizer sentido para o seu negócio.',
    tags: ['Categorias livres', 'Sem limite de itens'],
  },
];

export const PILLARS: PillarItem[] = [
  {
    icon: 'sparkles',
    title: 'Pensado para a revenda',
    description:
      'Uma experiência visual agradável e direta para quem vende perfumes, cosméticos e moda no dia a dia.',
  },
  {
    icon: 'layers',
    title: 'Tudo organizado em um só lugar',
    description:
      'Substitua anotações soltas por cadastros estruturados de produtos, clientes e movimentações.',
  },
  {
    icon: 'shield',
    title: 'Clareza nos recebimentos',
    description:
      'Acompanhe vendas fiadas, datas de vencimento e despesas com mais segurança e previsibilidade.',
  },
];

export const PLANS: PlanItem[] = [
  {
    id: 'mp',
    name: 'Plano Mp',
    badge: 'Essencial',
    subtitle: 'Adquira a plataforma Minha Perfumaria com todas as funcionalidades atuais de gestão.',
    priceLabel: 'Sob consulta',
    priceHint: 'Acesso às ferramentas atuais do sistema',
    features: [
      'Organização de produtos e categorias',
      'Controle de estoque e reposição',
      'Registro de vendas à vista e fiadas',
      'Gestão completa de clientes',
      'Acompanhamento de parcelas e recebimentos',
      'Controle de despesas e receitas',
    ],
    ctaLabel: 'Escolher Plano Mp',
  },
  {
    id: 'mp-vip',
    name: 'Plano MpVip',
    badge: 'Mais completo',
    subtitle: 'Tudo do Plano Mp mais agilidade para se comunicar com clientes e fornecedores.',
    priceLabel: 'Sob consulta',
    priceHint: 'Inclui recursos do Plano Mp + links de WhatsApp',
    features: [
      'Todos os recursos do Plano Mp',
      'Conexão direta com link do WhatsApp',
      'Mensagens prontas e personalizadas de cobrança para clientes em atraso',
      'Mensagens personalizadas de aniversário para valorizar seus clientes',
      'Mensagens prontas para fornecedores quando o produto estiver acabando',
    ],
    note: 'As mensagens não são enviadas automaticamente — elas ficam prontas para você revisar e enviar pelo link do WhatsApp.',
    ctaLabel: 'Escolher Plano MpVip',
  },
  {
    id: 'master-mp',
    name: 'Plano MasterMp',
    badge: 'Safira • IA',
    subtitle: 'O máximo em personalização, vendas digitais e inteligência artificial para sua marca.',
    priceLabel: 'Sob consulta',
    priceHint: 'Inclui Mp + MpVip + agente de IA e site próprio',
    features: [
      'Todos os benefícios dos planos Mp e MpVip',
      'Agente de IA integrado para auxiliar na administração do sistema',
      'Fechamento de vendas também pelo WhatsApp com o agente',
      'Site personalizado com a identidade visual da sua marca',
      'Tela exclusiva de compra direta pelo site com link para redes sociais',
    ],
    ctaLabel: 'Escolher MasterMp',
  },
];

export const FEATURES: FeatureItem[] = [
  {
    icon: 'box',
    title: 'Controle de estoque',
    description:
      'Acompanhe quantidades disponíveis e identifique rapidamente itens que precisam de reposição.',
    highlight: 'Estoque',
  },
  {
    icon: 'tag',
    title: 'Organização de produtos',
    description:
      'Cadastre perfumes, cosméticos e acessórios de forma padronizada para consultar preços e categorias com agilidade.',
    highlight: 'Catálogo',
  },
  {
    icon: 'wallet',
    title: 'Controle financeiro',
    description:
      'Visualize receitas e despesas em uma visão consolidada para entender o movimento do seu negócio.',
    highlight: 'Financeiro',
  },
  {
    icon: 'users',
    title: 'Gestão de clientes',
    description:
      'Mantenha os dados e o histórico de compras de cada cliente organizados em um só cadastro.',
    highlight: 'Clientes',
  },
  {
    icon: 'bag',
    title: 'Registro de vendas',
    description:
      'Registre vendas à vista ou a prazo com facilidade, mantendo o histórico sempre acessível.',
    highlight: 'Vendas',
  },
  {
    icon: 'calendar',
    title: 'Acompanhamento de parcelas',
    description:
      'Monitore vendas fiadas, datas de vencimento e recebimentos pendentes sem esquecimentos.',
    highlight: 'Fiado',
  },
  {
    icon: 'receipt',
    title: 'Organização de despesas',
    description:
      'Separe custos com reposição, entregas e demais saídas para manter o caixa equilibrado.',
    highlight: 'Despesas',
  },
];

export const STEPS: StepData[] = [
  {
    id: 1,
    label: 'Estoque',
    title: 'Organize produtos e estoque',
    description:
      'Cadastre seus itens com informações claras e acompanhe o que está disponível para venda em tempo real.',
    bullets: [
      'Cadastro organizado por linha, marca ou categoria.',
      'Consulta rápida de preços e quantidades disponíveis.',
      'Visualização de itens com estoque baixo para reposição.',
    ],
    screenTitle: 'Produtos & Estoque',
    screenSubtitle: 'Exemplo ilustrativo de organização do catálogo',
    metrics: [
      { label: 'Categorias', value: 'Perfumes', detail: 'Cosméticos e moda' },
      { label: 'Disponibilidade', value: 'Em dia', detail: 'Controle unitário' },
      { label: 'Reposição', value: 'Alerta', detail: 'Itens baixos' },
    ],
    rows: [
      { title: 'Fragrância Floral 100ml', meta: 'Categoria: Perfumaria', status: 'Disponível', tone: 'gold' },
      { title: 'Kit Cuidados Diários', meta: 'Categoria: Cosméticos', status: 'Repor em breve', tone: 'rose' },
      { title: 'Colônia Amadeirada', meta: 'Categoria: Perfumaria', status: 'Em estoque', tone: 'neutral' },
    ],
  },
  {
    id: 2,
    label: 'Vendas',
    title: 'Registre vendas e clientes',
    description:
      'Associe cada venda ao cliente correto e escolha entre pagamento à vista ou parcelado/fiado.',
    bullets: [
      'Histórico de pedidos vinculado ao cadastro do cliente.',
      'Registro simples de vendas à vista ou fiadas.',
      'Acompanhamento de parcelas em aberto e quitadas.',
    ],
    screenTitle: 'Vendas & Parcelas',
    screenSubtitle: 'Exemplo ilustrativo de acompanhamento de clientes',
    metrics: [
      { label: 'Atendimento', value: 'Rápido', detail: 'Registro guiado' },
      { label: 'Vendas fiadas', value: 'Visíveis', detail: 'Por cliente' },
      { label: 'Recebimentos', value: 'Parcelas', detail: 'Controle de datas' },
    ],
    rows: [
      { title: 'Venda para cliente cadastrada', meta: 'Pagamento à vista', status: 'Concluída', tone: 'gold' },
      { title: 'Parcela de venda fiada', meta: 'Acompanhamento de vencimento', status: 'A receber', tone: 'rose' },
      { title: 'Pedido de reposição', meta: 'Vinculado ao histórico', status: 'Registrado', tone: 'neutral' },
    ],
  },
  {
    id: 3,
    label: 'Financeiro',
    title: 'Acompanhe receitas e despesas',
    description:
      'Tenha clareza sobre entradas, saídas e recebimentos futuros para planejar suas compras com tranquilidade.',
    bullets: [
      'Registro organizado de receitas de vendas.',
      'Controle separado das despesas do negócio.',
      'Visão clara para equilibrar entradas e saídas.',
    ],
    screenTitle: 'Caixa & Despesas',
    screenSubtitle: 'Exemplo ilustrativo do resumo financeiro',
    metrics: [
      { label: 'Entradas', value: 'Receitas', detail: 'Vendas recebidas' },
      { label: 'Saídas', value: 'Despesas', detail: 'Custos organizados' },
      { label: 'Planejamento', value: 'Fluxo', detail: 'Visão consolidada' },
    ],
    rows: [
      { title: 'Recebimento de venda', meta: 'Entrada registrada no caixa', status: 'Entrada', tone: 'gold' },
      { title: 'Compra de reposição', meta: 'Despesa com produtos', status: 'Saída', tone: 'rose' },
      { title: 'Custo de entrega', meta: 'Despesa operacional', status: 'Organizada', tone: 'neutral' },
    ],
  },
];

export {
  PRIVACY_VERSION, PRIVACY_UPDATED_AT, PRIVACY_CONTACT, PRIVACY_SECTIONS,
} from '../../core/politica/politica-privacidade';
