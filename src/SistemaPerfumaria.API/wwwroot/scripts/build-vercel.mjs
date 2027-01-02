// Build usado pela Vercel. AMBIENTE_SITE escolhe a API: vazio é produção, "homologacao" é homologação.
// Confere o resultado, para um site nunca ir ao ar apontando para a API do outro ambiente.
import { execSync } from 'node:child_process';
import { readdirSync, readFileSync } from 'node:fs';

const APIS = {
  production: 'https://sistema-perfumaria-api.onrender.com',
  staging: 'https://sistema-perfumaria-api-homologacao.onrender.com',
};
const ambiente = process.env.AMBIENTE_SITE ?? '';
const configuracao = { '': 'production', homologacao: 'staging' }[ambiente];
if (!configuracao) throw new Error(`AMBIENTE_SITE "${ambiente}" é desconhecido. Use "homologacao" ou deixe vazio.`);

execSync(`npm run build -- --configuration=${configuracao}`, { stdio: 'inherit' });

const pasta = 'dist/minha-perfumaria-web/browser/';
const codigo = readdirSync(pasta)
  .filter((nome) => nome.endsWith('.js'))
  .map((nome) => readFileSync(pasta + nome, 'utf8'))
  .join('\n');
const proibidas = [...Object.values(APIS).filter((api) => api !== APIS[configuracao]), 'localhost:62673', 'localhost:5280'];

if (!codigo.includes(APIS[configuracao])) throw new Error('O site não aponta para a API deste ambiente.');
for (const api of proibidas) if (codigo.includes(api)) throw new Error(`O site aponta para a API de outro ambiente: ${api}`);
console.log(`Site de ${configuracao} conferido: usa só ${APIS[configuracao]}`);
