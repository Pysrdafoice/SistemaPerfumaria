export interface PrivacySection {
  id: string;
  title: string;
  paragraphs?: string[];
  items?: string[];
  closing?: string[];
  highlight?: boolean;
}

export interface PrivacyContact {
  name: string;
  email: string;
}
