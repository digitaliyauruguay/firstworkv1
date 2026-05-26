import { useLanguage } from '../i18n/LanguageProvider';

export function useTranslation() {
  const { t, translate, locale, setLocale, availableLocales } = useLanguage();
  return { t, translate, locale, setLocale, availableLocales };
}
