import type { PrivacyBlock, PrivacySection } from './politica-privacidade.models';

/**
 * Versão da política aceita no cadastro. Deve ser igual a PoliticaPrivacidade.VersaoAtual
 * da API. Ao mudar o texto da política, altere esta constante e a da API juntas.
 */
export const PRIVACY_VERSION = '2027-01-01';

export const PRIVACY_UPDATED_AT = '1º de janeiro de 2027';

/**
 * Responsável pelo tratamento e canal para pedidos de titulares (LGPD, art. 18).
 * Campo vazio não aparece na política; sem e-mail, ela orienta
 * o uso do canal de atendimento informado na contratação.
 */
const RESPONSAVEL = {
  nome: 'Anderson da Cruz Gomes',
  documento: '',
  email: 'andersondafoice@gmail.com',
  encarregado: 'Anderson da Cruz Gomes',
};

const SEM_EMAIL = 'canal de atendimento informado na contratação do sistema';

const paragrafo = (texto: string): PrivacyBlock => ({ tipo: 'paragrafo', texto });
const subtitulo = (texto: string): PrivacyBlock => ({ tipo: 'subtitulo', texto });
const lista = (...itens: string[]): PrivacyBlock => ({ tipo: 'lista', itens });

/** Lista "rótulo: valor" só com os campos preenchidos. */
const campos = (...pares: [rotulo: string, valor: string][]): PrivacyBlock =>
  lista(...pares.filter(([, valor]) => valor).map(([rotulo, valor]) => `${rotulo}: ${valor}`));

