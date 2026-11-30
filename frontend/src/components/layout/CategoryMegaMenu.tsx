import { useQuery } from '@tanstack/react-query'
import { ChevronRight, Grip } from 'lucide-react'
import { useEffect, useId, useRef, useState } from 'react'
import { Link, useLocation } from 'react-router'
import { useTranslation } from 'react-i18next'
import { catalogApi } from '../../api/catalog'
import { mediaUrl } from '../../api/client'
import type { CategoryNode } from '../../api/types'
import { useLocalized } from '../../lib/useLocalized'

/**
 * "Browse categories" button + mega menu (desktop). Built from the live category tree, so it follows the admin:
 * order = category Sort order, icon = category Icon, only categories with visible products appear.
 * Left: top-level categories. Right: the hovered category's sub-categories as column headings, their children below.
 */
export function CategoryMegaMenu() {
  const { t } = useTranslation()
  const { pick, path, lang } = useLocalized()
  const location = useLocation()
  const tree = useQuery({ queryKey: ['categories', lang], queryFn: () => catalogApi.categories(lang) })
  const roots = tree.data?.data ?? []
  const [open, setOpen] = useState(false)
  const [activeId, setActiveId] = useState<number | null>(null)
  const wrapper = useRef<HTMLDivElement>(null)
  const closeTimer = useRef<number | undefined>(undefined)
  const panelId = useId()

  const active = roots.find(r => r.id === activeId) ?? roots[0]

  // Close on navigation, outside click and Escape.
  useEffect(() => setOpen(false), [location.pathname, location.search])
  useEffect(() => {
    if (!open) return
    const onDown = (e: PointerEvent) => { if (!wrapper.current?.contains(e.target as Node)) setOpen(false) }
    const onKey = (e: KeyboardEvent) => { if (e.key === 'Escape') setOpen(false) }
    document.addEventListener('pointerdown', onDown)
    document.addEventListener('keydown', onKey)
    return () => { document.removeEventListener('pointerdown', onDown); document.removeEventListener('keydown', onKey) }
  }, [open])

  // Hover opens; leaving closes after a short delay so the pointer can travel from the button to the panel.
  const enter = () => { window.clearTimeout(closeTimer.current); setOpen(true) }
  const leave = () => { closeTimer.current = window.setTimeout(() => setOpen(false), 180) }

  return (
    <div ref={wrapper} className="relative h-full" onMouseEnter={enter} onMouseLeave={leave}>
      <button
        type="button" aria-expanded={open} aria-controls={panelId} onClick={() => setOpen(o => !o)}
        className="flex h-full w-72 items-center gap-4 bg-leaf-500 px-6 text-base font-semibold text-white transition-colors hover:bg-leaf-600"
      >
        <Grip className="size-5" aria-hidden />{t('nav.browseCategories')}
      </button>

      {open && roots.length > 0 && (
        <div id={panelId} className="absolute start-0 top-full z-50 flex max-h-[calc(100svh-var(--header-h,8rem)-1rem)] w-[min(80rem,calc(100vw-2rem))] overflow-hidden rounded-b-xl bg-white shadow-2xl ring-1 ring-black/5">
          <ul className="w-72 shrink-0 overflow-y-auto border-e border-gray-100 py-2" role="menu" aria-label={t('nav.browseCategories')}>
            {roots.map(r => {
              const isActive = r.id === active?.id
              return (
                <li key={r.id} role="none">
                  <Link
                    role="menuitem" to={path(`/category/${r.slug}`)}
                    onMouseEnter={() => setActiveId(r.id)} onFocus={() => setActiveId(r.id)}
                    className={`mx-2 flex items-center gap-3 rounded-lg px-3 py-2.5 text-[15px] font-medium transition-colors ${isActive ? 'bg-gray-50 text-leaf-600' : 'text-gray-800 hover:text-leaf-600'}`}
                  >
                    <span className="flex size-8 shrink-0 items-center justify-center">
                      {r.iconUrl ? <img src={mediaUrl(r.iconUrl)} alt="" className="max-h-8 max-w-8 object-contain" loading="lazy" />
                        : <span className="size-2 rounded-full bg-gray-300" />}
                    </span>
                    <span className="flex-1 leading-tight">{pick(r.name, r.arName)}</span>
                    {r.children.length > 0 && <ChevronRight className="size-4 text-gray-400 rtl:rotate-180" aria-hidden />}
                  </Link>
                </li>
              )
            })}
          </ul>

          {active && <SubPanel node={active} />}
        </div>
      )}
    </div>
  )
}

