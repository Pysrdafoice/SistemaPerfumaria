// Verificação de ponta a ponta da Etapa 9 no navegador: cadastro, confirmação, login, avisos e resumo diário.
// Inicia a API em Testing (banco próprio, e-mail simulado), serve dist/testes e dirige o Chrome sem janela.
// Uso: PERFUMARIA_TESTES_PG definida, API compilada e "npm run e2e". CHROME indica outro navegador.
import { spawn, execFileSync } from 'node:child_process';
import { createReadStream, existsSync, mkdtempSync, openSync, readFileSync, statSync, writeFileSync } from 'node:fs';
import http from 'node:http';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const RAIZ = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const PASTA_API = path.resolve(RAIZ, '..');
const DLL = path.join(PASTA_API, 'bin/Debug/net10.0/SistemaPerfumaria.API.dll');
const WEB = path.join(RAIZ, 'dist/testes/browser');
const API = 'http://localhost:5280';
const SITE = 'http://localhost:4280';
const SAIDA = mkdtempSync(path.join(tmpdir(), 'perfumaria-e2e-'));
const SEGREDO = 'segredo-da-homologacao-somente-de-teste';
const AGENDADOR = 'segredo-do-agendador-somente-de-teste-1';
const SENHA = 'senha-ficticia-123';
const CHROME = [
  process.env.CHROME,
  'C:/Program Files/Google/Chrome/Application/chrome.exe',
  'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',
  '/usr/bin/google-chrome',
  '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome',
].find((c) => c && existsSync(c));

const servidor = process.env.PERFUMARIA_TESTES_PG;
if (!servidor) throw new Error('Defina PERFUMARIA_TESTES_PG com um PostgreSQL local.');
if (!CHROME) throw new Error('Chrome não encontrado. Informe o caminho em CHROME.');
for (const [nome, caminho] of [['a API (dotnet build)', DLL], ['o site (npm run e2e)', WEB]])
  if (!existsSync(caminho)) throw new Error(`Compile ${nome} antes.`);

const ambiente = {
  ...process.env,
  ASPNETCORE_ENVIRONMENT: 'Testing',
  ASPNETCORE_URLS: API,
  ConnectionStrings__ConexaoPadrao: `${servidor};Database=perfumaria_teste_e2e`,
  Jwt__Key: 'chave-usada-somente-nos-testes-0123456789',
  Cors__OrigensPermitidas__0: SITE,
  Frontend__BaseUrl: SITE,
  Homologacao__Segredo: SEGREDO,
  Notificacoes__Habilitado: 'true',
  Notificacoes__SegredoAgendador: AGENDADOR,
  DadosDeTeste__Senha: SENHA,
};

const dormir = (ms) => new Promise((r) => setTimeout(r, ms));
let falhas = 0;
const conferir = (nome, certo, detalhe = '') => {
  if (!certo) falhas++;
  console.log(certo ? 'OK   ' : 'FALHA', nome, certo ? '' : detalhe);
};

const processos = [];
const TIPOS = { '.js': 'text/javascript', '.css': 'text/css', '.html': 'text/html', '.svg': 'image/svg+xml' };
const site = http
  .createServer((pedido, resposta) => {
    let arquivo = path.join(WEB, new URL(pedido.url, SITE).pathname);
    if (!existsSync(arquivo) || statSync(arquivo).isDirectory()) arquivo = path.join(WEB, 'index.html');
    resposta.setHeader('content-type', TIPOS[path.extname(arquivo)] ?? 'application/octet-stream');
    createReadStream(arquivo).pipe(resposta);
  })
  .listen(4280, 'localhost');
const encerrar = (codigo) => {
  for (const processo of processos) processo.kill();
  site.close();
  process.exit(codigo);
};
setTimeout(() => {
  console.log('Tempo esgotado.');
  encerrar(2);
}, 100_000);

/** Cada chamada usa um "IP" diferente, para o limite por IP não atingir o próprio teste. */
const ip = () => crypto.randomUUID();
const homologar = async (metodo, rota, corpo) =>
  (
    await fetch(`${API}/api/homologacao/${rota}`, {
      method: metodo,
      headers: { 'X-Homologacao-Segredo': SEGREDO, 'CF-Connecting-IP': ip(), 'Content-Type': 'application/json' },
      body: corpo && JSON.stringify(corpo),
    })
  ).json();
