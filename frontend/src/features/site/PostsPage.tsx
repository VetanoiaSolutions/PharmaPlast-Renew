import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { CalendarDays, ImageOff } from 'lucide-react'
import { useState } from 'react'
import { Link } from 'react-router'
import { useTranslation } from 'react-i18next'
import { mediaUrl } from '../../api/client'
import { siteApi } from '../../api/site'
import type { PostCard, PostKind } from '../../api/types'
import { Pagination } from '../../components/ui/Pagination'
import { EmptyState, ErrorState, Skeleton } from '../../components/ui/States'
import { useLocalized } from '../../lib/useLocalized'
import { usePageTitle } from '../../lib/usePageTitle'

export const formatDate = (iso: string, lang: string) =>
  new Date(iso).toLocaleDateString(lang === 'ar' ? 'ar-EG' : 'en-GB', { day: 'numeric', month: 'long', year: 'numeric', numberingSystem: 'latn' })

/** /blog and /events: published posts of one kind, newest first. */
export function PostsPage({ kind }: { kind: PostKind }) {
  const { t } = useTranslation()
  const [page, setPage] = useState(1)
  const title = kind === 'Event' ? t('site.events') : t('site.blog')
  usePageTitle(title)
  const q = useQuery({ queryKey: ['posts', kind, page], queryFn: () => siteApi.posts({ kind, pageNumber: page, pageSize: 12 }), placeholderData: keepPreviousData })

  return (
    <div className="mx-auto max-w-7xl px-4 py-14 sm:px-6">
      <h1 className="text-3xl font-bold text-brand-900 sm:text-4xl">{title}</h1>
      <div className="mt-10">
        {q.isPending ? <div className="grid gap-6 sm:grid-cols-2 lg:grid-cols-3">{Array.from({ length: 6 }, (_, i) => <Skeleton key={i} className="h-80" />)}</div>
          : q.isError ? <ErrorState onRetry={() => q.refetch()} />
          : q.data.data.length === 0 ? <EmptyState title={t('site.noPosts')} />
          : <>
              <div className="grid gap-6 sm:grid-cols-2 lg:grid-cols-3">{q.data.data.map(p => <PostCardView key={p.id} post={p} />)}</div>
              <Pagination info={q.data.paginationHeader} onPage={setPage} />
            </>}
      </div>
    </div>
  )
}

function PostCardView({ post }: { post: PostCard }) {
  const { t } = useTranslation()
  const { pick, path, lang } = useLocalized()
  return (
    <Link to={path(`/news/${post.slug}`)} className="group flex flex-col overflow-hidden rounded-2xl bg-white ring-1 ring-gray-200 transition hover:-translate-y-0.5 hover:shadow-lg">
      <div className="aspect-[16/10] bg-gray-50">
        {post.imageUrl ? <img src={mediaUrl(post.imageUrl)} alt="" loading="lazy" className="size-full object-cover" />
          : <div className="flex size-full items-center justify-center text-gray-300"><ImageOff className="size-8" /></div>}
      </div>
      <div className="flex flex-1 flex-col p-5">
        <p className="flex items-center gap-1.5 text-xs text-gray-500"><CalendarDays className="size-3.5" />{formatDate(post.publishedAt, lang)}</p>
        <h2 className="mt-2 font-semibold text-gray-900 group-hover:text-brand-700">{pick(post.title, post.arTitle)}</h2>
        {post.excerpt && <p className="mt-2 line-clamp-3 text-sm text-gray-600">{pick(post.excerpt, post.arExcerpt)}</p>}
        <span className="mt-auto pt-4 text-sm font-semibold text-brand-600">{t('site.readMore')} →</span>
      </div>
    </Link>
  )
}
