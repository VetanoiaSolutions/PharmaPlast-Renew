import { Check, ChevronDown } from 'lucide-react'
import { useEffect, useId, useRef, useState } from 'react'
import { useLocation, useNavigate } from 'react-router'
import { useTranslation } from 'react-i18next'
import { languageList, saveLanguage, type Lang } from '../../config/languages'
import { useLocalized } from '../../lib/useLocalized'
import { LanguageFlag } from './LanguageFlag'

/**
 * Language dropdown: native names + codes. Choosing a language keeps the visitor on the same page
 * (/fr/... <-> /de/...) and remembers the choice in localStorage.
 */
export function LanguageSwitcher() {
  const { t } = useTranslation()
  const { lang } = useLocalized()
  const navigate = useNavigate()
  const location = useLocation()
  const [open, setOpen] = useState(false)
  const root = useRef<HTMLDivElement>(null)
  const listId = useId()

  useEffect(() => {
    if (!open) return
    const onDown = (e: PointerEvent) => { if (!root.current?.contains(e.target as Node)) setOpen(false) }
    const onKey = (e: KeyboardEvent) => { if (e.key === 'Escape') { setOpen(false); root.current?.querySelector('button')?.focus() } }
    document.addEventListener('pointerdown', onDown)
    document.addEventListener('keydown', onKey)
    // Focus the current language so keyboard users start from it.
    root.current?.querySelector<HTMLElement>('[aria-checked="true"]')?.focus()
    return () => { document.removeEventListener('pointerdown', onDown); document.removeEventListener('keydown', onKey) }
  }, [open])

  const choose = (code: Lang) => {
    saveLanguage(code)
    setOpen(false)
    if (code === lang) return
    navigate(location.pathname.replace(/^\/[a-z]{2}(?=\/|$)/, `/${code}`) + location.search)
  }

  // Arrow keys move between options.
  const onListKey = (e: React.KeyboardEvent<HTMLUListElement>) => {
    if (e.key !== 'ArrowDown' && e.key !== 'ArrowUp') return
    e.preventDefault()
    const items = Array.from(e.currentTarget.querySelectorAll<HTMLElement>('[role="menuitemradio"]'))
    const i = items.indexOf(document.activeElement as HTMLElement)
    items[(i + (e.key === 'ArrowDown' ? 1 : -1) + items.length) % items.length]?.focus()
  }

  return (
    <div ref={root} className="relative">
      <button type="button" onClick={() => setOpen(o => !o)} aria-haspopup="menu" aria-expanded={open} aria-controls={listId}
        aria-label={`${t('lang.label')}: ${languageList.find(l => l.code === lang)?.native}`}
        className="inline-flex items-center gap-1.5 rounded-lg px-2.5 py-2 text-sm font-semibold text-gray-700 ring-1 ring-gray-200 hover:bg-gray-50">
        <LanguageFlag lang={lang} />
        <span className="uppercase">{lang}</span>
        <ChevronDown className={`size-3.5 text-gray-400 transition ${open ? 'rotate-180' : ''}`} aria-hidden />
      </button>
      {open && (
        <ul id={listId} role="menu" aria-label={t('lang.label')} onKeyDown={onListKey}
          className="absolute end-0 top-full z-50 mt-2 max-h-[70vh] w-56 overflow-y-auto rounded-xl bg-white py-1.5 shadow-xl ring-1 ring-black/5">
          {languageList.map(l => (
            <li key={l.code} role="none">
              <button type="button" role="menuitemradio" aria-checked={l.code === lang} onClick={() => choose(l.code)} lang={l.code} dir={l.dir}
                className={`flex w-full items-center gap-3 px-4 py-2 text-start text-sm hover:bg-gray-50 focus:bg-gray-50 focus:outline-none ${l.code === lang ? 'font-semibold text-brand-700' : 'text-gray-800'}`}>
                <LanguageFlag lang={l.code} />
                <span className="flex-1">{l.native}</span>
                <span className="text-xs font-semibold text-gray-400 uppercase">{l.code}</span>
                {l.code === lang && <Check className="size-4 text-brand-600" aria-hidden />}
              </button>
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}
