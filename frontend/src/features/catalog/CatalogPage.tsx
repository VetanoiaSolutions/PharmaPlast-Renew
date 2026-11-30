import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { Search, X } from 'lucide-react'
import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams, useSearchParams } from 'react-router'
import { useTranslation } from 'react-i18next'
import { catalogApi } from '../../api/catalog'
import { ApiError } from '../../api/client'
import { Breadcrumb } from '../../components/catalog/Breadcrumb'
import { ProductGrid } from '../../components/catalog/ProductCard'
import { Pagination } from '../../components/ui/Pagination'
import { EmptyState, ErrorState, Skeleton } from '../../components/ui/States'
import { useLocalized } from '../../lib/useLocalized'
import { usePageTitle } from '../../lib/usePageTitle'
import { NotFoundPage } from '../NotFoundPage'
import { CategoryTree } from './CategoryTree'

/** /products (all) and /category/:slug. Search text and page number live in the URL so results can be shared. */
export function CatalogPage() {
  const { t } = useTranslation()
  const { pick, path } = useLocalized()
  const { slug } = useParams()
  const navigate = useNavigate()
  const [params, setParams] = useSearchParams()
  const search = params.get('q') ?? ''
  const page = Math.max(1, Number(params.get('page')) || 1)
  const [draft, setDraft] = useState(search)
  useEffect(() => setDraft(search), [search])

  const tree = useQuery({ queryKey: ['categories'], queryFn: () => catalogApi.categories() })
  const category = useQuery({ queryKey: ['category', slug], queryFn: () => catalogApi.category(slug!), enabled: !!slug, retry: false })
  const products = useQuery({
    queryKey: ['products', { slug, search, page }],
    queryFn: () => catalogApi.products({ category: slug, search: search || undefined, pageNumber: page, pageSize: 24 }),
    placeholderData: keepPreviousData,
    retry: false,
  })

  const current = category.data?.data.category
  const title = current ? pick(current.name, current.arName) : t('catalog.title')
  usePageTitle(title)

  if (slug && category.error instanceof ApiError && category.error.status === 404) return <NotFoundPage />

  const update = (next: { q?: string; page?: number }) => {
    const p = new URLSearchParams(params)
    if (next.q !== undefined) { if (next.q) p.set('q', next.q); else p.delete('q'); p.delete('page') }
    if (next.page !== undefined) { if (next.page > 1) p.set('page', String(next.page)); else p.delete('page') }
    setParams(p)
    if (next.page !== undefined) window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  const total = products.data?.paginationHeader?.totalItems ?? 0
  const crumbs = [{ label: t('nav.home'), to: path('/') }, { label: t('nav.products'), to: slug ? path('/products') : undefined }]
  category.data?.data.breadcrumb.forEach((b, i, all) => crumbs.push({ label: pick(b.name, b.arName), to: i < all.length - 1 ? path(`/category/${b.slug}`) : undefined }))

  return (
    <div className="mx-auto max-w-7xl px-4 py-10 sm:px-6">
      <Breadcrumb items={crumbs} />
      <div className="mt-6 flex flex-col gap-2">
        <h1 className="text-3xl font-bold text-brand-900 sm:text-4xl">{title}</h1>
        {current?.description && <p className="max-w-3xl text-gray-600">{pick(current.description, current.arDescription)}</p>}
      </div>

      <div className="mt-8 grid gap-10 lg:grid-cols-[16rem_1fr]">
        <aside className="hidden lg:block">
          <h2 className="mb-3 text-xs font-semibold tracking-wide text-gray-500 uppercase">{t('catalog.categories')}</h2>
          <Link to={path('/products')} className={`mb-1 block rounded-md px-2 py-1.5 text-sm ${!slug ? 'bg-brand-50 font-semibold text-brand-700' : 'text-gray-700 hover:text-brand-700'}`}>{t('catalog.allCategories')}</Link>
          {tree.data && <CategoryTree key={slug} nodes={tree.data.data} activeSlug={slug} />}
        </aside>

        <div>
          <div className="flex flex-col gap-3 sm:flex-row sm:items-center">
            <form role="search" className="relative flex-1" onSubmit={e => { e.preventDefault(); update({ q: draft.trim() }) }}>
              <Search className="pointer-events-none absolute start-3 top-1/2 size-4 -translate-y-1/2 text-gray-400" aria-hidden />
              <input
                type="search" value={draft} onChange={e => setDraft(e.target.value)} placeholder={t('catalog.searchPlaceholder')} aria-label={t('common.search')}
                className="w-full rounded-xl border-0 py-3 ps-10 pe-10 text-sm ring-1 ring-gray-300 ring-inset focus:ring-2 focus:ring-brand-500"
              />
              {search && (
                <button type="button" onClick={() => update({ q: '' })} className="absolute end-2 top-1/2 -translate-y-1/2 rounded p-1 text-gray-400 hover:text-gray-700" aria-label={t('catalog.clearFilters')}><X className="size-4" /></button>
              )}
            </form>
            {tree.data && (
              <select
                className="rounded-xl border-0 py-3 text-sm ring-1 ring-gray-300 ring-inset lg:hidden" aria-label={t('catalog.categories')}
                value={slug ?? ''} onChange={e => navigate(e.target.value ? path(`/category/${e.target.value}`) : path('/products'))}
              >
                <option value="">{t('catalog.allCategories')}</option>
                {flatten(tree.data.data).map(({ node, depth }) => (
                  <option key={node.id} value={node.slug}>{'  '.repeat(depth)}{pick(node.name, node.arName)}</option>
                ))}
              </select>
            )}
          </div>

          {!!current?.children.length && (
            <div className="mt-5 flex flex-wrap gap-2" aria-label={t('catalog.subcategories')}>
              {current.children.map(c => (
                <Link key={c.id} to={path(`/category/${c.slug}`)} className="rounded-full bg-white px-3 py-1.5 text-sm text-gray-700 ring-1 ring-gray-200 hover:text-brand-700 hover:ring-brand-300">
                  {pick(c.name, c.arName)} <span className="text-gray-400">{c.productCount}</span>
                </Link>
              ))}
            </div>
          )}

          <p className="mt-6 mb-4 text-sm text-gray-500" aria-live="polite">{products.data && t('catalog.results', { count: total })}</p>

          {products.isPending ? (
            <div className="grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">{Array.from({ length: 8 }, (_, i) => <Skeleton key={i} className="h-72" />)}</div>
          ) : products.isError ? (
            <ErrorState onRetry={() => products.refetch()} />
          ) : total === 0 ? (
            <EmptyState title={t('catalog.noResults')} action={search ? <button type="button" className="text-sm font-semibold text-brand-600" onClick={() => update({ q: '' })}>{t('catalog.clearFilters')}</button> : undefined} />
          ) : (
            <div className={products.isPlaceholderData ? 'opacity-60 transition-opacity' : ''}>
              <ProductGrid products={products.data.data} />
              <Pagination info={products.data.paginationHeader} onPage={p => update({ page: p })} />
            </div>
          )}
        </div>
      </div>
    </div>
  )
}

function flatten(nodes: import('../../api/types').CategoryNode[], depth = 0): { node: import('../../api/types').CategoryNode; depth: number }[] {
  return nodes.flatMap(n => [{ node: n, depth }, ...flatten(n.children, depth + 1)])
}
