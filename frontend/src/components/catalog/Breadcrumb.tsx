import { ChevronRight } from 'lucide-react'
import { Link } from 'react-router'

export function Breadcrumb({ items }: { items: { label: string; to?: string }[] }) {
  return (
    <nav aria-label="breadcrumb" className="text-sm text-gray-500">
      <ol className="flex flex-wrap items-center gap-1.5">
        {items.map((item, i) => (
          <li key={i} className="flex items-center gap-1.5">
            {i > 0 && <ChevronRight className="size-3.5 text-gray-300 rtl:rotate-180" aria-hidden />}
            {item.to ? <Link to={item.to} className="hover:text-brand-700">{item.label}</Link> : <span className="text-gray-700" aria-current="page">{item.label}</span>}
          </li>
        ))}
      </ol>
    </nav>
  )
}