function SubPanel({ node }: { node: CategoryNode }) {
  const { t } = useTranslation()
  const { pick, path } = useLocalized()
  const leafChildren = node.children.filter(c => c.children.length === 0)
  const groups = node.children.filter(c => c.children.length > 0)

  return (
    <div className="min-w-0 flex-1 overflow-y-auto px-10 py-7">
      <div className="mb-6 flex items-baseline justify-between gap-4 border-b border-gray-100 pb-4">
        <Link to={path(`/category/${node.slug}`)} className="text-lg font-semibold text-brand-900 hover:text-leaf-600">{pick(node.name, node.arName)}</Link>
        <Link to={path(`/category/${node.slug}`)} className="shrink-0 text-sm font-medium text-leaf-600 hover:underline">
          {t('common.viewAll')} ({node.productCount})
        </Link>
      </div>

      {node.children.length === 0 ? (
        <p className="text-sm text-gray-500">{pick(node.description, node.arDescription) || t('catalog.results', { count: node.productCount })}</p>
      ) : (
        // CSS columns keep groups of different lengths compact, like the old menu.
        <div className="columns-2 gap-10 lg:columns-3 xl:columns-4">
          {groups.map(g => (
            <div key={g.id} className="mb-7 break-inside-avoid">
              <Link to={path(`/category/${g.slug}`)} className="block font-semibold text-gray-900 hover:text-leaf-600">{pick(g.name, g.arName)}</Link>
              <ul className="mt-3 space-y-2.5">
                {g.children.map(c => (
                  <li key={c.id}><Link to={path(`/category/${c.slug}`)} className="text-[15px] text-gray-500 hover:text-leaf-600">{pick(c.name, c.arName)}</Link></li>
                ))}
              </ul>
            </div>
          ))}
          {/* Sub-categories without children of their own: one bold heading each, as on the old site. */}
          {leafChildren.map(c => (
            <div key={c.id} className="mb-5 break-inside-avoid">
              <Link to={path(`/category/${c.slug}`)} className="font-semibold text-gray-900 hover:text-leaf-600">{pick(c.name, c.arName)}</Link>
            </div>
          ))}
        </div>
      )}
    </div>
  )
}

/** Mobile/tablet: categories as an expandable list inside the menu drawer. */
export function CategoryAccordion() {
  const { t } = useTranslation()
  const { pick, path, lang } = useLocalized()
  const tree = useQuery({ queryKey: ['categories', lang], queryFn: () => catalogApi.categories(lang) })
  const [openId, setOpenId] = useState<number | null>(null)
  return (
    <div>
      <p className="px-3 pt-2 pb-1 text-xs font-semibold tracking-wide text-gray-500 uppercase">{t('nav.browseCategories')}</p>
      <ul>
        {tree.data?.data.map(r => (
          <li key={r.id}>
            <div className="flex items-center">
              <Link to={path(`/category/${r.slug}`)} className="flex flex-1 items-center gap-3 rounded-lg px-3 py-2 text-sm font-medium text-gray-800">
                {r.iconUrl ? <img src={mediaUrl(r.iconUrl)} alt="" className="size-6 object-contain" loading="lazy" /> : <span className="size-6" />}
                {pick(r.name, r.arName)}
              </Link>
              {r.children.length > 0 && (
                <button type="button" onClick={() => setOpenId(o => (o === r.id ? null : r.id))} aria-expanded={openId === r.id} aria-label={pick(r.name, r.arName)}
                  className="rounded-lg p-2 text-gray-500 hover:bg-gray-100">
                  <ChevronRight className={`size-4 transition ${openId === r.id ? 'rotate-90' : 'rtl:rotate-180'}`} />
                </button>
              )}
            </div>
            {openId === r.id && (
              <ul className="ms-12 mb-2 space-y-1 border-s border-gray-200 ps-3">
                {r.children.map(c => (
                  <li key={c.id}><Link to={path(`/category/${c.slug}`)} className="block py-1 text-sm text-gray-600">{pick(c.name, c.arName)}</Link></li>
                ))}
              </ul>
            )}
          </li>
        ))}
      </ul>
    </div>
  )
}
