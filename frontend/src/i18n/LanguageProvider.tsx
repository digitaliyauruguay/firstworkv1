import React, { createContext, useCallback, useContext, useEffect, useMemo, useState } from 'react';
import { Locale, translations, defaultLocale } from './index';

const LOCALE_STORAGE_KEY = 'firstwork_locale';
const availableLocales: Locale[] = ['en', 'es', 'pt'];

interface LanguageContextValue {
  locale: Locale;
  setLocale: (locale: Locale) => void;
  t: (key: string, fallback?: string) => string;
  translate: <T = any>(key: string) => T | undefined;
  availableLocales: Locale[];
}

const LanguageContext = createContext<LanguageContextValue | undefined>(undefined);

function getNestedValue(obj: any, key: string): any {
  return key.split('.').reduce((current, part) => {
    if (current && typeof current === 'object') {
      return current[part];
    }
    return undefined;
  }, obj);
}

export function LanguageProvider({ children }: { children: React.ReactNode }) {
  const [locale, setLocaleState] = useState<Locale>(defaultLocale);

  useEffect(() => {
    const stored = typeof window !== 'undefined' ? localStorage.getItem(LOCALE_STORAGE_KEY) : null;
    if (stored && (stored === 'en' || stored === 'es' || stored === 'pt')) {
      setLocaleState(stored);
    }
  }, []);

  const setLocale = useCallback((nextLocale: Locale) => {
    setLocaleState(nextLocale);
    if (typeof window !== 'undefined') {
      localStorage.setItem(LOCALE_STORAGE_KEY, nextLocale);
    }
  }, []);

  useEffect(() => {
    document.documentElement.lang = locale;
  }, [locale]);

  const t = useCallback((key: string, fallback = '') => {
    const value = getNestedValue(translations[locale], key);
    if (typeof value === 'string') {
      return value;
    }
    const fallbackValue = getNestedValue(translations[defaultLocale], key);
    return typeof fallbackValue === 'string' ? fallbackValue : fallback ?? key;
  }, [locale]);

  const translate = useCallback(<T = any>(key: string): T | undefined => {
    const value = getNestedValue(translations[locale], key);
    if (value !== undefined) {
      return value as T;
    }
    const fallbackValue = getNestedValue(translations[defaultLocale], key);
    return fallbackValue as T | undefined;
  }, [locale]);

  const value = useMemo(
    () => ({ locale, setLocale, t, translate, availableLocales }),
    [locale]
  );

  return <LanguageContext.Provider value={value}>{children}</LanguageContext.Provider>;
}

export function useLanguage() {
  const context = useContext(LanguageContext);
  if (!context) {
    throw new Error('useLanguage must be used within LanguageProvider');
  }
  return context;
}

