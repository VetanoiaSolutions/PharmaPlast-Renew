import { useEffect } from 'react'
import { Navigate, Outlet, ScrollRestoration, useLocation, useParams } from 'react-router'
import { useTranslation } from 'react-i18next'
import { initialLanguage, isLang, languageInfo, saveLanguage } from '../../config/languages'
import { Footer } from './Footer'
import { Header } from './Header'

/** Wraps every public page under /:lang. Sets the interface language, <html lang> and text direction. */
export function PublicLayout() {
  const { lang } = useParams()
  const { i18n } = useTranslation()
  const valid = isLang(lang)
  const { pathname } = useLocation()

  useEffect(() => {
    if (!valid) return
    void i18n.changeLanguage(lang)
    document.documentElement.lang = lang
    document.documentElement.dir = languageInfo(lang).dir
    saveLanguage(lang)   // opening a /de/... link also makes German the visitor's language
  }, [lang, valid, i18n])

  // Old WordPress post URLs live at the root ("/arab-health-2025/"): single-segment slugs go to the post page.
  if (!valid) {
    const single = /^\/([a-z0-9]+(?:-[a-z0-9]+)*)\/?$/.exec(pathname)
    return <Navigate to={single ? `/en/news/${single[1]}` : `/${initialLanguage()}`} replace />
  }

  return (
    <div className="flex min-h-screen flex-col">
      <a href="#main" className="sr-only focus:not-sr-only focus:absolute focus:start-4 focus:top-4 focus:z-50 focus:rounded focus:bg-white focus:px-3 focus:py-2">Skip to content</a>
      <Header />
      <main id="main" className="flex-1"><Outlet /></main>
      <Footer />
      <ScrollRestoration />
    </div>
  )
}
