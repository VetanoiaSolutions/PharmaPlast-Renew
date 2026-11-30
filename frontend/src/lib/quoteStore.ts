import { useSyncExternalStore } from 'react'
import { readJson, writeJson } from './storage'

/** The visitor's quote list ("cart" without prices), kept in localStorage so it survives page reloads. */
export interface QuoteItem {
  id: number; slug: string; name: string; arName: string | null; imageUrl: string | null
  quantity: number | null; note: string
}

const KEY = 'pp.quote'
let items: QuoteItem[] = readJson<QuoteItem[]>('local', KEY, [])
const listeners = new Set<() => void>()

function set(next: QuoteItem[]) {
  items = next
  writeJson('local', KEY, next)
  listeners.forEach(l => l())
}

// Keep several open tabs in sync.
window.addEventListener('storage', e => {
  if (e.key === KEY) { items = readJson<QuoteItem[]>('local', KEY, []); listeners.forEach(l => l()) }
})

export const quoteStore = {
  add: (item: Omit<QuoteItem, 'quantity' | 'note'>) => {
    if (!items.some(i => i.id === item.id)) set([...items, { ...item, quantity: null, note: '' }])
  },
  remove: (id: number) => set(items.filter(i => i.id !== id)),
  update: (id: number, patch: Partial<Pick<QuoteItem, 'quantity' | 'note'>>) => set(items.map(i => (i.id === id ? { ...i, ...patch } : i))),
  clear: () => set([]),
}

export function useQuoteItems() {
  return useSyncExternalStore(
    cb => { listeners.add(cb); return () => listeners.delete(cb) },
    () => items,
  )
}
