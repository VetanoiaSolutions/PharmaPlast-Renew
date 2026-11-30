import { Briefcase, ChevronDown } from 'lucide-react'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { mediaUrl } from '../../api/client'
import type { ContentItem } from '../../api/types'
import { SmartLink } from '../../components/site/SmartLink'
import { SafeHtml } from '../../components/ui/SafeHtml'
import { EmptyState, Spinner } from '../../components/ui/States'
import { useContent } from '../../lib/useContent'
import { useLocalized } from '../../lib/useLocalized'
import { usePageTitle } from '../../lib/usePageTitle'

/** Careers: open positions from "careers.jobs". */
export function CareersPage() {
  const { t } = useTranslation()
  usePageTitle(t('site.careers'))
  const content = useContent('careers')
  const jobs = content.items('careers.jobs')
  return (
    <div className="mx-auto max-w-5xl px-4 py-14 sm:px-6">
      <h1 className="text-3xl font-bold text-brand-900 sm:text-4xl">{t('site.careersTitle')}</h1>
      <p className="mt-3 text-lg text-gray-600">{t('site.careersText')}</p>
      <div className="mt-10 space-y-6">
        {content.isPending ? <Spinner /> : jobs.length === 0 ? <EmptyState title={t('site.noJobs')} /> : jobs.map(j => <JobCard key={j.id} job={j} />)}
      </div>
    </div>
  )
}

function JobCard({ job }: { job: ContentItem }) {
  const { t } = useTranslation()
  const { pick, isAr } = useLocalized()
  const [open, setOpen] = useState(false)
  const title = pick(job.title, job.arTitle)
  return (
    <article className="overflow-hidden rounded-2xl bg-white ring-1 ring-gray-200">
      <div className="grid sm:grid-cols-[14rem_1fr]">
        {job.imageUrl ? <img src={mediaUrl(job.thumbUrl ?? job.imageUrl)} alt="" loading="lazy" className="h-48 w-full object-cover sm:h-full" />
          : <div className="flex h-32 items-center justify-center bg-brand-50 sm:h-full"><Briefcase className="size-10 text-brand-300" /></div>}
        <div className="p-6">
          <h2 className="text-xl font-bold text-gray-900">{title}</h2>
          <div className="mt-5 flex flex-wrap gap-3">
            {job.linkUrl && <SmartLink to={job.linkUrl} className="rounded-lg bg-brand-600 px-5 py-2.5 text-sm font-semibold text-white hover:bg-brand-700">{pick(job.linkText, job.arLinkText) || 'Apply'}</SmartLink>}
            {job.body && (
              <button type="button" onClick={() => setOpen(o => !o)} aria-expanded={open} className="inline-flex items-center gap-1 rounded-lg px-4 py-2.5 text-sm font-semibold text-brand-700 ring-1 ring-brand-200 hover:bg-brand-50">
                {open ? t('site.hideDetails') : t('site.showDetails')}<ChevronDown className={`size-4 transition ${open ? 'rotate-180' : ''}`} />
              </button>
            )}
          </div>
        </div>
      </div>
      {open && job.body && <div className="border-t border-gray-100 p-6" dir={isAr && !job.arBody ? 'ltr' : undefined}><SafeHtml html={pick(job.body, job.arBody)} /></div>}
    </article>
  )
}
