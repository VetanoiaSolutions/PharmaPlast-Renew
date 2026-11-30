import { useQuery } from '@tanstack/react-query'
import { Link } from 'react-router'
import { adminApi } from '../../api/admin'
import { ErrorState, Spinner } from '../../components/ui/States'
import { PageHeader } from './AdminLayout'

export function DashboardPage() {
  const q = useQuery({ queryKey: ['admin', 'dashboard'], queryFn: adminApi.dashboard })
  if (q.isPending) return <Spinner />
  if (q.isError) return <ErrorState onRetry={() => q.refetch()} />
  const d = q.data.data
  const cards = [
    { label: 'New quote requests', value: d.newQuotes, to: '/admin/quotes?status=New', highlight: d.newQuotes > 0 },
    { label: 'Unread messages', value: d.unreadMessages, to: '/admin/messages?unread=1', highlight: d.unreadMessages > 0 },
    { label: 'Visible products', value: `${d.productsVisible} / ${d.productsTotal}`, to: '/admin/products' },
    { label: 'Categories', value: d.categories, to: '/admin/categories' },
    { label: 'Images', value: d.mediaFiles, to: '/admin/media' },
  ]
  return (
    <>
      <PageHeader title="Dashboard" />
      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
        {cards.map(c => (
          <Link key={c.label} to={c.to} className={`rounded-2xl bg-white p-5 ring-1 transition hover:shadow-md ${c.highlight ? 'ring-brand-300' : 'ring-gray-200'}`}>
            <p className="text-sm text-gray-500">{c.label}</p>
            <p className={`mt-2 text-3xl font-bold ${c.highlight ? 'text-brand-700' : 'text-gray-900'}`}>{c.value}</p>
          </Link>
        ))}
      </div>
    </>
  )
}
