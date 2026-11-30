import { useQuery } from '@tanstack/react-query'
import { CalendarDays } from 'lucide-react'
import { useParams } from 'react-router'
import { useTranslation } from 'react-i18next'
import { ApiError, mediaUrl } from '../../api/client'
import { siteApi } from '../../api/site'
import { Breadcrumb } from '../../components/catalog/Breadcrumb'
import { SafeHtml } from '../../components/ui/SafeHtml'
import { ErrorState, Spinner } from '../../components/ui/States'
import { useLocalized } from '../../lib/useLocalized'
import { usePageTitle } from '../../lib/usePageTitle'
import { NotFoundPage } from '../NotFoundPage'
import { formatDate } from './PostsPage'

export function PostPage() {
  const { slug } = useParams()
  const { t } = useTranslation()
  const { pick, path, isAr, lang } = useLocalized()
  const q = useQuery({ queryKey: ['post', slug], queryFn: () => siteApi.post(slug!), retry: false })
  const post = q.data?.data
  usePageTitle(post ? pick(post.title, post.arTitle) : undefined)

  if (q.isPending) return <Spinner />
  if (q.error instanceof ApiError && q.error.status === 404) return <NotFoundPage />
  if (!post) return <div className="py-16"><ErrorState onRetry={() => q.refetch()} /></div>

  const listPath = post.kind === 'Event' ? '/events' : '/blog'
  const body = pick(post.body, post.arBody)
  return (
    <article className="mx-auto max-w-3xl px-4 py-10 sm:px-6">
      <Breadcrumb items={[{ label: t('nav.home'), to: path('/') }, { label: post.kind === 'Event' ? t('site.events') : t('site.blog'), to: path(listPath) }, { label: pick(post.title, post.arTitle) }]} />
      <h1 className="mt-6 text-3xl font-bold text-brand-900 sm:text-4xl">{pick(post.title, post.arTitle)}</h1>
      <p className="mt-3 flex items-center gap-1.5 text-sm text-gray-500"><CalendarDays className="size-4" />{formatDate(post.publishedAt, lang)}</p>
      {post.imageUrl && <img src={mediaUrl(post.imageUrl)} alt="" className="mt-8 w-full rounded-2xl" />}
      {isAr && body && !post.arBody && <p className="mt-8 rounded-lg bg-amber-50 px-4 py-2 text-sm text-amber-800">{t('site.englishOnly')}</p>}
      {body && <div dir={isAr && !post.arBody ? 'ltr' : undefined}><SafeHtml html={body} className="mt-8 text-lg" /></div>}
    </article>
  )
}