const tokenDe = async (email) => {
  for (let i = 0; i < 20; i++) {
    const [mensagem] = await homologar('GET', `emails?para=${encodeURIComponent(email)}`);
    if (mensagem) return mensagem.texto.match(/confirmar-email#token=([\w-]+)/)[1];
    await dormir(150);
  }
  throw new Error(`Nenhum e-mail simulado para ${email}.`);
};

try {
  execFileSync('dotnet', [DLL, '--dados-de-teste', 'recriar'], { cwd: PASTA_API, env: ambiente, stdio: 'pipe' });
  const log = openSync(path.join(SAIDA, 'api.log'), 'w');
  processos.push(spawn('dotnet', [DLL], { cwd: PASTA_API, env: ambiente, stdio: ['ignore', log, log] }));
  processos.push(
    spawn(CHROME, ['--headless=new', '--remote-debugging-port=9334', `--user-data-dir=${SAIDA}/perfil`, '--window-size=1100,900', 'about:blank'], {
      stdio: 'ignore',
    }),
  );

  let alvo;
  for (let i = 0; i < 80 && !alvo; i++) {
    await dormir(250);
    alvo = await fetch('http://127.0.0.1:9334/json').then((r) => r.json()).then((l) => l.find((t) => t.type === 'page')).catch(() => null);
  }
  for (let i = 0; i < 80 && !(await fetch(`${API}/health`).then((r) => r.ok).catch(() => false)); i++) await dormir(250);

  // ---- Controle do navegador ----
  const canal = new WebSocket(alvo.webSocketDebuggerUrl);
  await new Promise((r) => (canal.onopen = r));
  let numero = 0;
  let resposta = null; // Resposta simulada: { rota, status, corpo }.
  const espera = new Map();
  const destinos = new Set();
  const comando = (method, params = {}) =>
    new Promise((r) => {
      espera.set(++numero, r);
      canal.send(JSON.stringify({ id: numero, method, params }));
    });
  canal.onmessage = ({ data }) => {
    const m = JSON.parse(data);
    if (m.id) return espera.get(m.id)?.(m);
    if (m.method === 'Runtime.exceptionThrown') conferir('sem erro de JavaScript', false, JSON.stringify(m.params.exceptionDetails).slice(0, 400));
    if (m.method !== 'Fetch.requestPaused') return;
    const { requestId, request } = m.params;
    if (!request.url.startsWith('data:')) destinos.add(new URL(request.url).origin);
    if (resposta && request.method === 'POST' && request.url.endsWith(resposta.rota))
      return comando('Fetch.fulfillRequest', {
        requestId,
        responseCode: resposta.status,
        responseHeaders: [
          { name: 'Access-Control-Allow-Origin', value: SITE },
          { name: 'Content-Type', value: 'application/json' },
        ],
        body: Buffer.from(JSON.stringify(resposta.corpo)).toString('base64'),
      });
    const headers = Object.entries(request.headers).map(([name, value]) => ({ name, value }));
    comando('Fetch.continueRequest', {
      requestId,
      ...(request.url.startsWith(API) && { headers: [...headers, { name: 'CF-Connecting-IP', value: ip() }] }),
    });
  };
  const js = async (codigo) =>
    (await comando('Runtime.evaluate', { expression: codigo, awaitPromise: true, returnByValue: true })).result?.result?.value;
  const texto = async () => (await js('document.body.innerText')) ?? '';
  const caminho = () => js('location.pathname + location.hash');
  const ate = async (condicao, limite = 8000) => {
    for (let i = 0; i < limite / 100; i++) {
      if (await condicao()) return true;
      await dormir(100);
    }
    return false;
  };
  const ve = (regra) => ate(async () => regra.test(await texto()));
  const ir = async (rota) => {
    await comando('Page.navigate', { url: 'about:blank' });
    await comando('Page.navigate', { url: SITE + rota });
    await ate(() => js("!!document.querySelector('app-root') && !document.querySelector('.tela-carregamento')"));
  };
  const elemento = (seletor) => `document.querySelector(${JSON.stringify(seletor)})`;
  const clicar = async (seletor) => {
    await ate(() => js(`!!${elemento(seletor)}`), 3000);
    await js(`${elemento(seletor)}?.click()`);
  };
  const clicarTexto = (rotulo) =>
    js(`[...document.querySelectorAll('button')].find((e) => e.textContent.trim() === ${JSON.stringify(rotulo)})?.click()`);
  const preencher = async (seletor, valor) => {
    await ate(() => js(`!!${elemento(seletor)}`), 3000);
    await js(`(() => { const e = ${elemento(seletor)}; if (!e) return; e.value = ${JSON.stringify(valor)}; e.dispatchEvent(new Event('input', { bubbles: true })); })()`);
  };
  const foto = async (nome) =>
    writeFileSync(path.join(SAIDA, `${nome}.png`), Buffer.from((await comando('Page.captureScreenshot')).result.data, 'base64'));
  const entrar = async (email, senha = SENHA) => {
    await js('sessionStorage.clear()');
    await ir('/login');
    await preencher('#email', email);
    await preencher('#senha', senha);
    await clicar('form button[type=submit]');
  };
  const noPainel = () => ate(async () => (await caminho())?.startsWith('/painel'));
  const semRolagemLateral = () => js('document.documentElement.scrollWidth <= innerWidth');
  const larguraDeCelular = (ligada) =>
    ligada
      ? comando('Emulation.setDeviceMetricsOverride', { width: 375, height: 740, deviceScaleFactor: 1, mobile: true })
      : comando('Emulation.clearDeviceMetricsOverride');
  await comando('Page.enable');
  await comando('Runtime.enable');
  await comando('Fetch.enable');
  // O navegador fica em outro fuso de propósito: as telas mostram sempre Brasília.
  await comando('Emulation.setTimezoneOverride', { timezoneId: 'Asia/Tokyo' });

  // Sem isto, o site seguiria o tema do computador de quem roda a verificação.
  await comando('Emulation.setEmulatedMedia', { features: [{ name: 'prefers-color-scheme', value: 'light' }] });

  // ---- Cadastro e confirmação ----
  const email = 'nova-conta@exemplo.test';
  const senha = 'outra-senha-ficticia-1';
  await ir('/');
  await clicarTexto('Criar conta');
  await ate(() => js("!!document.querySelector('[formcontrolname=privacyAccepted]')"), 3000);
  await preencher('[formcontrolname=name]', 'Nova Conta');
  await preencher('[formcontrolname=email]', email);
  await preencher('[formcontrolname=password]', senha);
  await clicar('[formcontrolname=privacyAccepted]');
  await js("document.querySelector('[formcontrolname=privacyAccepted]').closest('form').requestSubmit()");
  conferir('cadastro leva à confirmação pendente', await ve(/Enviamos um link de confirmação para nova-conta@exemplo\.test/), await texto());
  conferir('cadastro não inicia sessão', !(await js("sessionStorage.getItem('minha_perfumaria_token')")));
  await foto('1-pendente-claro');

  await entrar(email, senha);
  conferir('login bloqueado antes de confirmar', await ve(/ainda não foi confirmada/), await texto());

  await ir('/confirmar-email#token=inventado');
  await clicar('.acoes button');
  conferir('token inválido', await ve(/Link inválido/), await texto());
  // A expiração em si é testada na API. Aqui interessa a tela, e esperar 30 minutos não é opção.
  resposta = { rota: '/confirmar-email', status: 400, corpo: { codigo: 'token_expirado', detail: 'O link vale só por 30 minutos.' } };
  await ir('/confirmar-email#token=vencido');
  await clicar('.acoes button');
  conferir('token expirado', await ve(/Este link expirou/), await texto());
  resposta = null;

  const token = await tokenDe(email);
  await ir(`/confirmar-email#token=${token}`);
  await clicar('.acoes button');
  conferir('link do e-mail confirma a conta', await ve(/E-mail confirmado/), await texto());
  await ir(`/confirmar-email#token=${token}`);
  await clicar('.acoes button');
  conferir('link não serve duas vezes', await ve(/já foi utilizado/), await texto());
  await entrar(email, senha);
  conferir('login liberado', await noPainel(), await texto());

  // ---- Reenvio, com a conta fictícia que nunca confirmou ----
  const pendente = 'nao-verificada@homologacao.test';
  await js('sessionStorage.clear()');
  await ir('/verifique-seu-email');
  await preencher('#email', pendente);
  await clicar('form button');
  conferir('reenvio responde sem revelar se a conta existe', await ve(/Se houver um cadastro aguardando/), await texto());
  await ir(`/confirmar-email#token=${await tokenDe(pendente)}`);
  await clicar('.acoes button');
  conferir('link reenviado confirma a conta', await ve(/E-mail confirmado/), await texto());

  // ---- Resumo diário pela execução manual ----
  const amanha = new Date(Date.now() - 3 * 3600e3 + 86400e3).toISOString().slice(0, 10);
  const resumo = (hora) => homologar('POST', 'resumo-diario', { horarioBrasilia: `${amanha}T${hora}` });
  conferir('08:04 não envia', (await resumo('08:04')).simulados === 0);
  const as0805 = await resumo('08:05');
  conferir('08:05 simula os resumos e não envia de verdade', as0805.simulados >= 2 && as0805.enviados === 0, JSON.stringify(as0805));
  conferir('08:06 não repete', (await resumo('08:06')).simulados === 0);

  // ---- Notificações, preferências e painel ----
  await entrar('verificada@homologacao.test');
  await noPainel();
  const abrir = (rota) => js(`history.pushState({}, '', '${rota}'); dispatchEvent(new PopStateEvent('popstate'))`);
  await abrir('/painel/notificacoes');
  for (const aviso of ['Marca Boleto vencido Conta-1', 'Perfume Sem Estoque Conta-1', 'Cliente Aniversariante Conta-1'])
    conferir(`Central mostra "${aviso}"`, await ve(new RegExp(aviso)), await texto());
  conferir('Central não mostra outra conta', !/Conta-[2-5]/.test(await texto()));
  await foto('2-central-claro');

  await abrir('/painel/configuracoes/notificacoes');
  const [ano, mes, dia] = amanha.split('-');
  const painel = () => js("document.querySelector('app-historico-resumos')?.innerText ?? ''");
  conferir('painel mostra o resumo simulado às 08:05 de Brasília',
    await ate(async () => new RegExp(`Simulado\\s+${dia}/${mes}/${ano} às 08:05`).test(await painel())), await painel());
  const caixa = "document.querySelector('app-configuracoes-notificacoes input[type=checkbox]')";
  const antes = await js(`${caixa}.checked`);
  await js(`${caixa}.click()`);
  await js(`${caixa}.closest('form')?.requestSubmit()`);
  await dormir(1200);
  await abrir('/painel/notificacoes');
  await ve(/Central de Notificações/);
  await abrir('/painel/configuracoes/notificacoes');
  await ate(() => js(`!!${caixa}`));
  conferir('preferência continua salva ao voltar', (await js(`${caixa}.checked`)) === !antes);

  conferir('tema claro', await js("document.documentElement.dataset.tema !== 'escuro'"));
  await clicar('app-alternar-tema button');
  conferir('tema escuro', await ate(() => js("document.documentElement.dataset.tema === 'escuro'"), 2000));
  await js("document.querySelector('app-historico-resumos').scrollIntoView({ block: 'center' })");
  await dormir(300);
  await foto('3-painel-escuro');
  await larguraDeCelular(true);
  await dormir(300);
  conferir('painel sem rolagem lateral no celular', await semRolagemLateral());
  await foto('4-painel-celular');
  await js('sessionStorage.clear()');
  await ir('/verifique-seu-email');
  conferir('confirmação sem rolagem lateral no celular', await semRolagemLateral());
  await foto('5-pendente-celular-escuro');
  await larguraDeCelular(false);

  // ---- Isolamento e segredos ----
  conferir('o site só fala com a API de teste', [...destinos].every((d) => d === SITE || d === API), [...destinos].join());
  const execucoes = await (await fetch(`${API}/api/agendador/execucoes`, { headers: { 'X-Agendador-Segredo': AGENDADOR } })).json();
  conferir('monitoramento registra as 3 execuções manuais', execucoes.filter((e) => e.origem === 3).length === 3, JSON.stringify(execucoes));
  const registro = readFileSync(path.join(SAIDA, 'api.log'), 'utf8');
  conferir('log sem token, senha, segredo ou endereço', ![token, senha, SENHA, SEGREDO, AGENDADOR, email].some((s) => registro.includes(s)));
} catch (erro) {
  falhas++;
  console.log('ERRO', erro.stderr?.toString().slice(0, 1500) || erro);
}
console.log(falhas ? `${falhas} falha(s).` : 'Tudo certo.', `Capturas e log em ${SAIDA}`);
encerrar(falhas ? 1 : 0);
