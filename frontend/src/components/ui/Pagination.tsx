import { ChevronLeft, ChevronRight } from 'lucide-react'
import { useTranslation } from 'react-i18next'
import type { Pagination as P } from '../../api/types'

export function Pagination({ info, onPage }: { info?: P; onPage: (page: number) => void }) {
  const { t } = useTranslation()
  if (!info || info.totalPages <= 1) return null
  const { currentPage: page, totalPages: total } = info
  const btn = 'inline-flex items-center gap-1 rounded-lg px-3 py-2 text-sm font-medium text-gray-700 ring-1 ring-inset ring-gray-200 hover:bg-gray-50 disabled:opacity-40 disabled:hover:bg-transparent'
  return (
    <nav aria-label="pagination" className="mt-10 flex items-center justify-center gap-3">
      <button type="button" className={btn} disabled={page <= 1} onClick={() => onPage(page - 1)}>
        <ChevronLeft className="size-4 rtl:rotate-180" aria-hidden />{t('common.previous')}
      </button>
      <span className="text-sm text-gray-600">{t('common.pageOf', { page, total })}</span>
      <button type="button" className={btn} disabled={page >= total} onClick={() => onPage(page + 1)}>
        {t('common.next')}<ChevronRight className="size-4 rtl:rotate-180" aria-hidden />
      </button>
    </nav>
  )
}