export const PRIVACY_SECTIONS: PrivacySection[] = [
  {
    id: 'secao-1',
    title: '1. Introdução',
    blocks: [
      paragrafo(
        'A Minha Perfumaria valoriza a privacidade, a segurança e a proteção dos dados pessoais de seus usuários, clientes, fornecedores e parceiros comerciais.',
      ),
      paragrafo(
        'Esta Política de Privacidade estabelece as diretrizes para coleta, utilização, armazenamento, processamento, compartilhamento, retenção e eliminação de dados pessoais no âmbito da plataforma Minha Perfumaria.',
      ),
      paragrafo(
        'O tratamento de dados pessoais observará a legislação brasileira aplicável, especialmente:',
      ),
      lista(
        'Lei nº 13.709/2018 — Lei Geral de Proteção de Dados Pessoais (LGPD);',
        'Lei nº 12.965/2014 — Marco Civil da Internet;',
        'Regulamentações e orientações da Autoridade Nacional de Proteção de Dados (ANPD);',
        'Demais normas aplicáveis à prestação de serviços digitais.',
      ),
      paragrafo(
        'A plataforma foi desenvolvida para auxiliar na organização e gestão de atividades comerciais, incluindo controle de estoque, vendas, clientes, fornecedores, recebimentos, despesas e notificações.',
      ),
    ],
  },
  {
    id: 'secao-2',
    title: '2. Identificação do responsável pelo tratamento de dados',
    blocks: [
      campos(
        ['Nome do produto', 'Minha Perfumaria'],
        ['Responsável legal', RESPONSAVEL.nome],
        ['CPF ou CNPJ', RESPONSAVEL.documento],
        ['Canal de privacidade', RESPONSAVEL.email || SEM_EMAIL],
        ['Localização', 'Brasil'],
      ),
      paragrafo(
        'A Minha Perfumaria poderá atuar como controladora ou operadora de dados pessoais, conforme a natureza das atividades realizadas.',
      ),
      subtitulo('2.1. Minha Perfumaria como controladora'),
      paragrafo(
        'A Minha Perfumaria atua como controladora quando determina as finalidades e os meios de tratamento dos dados pessoais necessários às suas próprias atividades, incluindo:',
      ),
      lista(
        'Criação e gerenciamento de contas;',
        'Autenticação e controle de acesso;',
        'Recuperação de senha;',
        'Segurança da plataforma;',
        'Prevenção de fraudes;',
        'Atendimento e suporte técnico;',
        'Gerenciamento de notificações da conta;',
        'Cumprimento de obrigações legais;',
        'Registro de atividades e auditoria.',
      ),
      subtitulo('2.2. Minha Perfumaria como operadora'),
      paragrafo(
        'A Minha Perfumaria atua como operadora quando realiza o tratamento de dados pessoais em nome do usuário responsável pelo negócio.',
      ),
      paragrafo(
        'Nesse caso, o usuário é considerado controlador dos dados cadastrados para a gestão de sua atividade comercial.',
      ),
      paragrafo(
        'A plataforma realiza o tratamento necessário à prestação do serviço, conforme as instruções legítimas do controlador e as disposições da legislação aplicável.',
      ),
    ],
  },
  {
    id: 'dados',
    title: '3. Dados pessoais coletados e tratados',
    blocks: [
      paragrafo(
        'A quantidade e a natureza dos dados tratados dependem das funcionalidades utilizadas.',
      ),
      subtitulo('3.1. Dados de cadastro e autenticação'),
      paragrafo('Podem ser tratados:'),
      lista(
        'Nome completo;',
        'Endereço de e-mail;',
        'Credenciais de acesso;',
        'Identificadores de usuário;',
        'Informações de autenticação;',
        'Códigos de recuperação de senha;',
        'Informações relacionadas às sessões de acesso.',
      ),
      paragrafo(
        'As senhas devem ser armazenadas mediante mecanismos criptográficos de hash adequados, não sendo mantidas em texto legível.',
      ),
      subtitulo('3.2. Dados dos clientes cadastrados'),
      paragrafo('Para permitir a gestão comercial, poderão ser cadastrados:'),
      lista(
        'Nome completo;',
        'Número de telefone;',
        'Endereço de e-mail;',
        'Data de nascimento;',
        'Informações cadastrais;',
        'Histórico de compras;',
        'Produtos adquiridos;',
        'Valores das vendas;',
        'Valores pagos;',
        'Valores pendentes;',
        'Parcelas e vencimentos;',
        'Histórico de pagamentos e recebimentos;',
        'Classificações comerciais;',
        'Observações pertinentes à relação comercial.',
      ),
      paragrafo(
        'Essas informações são utilizadas para auxiliar o usuário na administração de seus clientes e compromissos comerciais.',
      ),
      paragrafo(
        'O usuário deverá assegurar que os dados cadastrados sejam necessários, pertinentes e obtidos de maneira legítima.',
      ),
      subtitulo('3.3. Dados financeiros e comerciais'),
      paragrafo(
        'A plataforma poderá tratar informações relacionadas à operação do negócio, incluindo:',
      ),
      lista(
        'Vendas realizadas;',
        'Receitas;',
        'Despesas;',
        'Custos de aquisição;',
        'Preços de venda;',
        'Valores recebidos;',
        'Valores a receber;',
        'Parcelamentos;',
        'Contas a pagar;',
        'Boletos e respectivos vencimentos;',
        'Situação de pagamentos;',
        'Indicadores financeiros;',
        'Histórico de movimentações.',
      ),
      paragrafo(
        'Essas informações são utilizadas para disponibilizar ferramentas de acompanhamento e organização financeira.',
      ),
      paragrafo(
        'A Minha Perfumaria não atua como instituição financeira e o registro de um pagamento na plataforma não representa, por si só, a efetivação ou compensação bancária da operação.',
      ),
      subtitulo('3.4. Dados de produtos e estoque'),
      paragrafo('Poderão ser tratados:'),
      lista(
        'Nome dos produtos;',
        'Marcas;',
        'Categorias;',
        'Códigos de catálogo;',
        'Quantidades disponíveis;',
        'Quantidades mínimas;',
        'Preços;',
        'Custos;',
        'Entradas e saídas;',
        'Histórico de movimentações;',
        'Informações sobre reposição;',
        'Observações comerciais.',
      ),
      paragrafo(
        'Esses dados são utilizados para permitir o gerenciamento e acompanhamento do estoque.',
      ),
      subtitulo('3.5. Dados de fornecedores e parceiros'),
      paragrafo('A plataforma poderá tratar:'),
      lista(
        'Nome ou razão social;',
        'Nome do contato responsável;',
        'Número de telefone;',
        'Endereço de e-mail;',
        'Categorias de produtos fornecidos;',
        'Informações comerciais;',
        'Avaliações;',
        'Observações sobre o relacionamento comercial.',
      ),
      paragrafo(
        'Quando essas informações permitirem identificar uma pessoa natural, serão tratadas como dados pessoais, nos termos da LGPD.',
      ),
      subtitulo('3.6. Dados de notificações e lembretes'),
      paragrafo(
        'A plataforma poderá utilizar informações cadastradas para gerar notificações relacionadas a:',
      ),
      lista(
        'Boletos próximos do vencimento;',
        'Contas a pagar;',
        'Parcelas próximas do vencimento;',
        'Clientes com pagamentos pendentes;',
        'Pagamentos vencidos;',
        'Produtos com estoque baixo;',
        'Necessidade de reposição de produtos;',
        'Aniversários de clientes;',
        'Eventos relevantes do negócio;',
        'Atualizações e avisos da plataforma.',
      ),
      paragrafo('As notificações possuem finalidade administrativa, operacional e informativa.'),
      paragrafo(
        'A geração de lembretes não representa garantia de recebimento, pagamento ou disponibilidade de produtos.',
      ),
      paragrafo(
        'O usuário permanece responsável pela conferência de suas obrigações e movimentações comerciais.',
      ),
      subtitulo('3.7. Importação de dados em massa'),
      paragrafo(
        'A plataforma poderá disponibilizar funcionalidades para importação de registros comerciais por meio de arquivos estruturados, como CSV.',
      ),
      paragrafo(
        'Os arquivos poderão conter dados pessoais e financeiros necessários ao cadastro de clientes e ao registro de informações comerciais.',
      ),
      paragrafo('O tratamento dessas informações terá como finalidade:'),
      lista(
        'Validar os dados recebidos;',
        'Identificar inconsistências;',
        'Organizar os registros;',
        'Evitar duplicidades, quando aplicável;',
        'Inserir os dados autorizados no sistema.',
      ),
      paragrafo(
        'O usuário deverá verificar a legitimidade dos dados antes de realizar a importação.',
      ),
      paragrafo(
        'Arquivos temporários deverão ser eliminados após o período necessário ao processamento, conforme a política de retenção aplicável.',
      ),
      subtitulo('3.8. Dados técnicos e registros de acesso'),
      paragrafo(
        'Para garantir a segurança e o funcionamento da plataforma, poderão ser coletados:',
      ),
      lista(
        'Endereço IP;',
        'Data e horário de acesso;',
        'Informações do navegador;',
        'Sistema operacional;',
        'Identificadores de sessão;',
        'Registros de autenticação;',
        'Tentativas de acesso;',
        'Eventos de segurança;',
        'Registros de erros;',
        'Informações técnicas necessárias ao funcionamento do serviço.',
      ),
      paragrafo(
        'Esses dados poderão ser utilizados para prevenção de fraudes, investigação de incidentes, manutenção e segurança da informação.',
      ),
      subtitulo('3.9. Registros de auditoria'),
      paragrafo(
        'A plataforma poderá registrar ações relevantes realizadas por usuários autenticados, incluindo:',
      ),
      lista(
        'Criação de registros;',
        'Alteração de informações;',
        'Exclusão ou desativação de registros;',
        'Registro de vendas;',
        'Registro de recebimentos;',
        'Alterações de configurações;',
        'Acessos administrativos;',
        'Operações de importação;',
        'Alterações relevantes em dados financeiros.',
      ),
      paragrafo(
        'Os registros poderão conter a identificação do usuário responsável, a ação realizada e a respectiva data e horário.',
      ),
      paragrafo(
        'A finalidade desses registros é garantir a rastreabilidade, a integridade das informações e a segurança da plataforma.',
      ),
    ],
  },
  {
    id: 'secao-4',
    title: '4. Dados pessoais sensíveis',
    blocks: [
      paragrafo(
        'A Minha Perfumaria não foi desenvolvida para coletar ou armazenar dados pessoais sensíveis, conforme definidos no artigo 5º, inciso II, da LGPD.',
      ),
      paragrafo('O usuário deverá evitar o registro de informações como:'),
      lista(
        'Origem racial ou étnica;',
        'Convicções religiosas;',
        'Opiniões políticas;',
        'Filiação sindical;',
        'Informações sobre saúde;',
        'Informações sobre vida sexual;',
        'Dados genéticos;',
        'Dados biométricos vinculados a uma pessoa natural.',
      ),
      paragrafo(
        'Os campos de observação não deverão ser utilizados para armazenar informações sensíveis, discriminatórias ou sem relação com a atividade comercial.',
      ),
      paragrafo(
        'Caso seja identificado tratamento indevido dessas informações, poderão ser adotadas medidas para restringir, corrigir ou eliminar os registros, observadas as responsabilidades legais aplicáveis.',
      ),
    ],
  },
  {
    id: 'secao-5',
    title: '5. Finalidades e bases legais do tratamento',
    blocks: [
      paragrafo(
        'O tratamento de dados pessoais será realizado de acordo com as hipóteses legais previstas na LGPD.',
      ),
      subtitulo('5.1. Execução de contrato'),
      paragrafo('Fundamentação: artigo 7º, inciso V, da LGPD.'),
      paragrafo('Os dados poderão ser tratados para:'),
      lista(
        'Criar e manter contas;',
        'Disponibilizar funcionalidades contratadas;',
        'Gerenciar autenticação;',
        'Prestar suporte relacionado ao serviço;',
        'Disponibilizar ferramentas de gestão comercial;',
        'Processar informações necessárias à execução do serviço.',
      ),
      subtitulo('5.2. Cumprimento de obrigação legal ou regulatória'),
      paragrafo('Fundamentação: artigo 7º, inciso II, da LGPD.'),
      paragrafo(
        'Os dados poderão ser tratados quando necessário ao cumprimento de obrigações legais, regulatórias ou determinações de autoridades competentes.',
      ),
      subtitulo('5.3. Legítimo interesse'),
      paragrafo('Fundamentação: artigo 7º, inciso IX, da LGPD.'),
      paragrafo(
        'Mediante avaliação de necessidade, proporcionalidade e dos direitos dos titulares, os dados poderão ser utilizados para:',
      ),
      lista(
        'Prevenir fraudes;',
        'Proteger a infraestrutura;',
        'Identificar acessos indevidos;',
        'Investigar incidentes;',
        'Manter registros de segurança;',
        'Aprimorar a estabilidade e a qualidade do serviço.',
      ),
      subtitulo('5.4. Exercício regular de direitos'),
      paragrafo('Fundamentação: artigo 7º, inciso VI, da LGPD.'),
      paragrafo(
        'Os dados poderão ser preservados e utilizados quando necessários ao exercício regular de direitos em processos judiciais, administrativos ou arbitrais.',
      ),
      subtitulo('5.5. Consentimento'),
      paragrafo('Fundamentação: artigo 7º, inciso I, da LGPD.'),
      paragrafo(
        'Quando o consentimento for a base legal adequada, ele deverá ser obtido de maneira livre, informada, inequívoca e vinculada a finalidades determinadas.',
      ),
      paragrafo(
        'O titular poderá revogá-lo por procedimento facilitado, observadas as hipóteses legais de conservação dos dados.',
      ),
      subtitulo('5.6. Dados dos clientes do usuário'),
      paragrafo(
        'O usuário, na condição de controlador dos dados de seus clientes, deverá identificar e observar a base legal adequada para cada finalidade de tratamento.',
      ),
      paragrafo('A disponibilização da plataforma não substitui essa responsabilidade.'),
    ],
  },
  {
    id: 'secao-6',
    title: '6. Notificações e comunicações',
    blocks: [
      paragrafo(
        'A Minha Perfumaria poderá disponibilizar notificações para facilitar o acompanhamento das atividades comerciais e administrativas.',
      ),
      paragrafo('As notificações poderão envolver:'),
      lista(
        'Vencimentos;',
        'Cobranças;',
        'Recebimentos;',
        'Aniversários;',
        'Estoque baixo;',
        'Reposição de produtos;',
        'Segurança da conta;',
        'Recuperação de acesso;',
        'Atualizações importantes do serviço.',
      ),
      paragrafo(
        'As comunicações essenciais ao funcionamento e à segurança da conta poderão ser realizadas independentemente de consentimento, quando amparadas por base legal adequada.',
      ),
      paragrafo(
        'Comunicações opcionais ou promocionais, quando disponibilizadas, deverão respeitar as preferências do titular e as exigências legais aplicáveis.',
      ),
      paragrafo(
        'O usuário deverá assegurar a legitimidade de eventuais comunicações enviadas aos seus próprios clientes.',
      ),
    ],
  },
  {
    id: 'secao-7',
    title: '7. Integração com WhatsApp',
    blocks: [
      paragrafo(
        'A plataforma poderá disponibilizar recursos que facilitem a comunicação entre o usuário, seus clientes e fornecedores.',
      ),
      paragrafo(
        'Quando a funcionalidade consistir na geração de links ou mensagens previamente preenchidas, o envio dependerá da ação do próprio usuário no aplicativo WhatsApp.',
      ),
      paragrafo('Antes do envio, o usuário deverá revisar:'),
      lista(
        'O destinatário;',
        'O conteúdo da mensagem;',
        'Os valores informados;',
        'As datas de vencimento;',
        'Os dados pessoais incluídos.',
      ),
      paragrafo(
        'Ao acessar o WhatsApp, o usuário estará sujeito às políticas e aos termos de privacidade do respectivo provedor.',
      ),
      paragrafo(
        'A Minha Perfumaria não deverá incluir informações pessoais ou financeiras além das necessárias à comunicação pretendida.',
      ),
      paragrafo(
        'Integrações automatizadas futuras dependerão de avaliação específica, atualização desta Política e adoção das medidas legais e técnicas pertinentes.',
      ),
    ],
  },
  {
    id: 'secao-8',
    title: '8. Compartilhamento de dados pessoais',
    blocks: [
      paragrafo('A Minha Perfumaria não comercializa dados pessoais.'),
      paragrafo(
        'O compartilhamento poderá ocorrer quando necessário à prestação dos serviços, à segurança da plataforma ou ao cumprimento de obrigações legais.',
      ),
      subtitulo('8.1. Prestadores de infraestrutura'),
      paragrafo(
        'A plataforma utiliza ou poderá utilizar os seguintes provedores, conforme a infraestrutura efetivamente contratada:',
      ),
      subtitulo('Supabase'),
      paragrafo(
        'Responsável por serviços de banco de dados e infraestrutura relacionada ao armazenamento de informações.',
      ),
      subtitulo('Render'),
      paragrafo('Responsável pela hospedagem e execução da API e dos serviços de backend.'),
      subtitulo('Vercel'),
      paragrafo('Responsável pela hospedagem da aplicação web e disponibilização do frontend.'),
      subtitulo('Brevo'),
      paragrafo(
        'Responsável pelo envio de e-mails da plataforma: códigos de recuperação de senha e, para quem mantém essa opção ligada, o resumo diário de avisos. O resumo pode conter nomes de clientes e fornecedores, valores pendentes, vencimentos, aniversários e situação do estoque.',
      ),
      paragrafo(
        'Os prestadores deverão tratar os dados conforme as finalidades contratadas e as obrigações legais aplicáveis.',
      ),
      subtitulo('8.2. Autoridades públicas'),
      paragrafo(
        'Os dados poderão ser compartilhados com autoridades públicas, órgãos reguladores ou autoridades judiciais quando houver obrigação legal, ordem judicial ou outra hipótese legal que autorize o compartilhamento.',
      ),
      subtitulo('8.3. Suporte técnico'),
      paragrafo('O acesso técnico a informações poderá ocorrer quando necessário para:'),
      lista(
        'Resolver problemas;',
        'Investigar falhas;',
        'Prestar suporte;',
        'Corrigir inconsistências;',
        'Manter a segurança;',
        'Atender solicitações legítimas.',
      ),
      paragrafo(
        'Esse acesso deverá ser restrito às pessoas autorizadas e limitado às informações necessárias.',
      ),
    ],
  },
  {
    id: 'secao-9',
    title: '9. Transferência internacional de dados',
    blocks: [
      paragrafo(
        'A infraestrutura tecnológica utilizada pela Minha Perfumaria poderá envolver o armazenamento ou processamento de dados pessoais em servidores localizados fora do Brasil.',
      ),
      paragrafo(
        'Nessas situações, a transferência internacional deverá observar os artigos 33 a 36 da LGPD e a regulamentação da ANPD, especialmente a Resolução CD/ANPD nº 19/2024.',
      ),
      paragrafo(
        'A transferência deverá estar fundamentada em hipótese legal de tratamento e em mecanismo válido de transferência internacional, conforme o caso.',
      ),
      paragrafo(
        'A Minha Perfumaria deverá adotar as salvaguardas contratuais, técnicas e organizacionais aplicáveis, incluindo cláusulas-padrão contratuais aprovadas pela ANPD quando esse for o mecanismo utilizado.',
      ),
      paragrafo(
        'Os titulares poderão solicitar informações sobre as transferências internacionais e as respectivas garantias por meio do canal de privacidade indicado nesta Política.',
      ),
    ],
  },
  {
    id: 'secao-10',
    title: '10. Segurança da informação',
    blocks: [
      paragrafo(
        'A Minha Perfumaria deverá adotar medidas técnicas e administrativas destinadas a proteger os dados pessoais contra:',
      ),
      lista(
        'Acessos não autorizados;',
        'Vazamentos;',
        'Perdas;',
        'Alterações indevidas;',
        'Destruição;',
        'Fraudes;',
        'Compartilhamento indevido;',
        'Tratamentos ilícitos.',
      ),
      paragrafo('Entre as medidas de segurança aplicáveis à plataforma estão:'),
      lista(
        'Autenticação de usuários;',
        'Controle de acesso;',
        'Proteção de senhas;',
        'Validação de dados;',
        'Restrição de acesso às rotas da API;',
        'Controle de permissões;',
        'Limitação de tentativas de autenticação;',
        'Comunicação por HTTPS;',
        'Validação de tokens de acesso;',
        'Registros de auditoria;',
        'Monitoramento de eventos de segurança;',
        'Atualização e manutenção de componentes;',
        'Restrição de acesso administrativo.',
      ),
      paragrafo(
        'O acesso aos dados deverá observar o princípio do menor privilégio, limitando-se às pessoas e aos serviços que necessitem dessas informações.',
      ),
      paragrafo(
        'Apesar da adoção de medidas de segurança, nenhum ambiente digital é totalmente livre de riscos.',
      ),
    ],
  },
  {
    id: 'secao-11',
    title: '11. Incidentes de segurança',
    blocks: [
      paragrafo(
        'A Minha Perfumaria manterá procedimentos destinados à identificação, contenção, investigação e tratamento de incidentes de segurança.',
      ),
      paragrafo(
        'Quando um incidente puder acarretar risco ou dano relevante aos titulares, serão adotadas as providências previstas no artigo 48 da LGPD e na regulamentação da ANPD.',
      ),
      paragrafo(
        'Quando atuar como controladora, a Minha Perfumaria realizará as comunicações legalmente exigidas à ANPD e aos titulares afetados, observados os prazos regulamentares.',
      ),
      paragrafo(
        'Quando atuar como operadora, comunicará o incidente ao controlador responsável sem demora injustificada, fornecendo as informações necessárias para avaliação e cumprimento das obrigações legais.',
      ),
    ],
  },
  {
    id: 'secao-12',
    title: '12. Cookies e armazenamento local',
    blocks: [
      paragrafo(
        'A plataforma poderá utilizar mecanismos de armazenamento no navegador necessários ao funcionamento do serviço, incluindo:',
      ),
      lista(
        'Manutenção da sessão de autenticação;',
        'Preferência de tema claro ou escuro;',
        'Configurações de interface;',
        'Preferências de funcionamento.',
      ),
      paragrafo(
        'A Minha Perfumaria não utiliza, conforme sua configuração atual, cookies destinados à publicidade comportamental ou ao rastreamento publicitário.',
      ),
      paragrafo(
        'Caso sejam incorporadas novas tecnologias de rastreamento ou ferramentas de análise que alterem essa condição, esta Política deverá ser atualizada e os mecanismos de transparência e consentimento aplicáveis deverão ser implementados.',
      ),
      paragrafo(
        'O usuário poderá gerenciar os dados armazenados no navegador por meio das configurações do próprio navegador.',
      ),
      paragrafo(
        'A exclusão desses dados poderá afetar a sessão de acesso ou determinadas preferências.',
      ),
    ],
  },
  {
    id: 'secao-13',
    title: '13. Armazenamento e retenção de dados',
    blocks: [
      paragrafo(
        'Os dados pessoais serão mantidos pelo período necessário ao cumprimento das finalidades para as quais foram coletados.',
      ),
      paragrafo('A retenção poderá considerar:'),
      lista(
        'A duração da conta;',
        'A execução do contrato;',
        'A necessidade de manutenção do histórico comercial;',
        'O cumprimento de obrigações legais;',
        'A prevenção de fraudes;',
        'O exercício regular de direitos;',
        'Os prazos legais aplicáveis.',
      ),
      subtitulo('13.1. Histórico de vendas e recebimentos'),
      paragrafo(
        'Registros vinculados a vendas, pagamentos e movimentações financeiras poderão ser preservados quando houver fundamento legal para sua conservação.',
      ),
      paragrafo(
        'A desativação de um cliente poderá ser utilizada para impedir novas operações sem comprometer registros históricos cuja manutenção seja necessária.',
      ),
      paragrafo(
        'A existência de histórico comercial não impede o exercício dos direitos previstos na LGPD.',
      ),
      paragrafo(
        'Pedidos de eliminação serão avaliados conforme a finalidade do tratamento e as hipóteses legais de conservação.',
      ),
      subtitulo('13.2. Encerramento da conta'),
      paragrafo(
        'Após o encerramento da conta, os dados pessoais serão eliminados ou anonimizados quando não houver fundamento legal para sua conservação.',
      ),
      paragrafo('Poderão ser mantidos dados estritamente necessários:'),
      lista(
        'Ao cumprimento de obrigação legal ou regulatória;',
        'Ao exercício regular de direitos;',
        'À prevenção e investigação de fraudes, quando legalmente cabível;',
        'Às demais hipóteses previstas na legislação.',
      ),
      paragrafo(
        'Eventuais cópias de segurança deverão seguir ciclos de retenção e descarte compatíveis com as finalidades e obrigações legais.',
      ),
    ],
  },
  {
    id: 'direitos',
    title: '14. Direitos dos titulares de dados',
    highlight: true,
    blocks: [
      paragrafo('Nos termos do artigo 18 da LGPD, o titular poderá solicitar:'),
      lista(
        'Confirmação da existência de tratamento de seus dados pessoais;',
        'Acesso aos dados pessoais;',
        'Correção de dados incompletos, inexatos ou desatualizados;',
        'Anonimização, bloqueio ou eliminação de dados desnecessários, excessivos ou tratados irregularmente;',
        'Portabilidade dos dados, conforme regulamentação aplicável;',
        'Eliminação de dados tratados com consentimento, ressalvadas as hipóteses legais de conservação;',
        'Informações sobre entidades públicas e privadas com as quais os dados foram compartilhados;',
        'Informações sobre a possibilidade de não fornecer consentimento e suas consequências;',
        'Revogação do consentimento;',
        'Oposição ao tratamento realizado em desconformidade com a legislação, nas hipóteses legais;',
        'Solicitação de revisão de decisões tomadas unicamente com base em tratamento automatizado, quando aplicável.',
      ),
      paragrafo(
        'Os direitos poderão ser exercidos gratuitamente, mediante solicitação ao canal de privacidade.',
      ),
      paragrafo(
        'Para proteger os dados pessoais, poderá ser solicitada a confirmação da identidade do requerente, de maneira proporcional e segura.',
      ),
      paragrafo(
        'As solicitações serão atendidas nos prazos e condições previstos na legislação aplicável.',
      ),
      paragrafo(
        'A confirmação de tratamento e o acesso aos dados poderão ser fornecidos imediatamente, em formato simplificado, ou mediante declaração completa, no prazo legal de até 15 dias, conforme o artigo 19 da LGPD.',
      ),
      paragrafo(
        'O titular também poderá apresentar petição à Autoridade Nacional de Proteção de Dados, observados os procedimentos aplicáveis.',
      ),
    ],
  },
  {
    id: 'secao-15',
    title: '15. Dados pessoais dos clientes cadastrados',
    blocks: [
      paragrafo(
        'O usuário responsável pelo negócio é responsável pelos dados pessoais que cadastra na plataforma, quando atuar como controlador.',
      ),
      paragrafo('São responsabilidades do usuário:'),
      lista(
        'Coletar apenas os dados necessários;',
        'Utilizar bases legais adequadas;',
        'Informar os titulares sobre o tratamento;',
        'Manter os dados atualizados;',
        'Evitar informações excessivas ou sensíveis;',
        'Restringir o acesso às pessoas autorizadas;',
        'Proteger suas credenciais de acesso;',
        'Atender às solicitações dos titulares;',
        'Respeitar os direitos previstos na LGPD;',
        'Comunicar incidentes de segurança quando legalmente exigido;',
        'Utilizar os dados exclusivamente para finalidades legítimas.',
      ),
      paragrafo(
        'A Minha Perfumaria prestará o suporte técnico necessário ao controlador para atendimento das solicitações relacionadas aos dados tratados pela plataforma, conforme suas obrigações legais e contratuais.',
      ),
    ],
  },
  {
    id: 'secao-16',
    title: '16. Dados de crianças e adolescentes',
    blocks: [
      paragrafo(
        'A plataforma é destinada à gestão de atividades comerciais por pessoas legalmente aptas a utilizar o serviço.',
      ),
      paragrafo(
        'O tratamento de dados pessoais de crianças e adolescentes deverá observar o seu melhor interesse e as disposições do artigo 14 da LGPD.',
      ),
      paragrafo(
        'O usuário não deverá cadastrar dados de crianças ou adolescentes sem verificar a existência de base legal adequada e o cumprimento dos requisitos aplicáveis.',
      ),
    ],
  },
  {
    id: 'secao-17',
    title: '17. Decisões automatizadas e classificações comerciais',
    blocks: [
      paragrafo(
        'A plataforma poderá utilizar regras de negócio para organizar informações, gerar indicadores e identificar situações comerciais, incluindo:',
      ),
      lista(
        'Valores pendentes;',
        'Atrasos de pagamento;',
        'Vencimentos;',
        'Classificações comerciais;',
        'Limites de crédito;',
        'Situações de estoque;',
        'Alertas administrativos.',
      ),
      paragrafo('Essas funcionalidades possuem finalidade de apoio à gestão.'),
      paragrafo(
        'Quando houver decisões tomadas unicamente com base em tratamento automatizado de dados pessoais que afetem os interesses dos titulares, serão observados os direitos previstos no artigo 20 da LGPD.',
      ),
      paragrafo(
        'O usuário responsável pelo negócio deverá avaliar a adequação das decisões comerciais realizadas com auxílio da plataforma, evitando práticas discriminatórias ou abusivas.',
      ),
    ],
  },
  {
    id: 'secao-18',
    title: '18. Uso de inteligência artificial',
    blocks: [
      paragrafo(
        'Caso sejam disponibilizadas funcionalidades de inteligência artificial, o tratamento de dados deverá observar as finalidades informadas, a necessidade, a transparência e as demais exigências legais.',
      ),
      paragrafo(
        'Antes da disponibilização de recursos que envolvam novos provedores ou novas finalidades de tratamento, a Política de Privacidade deverá ser atualizada.',
      ),
      paragrafo(
        'Dados pessoais não deverão ser utilizados para treinamento de modelos externos de inteligência artificial sem fundamento legal adequado e transparência aos titulares.',
      ),
    ],
  },
  {
    id: 'secao-19',
    title: '19. Responsabilidades dos usuários',
    blocks: [
      paragrafo('O usuário deverá utilizar a plataforma de maneira legítima e responsável.'),
      paragrafo('É vedado:'),
      lista(
        'Cadastrar informações obtidas ilegalmente;',
        'Compartilhar credenciais de acesso indevidamente;',
        'Utilizar dados para discriminação;',
        'Realizar consultas sem autorização;',
        'Utilizar a plataforma para fraudes;',
        'Inserir dados pessoais excessivos;',
        'Tentar acessar informações de outros usuários;',
        'Comprometer a segurança ou a integridade do sistema;',
        'Utilizar os dados para finalidades incompatíveis com aquelas informadas aos titulares.',
      ),
      paragrafo(
        'O usuário deverá comunicar suspeitas de acesso indevido ou comprometimento de sua conta.',
      ),
    ],
  },
  {
    id: 'secao-20',
    title: '20. Princípios de proteção de dados',
    blocks: [
      paragrafo(
        'O tratamento de dados pessoais deverá observar os princípios previstos no artigo 6º da LGPD, incluindo:',
      ),
      lista(
        'Finalidade;',
        'Adequação;',
        'Necessidade;',
        'Livre acesso;',
        'Qualidade dos dados;',
        'Transparência;',
        'Segurança;',
        'Prevenção;',
        'Não discriminação;',
        'Responsabilização e prestação de contas.',
      ),
    ],
  },
  {
    id: 'secao-21',
    title: '21. Alterações nesta Política de Privacidade',
    blocks: [
      paragrafo('Esta Política poderá ser atualizada para refletir:'),
      lista(
        'Alterações legislativas;',
        'Regulamentações da ANPD;',
        'Novas funcionalidades;',
        'Mudanças na infraestrutura;',
        'Alterações nos procedimentos de segurança;',
        'Inclusão ou substituição de prestadores de serviços;',
        'Novas finalidades de tratamento.',
      ),
      paragrafo(
        'Alterações relevantes serão comunicadas por meios adequados, como avisos no sistema ou comunicação por e-mail.',
      ),
      paragrafo(
        'Quando necessário, será solicitado novo consentimento para tratamentos que dependam dessa base legal.',
      ),
      paragrafo(
        'A versão vigente estará disponível na plataforma, acompanhada da respectiva data de atualização.',
      ),
    ],
  },
  {
    id: 'contato',
    title: '22. Contato e atendimento aos titulares',
    blocks: [
      paragrafo(
        'Para esclarecer dúvidas, exercer direitos ou comunicar questões relacionadas à proteção de dados pessoais, entre em contato pelo canal oficial:',
      ),
      campos(
        ['Responsável pelo tratamento', RESPONSAVEL.nome],
        ['E-mail de privacidade', RESPONSAVEL.email || SEM_EMAIL],
        ['Encarregado pelo tratamento de dados', RESPONSAVEL.encarregado],
      ),
      paragrafo(
        'Também é possível obter informações sobre proteção de dados junto à Autoridade Nacional de Proteção de Dados:',
      ),
      paragrafo('https://www.gov.br/anpd'),
    ],
  },
  {
    id: 'secao-23',
    title: '23. Disposições finais',
    blocks: [
      paragrafo(
        'A Minha Perfumaria compromete-se a adotar práticas de tratamento de dados pessoais compatíveis com a legislação brasileira e com os princípios de segurança, transparência e privacidade.',
      ),
      paragrafo(
        'A utilização da plataforma pressupõe a ciência desta Política de Privacidade, sem prejuízo da obtenção de consentimento específico quando legalmente necessário.',
      ),
      paragrafo(
        'Esta Política não limita os direitos assegurados aos titulares pela legislação aplicável.',
      ),
      subtitulo('Minha Perfumaria'),
      paragrafo('Organização, praticidade e elegância na gestão do seu negócio.'),
    ],
  },
];
