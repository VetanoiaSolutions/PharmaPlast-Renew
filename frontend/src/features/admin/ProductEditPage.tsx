import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ArrowDown, ArrowUp, ExternalLink, ImagePlus, Plus, Trash2, X } from 'lucide-react'
import { useEffect, useMemo, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { adminApi } from '../../api/admin'
import { ApiError, mediaUrl } from '../../api/client'
import type { AdminProduct, Media, SaveSection } from '../../api/types'
import { Button } from '../../components/ui/Button'
import { Checkbox, TextArea, TextField } from '../../components/ui/Field'
import { ErrorState, Spinner } from '../../components/ui/States'
import { useToast } from '../../components/ui/Toast'
import { PageHeader } from './AdminLayout'
import { categoryOptions } from './categoryOptions'
import { MediaPicker } from './MediaLibrary'

interface Draft {
  name: string; arName: string; slug: string; sku: string; shortDescription: string; arShortDescription: string
  isNew: boolean; isActive: boolean; sortOrder: number; categoryIds: number[]
  mainImage: Media | null; gallery: Media[]; sections: (SaveSection & { uid: string })[]
}

const uid = () => Math.random().toString(36).slice(2)
const empty: Draft = { name: '', arName: '', slug: '', sku: '', shortDescription: '', arShortDescription: '', isNew: false, isActive: true, sortOrder: 0, categoryIds: [], mainImage: null, gallery: [], sections: [] }
const fromProduct = (p: AdminProduct): Draft => ({
  name: p.name, arName: p.arName ?? '', slug: p.slug, sku: p.sku ?? '', shortDescription: p.shortDescription ?? '', arShortDescription: p.arShortDescription ?? '',
  isNew: p.isNew, isActive: p.isActive, sortOrder: p.sortOrder, categoryIds: p.categoryIds, mainImage: p.mainImage, gallery: p.gallery,
  sections: p.sections.map(s => ({ ...s, arTitle: s.arTitle ?? '', arContent: s.arContent ?? '', uid: uid() })),
})

export function ProductEditPage() {
  const { id } = useParams()
  const isNew = id === 'new'
  const productId = isNew ? 0 : Number(id)
  const navigate = useNavigate()
  const toast = useToast()
  const client = useQueryClient()

  const product = useQuery({ queryKey: ['admin', 'product', productId], queryFn: () => adminApi.product(productId), enabled: !isNew })
  const categories = useQuery({ queryKey: ['admin', 'categories'], queryFn: adminApi.categories })
  const [draft, setDraft] = useState<Draft | null>(isNew ? empty : null)
  useEffect(() => { if (product.data) setDraft(fromProduct(product.data.data)) }, [product.data])

  const [picker, setPicker] = useState<'main' | 'gallery' | null>(null)
  const [catFilter, setCatFilter] = useState('')
  const options = useMemo(() => (categories.data ? categoryOptions(categories.data.data) : []), [categories.data])

  const save = useMutation({
    mutationFn: (d: Draft) => {
      const body = {
        id: productId || undefined, name: d.name, arName: d.arName || null, slug: d.slug || null, sku: d.sku || null,
        shortDescription: d.shortDescription || null, arShortDescription: d.arShortDescription || null,
        isNew: d.isNew, isActive: d.isActive, sortOrder: d.sortOrder, categoryIds: d.categoryIds,
        mainImageId: d.mainImage?.id ?? null, galleryImageIds: d.gallery.map(g => g.id),
        sections: d.sections.map(({ key, title, arTitle, content, arContent }) => ({ key: key || null, title, arTitle: arTitle || null, content, arContent: arContent || null })),
      }
      return isNew ? adminApi.addProduct(body) : adminApi.editProduct(body)
    },
    onSuccess: res => {
      toast('success', 'Product saved')
      void client.invalidateQueries({ queryKey: ['admin'] })
      void client.invalidateQueries({ queryKey: ['product'] })
      if (isNew) navigate(`/admin/products/${res.data}`, { replace: true })
    },
    onError: e => toast('error', e instanceof ApiError ? e.messages.join(' · ') : 'Save failed'),
  })
  const remove = useMutation({
    mutationFn: () => adminApi.deleteProduct(productId),
    onSuccess: () => { toast('success', 'Product deleted'); void client.invalidateQueries({ queryKey: ['admin'] }); navigate('/admin/products') },
    onError: e => toast('error', e instanceof ApiError ? e.message : 'Delete failed'),
  })

  if (!isNew && product.isPending) return <Spinner />
  if (!isNew && product.isError) return <ErrorState message={product.error instanceof ApiError ? product.error.message : undefined} onRetry={() => product.refetch()} />
  if (!draft) return <Spinner />

  const set = <K extends keyof Draft>(key: K, value: Draft[K]) => setDraft(d => (d ? { ...d, [key]: value } : d))
  const setSection = (i: number, patch: Partial<SaveSection>) => set('sections', draft.sections.map((s, j) => (j === i ? { ...s, ...patch } : s)))
  const moveSection = (i: number, dir: -1 | 1) => {
    const next = [...draft.sections]; const j = i + dir
    if (j < 0 || j >= next.length) return
    ;[next[i], next[j]] = [next[j], next[i]]
    set('sections', next)
  }
  const card = 'rounded-2xl bg-white p-5 ring-1 ring-gray-200'

  return (
    <form onSubmit={e => { e.preventDefault(); save.mutate(draft) }}>
      <PageHeader
        title={isNew ? 'New product' : draft.name || 'Product'}
        actions={<>
          {!isNew && product.data?.data.isActive && <a className="inline-flex items-center gap-1 rounded-lg px-3 py-2 text-sm text-gray-600 hover:bg-gray-100" href={`/en/product/${product.data.data.slug}`} target="_blank" rel="noreferrer"><ExternalLink className="size-4" />View</a>}
          {!isNew && <Button variant="ghost" className="text-red-600" disabled={remove.isPending} onClick={() => { if (confirm('Delete this product? Quote requests keep its name.')) remove.mutate() }}><Trash2 className="size-4" />Delete</Button>}
          <Button type="submit" disabled={save.isPending}>{save.isPending ? 'Saving…' : 'Save'}</Button>
        </>}
      >
        <Link to="/admin/products" className="text-sm text-gray-500 hover:text-gray-800">← All products</Link>
      </PageHeader>

      <div className="grid gap-6 xl:grid-cols-[1fr_22rem]">
        <div className="space-y-6">
          <section className={`${card} grid gap-4 sm:grid-cols-2`}>
            <TextField label="Name (English)" required maxLength={250} value={draft.name} onChange={e => set('name', e.target.value)} />
            <TextField label="Name (Arabic)" dir="rtl" maxLength={250} value={draft.arName} onChange={e => set('arName', e.target.value)} />
            <TextField label="URL slug" value={draft.slug} maxLength={250} onChange={e => set('slug', e.target.value)} hint="Lower-case letters, digits and dashes. Leave empty to generate it from the name." />
            <TextField label="Product code (SKU)" value={draft.sku} maxLength={100} onChange={e => set('sku', e.target.value)} />
            <TextArea label="Short description (English)" rows={3} maxLength={1000} value={draft.shortDescription} onChange={e => set('shortDescription', e.target.value)} hint="Plain text, shown on product cards." />
            <TextArea label="Short description (Arabic)" dir="rtl" rows={3} maxLength={1000} value={draft.arShortDescription} onChange={e => set('arShortDescription', e.target.value)} />
          </section>

          <section className={card}>
            <div className="mb-4 flex items-center justify-between">
              <div><h2 className="font-semibold text-gray-900">Information sections</h2><p className="text-xs text-gray-500">Shown as tabs on the product page. Content is HTML.</p></div>
              <Button variant="secondary" onClick={() => set('sections', [...draft.sections, { uid: uid(), key: '', title: '', arTitle: '', content: '', arContent: '' }])}><Plus className="size-4" />Add section</Button>
            </div>
            <div className="space-y-4">
              {draft.sections.length === 0 && <p className="text-sm text-gray-500">No sections yet.</p>}
              {draft.sections.map((s, i) => (
                <div key={s.uid} className="rounded-xl bg-gray-50 p-4 ring-1 ring-gray-100">
                  <div className="mb-3 flex items-center justify-between gap-2">
                    <span className="text-xs font-semibold text-gray-500">Section {i + 1}{s.key ? ` · ${s.key}` : ''}</span>
                    <div className="flex gap-1">
                      <button type="button" className="rounded p-1.5 text-gray-500 hover:bg-white disabled:opacity-30" disabled={i === 0} onClick={() => moveSection(i, -1)} aria-label="Move up"><ArrowUp className="size-4" /></button>
                      <button type="button" className="rounded p-1.5 text-gray-500 hover:bg-white disabled:opacity-30" disabled={i === draft.sections.length - 1} onClick={() => moveSection(i, 1)} aria-label="Move down"><ArrowDown className="size-4" /></button>
                      <button type="button" className="rounded p-1.5 text-red-500 hover:bg-white" onClick={() => set('sections', draft.sections.filter((_, j) => j !== i))} aria-label="Remove section"><Trash2 className="size-4" /></button>
                    </div>
                  </div>
                  <div className="grid gap-3 sm:grid-cols-2">
                    <TextField label="Title (English)" required maxLength={150} value={s.title} onChange={e => setSection(i, { title: e.target.value })} />
                    <TextField label="Title (Arabic)" dir="rtl" maxLength={150} value={s.arTitle ?? ''} onChange={e => setSection(i, { arTitle: e.target.value })} />
                    <TextArea label="Content (English, HTML)" rows={6} className="font-mono" value={s.content} onChange={e => setSection(i, { content: e.target.value })} />
                    <TextArea label="Content (Arabic, HTML)" dir="rtl" rows={6} value={s.arContent ?? ''} onChange={e => setSection(i, { arContent: e.target.value })} />
                  </div>
                </div>
              ))}
            </div>
          </section>
        </div>

        <div className="space-y-6">
          <section className={`${card} space-y-3`}>
            <h2 className="font-semibold text-gray-900">Publishing</h2>
            <Checkbox label="Visible on the website" checked={draft.isActive} onChange={e => set('isActive', e.target.checked)} />
            <Checkbox label={'Show a "New" badge'} checked={draft.isNew} onChange={e => set('isNew', e.target.checked)} />
            <TextField label="Sort order" type="number" value={draft.sortOrder} onChange={e => set('sortOrder', Number(e.target.value) || 0)} hint="Lower numbers are listed first." />
          </section>

          <section className={card}>
            <h2 className="mb-3 font-semibold text-gray-900">Main image</h2>
            {draft.mainImage ? (
              <div className="relative flex aspect-square items-center justify-center rounded-xl bg-gray-50 ring-1 ring-gray-100">
                <img src={mediaUrl(draft.mainImage.url)} alt="" className="max-h-full object-contain p-3" />
                <button type="button" onClick={() => set('mainImage', null)} className="absolute end-2 top-2 rounded-full bg-white p-1 shadow" aria-label="Remove main image"><X className="size-4" /></button>
              </div>
            ) : null}
            <Button variant="secondary" className="mt-3 w-full" onClick={() => setPicker('main')}><ImagePlus className="size-4" />{draft.mainImage ? 'Change' : 'Choose image'}</Button>
          </section>

          <section className={card}>
            <h2 className="mb-3 font-semibold text-gray-900">Gallery</h2>
            <div className="grid grid-cols-3 gap-2">
              {draft.gallery.map((g, i) => (
                <div key={g.id} className="group relative aspect-square rounded-lg bg-gray-50 ring-1 ring-gray-100">
                  <img src={mediaUrl(g.thumbUrl)} alt="" className="size-full object-contain p-1" />
                  <div className="absolute inset-x-0 bottom-0 flex justify-center gap-0.5 bg-white/90 opacity-0 group-hover:opacity-100 group-focus-within:opacity-100">
                    <button type="button" className="p-1 disabled:opacity-30" disabled={i === 0} aria-label="Move earlier" onClick={() => { const n = [...draft.gallery]; [n[i - 1], n[i]] = [n[i], n[i - 1]]; set('gallery', n) }}><ArrowUp className="size-3.5 -rotate-90" /></button>
                    <button type="button" className="p-1 text-red-600" aria-label="Remove" onClick={() => set('gallery', draft.gallery.filter(x => x.id !== g.id))}><X className="size-3.5" /></button>
                    <button type="button" className="p-1 disabled:opacity-30" disabled={i === draft.gallery.length - 1} aria-label="Move later" onClick={() => { const n = [...draft.gallery]; [n[i + 1], n[i]] = [n[i], n[i + 1]]; set('gallery', n) }}><ArrowUp className="size-3.5 rotate-90" /></button>
                  </div>
                </div>
              ))}
            </div>
            <Button variant="secondary" className="mt-3 w-full" onClick={() => setPicker('gallery')}><ImagePlus className="size-4" />Choose images</Button>
          </section>

          <section className={card}>
            <h2 className="font-semibold text-gray-900">Categories <span className="text-xs font-normal text-gray-500">({draft.categoryIds.length} selected)</span></h2>
            <input type="search" value={catFilter} onChange={e => setCatFilter(e.target.value)} placeholder="Filter categories" className="mt-3 w-full rounded-lg border-0 py-1.5 text-sm ring-1 ring-gray-300" />
            <div className="mt-2 max-h-80 space-y-1 overflow-y-auto pe-1">
              {options.filter(o => !catFilter || o.path.toLowerCase().includes(catFilter.toLowerCase())).map(o => (
                <div key={o.category.id} style={{ paddingInlineStart: catFilter ? 0 : o.depth * 14 }}>
                  <Checkbox
                    label={<span className={o.category.isActive ? '' : 'text-gray-400'}>{catFilter ? o.path : o.category.name}</span>}
                    checked={draft.categoryIds.includes(o.category.id)}
                    onChange={e => set('categoryIds', e.target.checked ? [...draft.categoryIds, o.category.id] : draft.categoryIds.filter(x => x !== o.category.id))}
                  />
                </div>
              ))}
            </div>
          </section>
        </div>
      </div>

      {picker === 'main' && <MediaPicker open onClose={() => setPicker(null)} initial={draft.mainImage ? [draft.mainImage] : []} onDone={s => set('mainImage', s[0] ?? null)} />}
      {picker === 'gallery' && <MediaPicker open multiple onClose={() => setPicker(null)} initial={draft.gallery} onDone={s => set('gallery', s)} />}
    </form>
  )
}
