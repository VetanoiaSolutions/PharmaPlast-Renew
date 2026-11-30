import { CZ, DE, EG, ES, FR, GB, IT, PL, PT, RU } from 'country-flag-icons/react/3x2'
import type { Lang } from '../../config/languages'

// SVG flags (emoji flags show as plain letters on Windows). Arabic = Egypt, Pharmaplast's home country.
const flags: Record<Lang, typeof GB> = { en: GB, ar: EG, fr: FR, pl: PL, it: IT, de: DE, pt: PT, ru: RU, cs: CZ, es: ES }

/** Decorative: the language name next to it is what screen readers read. */
export function LanguageFlag({ lang, className = '' }: { lang: Lang; className?: string }) {
  const Flag = flags[lang]
  return <Flag aria-hidden className={`h-3.5 w-[1.3125rem] shrink-0 rounded-[2px] shadow-[0_0_0_1px_rgba(0,0,0,0.08)] ${className}`} />
}
