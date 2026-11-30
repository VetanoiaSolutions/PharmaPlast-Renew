import { AlertTriangle, Loader2, PackageSearch } from 'lucide-react'
import type { ReactNode } from 'react'
import { useTranslation } from 'react-i18next'

export function Spinner({ label }: { label?: string }) {
  const { t } = useTranslation()
  return (
    <div role="status" className="flex items-center justify-center gap-3 py-16 text-gray-500">
      <Loader2 className="size-5 animate-spin" aria-hidden />
      <span className="text-sm">{label ?? t('common.loading')}</span>
    </div>
  )
}

export function ErrorState({ message, onRetry }: { message?: string; onRetry?: () => void }) {
  const { t } = useTranslation()
  return (
    <div role="alert" className="mx-auto flex max-w-md flex-col items-center gap-3 rounded-xl bg-red-50 px-6 py-10 text-center">
      <AlertTriangle className="size-7 text-red-500" aria-hidden />
      <p className="text-sm text-red-800">{message ?? t('common.error')}</p>
      {onRetry && <button type="button" onClick={onRetry} className="text-sm font-semibold text-red-700 underline">{t('common.retry')}</button>}
    </div>
  )
}

export function EmptyState({ title, text, action }: { title: string; text?: string; action?: ReactNode }) {
  return (
    <div className="mx-auto flex max-w-md flex-col items-center gap-3 px-6 py-14 text-center">
      <PackageSearch className="size-9 text-brand-300" aria-hidden />
      <p className="font-semibold text-gray-900">{title}</p>
      {text && <p className="text-sm text-gray-500">{text}</p>}
      {action}
    </div>
  )
}

export function Skeleton({ className = '' }: { className?: string }) {
  return <div aria-hidden className={`animate-pulse rounded-lg bg-gray-100 ${className}`} />
}
