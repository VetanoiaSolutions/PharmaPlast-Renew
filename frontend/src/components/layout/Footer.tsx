import { Mail, MapPin, Phone } from 'lucide-react'
import { Link } from 'react-router'
import { useTranslation } from 'react-i18next'
import { useContactDetails } from '../../lib/useContactDetails'
import { useContent } from '../../lib/useContent'
import { mediaUrl } from '../../api/client'
import { useLocalized } from '../../lib/useLocalized'

export function Footer() {
  const { t } = useTranslation()
  const { path } = useLocalized()
  const contact = useContactDetails()
  // Background photo: admin > Site content > Footer (falls back to the old site's footer photo).
  const background = useContent('site').first('site.footer')?.imageUrl ?? '/uploads/2026/09/footer.jpg'
  return (
    <footer className="relative isolate mt-24 overflow-hidden bg-brand-900 text-brand-100">
      <img src={mediaUrl(background)} alt="" aria-hidden loading="lazy" className="absolute inset-0 -z-20 size-full object-cover" onError={e => { e.currentTarget.style.display = 'none' }} />
      <div aria-hidden className="absolute inset-0 -z-10 bg-gradient-to-b from-brand-900/55 via-brand-900/70 to-brand-900/90" />
      <div className="mx-auto grid max-w-7xl gap-10 px-4 py-14 sm:px-6 md:grid-cols-3">
        <div>
          <div className="inline-block rounded-xl bg-white p-3"><img src="/logo.png" alt="Pharmaplast" className="h-10 w-auto" /></div>
          <p className="mt-4 max-w-xs text-sm text-brand-200">{t('home.valueHistoryText')}</p>
        </div>
        <div>
          <h2 className="text-sm font-semibold text-white">{t('footer.explore')}</h2>
          <ul className="mt-4 space-y-2 text-sm">
            <li><Link to={path('/products')} className="hover:text-white">{t('nav.products')}</Link></li>
            <li><Link to={path('/about')} className="hover:text-white">{t('nav.about')}</Link></li>
            <li><Link to={path('/blog')} className="hover:text-white">{t('nav.blog')}</Link></li>
            <li><Link to={path('/events')} className="hover:text-white">{t('nav.events')}</Link></li>
            <li><Link to={path('/careers')} className="hover:text-white">{t('nav.careers')}</Link></li>
            <li><Link to={path('/contact')} className="hover:text-white">{t('nav.contact')}</Link></li>
            <li><Link to={path('/quote')} className="hover:text-white">{t('nav.quote')}</Link></li>
          </ul>
        </div>
        <div>
          <h2 className="text-sm font-semibold text-white">{t('footer.reach')}</h2>
          <ul className="mt-4 space-y-3 text-sm">
            {contact.emails.map(e => (
              <li key={e} className="flex gap-2"><Mail className="mt-0.5 size-4 shrink-0" aria-hidden /><a href={`mailto:${e}`} className="hover:text-white">{e}</a></li>
            ))}
            {/* One number per line, like the emails. The number itself is an LTR island so "+20 3 450 0264" keeps its digit
                order inside Arabic text, while the row (icon + number) still follows the page direction. */}
            {contact.phones.map(p => (
              <li key={p} className="flex gap-2"><Phone className="mt-0.5 size-4 shrink-0" aria-hidden />
                <a href={`tel:${p.replace(/[^+\d]/g, '')}`} className="hover:text-white"><bdi dir="ltr">{p}</bdi></a>
              </li>
            ))}
            {contact.addresses.map(a => (
              <li key={a} className="flex gap-2"><MapPin className="mt-0.5 size-4 shrink-0" aria-hidden />{a}</li>
            ))}
          </ul>
        </div>
      </div>
      <div className="border-t border-white/10 py-5 text-center text-xs text-brand-300">
        {t('footer.copyright')}
      </div>
    </footer>
  )
}
