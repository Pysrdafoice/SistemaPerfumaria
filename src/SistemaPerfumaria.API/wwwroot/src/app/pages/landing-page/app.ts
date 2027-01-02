import { NgTemplateOutlet } from '@angular/common';
import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  HostListener,
  OnDestroy,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';
import { ApiErrorResponse, CODIGO_ERRO } from '../../core/auth/auth.models';
import { AuthService } from '../../core/auth/auth.service';
import { BorrifoManequimDirective } from './borrifo-manequim.directive';

import type {
  ModalType, StepId, IntroPhase, BrandSlide, StepData, PlanItem,
} from './landing.models';
import {
  NAV_ITEMS, BRANDS, CATEGORIES, PILLARS, PLANS, FEATURES, STEPS,
  PRIVACY_SECTIONS, PRIVACY_UPDATED_AT, PRIVACY_VERSION,
} from './landing.data';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [NgTemplateOutlet, ReactiveFormsModule, BorrifoManequimDirective],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App implements OnInit, AfterViewInit, OnDestroy {
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly autenticacao = inject(AuthService);

  readonly currentYear = new Date().getFullYear();
  readonly isDarkMode = signal<boolean>(false);
  readonly mobileMenuOpen = signal<boolean>(false);
  readonly introPhase = signal<IntroPhase>('closed');
  readonly activeStep = signal<StepId>(1);
  readonly activeModal = signal<ModalType>(null);
  readonly selectedPlan = signal<PlanItem | null>(null);
  readonly feedbackMessage = signal<string | null>(null);
  readonly carregando = signal<boolean>(false);
  readonly hangerPaused = signal<boolean>(false);
  readonly hangerDownloadNotice = signal<string | null>(null);
  readonly activeCategoryIndex = signal<number>(0);
  readonly marqueePaused = signal<boolean>(false);
  readonly carouselPaused = signal<boolean>(false);
  readonly carouselHovered = signal<boolean>(false);

  private carouselTimer: ReturnType<typeof setInterval> | null = null;
  private introTimers: ReturnType<typeof setTimeout>[] = [];
  private revealObserver: IntersectionObserver | null = null;
  private touchStartX = 0;

  readonly loginForm = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(10)]],
  });

  readonly registerForm = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.minLength(2)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(10)]],
    privacyAccepted: [false, [Validators.requiredTrue]],
  });

  readonly navItems = NAV_ITEMS;

  readonly brands = BRANDS;

  readonly categories = CATEGORIES;

  readonly privacySections = PRIVACY_SECTIONS;

  readonly privacyUpdatedAt = PRIVACY_UPDATED_AT;

  /** Lista repetida para a faixa de logos correr em loop sem espaços vazios em telas largas. */
  readonly marqueeBrands: BrandSlide[] = [...BRANDS, ...BRANDS];

  readonly pillars = PILLARS;

  readonly plans = PLANS;

  readonly features = FEATURES;

  readonly steps = STEPS;

  readonly activeStepData = computed<StepData>(() => {
    const current = this.activeStep();
    return this.steps.find((step) => step.id === current) ?? this.steps[0];
  });

  ngOnInit(): void {
    try {
      const savedTheme = localStorage.getItem('mp-theme');
      if (savedTheme === 'dark') {
        this.isDarkMode.set(true);
      } else if (savedTheme === 'light') {
        this.isDarkMode.set(false);
      } else if (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches) {
        this.isDarkMode.set(true);
      }
    } catch {
      // Ignora ambientes sem acesso a localStorage ou matchMedia
    }

    this.updateFavicon();
    this.startCarouselAutoplay();

    let reduceMotion = false;
    try {
      reduceMotion =
        Boolean(window.matchMedia) &&
        window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    } catch {
      reduceMotion = false;
    }

    if (reduceMotion) {
      this.introPhase.set('done');
    } else {
      this.playIntro();
    }
  }

  ngAfterViewInit(): void {
    this.setupRevealAnimations();
  }

  ngOnDestroy(): void {
    this.stopCarouselAutoplay();
    this.clearIntroTimers();
    if (this.revealObserver) {
      this.revealObserver.disconnect();
      this.revealObserver = null;
    }
    try {
      document.body.style.overflow = '';
    } catch {
      // Ignora ambientes restritos
    }
  }

  @HostListener('document:keydown.escape')
  onEscapeKey(): void {
    if (this.introPhase() !== 'done') {
      this.skipIntro();
      return;
    }
    if (this.activeModal() !== null) {
      this.closeModal();
    }
    if (this.mobileMenuOpen()) {
      this.mobileMenuOpen.set(false);
    }
  }

  private clearIntroTimers(): void {
    for (const timer of this.introTimers) {
      clearTimeout(timer);
    }
    this.introTimers = [];
  }

  /**
   * Sequência de abertura: portas douradas abrem -> luz dourada -> manequim borrifa perfume com espirais -> conteúdo aparece.
   */
  private playIntro(): void {
    this.clearIntroTimers();
    this.introPhase.set('closed');
    try {
      document.body.style.overflow = 'hidden';
    } catch {
      // Ignora ambientes restritos
    }

    this.introTimers.push(
      setTimeout(() => this.introPhase.set('opening'), 140),
      setTimeout(() => this.introPhase.set('spray'), 1600),
      setTimeout(() => this.introPhase.set('reveal'), 3600),
      setTimeout(() => {
        this.introPhase.set('done');
        try {
          document.body.style.overflow = '';
        } catch {
          // Ignora ambientes restritos
        }
      }, 4450)
    );
  }

  skipIntro(): void {
    this.clearIntroTimers();
    this.introPhase.set('done');
    try {
      document.body.style.overflow = '';
    } catch {
      // Ignora ambientes restritos
    }
  }

  replayIntro(): void {
    if (typeof window !== 'undefined') {
      try {
        window.scrollTo({ top: 0, behavior: 'auto' });
      } catch {
        // Ignora ambientes restritos
      }
    }
    this.playIntro();
  }

  private setupRevealAnimations(): void {
    if (typeof document === 'undefined') {
      return;
    }
    const nodes = Array.from(document.querySelectorAll<HTMLElement>('[data-reveal]'));
    if (nodes.length === 0) {
      return;
    }

    if (typeof IntersectionObserver === 'undefined') {
      for (const el of nodes) {
        el.classList.add('is-visible');
      }
      return;
    }

    try {
      this.revealObserver = new IntersectionObserver(
        (entries) => {
          for (const entry of entries) {
            if (entry.isIntersecting) {
              entry.target.classList.add('is-visible');
              this.revealObserver?.unobserve(entry.target);
            }
          }
        },
        { threshold: 0.1, rootMargin: '0px 0px -36px 0px' }
      );

      for (const el of nodes) {
        this.revealObserver.observe(el);
      }
    } catch {
      for (const el of nodes) {
        el.classList.add('is-visible');
      }
    }
  }

  /**
   * Atualiza o favicon dinamicamente com o ícone da manequim nas cores da marca.
   */
  private updateFavicon(): void {
    try {
      const dark = this.isDarkMode();
      const bg = dark ? '#F8F3EF' : '#44343A';
      const fg = dark ? '#8D5365' : '#F8F3EF';
      const svg = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64"><rect width="64" height="64" rx="16" fill="${bg}"/><circle cx="32" cy="14" r="6" fill="${fg}"/><path d="M37 12c6-4 10 3 6 12-2 4-1 7 1 10-4 2-7-2-6-8 1-5-1-8-3-10z" fill="${fg}"/><path d="M26 24c4-2 8-2 12 0l4 8c-4 6-5 10 0 18H22c5-8 4-12 0-18z" fill="${fg}"/><rect x="30.5" y="49" width="3" height="9" fill="#B99A69"/><path d="M24 58h16" stroke="#B99A69" stroke-width="2.5" stroke-linecap="round"/></svg>`;
      const dataUrl = `data:image/svg+xml,${encodeURIComponent(svg)}`;
      let link = document.querySelector<HTMLLinkElement>('link[rel="icon"]');
      if (!link) {
        link = document.createElement('link');
        link.rel = 'icon';
        document.head.appendChild(link);
      }
      link.href = dataUrl;
    } catch {
      // Ignora ambientes restritos sem manipulação do head
    }
  }

  toggleTheme(): void {
    const next = !this.isDarkMode();
    this.isDarkMode.set(next);
    try {
      localStorage.setItem('mp-theme', next ? 'dark' : 'light');
    } catch {
      // Ignora ambientes sem acesso a localStorage
    }
    this.updateFavicon();
  }

  toggleMobileMenu(): void {
    this.mobileMenuOpen.update((open) => !open);
  }

  navigateToLogin(): void {
    this.mobileMenuOpen.set(false);
    this.closeModal();
    void this.router.navigateByUrl('/login');
  }

  scrollToSection(sectionId: string, event?: Event): void {
    if (event) {
      event.preventDefault();
    }
    this.mobileMenuOpen.set(false);
    try {
      const target = document.getElementById(sectionId);
      if (target) {
        target.scrollIntoView({ behavior: 'smooth', block: 'start' });
      }
    } catch {
      // Ignora falha de rolagem em ambientes restritos
    }
  }

  selectStep(stepId: StepId): void {
    this.activeStep.set(stepId);
  }

  openModal(modal: Exclude<ModalType, null>): void {
    this.mobileMenuOpen.set(false);
    this.feedbackMessage.set(null);
    if (modal !== 'register') {
      this.selectedPlan.set(null);
    } else {
      this.selectedPlan.set(null);
    }
    this.activeModal.set(modal);
  }

  /** Abre a Política de Privacidade e, se informado, rola até a seção pedida (ex.: 'direitos'). */
  openPrivacy(sectionId?: string): void {
    this.openModal('privacy');
    if (!sectionId) {
      return;
    }
    setTimeout(() => {
      try {
        document
          .getElementById('mp-priv-' + sectionId)
          ?.scrollIntoView({ behavior: 'smooth', block: 'start' });
      } catch {
        // Ignora falha de rolagem em ambientes restritos
      }
    }, 80);
  }

  scrollPrivacyTo(sectionId: string): void {
    try {
      document
        .getElementById('mp-priv-' + sectionId)
        ?.scrollIntoView({ behavior: 'smooth', block: 'start' });
    } catch {
      // Ignora falha de rolagem em ambientes restritos
    }
  }

  selectPlan(plan: PlanItem): void {
    this.mobileMenuOpen.set(false);
    this.feedbackMessage.set(null);
    this.selectedPlan.set(plan);
    this.activeModal.set('register');
  }

  closeModal(): void {
    this.activeModal.set(null);
    this.selectedPlan.set(null);
    this.feedbackMessage.set(null);
  }

  onBackdropClick(event: MouseEvent): void {
    if (event.target === event.currentTarget) {
      this.closeModal();
    }
  }

  onLoginSubmit(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      this.feedbackMessage.set('Informe um e-mail válido e uma senha com pelo menos 10 caracteres.');
      return;
    }

    const dados = this.loginForm.getRawValue();
    this.feedbackMessage.set(null);
    this.carregando.set(true);

    this.autenticacao
      .entrar({ email: dados.email, senha: dados.password })
      .pipe(finalize(() => this.carregando.set(false)))
      .subscribe({
        next: () => void this.router.navigateByUrl('/painel'),
        error: (resposta: { error?: ApiErrorResponse }) => {
          if (resposta.error?.codigo === CODIGO_ERRO.emailNaoVerificado) {
            void this.router.navigate(['/verifique-seu-email'], {
              state: { email: dados.email.trim(), origem: 'login' },
            });
            return;
          }

          this.feedbackMessage.set(
            resposta.error?.message ??
              resposta.error?.detail ??
              'Não foi possível entrar. Verifique suas credenciais.'
          );
        },
      });
  }

  onRegisterSubmit(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      const { name, email, password, privacyAccepted } = this.registerForm.controls;
      const dadosValidos = name.valid && email.valid && password.valid;
      this.feedbackMessage.set(
        dadosValidos && !privacyAccepted.value
          ? 'Para criar a conta, é preciso ler e aceitar a Política de Privacidade.'
          : 'Preencha seu nome, um e-mail válido e uma senha com pelo menos 10 caracteres.'
      );
      return;
    }

    const dados = this.registerForm.getRawValue();
    this.feedbackMessage.set(null);
    this.carregando.set(true);

    this.autenticacao
      .cadastrar({
        nome: dados.name,
        email: dados.email,
        senha: dados.password,
        aceitouPolitica: dados.privacyAccepted,
        versaoPolitica: PRIVACY_VERSION,
      })
      .pipe(finalize(() => this.carregando.set(false)))
      .subscribe({
        next: (resposta) =>
          void this.router.navigate(['/verifique-seu-email'], {
            state: {
              email: resposta.email,
              origem: resposta.emailEnviado ? 'cadastro' : 'falha-no-envio',
            },
          }),
        error: (resposta: { error?: ApiErrorResponse }) => {
          this.feedbackMessage.set(
            resposta.error?.message ??
              resposta.error?.detail ??
              'Não foi possível concluir o cadastro.'
          );
        },
      });
  }

  toggleHangerAnimation(): void {
    this.hangerPaused.update((paused) => !paused);
  }

  /**
   * Exporta a arara de roupas animada como arquivo SVG independente com loop contínuo.
   */
  downloadAnimatedHangerSvg(): void {
    try {
      const svgContent = `<?xml version="1.0" encoding="UTF-8"?>
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 420 332" width="840" height="664" fill="none">
  <style>
    .ga{transform-box:fill-box;transform-origin:center top;animation:sa 4.6s ease-in-out infinite}
    .gb{transform-box:fill-box;transform-origin:center top;animation:sb 5.1s ease-in-out -.6s infinite}
    .sc{transform-box:fill-box;transform-origin:center top;animation:ss 4.1s cubic-bezier(.45,.05,.55,.95) -.3s infinite}
    .pc{transform-box:fill-box;transform-origin:center top;animation:sp 3.8s ease-in-out -.8s infinite}
    .ht{transform-box:fill-box;transform-origin:center bottom;animation:sh 5.8s ease-in-out infinite}
    .spk{transform-box:fill-box;transform-origin:center;animation:tw 3.1s ease-in-out infinite}
    .d1{animation-delay:1.4s}
    @keyframes sa{0%,100%{transform:rotate(-1.5deg)}50%{transform:rotate(1.7deg)}}
    @keyframes sb{0%,100%{transform:rotate(1.6deg)}50%{transform:rotate(-1.4deg)}}
    @keyframes ss{0%,100%{transform:rotate(-3.2deg) skewX(1deg)}50%{transform:rotate(3.4deg) skewX(-1deg)}}
    @keyframes sp{0%,100%{transform:rotate(-2.5deg)}50%{transform:rotate(2.8deg)}}
    @keyframes sh{0%,100%{transform:rotate(-13deg)}50%{transform:rotate(-10.5deg)}}
    @keyframes tw{0%,100%{opacity:.25;transform:scale(.7)}50%{opacity:1;transform:scale(1.18)}}
  </style>
  <rect width="420" height="332" rx="24" fill="#F8F3EF"/>
  <path d="M36 276 C42 252 108 242 214 248 C320 254 394 276 386 300 C376 322 292 328 190 318 C92 310 30 296 36 276 Z" fill="#EADBD3" opacity=".85"/>
  <g stroke="#2F2328" stroke-linecap="round" stroke-linejoin="round">
    <path d="M40 278 C46 254 74 252 94 274" stroke-width="3.6" fill="none"/>
    <circle cx="40" cy="280" r="4.5" fill="#44343A"/><circle cx="94" cy="275" r="4.2" fill="#44343A"/>
    <line x1="66" y1="44" x2="66" y2="262" stroke="#44343A" stroke-width="4.2"/>
    <line x1="84" y1="38" x2="364" y2="90" stroke="#44343A" stroke-width="3.5"/>
    <line x1="64" y1="48" x2="352" y2="100" stroke="#B99A69" stroke-width="4.4"/>
    <line x1="348" y1="98" x2="348" y2="292" stroke="#44343A" stroke-width="4.2"/>
    <path d="M312 310 C324 282 362 278 384 302" stroke-width="3.8" fill="none"/>
    <circle cx="312" cy="312" r="4.8" fill="#44343A"/><circle cx="384" cy="304" r="4.8" fill="#44343A"/>
  </g>
  <g class="ht">
    <ellipse cx="70" cy="40" rx="28" ry="6.5" fill="#EADBD3" stroke="#44343A" stroke-width="1.3"/>
    <path d="M52 38 C53 20 62 12 69 16 C75 11 84 18 87 38 Z" fill="#F8F3EF" stroke="#44343A" stroke-width="1.3"/>
    <path d="M53 33 Q70 37 86 33 L87 37 Q70 41 52 37 Z" fill="#44343A"/>
  </g>
  <g class="ga"><path d="M66 66 L104 66 L112 162 L92 166 L90 112 L74 168 L52 164 L48 118 L54 78 Z" fill="#EADBD3" stroke="#44343A" stroke-width="1.3"/></g>
  <g class="gb"><path d="M98 72 L134 72 L132 118 L118 118 L116 100 L114 118 L99 118 Z" fill="#8D5365" stroke="#44343A" stroke-width="1.2"/></g>
  <g class="ga"><path d="M120 76 L156 76 L168 106 L154 112 L149 96 L151 162 L114 162 L116 100 L102 108 L110 82 Z" fill="#F8F3EF" stroke="#44343A" stroke-width="1.3"/></g>
  <g class="gb"><path d="M150 84 L190 84 L204 118 L188 124 L184 108 L185 186 L144 186 L145 110 L132 116 L140 88 Z" fill="#C99A9C" stroke="#44343A" stroke-width="1.3"/></g>
  <g class="ga"><path d="M184 90 L226 90 L238 128 L222 132 L218 116 L220 198 L178 198 L179 116 L165 124 L172 95 Z" fill="#44343A" stroke="#261A1E" stroke-width="1.3"/><polygon points="196,104 206,118 196,132 186,118" fill="#B99A69"/><polygon points="208,144 218,158 208,172 198,158" fill="#C99A9C"/></g>
  <g class="sc"><path d="M214 68 C222 52 246 58 242 84 L232 204 L218 200 L225 84 C225 74 214 78 210 100 L198 188 L186 184 L202 86 Z" fill="#8D5365" stroke="#44343A" stroke-width="1.2"/></g>
  <g class="gb"><path d="M240 100 L286 100 L296 194 L274 200 L272 136 L258 204 L230 202 L226 142 L232 106 Z" fill="#A3687A" stroke="#44343A" stroke-width="1.3"/></g>
  <g class="ga"><path d="M278 106 L316 106 L318 220 L300 220 L297 156 L293 220 L276 220 Z" fill="#EADBD3" stroke="#44343A" stroke-width="1.2"/></g>
  <g class="gb"><path d="M300 112 L356 112 L374 156 L364 226 L346 226 L348 164 L344 216 L310 216 L306 164 L302 224 L286 222 L286 154 Z" fill="#44343A" stroke="#261A1E" stroke-width="1.4"/><path d="M316 114 L340 114 L340 208 L316 208 Z" fill="#23181C"/></g>
  <g class="pc"><path d="M342 96 L316 146 M346 98 L360 144" stroke="#261A1E" stroke-width="3.2"/><path d="M310 144 C324 134 348 134 364 144 L360 162 C344 170 326 170 314 162 Z" fill="#DFC495" stroke="#44343A" stroke-width="1.3"/></g>
  <g><path d="M74 224 C74 202 104 202 104 224" stroke="#44343A" stroke-width="2.6" fill="none"/><path d="M64 224 L114 224 L120 272 L58 272 Z" fill="#6E4453" stroke="#44343A" stroke-width="1.4"/><circle cx="89" cy="246" r="2.6" fill="#B99A69"/></g>
  <g><path d="M118 276 Q134 260 148 266 L148 276 L118 282 Z" fill="#44343A"/><path d="M144 274 Q158 258 172 264 L172 276 L144 282 Z" fill="#44343A"/><path d="M168 258 Q186 246 198 254 L196 264 L168 264 Z" fill="#C99A9C"/><path d="M174 282 L192 276 L194 294 L174 294 Z" fill="#B99A69"/><path d="M234 278 Q254 274 268 284 L268 296 L234 290 Z" fill="#6E4453"/><path d="M286 264 L302 266 L306 296 L278 298 L280 288 Z" fill="#8D5365"/><path d="M308 268 L326 270 L330 302 L296 304 L300 292 Z" fill="#8D5365"/></g>
  <path class="spk" d="M 46 96 L 48 101.5 L 53.5 103.5 L 48 105.5 L 46 111 L 44 105.5 L 38.5 103.5 L 44 101.5 Z" fill="#B99A69"/>
  <path class="spk d1" d="M 380 120 L 382 125 L 387 127 L 382 129 L 380 134 L 378 129 L 373 127 L 378 125 Z" fill="#B99A69"/>
</svg>`;
      const blob = new Blob([svgContent], { type: 'image/svg+xml;charset=utf-8' });
      const url = URL.createObjectURL(blob);
      const anchor = document.createElement('a');
      anchor.href = url;
      anchor.download = 'arara-minha-perfumaria.svg';
      document.body.appendChild(anchor);
      anchor.click();
      document.body.removeChild(anchor);
      URL.revokeObjectURL(url);
      this.hangerDownloadNotice.set('Arquivo arara-minha-perfumaria.svg exportado com animação em loop.');
    } catch {
      this.hangerDownloadNotice.set('Não foi possível iniciar o download neste ambiente.');
    }
  }

  private startCarouselAutoplay(): void {
    this.stopCarouselAutoplay();
    this.carouselTimer = setInterval(() => {
      if (!this.carouselPaused() && !this.carouselHovered() && this.categories.length > 0) {
        this.activeCategoryIndex.update((index) => (index + 1) % this.categories.length);
      }
    }, 4200);
  }

  private stopCarouselAutoplay(): void {
    if (this.carouselTimer !== null) {
      clearInterval(this.carouselTimer);
      this.carouselTimer = null;
    }
  }

  nextCategory(): void {
    if (this.categories.length === 0) {
      return;
    }
    this.activeCategoryIndex.update((index) => (index + 1) % this.categories.length);
    this.startCarouselAutoplay();
  }

  prevCategory(): void {
    if (this.categories.length === 0) {
      return;
    }
    this.activeCategoryIndex.update(
      (index) => (index - 1 + this.categories.length) % this.categories.length
    );
    this.startCarouselAutoplay();
  }

  selectCategory(index: number): void {
    if (index >= 0 && index < this.categories.length) {
      this.activeCategoryIndex.set(index);
      this.startCarouselAutoplay();
    }
  }

  toggleCarouselAutoplay(): void {
    this.carouselPaused.update((paused) => !paused);
  }

  toggleMarquee(): void {
    this.marqueePaused.update((paused) => !paused);
  }

  onCarouselMouseEnter(): void {
    this.carouselHovered.set(true);
  }

  onCarouselMouseLeave(): void {
    this.carouselHovered.set(false);
  }

  onCarouselTouchStart(event: TouchEvent): void {
    this.touchStartX = event.changedTouches[0]?.clientX ?? 0;
  }

  onCarouselTouchEnd(event: TouchEvent): void {
    const touchEndX = event.changedTouches[0]?.clientX ?? 0;
    const delta = touchEndX - this.touchStartX;
    if (Math.abs(delta) > 40) {
      if (delta < 0) {
        this.nextCategory();
      } else {
        this.prevCategory();
      }
    }
  }
}