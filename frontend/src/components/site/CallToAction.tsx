import { useTranslation } from 'react-i18next'
import { ButtonLink } from '../ui/Button'
import { useLocalized } from '../../lib/useLocalized'

export function CallToAction() {
  const { t } = useTranslation()
  const { path } = useLocalized()
  return (
    <section className="mx-auto max-w-7xl px-4 sm:px-6">
      <div className="flex flex-col items-start gap-6 rounded-3xl bg-brand-700 px-8 py-12 text-white sm:flex-row sm:items-center sm:justify-between sm:px-12">
        <div><h2 className="text-2xl font-bold">{t('home.ctaTitle')}</h2><p className="mt-2 text-brand-100">{t('home.ctaText')}</p></div>
        <ButtonLink to={path('/contact')} variant="secondary" className="shrink-0">{t('home.ctaButton')}</ButtonLink>
      </div>
    </section>
  )
}
