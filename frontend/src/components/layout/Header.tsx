import { Menu, ShoppingCart, X } from 'lucide-react'
import { useEffect, useLayoutEffect, useRef, useState } from 'react'
import { Link, NavLink, useLocation } from 'react-router'
import { useTranslation } from 'react-i18next'
import { useQuoteItems } from '../../lib/quoteStore'
import { useLocalized } from '../../lib/useLocalized'
import { CategoryAccordion, CategoryMegaMenu } from './CategoryMegaMenu'
import { LanguageSwitcher } from './LanguageSwitcher'

/**
 * Two rows on desktop: logo + language + quote list, then a navy bar with "Browse categories" and the main menu
 * (same layout as the old site). Below lg: one row and a drawer. The header publishes its height as --header-h
 * so the hero can fill exactly the rest of the screen.
 */
export function Header() {
  const { t } = useTranslation()
  const { path } = useLocalized()
  const location = useLocation()
  const quoteCount = useQuoteItems().length
  const [open, setOpen] = useState(false)
  const ref = useRef<HTMLElement>(null)
  useEffect(() => setOpen(false), [location.pathname])

  useLayoutEffect(() => {
    const el = ref.current
    if (!el) return
    const publish = () => document.documentElement.style.setProperty('--header-h', `${el.offsetHeight}px`)
    publish()
    const observer = new ResizeObserver(publish)
    observer.observe(el)
    return () => observer.disconnect()
  }, [])

  const links = [
    { to: path('/'), label: t('nav.home'), end: true },
    { to: path('/about'), label: t('nav.about') },
    { to: path('/blog'), label: t('nav.blog') },
    { to: path('/events'), label: t('nav.events') },
    { to: path('/careers'), label: t('nav.careers') },
    { to: path('/contact'), label: t('nav.contact') },
  ]

  return (
    <header ref={ref} className="sticky top-0 z-40 bg-white shadow-sm">
      <div className="mx-auto flex h-16 max-w-7xl items-center gap-4 px-4 sm:h-20 sm:px-6">
        <Link to={path('/')} className="shrink-0" aria-label="Pharmaplast">
          <img src="/logo.png" alt="Pharmaplast" className="h-9 w-auto sm:h-12" />
        </Link>

        <div className="ms-auto flex items-center gap-2">
          <Link to={path('/products')} className="hidden rounded-lg px-3 py-2 text-sm font-semibold text-gray-700 hover:text-brand-700 lg:block">{t('nav.allProducts')}</Link>
          <LanguageSwitcher />
          {/* Quote list = the "cart" of this catalogue (nothing is sold online): cart icon with the item count on it. */}
          <Link to={path('/quote')} aria-label={`${t('nav.quote')}${quoteCount > 0 ? ` (${t('quote.items', { count: quoteCount })})` : ''}`}
            className="inline-flex items-center gap-2 rounded-lg bg-brand-600 py-2 ps-2.5 pe-3 text-sm font-semibold text-white hover:bg-brand-700">
            <span className="relative flex size-7 items-center justify-center rounded-md bg-white/15">
              <ShoppingCart className="size-[18px] rtl:-scale-x-100" aria-hidden />
              {quoteCount > 0 && (
                <span aria-hidden className="absolute -end-2 -top-2 flex h-[18px] min-w-[18px] items-center justify-center rounded-full bg-leaf-500 px-1 text-[11px] leading-none font-bold text-white ring-2 ring-brand-600">
                  {quoteCount > 99 ? '99+' : quoteCount}
                </span>
              )}
            </span>
            <span className="hidden sm:inline">{t('nav.quote')}</span>
          </Link>
          <button type="button" className="rounded-lg p-2 text-gray-700 hover:bg-gray-100 lg:hidden" onClick={() => setOpen(o => !o)} aria-expanded={open} aria-label={open ? t('nav.close') : t('nav.menu')}>
            {open ? <X className="size-6" /> : <Menu className="size-6" />}
          </button>
        </div>
      </div>

      {/* Desktop: navy bar with the category mega menu and the main links. */}
      <div className="hidden bg-navy lg:block">
        <div className="mx-auto flex h-14 max-w-7xl items-stretch px-4 sm:px-6">
          <CategoryMegaMenu />
          <nav className="flex items-stretch ps-6" aria-label="main">
            {links.map(l => (
              <NavLink key={l.to} to={l.to} end={l.end}
                className={({ isActive }) => `flex items-center px-4 text-[15px] font-bold tracking-wide uppercase transition-colors ${isActive ? 'bg-white/10 text-white' : 'text-white/90 hover:bg-white/10 hover:text-white'}`}>
                {l.label}
              </NavLink>
            ))}
          </nav>
        </div>
      </div>

      {/* Mobile / tablet drawer. */}
      {open && (
        <nav className="max-h-[calc(100svh-4rem)] overflow-y-auto border-t border-gray-100 bg-white px-3 py-3 lg:hidden" aria-label="mobile">
          <div className="flex flex-col gap-0.5 border-b border-gray-100 pb-3">
            {[{ to: path('/products'), label: t('nav.allProducts'), end: false }, ...links].map(l => (
              <NavLink key={l.to} to={l.to} end={l.end}
                className={({ isActive }) => `rounded-lg px-3 py-2 text-sm font-semibold uppercase ${isActive ? 'bg-brand-50 text-brand-700' : 'text-gray-800'}`}>
                {l.label}
              </NavLink>
            ))}
          </div>
          <div className="pt-2"><CategoryAccordion /></div>
        </nav>
      )}
    </header>
  )
}
