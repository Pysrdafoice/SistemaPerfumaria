import { DestroyRef, Directive, ElementRef, NgZone, effect, inject, input } from '@angular/core';

/** Tamanho original de assets/manequim.webp e o ponto do bico do frasco nessa imagem. */
const IMAGEM_LARGURA = 355;
const IMAGEM_ALTURA = 902;
const BICO_X = 72;
const BICO_Y = 172;

/** Um borrifo automático a cada 4 segundos, sincronizado com o reflexo de verniz do CSS. */
const CICLO_MS = 4000;
/** Evita rajadas seguidas quando o mouse entra e sai rápido da manequim. */
const INTERVALO_INTERACAO_MS = 900;

type Tom = 'ouro' | 'perola' | 'rose';

interface Particula {
  x: number;
  y: number;
  vx: number;
  vy: number;
  tamanho: number;
  vida: number;
  vidaMaxima: number;
  petala: boolean;
  rotacao: number;
  giro: number;
  tom: Tom;
}

interface Anel {
  x: number;
  y: number;
  raioMaximo: number;
  vida: number;
  vidaMaxima: number;
}

const CORES: Record<Tom, string> = {
  ouro: '214, 182, 122',
  perola: '253, 248, 245',
  rose: '219, 166, 180',
};

/**
 * Efeito "Combo Ideal" da manequim da landing page:
 * 1) borrifo dourado saindo do bico do frasco a cada 4s;
 * 2) reflexo de verniz acetinado cruzando só o corpo da manequim (máscara com a própria imagem);
 * 3) clique ou passagem do mouse disparam uma borrifada extra imediata.
 *
 * Roda fora do Angular, pausa quando a manequim sai da tela ou a aba fica oculta
 * e não anima nada quando o sistema pede movimento reduzido.
 */
