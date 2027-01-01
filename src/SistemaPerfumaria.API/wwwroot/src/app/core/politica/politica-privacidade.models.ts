export type PrivacyBlock =
  | { tipo: 'paragrafo' | 'subtitulo'; texto: string }
  | { tipo: 'lista'; itens: string[] };

export interface PrivacySection {
  id: string;
  title: string;
  blocks: PrivacyBlock[];
  highlight?: boolean;
}
