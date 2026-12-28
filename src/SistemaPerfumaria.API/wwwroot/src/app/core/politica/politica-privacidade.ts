import type { PrivacySection, PrivacyContact } from './politica-privacidade.models';

/**
 * Versão da política aceita no cadastro. Deve ser igual a PoliticaPrivacidade.VersaoAtual
 * da API. Ao mudar o texto da política, altere esta constante e a da API juntas.
 */
export const PRIVACY_VERSION = '2026-12-23';

export const PRIVACY_UPDATED_AT = '23 de dezembro de 2026';

/**
 * Canal oficial para pedidos de titulares (LGPD, art. 18) e dúvidas de privacidade.
 * Preencha antes da publicação. Enquanto estiver vazio, a política orienta o uso do
 * canal de atendimento informado na contratação.
 */
export const PRIVACY_CONTACT: PrivacyContact = {
  name: '',
  email: '',
};

export const PRIVACY_SECTIONS: PrivacySection[] = [
  {
    id: 'papeis',
    title: '1. Quem é responsável pelos dados',
    paragraphs: [
      'Esta Política explica como a Minha Perfumaria trata dados pessoais, em conformidade com a Lei Geral de Proteção de Dados Pessoais (LGPD, Lei nº 13.709/2018).',
      'Os papéis mudam conforme o tipo de dado:',
    ],
    items: [
      'Dados da sua conta (nome, e-mail e senha): a Minha Perfumaria é a controladora, ou seja, decide como esses dados são tratados.',
      'Dados que você cadastra no sistema (clientes, vendas, estoque, despesas e anotações): você é a controladora e a Minha Perfumaria atua como operadora, tratando esses dados apenas para o sistema funcionar e conforme as suas instruções.',
    ],
  },
  {
    id: 'dados',
    title: '2. Quais dados tratamos',
    items: [
      'Conta de acesso: nome, e-mail e senha. A senha é guardada apenas em forma de hash, nunca em texto legível.',
      'Clientes que você cadastra: nome, telefone, e-mail (opcional), nível, observações e o histórico de vendas, parcelas e recebimentos.',
      'Dados do seu negócio: produtos, categorias, marcas, estoque, despesas, anotações e configurações.',
      'Registros de auditoria: quem fez cada ação importante no sistema, o que foi feito e quando, para segurança e rastreabilidade.',
      'Dados técnicos: endereço IP e informações básicas de acesso, usados para a segurança (como limitar tentativas de login em excesso) e pela hospedagem do serviço.',
    ],
    closing: [
      'O sistema não foi feito para coletar dados pessoais sensíveis (como saúde, religião ou origem racial). Evite registrá-los nos campos de observação.',
      'Não usamos cookies de publicidade, rastreamento nem ferramentas de análise de terceiros. A sessão de login e a preferência de tema (claro ou escuro) ficam guardadas apenas no seu navegador.',
    ],
  },
  {
    id: 'finalidades',
    title: '3. Para que usamos os dados e em que base legal',
    items: [
      'Criar a sua conta e permitir o seu acesso: execução do contrato de uso do sistema (LGPD, art. 7º, V).',
      'Guardar e exibir estoque, vendas, recebimentos, despesas e clientes: execução do contrato (art. 7º, V). Quanto aos dados dos seus clientes, a base legal é definida por você, como controladora.',
      'Proteger o sistema, prevenir fraudes e manter o registro de auditoria: legítimo interesse (art. 7º, IX).',
      'Cumprir obrigações legais ou regulatórias e exercer direitos em processos: art. 7º, II e VI.',
    ],
    closing: [
      'Não vendemos dados pessoais e não os usamos para publicidade nem para criar perfis comerciais.',
    ],
  },
  {
    id: 'compartilhamento',
    title: '4. Com quem os dados são compartilhados',
    paragraphs: [
      'Compartilhamos dados apenas com os provedores necessários para o sistema funcionar:',
    ],
    items: [
      'Supabase: banco de dados PostgreSQL, em servidores nos Estados Unidos (região us-east-1).',
      'Render: hospedagem da API do sistema.',
      'Vercel: hospedagem do site e do painel.',
    ],
    closing: [
      'Como parte desses servidores fica fora do Brasil, há transferência internacional de dados. Ela é feita para executar o serviço contratado (LGPD, art. 33, IX), com provedores que publicam medidas de segurança e termos de proteção de dados.',
      'Também podemos compartilhar dados com autoridades quando houver obrigação legal ou ordem judicial.',
      'Recursos opcionais de planos superiores, como a integração com WhatsApp e o agente de IA, podem envolver outros provedores. Antes de ativá-los, esta Política será atualizada e você será avisada. Hoje, as mensagens de WhatsApp do sistema ficam apenas prontas para revisão: o envio acontece por você, no próprio WhatsApp.',
    ],
  },
  {
    id: 'seguranca',
    title: '5. Como protegemos os dados',
    items: [
      'Senhas guardadas em hash e acesso por login com sessão de duração limitada.',
      'Limite de tentativas de login por minuto, para dificultar tentativas de invasão.',
      'Rotas da API protegidas por autenticação e banco de dados com acesso restrito.',
      'Registro de auditoria das ações no sistema, inclusive do acesso técnico de suporte, quando necessário.',
      'Conexão protegida por HTTPS nos serviços de hospedagem.',
    ],
    closing: [
      'Nenhum sistema é totalmente imune a falhas. Se ocorrer um incidente de segurança que possa causar risco ou dano relevante, comunicaremos você e a Autoridade Nacional de Proteção de Dados (ANPD), conforme o art. 48 da LGPD.',
    ],
  },
  {
    id: 'retencao',
    title: '6. Por quanto tempo guardamos os dados',
    paragraphs: [
      'Mantemos os dados enquanto a sua conta estiver ativa. Clientes que já têm vendas registradas não podem ser excluídos, apenas desativados, para preservar o histórico financeiro.',
      'Ao encerrar a conta ou mediante pedido, eliminamos ou anonimizamos os dados, exceto os que precisarmos manter para cumprir obrigação legal ou exercer direitos (LGPD, art. 16).',
    ],
  },
  {
    id: 'direitos',
    title: '7. Seus direitos como titular (LGPD)',
    highlight: true,
    paragraphs: [
      'A LGPD garante a você, a qualquer momento e mediante pedido (art. 18):',
    ],
    items: [
      'confirmação de que tratamos dados seus;',
      'acesso aos dados;',
      'correção de dados incompletos, inexatos ou desatualizados;',
      'anonimização, bloqueio ou eliminação de dados desnecessários, excessivos ou tratados em desconformidade com a lei;',
      'portabilidade dos dados a outro fornecedor, nos termos da regulamentação;',
      'eliminação dos dados tratados com base no seu consentimento;',
      'informação sobre com quem compartilhamos os dados;',
      'informação sobre a possibilidade de não consentir e sobre as consequências da recusa;',
      'revogação do consentimento, quando essa for a base legal;',
      'revisão de decisões tomadas apenas de forma automatizada, quando houver (art. 20).',
    ],
    closing: [
      'Você pode corrigir grande parte dos dados diretamente no sistema. Para os demais pedidos, use o contato da seção 10. A confirmação de tratamento e o acesso aos dados são atendidos de forma imediata, em formato simplificado, ou em até 15 dias, por declaração completa (art. 19).',
      'Se não ficar satisfeita com a resposta, você também pode peticionar à ANPD (www.gov.br/anpd).',
    ],
  },
  {
    id: 'clientes',
    title: '8. Dados dos seus clientes: responsabilidades suas',
    paragraphs: [
      'Ao cadastrar clientes no sistema, você é a controladora desses dados. Por isso:',
    ],
    items: [
      'registre apenas o que for necessário para a sua revenda, como nome, telefone, e-mail e histórico de compras;',
      'tenha uma base legal para usar esses dados e informe os seus clientes sobre isso;',
      'atenda os pedidos dos seus clientes (acesso, correção, eliminação). A Minha Perfumaria ajuda tecnicamente a localizar, corrigir ou excluir os dados quando você solicitar.',
    ],
  },
  {
    id: 'alteracoes',
    title: '9. Alterações nesta Política',
    paragraphs: [
      'Podemos atualizar esta Política para refletir mudanças no sistema ou na lei. Mudanças relevantes serão avisadas no próprio sistema ou por e-mail, e a data no topo mostra a versão em vigor.',
    ],
  },
];
