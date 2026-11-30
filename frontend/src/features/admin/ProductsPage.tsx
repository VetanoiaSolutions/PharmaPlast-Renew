import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { ImageOff, Plus, Search } from 'lucide-react'
import { useState } from 'react'
import { Link, useSearchParams } from 'react-router'
import { adminApi } from '../../api/admin'
import { mediaUrl } from '../../api/client'
import { ButtonLink } from '../../components/ui/Button'
import { Pagination } from '../../components/ui/Pagination'
import { EmptyState, ErrorState, Spinner } from '../../components/ui/States'
import { PageHeader } from './AdminLayout'
import { categoryOptions } from './categoryOptions'

export function ProductsPage() {
  const [params, setParams] = useSearchParams()
  const search = params.get('q') ?? ''
  const categoryId = Number(params.get('category')) || undefined
  const status = params.get('status')
  const page = Number(params.get('page')) || 1
  const [draft, setDraft] = useState(search)

  const categories = useQuery({ queryKey: ['admin', 'categories'], queryFn: adminApi.categories })
  const q = useQuery({
    queryKey: ['admin', 'products', { search, categoryId, status, page }],
    queryFn: () => adminApi.products({ search: search || undefined, categoryId, isActive: status === null ? undefined : status === 'visible', pageNumber: page, pageSize: 25 }),
    placeholderData: keepPreviousData,
  })
  const set = (key: string, value: string | undefined) => {
    const p = new URLSearchParams(params)
    if (value) p.set(key, value); else p.delete(key)
    if (key !== 'page') p.delete('page')
    setParams(p)
  }

  return (
    <>
      <PageHeader title="Products" actions={<ButtonLink to="/admin/products/new"><Plus className="size-4" />New product</ButtonLink>}>
        {q.data && <p className="mt-1 text-sm text-gray-500">{q.data.paginationHeader?.totalItems} products</p>}
      </PageHeader>

      <div className="mb-4 flex flex-wrap gap-3">
        <form className="relative min-w-60 flex-1" onSubmit={e => { e.preventDefault(); set('q', draft.trim()) }}>
          <Search className="pointer-events-none absolute start-3 top-1/2 size-4 -translate-y-1/2 text-gray-400" />
          <input type="search" value={draft} onChange={e => setDraft(e.target.value)} placeholder="Search name, code or slug" className="w-full rounded-lg border-0 py-2 ps-9 text-sm ring-1 ring-gray-300" />
        </form>
        <select className="rounded-lg border-0 py-2 text-sm ring-1 ring-gray-300" value={categoryId ?? ''} onChange={e => set('category', e.target.value)} aria-label="Category">
          <option value="">All categories</option>
          {categories.data && categoryOptions(categories.data.data).map(o => <option key={o.category.id} value={o.category.id}>{'  '.repeat(o.depth)}{o.category.name}</option>)}
        </select>
        <select className="rounded-lg border-0 py-2 text-sm ring-1 ring-gray-300" value={status ?? ''} onChange={e => set('status', e.target.value)} aria-label="Status">
          <option value="">Any status</option><option value="visible">Visible</option><option value="hidden">Hidden</option>
        </select>
      </div>

      {q.isPending ? <Spinner /> : q.isError ? <ErrorState onRetry={() => q.refetch()} /> : q.data.data.length === 0 ? <EmptyState title="No products found" /> : (
        <div className={`overflow-x-auto rounded-2xl bg-white ring-1 ring-gray-200 ${q.isPlaceholderData ? 'opacity-60' : ''}`}>
          <table className="w-full text-sm">
            <thead className="bg-gray-50 text-start text-xs text-gray-500 uppercase">
              <tr><th className="w-16 px-4 py-3" /><th className="px-4 py-3 text-start">Product</th><th className="px-4 py-3 text-start">Categories</th><th className="px-4 py-3 text-start">Status</th></tr>
            </thead>
            <tbody className="divide-y divide-gray-100">
              {q.data.data.map(p => (
                <tr key={p.id} className="hover:bg-gray-50">
                  <td className="px-4 py-2">
                    <div className="flex size-12 items-center justify-center rounded-lg bg-gray-50 ring-1 ring-gray-100">
                      {p.imageUrl ? <img src={mediaUrl(p.imageUrl)} alt="" className="size-full object-contain p-1" loading="lazy" /> : <ImageOff className="size-4 text-gray-300" />}
                    </div>
                  </td>
                  <td className="px-4 py-2">
                    <Link to={`/admin/products/${p.id}`} className="font-medium text-gray-900 hover:text-brand-700">{p.name}</Link>
                    <p className="text-xs text-gray-500">{p.sku ? `${p.sku} · ` : ''}/{p.slug}</p>
                  </td>
                  <td className="max-w-xs px-4 py-2 text-gray-600"><span className="line-clamp-2">{p.categoryNames.join(', ') || '—'}</span></td>
                  <td className="px-4 py-2">
                    <span className={`rounded-full px-2 py-0.5 text-xs font-medium ${p.isActive ? 'bg-mint-50 text-mint-500' : 'bg-gray-100 text-gray-600'}`}>{p.isActive ? 'Visible' : 'Hidden'}</span>
                    {p.isNew && <span className="ms-1 rounded-full bg-brand-50 px-2 py-0.5 text-xs font-medium text-brand-700">New</span>}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      <Pagination info={q.data?.paginationHeader} onPage={p => set('page', String(p))} />
    </>
  )
}
