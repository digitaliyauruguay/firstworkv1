import { en } from './locales/en';
import { es } from './locales/es';
import { pt } from './locales/pt';

export const translations = {
  en,
  es,
  pt,
} as const;

export type Locale = keyof typeof translations;
export type TranslationRoot = typeof en;

export const defaultLocale: Locale = 'en';
