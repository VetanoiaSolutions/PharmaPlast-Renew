import { ChevronDown } from 'lucide-react'
import { useState } from 'react'
import { Link } from 'react-router'
import type { CategoryNode } from '../../api/types'
import { useLocalized } from '../../lib/useLocalized'

/** Sidebar tree. The branch holding the active category starts expanded. */
export function CategoryTree({ nodes, activeSlug, depth = 0 }: { nodes: CategoryNode[]; activeSlug?: string; depth?: number }) {
  return (
    <ul className={depth ? 'ms-3 mt-1 space-y-0.5 border-s border-gray-200 ps-2' : 'space-y-0.5'}>
      {nodes.map(n => <TreeItem key={n.id} node={n} activeSlug={activeSlug} depth={depth} />)}
    </ul>
  )
}

const contains = (node: CategoryNode, slug?: string): boolean => !!slug && (node.slug === slug || node.children.some(c => contains(c, slug)))

function TreeItem({ node, activeSlug, depth }: { node: CategoryNode; activeSlug?: string; depth: number }) {
  const { pick, path } = useLocalized()
  const [open, setOpen] = useState(() => contains(node, activeSlug))
  const active = node.slug === activeSlug
  return (
    <li>
      <div className="flex items-center">
        <Link
          to={path(`/category/${node.slug}`)}
          aria-current={active ? 'page' : undefined}
          className={`flex-1 rounded-md px-2 py-1.5 text-sm ${active ? 'bg-brand-50 font-semibold text-brand-700' : 'text-gray-700 hover:text-brand-700'}`}
        >
          {pick(node.name, node.arName)} <span className="text-xs text-gray-400">({node.productCount})</span>
        </Link>
        {node.children.length > 0 && (
          <button type="button" onClick={() => setOpen(o => !o)} aria-expanded={open} aria-label={pick(node.name, node.arName)} className="rounded p-1 text-gray-400 hover:text-gray-700">
            <ChevronDown className={`size-4 transition ${open ? '' : '-rotate-90 rtl:rotate-90'}`} />
          </button>
        )}
      </div>
      {open && node.children.length > 0 && <CategoryTree nodes={node.children} activeSlug={activeSlug} depth={depth + 1} />}
    </li>
  )
}
