/**
 * Site languages. English is the source and the fallback for anything not translated.
 * `native` is how each language names itself (shown in the language switcher).
 */
export const languageList = [
  { code: 'ar', native: 'العربية', dir: 'rtl', locale: 'ar-EG' },
  { code: 'en', native: 'English', dir: 'ltr', locale: 'en-GB' },
  { code: 'fr', native: 'Français', dir: 'ltr', locale: 'fr-FR' },
  { code: 'pl', native: 'Polski', dir: 'ltr', locale: 'pl-PL' },
  { code: 'it', native: 'Italiano', dir: 'ltr', locale: 'it-IT' },
  { code: 'de', native: 'Deutsch', dir: 'ltr', locale: 'de-DE' },
  { code: 'pt', native: 'Português', dir: 'ltr', locale: 'pt-PT' },
  { code: 'ru', native: 'Русский', dir: 'ltr', locale: 'ru-RU' },
  { code: 'cs', native: 'Čeština', dir: 'ltr', locale: 'cs-CZ' },
  { code: 'es', native: 'Español', dir: 'ltr', locale: 'es-ES' },
] as const

export type Lang = (typeof languageList)[number]['code']
export const languages: readonly Lang[] = languageList.map(l => l.code)
export const isLang = (value: string | undefined): value is Lang => languages.includes(value as Lang)
export const languageInfo = (code: Lang) => languageList.find(l => l.code === code)!

// The visitor's last choice, remembered across visits (localStorage may be unavailable: never fail).
const STORAGE_KEY = 'pp.lang'
export function savedLanguage(): Lang | null {
  try { const v = window.localStorage.getItem(STORAGE_KEY) ?? undefined; return isLang(v) ? v : null } catch { return null }
}
export function saveLanguage(code: Lang) {
  try { window.localStorage.setItem(STORAGE_KEY, code) } catch { /* not persisted */ }
}

/** First visit: the browser's preferred site language, else English. */
export function initialLanguage(): Lang {
  const saved = savedLanguage()
  if (saved) return saved
  try {
    for (const tag of navigator.languages ?? [navigator.language]) {
      const code = tag.slice(0, 2).toLowerCase()
      if (isLang(code)) return code
    }
  } catch { /* ignore */ }
  return 'en'
}
