import { useParams } from 'react-router'
import { isLang, languageInfo, type Lang } from '../config/languages'

/**
 * Current language from the URL (/en/..., /ar/...) plus two helpers:
 *  - pick(en, ar): Arabic when viewing in Arabic AND an Arabic value exists, otherwise the main value. For the other
 *    languages (fr, de...) the API already returns the translated text (English fallback) in the main field;
 *  - path('/products'): the same path in the current language ("/ar/products").
 */
export function useLocalized() {
  const { lang } = useParams()
  const current: Lang = isLang(lang) ? lang : 'en'
  return {
    lang: current,
    isAr: current === 'ar',
    isRtl: languageInfo(current).dir === 'rtl',
    locale: languageInfo(current).locale,
    pick: (en: string | null | undefined, arValue: string | null | undefined): string =>
      (current === 'ar' && arValue && arValue.trim() ? arValue : en) ?? '',
    path: (to: string) => `/${current}${to.startsWith('/') ? to : `/${to}`}`.replace(/\/$/, '') || `/${current}`,
  }
}
