import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useEffect, useState } from 'react'
import { Link, useParams, useSearchParams } from 'react-router'
import { adminApi } from '../../api/admin'
import { ApiError } from '../../api/client'
import { quoteStatuses, type QuoteStatus } from '../../api/types'
import { Button } from '../../components/ui/Button'
import { SelectField, TextArea } from '../../components/ui/Field'
import { Pagination } from '../../components/ui/Pagination'
import { EmptyState, ErrorState, Spinner } from '../../components/ui/States'
import { useToast } from '../../components/ui/Toast'
import { PageHeader } from './AdminLayout'

const statusLabel: Record<QuoteStatus, string> = { New: 'New', InProgress: 'In progress', Answered: 'Answered', Closed: 'Closed' }
const statusClass: Record<QuoteStatus, string> = { New: 'bg-brand-50 text-brand-700', InProgress: 'bg-amber-50 text-amber-700', Answered: 'bg-mint-50 text-mint-500', Closed: 'bg-gray-100 text-gray-600' }
export const StatusBadge = ({ s }: { s: QuoteStatus }) => <span className={`rounded-full px-2 py-0.5 text-xs font-medium ${statusClass[s]}`}>{statusLabel[s]}</span>
export const fmtDate = (iso: string) => new Date(iso).toLocaleString('en-GB', { dateStyle: 'medium', timeStyle: 'short' })

