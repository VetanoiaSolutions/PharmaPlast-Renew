import { useTranslation } from 'react-i18next'
import { ButtonLink } from '../components/ui/Button'
import { useLocalized } from '../lib/useLocalized'
import { usePageTitle } from '../lib/usePageTitle'

export function NotFoundPage() {
  const { t } = useTranslation()
  const { path } = useLocalized()
  usePageTitle(t('common.notFound'))
  return (
    <div className="mx-auto flex max-w-xl flex-col items-center px-4 py-28 text-center">
      <p className="text-6xl font-bold text-brand-200">404</p>
      <h1 className="mt-4 text-2xl font-bold text-gray-900">{t('common.notFound')}</h1>
      <p className="mt-2 text-gray-600">{t('common.notFoundText')}</p>
      <ButtonLink to={path('/')} className="mt-8">{t('common.backHome')}</ButtonLink>
    </div>
  )
}
