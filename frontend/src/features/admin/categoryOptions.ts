import type { AdminCategory } from '../../api/types'

/** Flat list in tree order with a depth, for <select>s and checkbox lists. */
export function categoryOptions(all: AdminCategory[]) {
  const byParent = new Map<number | null, AdminCategory[]>()
  for (const c of all) byParent.set(c.parentId, [...(byParent.get(c.parentId) ?? []), c])
  const ids = new Set(all.map(c => c.id))
  const out: { category: AdminCategory; depth: number; path: string }[] = []
  const walk = (parent: number | null, depth: number, prefix: string) => {
    for (const c of byParent.get(parent) ?? []) {
      const path = prefix ? `${prefix} › ${c.name}` : c.name
      out.push({ category: c, depth, path })
      if (depth < 10) walk(c.id, depth + 1, path)
    }
  }
  walk(null, 0, '')
  // Categories whose parent no longer exists still need to be listed.
  for (const c of all) if (c.parentId !== null && !ids.has(c.parentId) && !out.some(o => o.category.id === c.id)) out.push({ category: c, depth: 0, path: c.name })
  return out
}
