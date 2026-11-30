import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useState } from 'react'
import { useSearchParams } from 'react-router'
import { adminApi } from '../../api/admin'
import { Pagination } from '../../components/ui/Pagination'
import { EmptyState, ErrorState, Spinner } from '../../components/ui/States'
import { PageHeader } from './AdminLayout'
import { fmtDate } from './QuotesPage'

export function MessagesPage() {
  const [params, setParams] = useSearchParams()
  const unread = params.get('unread') === '1'
  const [page, setPage] = useState(1)
  const [openId, setOpenId] = useState<number | null>(null)
  const client = useQueryClient()
  const q = useQuery({ queryKey: ['admin', 'messages', { unread, page }], queryFn: () => adminApi.messages({ isRead: unread ? false : undefined, pageNumber: page }), placeholderData: keepPreviousData })
  const mark = useMutation({ mutationFn: (v: { id: number; isRead: boolean }) => adminApi.setMessageRead(v.id, v.isRead), onSuccess: () => client.invalidateQueries({ queryKey: ['admin'] }) })

  return (
    <>
      <PageHeader title="Messages" />
      <div className="mb-4 flex gap-2">
        {[false, true].map(u => (
          <button key={String(u)} type="button" onClick={() => { setParams(u ? { unread: '1' } : {}); setPage(1) }}
            className={`rounded-full px-3 py-1.5 text-sm ${unread === u ? 'bg-brand-600 text-white' : 'bg-white text-gray-700 ring-1 ring-gray-200'}`}>{u ? 'Unread' : 'All'}</button>
        ))}
      </div>
      {q.isPending ? <Spinner /> : q.isError ? <ErrorState onRetry={() => q.refetch()} /> : q.data.data.length === 0 ? <EmptyState title="No messages" /> : (
        <ul className="divide-y divide-gray-100 rounded-2xl bg-white ring-1 ring-gray-200">
          {q.data.data.map(m => (
            <li key={m.id}>
              <button type="button" className="flex w-full items-start gap-3 px-4 py-3 text-start hover:bg-gray-50" aria-expanded={openId === m.id}
                onClick={() => { setOpenId(openId === m.id ? null : m.id); if (!m.isRead) mark.mutate({ id: m.id, isRead: true }) }}>
                <span className={`mt-1.5 size-2 shrink-0 rounded-full ${m.isRead ? 'bg-transparent' : 'bg-brand-600'}`} aria-label={m.isRead ? undefined : 'unread'} />
                <div className="min-w-0 flex-1">
                  <div className="flex flex-wrap justify-between gap-2"><span className={`text-sm ${m.isRead ? 'text-gray-700' : 'font-semibold text-gray-900'}`}>{m.fullName} · {m.email}</span><span className="text-xs text-gray-500">{fmtDate(m.creationDate)}</span></div>
                  <p className="truncate text-sm text-gray-500">{m.subject ? `${m.subject} — ` : ''}{m.message}</p>
                </div>
              </button>
              {openId === m.id && (
                <div className="space-y-3 bg-gray-50 px-9 py-4 text-sm">
                  <p className="whitespace-pre-line text-gray-800">{m.message}</p>
                  {m.phone && <p className="text-gray-600">Phone: <span dir="ltr">{m.phone}</span></p>}
                  <div className="flex gap-4">
                    <a className="font-semibold text-brand-700 hover:underline" href={`mailto:${m.email}?subject=${encodeURIComponent('Re: ' + (m.subject ?? 'Your message to Pharmaplast'))}`}>Reply by email</a>
                    <button type="button" className="text-gray-600 hover:underline" onClick={() => mark.mutate({ id: m.id, isRead: false })}>Mark as unread</button>
                  </div>
                </div>
              )}
            </li>
          ))}
        </ul>
      )}
      <Pagination info={q.data?.paginationHeader} onPage={setPage} />
    </>
  )
}