export function QuotesPage() {
  const [params, setParams] = useSearchParams()
  const status = (params.get('status') as QuoteStatus | null) ?? undefined
  const page = Number(params.get('page')) || 1
  const q = useQuery({ queryKey: ['admin', 'quotes', { status, page }], queryFn: () => adminApi.quotes({ status, pageNumber: page }), placeholderData: keepPreviousData })

  return (
    <>
      <PageHeader title="Quote requests" />
      <div className="mb-4 flex flex-wrap gap-2">
        {[undefined, ...quoteStatuses].map(s => (
          <button key={s ?? 'all'} type="button" onClick={() => setParams(s ? { status: s } : {})}
            className={`rounded-full px-3 py-1.5 text-sm ${status === s ? 'bg-brand-600 text-white' : 'bg-white text-gray-700 ring-1 ring-gray-200 hover:bg-gray-50'}`}>
            {s ? statusLabel[s] : 'All'}
          </button>
        ))}
      </div>
      {q.isPending ? <Spinner /> : q.isError ? <ErrorState onRetry={() => q.refetch()} /> : q.data.data.length === 0 ? <EmptyState title="No quote requests" /> : (
        <div className="overflow-x-auto rounded-2xl bg-white ring-1 ring-gray-200">
          <table className="w-full text-sm">
            <thead className="bg-gray-50 text-xs text-gray-500 uppercase"><tr><th className="px-4 py-3 text-start">#</th><th className="px-4 py-3 text-start">From</th><th className="px-4 py-3 text-start">Company / country</th><th className="px-4 py-3 text-end">Products</th><th className="px-4 py-3 text-start">Received</th><th className="px-4 py-3 text-start">Status</th></tr></thead>
            <tbody className="divide-y divide-gray-100">
              {q.data.data.map(r => (
                <tr key={r.id} className="hover:bg-gray-50">
                  <td className="px-4 py-2.5 text-gray-500">{r.id}</td>
                  <td className="px-4 py-2.5"><Link to={`/admin/quotes/${r.id}`} className="font-medium text-gray-900 hover:text-brand-700">{r.fullName}</Link><p className="text-xs text-gray-500">{r.email}</p></td>
                  <td className="px-4 py-2.5 text-gray-600">{[r.company, r.country].filter(Boolean).join(' · ') || '—'}</td>
                  <td className="px-4 py-2.5 text-end">{r.itemCount}</td>
                  <td className="px-4 py-2.5 text-gray-600">{fmtDate(r.creationDate)}</td>
                  <td className="px-4 py-2.5"><StatusBadge s={r.status} /></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      <Pagination info={q.data?.paginationHeader} onPage={p => setParams(status ? { status, page: String(p) } : { page: String(p) })} />
    </>
  )
}

export function QuoteDetailPage() {
  const id = Number(useParams().id)
  const toast = useToast()
  const client = useQueryClient()
  const q = useQuery({ queryKey: ['admin', 'quote', id], queryFn: () => adminApi.quote(id) })
  const [status, setStatus] = useState<QuoteStatus>('New')
  const [note, setNote] = useState('')
  useEffect(() => { if (q.data) { setStatus(q.data.data.status); setNote(q.data.data.adminNote ?? '') } }, [q.data])
  const save = useMutation({
    mutationFn: () => adminApi.updateQuote({ id, status, adminNote: note }),
    onSuccess: () => { toast('success', 'Quote request updated'); void client.invalidateQueries({ queryKey: ['admin'] }) },
    onError: e => toast('error', e instanceof ApiError ? e.message : 'Save failed'),
  })
  if (q.isPending) return <Spinner />
  if (q.isError) return <ErrorState onRetry={() => q.refetch()} />
  const r = q.data.data

  return (
    <>
      <PageHeader title={`Quote request #${r.id}`}><Link to="/admin/quotes" className="text-sm text-gray-500 hover:text-gray-800">← All quote requests</Link></PageHeader>
      <div className="grid gap-6 xl:grid-cols-[1fr_22rem]">
        <div className="space-y-6">
          <section className="rounded-2xl bg-white p-5 ring-1 ring-gray-200">
            <h2 className="mb-3 font-semibold text-gray-900">Products</h2>
            <ul className="divide-y divide-gray-100">
              {r.items.map((i, n) => (
                <li key={n} className="flex flex-wrap justify-between gap-2 py-2.5 text-sm">
                  <div>
                    {i.productSlug ? <a href={`/en/product/${i.productSlug}`} target="_blank" rel="noreferrer" className="font-medium text-brand-700 hover:underline">{i.productName}</a> : <span className="font-medium">{i.productName}</span>}
                    {i.note && <p className="text-gray-500">{i.note}</p>}
                  </div>
                  <span className="text-gray-700">{i.quantity ? `Qty ${i.quantity.toLocaleString('en-GB')}` : 'Qty not given'}</span>
                </li>
              ))}
            </ul>
          </section>
          {r.message && <section className="rounded-2xl bg-white p-5 ring-1 ring-gray-200"><h2 className="mb-2 font-semibold text-gray-900">Message</h2><p className="text-sm whitespace-pre-line text-gray-700">{r.message}</p></section>}
        </div>
        <div className="space-y-6">
          <section className="space-y-1 rounded-2xl bg-white p-5 text-sm ring-1 ring-gray-200">
            <h2 className="mb-2 font-semibold text-gray-900">Customer</h2>
            <p className="font-medium">{r.fullName}</p>
            <p><a href={`mailto:${r.email}?subject=${encodeURIComponent(`Your Pharmaplast quote request #${r.id}`)}`} className="text-brand-700 hover:underline">{r.email}</a></p>
            {r.phone && <p dir="ltr" className="text-start">{r.phone}</p>}
            {r.company && <p>{r.company}</p>}
            {r.country && <p>{r.country}</p>}
            <p className="pt-2 text-xs text-gray-500">Received {fmtDate(r.creationDate)}</p>
          </section>
          <form className="space-y-4 rounded-2xl bg-white p-5 ring-1 ring-gray-200" onSubmit={e => { e.preventDefault(); save.mutate() }}>
            <SelectField label="Status" value={status} onChange={e => setStatus(e.target.value as QuoteStatus)}>{quoteStatuses.map(s => <option key={s} value={s}>{statusLabel[s]}</option>)}</SelectField>
            <TextArea label="Internal note" value={note} maxLength={4000} onChange={e => setNote(e.target.value)} hint="Only visible to staff." />
            <Button type="submit" disabled={save.isPending} className="w-full">Save</Button>
          </form>
        </div>
      </div>
    </>
  )
}
