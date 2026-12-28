export type ModalType = 'login' | 'register' | 'privacy' | null;
export type StepId = 1 | 2 | 3;
export type IntroPhase = 'closed' | 'opening' | 'spray' | 'reveal' | 'done';
export type PillarIconType = 'sparkles' | 'layers' | 'shield';
export type FeatureIconType = 'box' | 'tag' | 'wallet' | 'users' | 'bag' | 'calendar' | 'receipt';
export type PlanId = 'mp' | 'mp-vip' | 'master-mp';

export interface NavItem {
  id: string;
  label: string;
}

export interface BrandSlide {
  id: 'avon' | 'boticario' | 'jequiti' | 'abelha-rainha' | 'zero';
  name: string;
}

export interface CategorySlide {
  id: 'perfumes' | 'maquiagem' | 'roupas' | 'acessorios' | 'cuidados' | 'mais';
  title: string;
  description: string;
  tags: string[];
}

export interface PillarItem {
  icon: PillarIconType;
  title: string;
  description: string;
}

export interface FeatureItem {
  icon: FeatureIconType;
  title: string;
  description: string;
  highlight: string;
}

export interface PreviewMetric {
  label: string;
  value: string;
  detail: string;
}

export interface PreviewRow {
  title: string;
  meta: string;
  status: string;
  tone: 'gold' | 'rose' | 'neutral';
}

export interface StepData {
  id: StepId;
  label: string;
  title: string;
  description: string;
  bullets: string[];
  screenTitle: string;
  screenSubtitle: string;
  metrics: PreviewMetric[];
  rows: PreviewRow[];
}

export interface PlanItem {
  id: PlanId;
  name: string;
  badge: string;
  subtitle: string;
  priceLabel: string;
  priceHint: string;
  features: string[];
  note?: string;
  ctaLabel: string;
}