@Directive({
  selector: '[mpBorrifoManequim]',
  standalone: true,
})
export class BorrifoManequimDirective {
  /** Liga o efeito; desligado, a manequim fica como imagem estática. */
  readonly ativo = input(false, { alias: 'mpBorrifoManequim' });

  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef).nativeElement;
  private readonly zona = inject(NgZone);

  private canvas: HTMLCanvasElement | null = null;
  private brilho: HTMLDivElement | null = null;
  private contexto: CanvasRenderingContext2D | null = null;
  private observadorTamanho: ResizeObserver | null = null;
  private observadorVisivel: IntersectionObserver | null = null;
  private quadro = 0;
  private visivel = true;
  private ultimoQuadro = 0;
  private inicioCiclo = 0;
  private ultimoCiclo = -1;
  private ultimaInteracao = 0;
  private largura = 0;
  private altura = 0;
  private bico = { x: 0, y: 0, escala: 1 };
  private readonly particulas: Particula[] = [];
  private readonly aneis: Anel[] = [];

  private readonly aoClicar = () => this.borrifarAgora();
  private readonly aoPassarMouse = () => this.borrifarAgora();
  private readonly aoMudarAba = () => this.agendar();

  constructor() {
    effect(() => (this.ativo() ? this.ligar() : this.desligar()));
    inject(DestroyRef).onDestroy(() => this.desligar());
  }

  private ligar(): void {
    if (this.canvas || typeof window === 'undefined' || this.movimentoReduzido()) return;

    this.zona.runOutsideAngular(() => {
      this.brilho = document.createElement('div');
      this.brilho.className = 'mp-art-sheen';
      this.brilho.setAttribute('aria-hidden', 'true');
      const imagem = this.host.querySelector('img');
      if (imagem) {
        const mascara = `url("${imagem.currentSrc || imagem.src}")`;
        this.brilho.style.setProperty('mask-image', mascara);
        this.brilho.style.setProperty('-webkit-mask-image', mascara);
      }

      this.canvas = document.createElement('canvas');
      this.canvas.className = 'mp-art-fx';
      this.canvas.setAttribute('aria-hidden', 'true');
      this.contexto = this.canvas.getContext('2d');
      this.host.append(this.brilho, this.canvas);

      this.observadorTamanho = new ResizeObserver(() => this.medir());
      this.observadorTamanho.observe(this.host);
      this.observadorVisivel = new IntersectionObserver(([entrada]) => {
        this.visivel = entrada.isIntersecting;
        this.agendar();
      });
      this.observadorVisivel.observe(this.host);

      this.host.addEventListener('click', this.aoClicar);
      this.host.addEventListener('mouseenter', this.aoPassarMouse);
      document.addEventListener('visibilitychange', this.aoMudarAba);

      this.medir();
      this.inicioCiclo = performance.now();
      this.ultimoCiclo = -1;
      this.agendar();
    });
  }

  private desligar(): void {
    cancelAnimationFrame(this.quadro);
    this.quadro = 0;
    this.observadorTamanho?.disconnect();
    this.observadorVisivel?.disconnect();
    this.observadorTamanho = this.observadorVisivel = null;
    this.host.removeEventListener('click', this.aoClicar);
    this.host.removeEventListener('mouseenter', this.aoPassarMouse);
    document.removeEventListener('visibilitychange', this.aoMudarAba);
    this.canvas?.remove();
    this.brilho?.remove();
    this.canvas = this.brilho = this.contexto = null;
    this.particulas.length = 0;
    this.aneis.length = 0;
  }

  private movimentoReduzido(): boolean {
    try {
      return window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    } catch {
      return false;
    }
  }

  /** Mantém o canvas no tamanho da manequim e recalcula onde fica o bico (a imagem usa object-contain). */
  private medir(): void {
    if (!this.canvas || !this.contexto) return;
    const { width, height } = this.host.getBoundingClientRect();
    this.largura = Math.max(1, width);
    this.altura = Math.max(1, height);
    const densidade = Math.min(2, window.devicePixelRatio || 1);
    this.canvas.width = Math.round(this.largura * densidade);
    this.canvas.height = Math.round(this.altura * densidade);
    this.contexto.setTransform(densidade, 0, 0, densidade, 0, 0);

    const escala = Math.min(this.largura / IMAGEM_LARGURA, this.altura / IMAGEM_ALTURA);
    const sobraX = (this.largura - IMAGEM_LARGURA * escala) / 2;
    const sobraY = (this.altura - IMAGEM_ALTURA * escala) / 2;
    this.bico = { x: sobraX + BICO_X * escala, y: sobraY + BICO_Y * escala, escala };
  }

  /** Só anima enquanto a manequim está na tela e a aba está visível. */
  private agendar(): void {
    const deveRodar = Boolean(this.canvas) && this.visivel && !document.hidden;
    if (deveRodar && !this.quadro) {
      this.ultimoQuadro = performance.now();
      this.quadro = requestAnimationFrame((agora) => this.desenhar(agora));
    } else if (!deveRodar && this.quadro) {
      cancelAnimationFrame(this.quadro);
      this.quadro = 0;
    }
  }

  private borrifarAgora(): void {
    const agora = performance.now();
    if (agora - this.ultimaInteracao < INTERVALO_INTERACAO_MS) return;
    this.ultimaInteracao = agora;
    this.criarBorrifo(true);
    this.brilho?.classList.remove('mp-art-sheen-flash');
    void this.brilho?.offsetWidth;
    this.brilho?.classList.add('mp-art-sheen-flash');
  }

  private criarBorrifo(interativo: boolean): void {
    const { x, y, escala } = this.bico;
    const alcance = IMAGEM_LARGURA * escala;

    this.aneis.push({
      x,
      y,
      raioMaximo: alcance * (interativo ? 0.22 : 0.15),
      vida: 0,
      vidaMaxima: interativo ? 0.75 : 0.6,
    });

    const quantidade = interativo ? 24 : 14;
    for (let i = 0; i < quantidade; i++) {
      const petala = interativo && i % 5 === 0;
      // Leque para cima e para a direita, na direção do pescoço.
      const angulo = -1.05 + Math.random() * 0.85;
      const velocidade = alcance * ((petala ? 0.28 : 0.36) + Math.random() * (interativo ? 0.6 : 0.42));
      this.particulas.push({
        x: x + (Math.random() - 0.5) * 3,
        y: y + (Math.random() - 0.5) * 3,
        vx: Math.cos(angulo) * velocidade,
        vy: Math.sin(angulo) * velocidade,
        tamanho: petala ? 3.5 + Math.random() * 3 : 1 + Math.random() * 1.8,
        vida: 0,
        vidaMaxima: (petala ? 1.2 : 0.85) + Math.random() * 0.5,
        petala,
        rotacao: Math.random() * Math.PI * 2,
        giro: (Math.random() - 0.5) * 3.4,
        tom: i % 3 === 0 ? 'ouro' : i % 3 === 1 ? 'perola' : 'rose',
      });
    }
  }

  private desenhar(agora: number): void {
    this.quadro = 0;
    const ctx = this.contexto;
    if (!ctx) return;

    const dt = Math.min(0.05, (agora - this.ultimoQuadro) / 1000);
    this.ultimoQuadro = agora;

    const ciclo = Math.floor((agora - this.inicioCiclo) / CICLO_MS);
    if (ciclo !== this.ultimoCiclo) {
      this.ultimoCiclo = ciclo;
      this.criarBorrifo(false);
    }

    ctx.clearRect(0, 0, this.largura, this.altura);
    this.desenharAneis(ctx, dt);
    this.desenharParticulas(ctx, dt);

    this.agendar();
  }

  private desenharAneis(ctx: CanvasRenderingContext2D, dt: number): void {
    for (let i = this.aneis.length - 1; i >= 0; i--) {
      const anel = this.aneis[i];
      anel.vida += dt;
      if (anel.vida >= anel.vidaMaxima) {
        this.aneis.splice(i, 1);
        continue;
      }
      const t = anel.vida / anel.vidaMaxima;
      const raio = 3 + (1 - Math.pow(1 - t, 3)) * anel.raioMaximo;
      ctx.strokeStyle = `rgba(${CORES.ouro}, ${((1 - t) * 0.8).toFixed(3)})`;
      ctx.lineWidth = Math.max(0.7, 1.8 * (1 - t));
      ctx.beginPath();
      ctx.arc(anel.x, anel.y, raio, 0, Math.PI * 2);
      ctx.stroke();
    }
  }

  private desenharParticulas(ctx: CanvasRenderingContext2D, dt: number): void {
    for (let i = this.particulas.length - 1; i >= 0; i--) {
      const p = this.particulas[i];
      p.vida += dt;
      if (p.vida >= p.vidaMaxima) {
        this.particulas.splice(i, 1);
        continue;
      }
      // Desacelera e sobe devagar, como névoa de perfume.
      p.vx *= 0.965;
      p.vy = p.vy * 0.965 - 10 * dt;
      p.x += p.vx * dt;
      p.y += p.vy * dt;
      p.rotacao += p.giro * dt;

      const t = p.vida / p.vidaMaxima;
      ctx.fillStyle = `rgba(${CORES[p.tom]}, ${(Math.sin(t * Math.PI) * 0.9).toFixed(3)})`;
      ctx.beginPath();
      if (p.petala) {
        ctx.ellipse(p.x, p.y, p.tamanho, p.tamanho * 0.56, p.rotacao, 0, Math.PI * 2);
      } else {
        ctx.arc(p.x, p.y, p.tamanho * (0.85 + t * 0.35), 0, Math.PI * 2);
      }
      ctx.fill();
    }
  }
}
