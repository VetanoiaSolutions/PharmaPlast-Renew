import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ArrowDown, ArrowUp, ImageOff, Pencil, Plus, Trash2, X, ImagePlus } from 'lucide-react'
import { useState } from 'react'
import { useSearchParams } from 'react-router'
import { contentAdminApi } from '../../api/admin'
import { ApiError, mediaUrl } from '../../api/client'
import type { AdminContentItem, Media } from '../../api/types'
import { Button } from '../../components/ui/Button'
import { Checkbox, SelectField, TextArea, TextField } from '../../components/ui/Field'
import { Modal } from '../../components/ui/Modal'
import { ErrorState, Spinner } from '../../components/ui/States'
import { useToast } from '../../components/ui/Toast'
import { PageHeader } from './AdminLayout'
import { contentSections, sectionByKey, type SectionDef } from './contentSections'
import { MediaPicker } from './MediaLibrary'

const pages = ['Home', 'About', 'Careers', 'Contact', 'Footer'] as const
const publicPath: Record<(typeof pages)[number], string> = { Home: '/en', About: '/en/about', Careers: '/en/careers', Contact: '/en/contact', Footer: '/en' }

export function SiteContentPage() {
  const [params, setParams] = useSearchParams()
  const section = sectionByKey(params.get('section')) ?? contentSections[0]
  const counts = useQuery({ queryKey: ['admin', 'content-counts'], queryFn: contentAdminApi.sectionCounts })

  return (
    <>
      <PageHeader title="Site content"><p className="mt-1 text-sm text-gray-500">Banners, sliders, page texts, job openings and contact details. Changes are live as soon as you save.</p></PageHeader>
      <div className="grid gap-6 lg:grid-cols-[16rem_1fr]">
        <nav aria-label="Sections" className="space-y-5">
          {pages.map(page => (
            <div key={page}>
              <div className="mb-1 flex items-center justify-between px-2">
                <h2 className="text-xs font-semibold tracking-wide text-gray-500 uppercase">{page}</h2>
                <a href={publicPath[page]} target="_blank" rel="noreferrer" className="text-xs text-brand-600 hover:underline">View</a>
              </div>
              {contentSections.filter(s => s.page === page).map(s => (
                <button key={s.key} type="button" onClick={() => setParams({ section: s.key })} aria-current={s.key === section.key}
                  className={`flex w-full items-center justify-between rounded-lg px-2 py-1.5 text-start text-sm ${s.key === section.key ? 'bg-brand-50 font-semibold text-brand-700' : 'text-gray-700 hover:bg-gray-100'}`}>
                  {s.label}<span className="text-xs text-gray-400">{counts.data?.data[s.key] ?? 0}</span>
                </button>
              ))}
            </div>
          ))}
        </nav>
        <SectionEditor key={section.key} section={section} />
      </div>
    </>
  )
}

function SectionEditor({ section }: { section: SectionDef }) {
  const toast = useToast()
  const client = useQueryClient()
  const q = useQuery({ queryKey: ['admin', 'content', section.key], queryFn: () => contentAdminApi.sectionItems(section.key) })
  const [editing, setEditing] = useState<AdminContentItem | 'new' | null>(null)
  const refresh = () => { void client.invalidateQueries({ queryKey: ['admin'] }); void client.invalidateQueries({ queryKey: ['content'] }) }
  const fail = (e: unknown) => toast('error', e instanceof ApiError ? e.messages.join(' · ') : 'Failed')

  const reorder = useMutation({ mutationFn: (ids: number[]) => contentAdminApi.reorder(section.key, ids), onSuccess: refresh, onError: fail })
  const remove = useMutation({ mutationFn: (id: number) => contentAdminApi.remove(id), onSuccess: () => { toast('success', 'Item deleted'); refresh() }, onError: fail })

  const items = q.data?.data ?? []
  const move = (i: number, dir: -1 | 1) => {
    const ids = items.map(x => x.id); const j = i + dir
    ;[ids[i], ids[j]] = [ids[j], ids[i]]
    reorder.mutate(ids)
  }
  const canAdd = section.multiple || items.length === 0

  return (
    <section className="rounded-2xl bg-white p-5 ring-1 ring-gray-200">
      <div className="mb-5 flex flex-wrap items-start justify-between gap-3">
        <div><h2 className="text-lg font-semibold text-gray-900">{section.label}</h2><p className="mt-0.5 text-sm text-gray-500">{section.help}</p></div>
        {canAdd && <Button onClick={() => setEditing('new')}><Plus className="size-4" />{section.multiple ? 'Add item' : 'Add'}</Button>}
      </div>
      {q.isPending ? <Spinner /> : q.isError ? <ErrorState onRetry={() => q.refetch()} /> : items.length === 0 ? (
        <p className="rounded-xl bg-gray-50 px-4 py-8 text-center text-sm text-gray-500">Nothing here yet. This block is hidden on the website until you add something.</p>
      ) : (
        <ul className="divide-y divide-gray-100 rounded-xl ring-1 ring-gray-100">
          {items.map((item, i) => (
            <li key={item.id} className={`flex items-center gap-3 p-3 ${item.isActive ? '' : 'bg-gray-50/80'}`}>
              {section.fields.some(f => f.key === 'image') && (
                <div className="flex size-14 shrink-0 items-center justify-center overflow-hidden rounded-lg bg-gray-50 ring-1 ring-gray-100">
                  {item.thumbUrl ? <img src={mediaUrl(item.thumbUrl)} alt="" className="size-full object-cover" loading="lazy" /> : <ImageOff className="size-4 text-gray-300" />}
                </div>
              )}
              <div className="min-w-0 flex-1">
                <p className="truncate text-sm font-medium text-gray-900">{summary(item, section)}</p>
                <p className="truncate text-xs text-gray-500">{detail(item)}</p>
              </div>
              {!item.isActive && <span className="rounded-full bg-gray-200 px-2 py-0.5 text-xs text-gray-600">Hidden</span>}
              <div className="flex shrink-0 gap-0.5">
                {section.multiple && <>
                  <button type="button" disabled={i === 0 || reorder.isPending} onClick={() => move(i, -1)} className="rounded p-1.5 text-gray-500 hover:bg-gray-100 disabled:opacity-30" aria-label="Move up"><ArrowUp className="size-4" /></button>
                  <button type="button" disabled={i === items.length - 1 || reorder.isPending} onClick={() => move(i, 1)} className="rounded p-1.5 text-gray-500 hover:bg-gray-100 disabled:opacity-30" aria-label="Move down"><ArrowDown className="size-4" /></button>
                </>}
                <button type="button" onClick={() => setEditing(item)} className="rounded p-1.5 text-gray-600 hover:bg-gray-100" aria-label="Edit"><Pencil className="size-4" /></button>
                <button type="button" onClick={() => { if (confirm('Delete this item?')) remove.mutate(item.id) }} className="rounded p-1.5 text-red-500 hover:bg-red-50" aria-label="Delete"><Trash2 className="size-4" /></button>
              </div>
            </li>
          ))}
        </ul>
      )}
      {editing && <ItemForm section={section} item={editing === 'new' ? null : editing} onClose={() => setEditing(null)} onSaved={refresh} />}
    </section>
  )
}

const strip = (s: string | null) => (s ?? '').replace(/<[^>]+>/g, ' ').replace(/\s+/g, ' ').trim()
function summary(i: AdminContentItem, s: SectionDef) {
  if (s.key === 'home.stats') return `${i.subtitle ?? ''} ${i.title ?? ''}`.trim()
  if (s.key === 'contact.details') return `${i.subtitle ?? ''}${i.title ? ` · ${i.title}` : ''}`
  return i.title || strip(i.subtitle) || strip(i.body).slice(0, 80) || i.linkUrl || (i.imageUrl ? 'Image' : '(empty)')
}
function detail(i: AdminContentItem) {
  return [i.title && i.subtitle ? strip(i.subtitle) : '', strip(i.body).slice(0, 100), i.linkUrl ?? '', i.videoUrl ?? ''].filter(Boolean).join(' · ')
}

function ItemForm({ section, item, onClose, onSaved }: { section: SectionDef; item: AdminContentItem | null; onClose: () => void; onSaved: () => void }) {
  const toast = useToast()
  const [v, setV] = useState({
    title: item?.title ?? '', arTitle: item?.arTitle ?? '', subtitle: item?.subtitle ?? '', arSubtitle: item?.arSubtitle ?? '',
    body: item?.body ?? '', arBody: item?.arBody ?? '', videoUrl: item?.videoUrl ?? '', linkUrl: item?.linkUrl ?? '',
    linkText: item?.linkText ?? '', arLinkText: item?.arLinkText ?? '', isActive: item?.isActive ?? true,
  })
  const [image, setImage] = useState<Media | null>(item?.image ?? null)
  const [picking, setPicking] = useState(false)
  const set = (k: keyof typeof v) => (e: { target: { value: string } }) => setV(x => ({ ...x, [k]: e.target.value }))

  const missing = section.fields.filter(f => f.required).find(f =>
    f.key === 'image' ? !image : f.key === 'link' ? !v.linkUrl.trim() : f.key === 'body' ? !v.body.trim() : f.key === 'video' ? !v.videoUrl.trim() : !v[f.key].trim())

  const save = useMutation({
    mutationFn: () => {
      const body = { ...v, id: item?.id, section: section.key, imageId: image?.id ?? null }
      return item ? contentAdminApi.edit(body) : contentAdminApi.add(body)
    },
    onSuccess: () => { toast('success', 'Saved'); onSaved(); onClose() },
    onError: e => toast('error', e instanceof ApiError ? e.messages.join(' · ') : 'Save failed'),
  })

  return (
    <Modal open onClose={onClose} title={`${item ? 'Edit' : 'Add'} · ${section.label}`} wide>
      <form className="space-y-5" onSubmit={e => { e.preventDefault(); if (missing) toast('error', `${missing.label} is required`); else save.mutate() }}>
        {section.fields.map(f => {
          const label = `${f.label}${f.required ? ' *' : ''}`
          switch (f.key) {
            case 'image':
              return (
                <div key="image">
                  <p className="mb-1.5 text-sm font-medium text-gray-700">{label}</p>
                  <div className="flex items-center gap-3">
                    <div className="flex size-24 items-center justify-center overflow-hidden rounded-lg bg-gray-50 ring-1 ring-gray-200">
                      {image ? <img src={mediaUrl(image.thumbUrl)} alt="" className="size-full object-contain" /> : <ImageOff className="size-5 text-gray-300" />}
                    </div>
                    <Button variant="secondary" onClick={() => setPicking(true)}><ImagePlus className="size-4" />{image ? 'Change' : 'Choose image'}</Button>
                    {image && <Button variant="ghost" onClick={() => setImage(null)}><X className="size-4" />Remove</Button>}
                  </div>
                  {f.hint && <p className="mt-1 text-xs text-gray-500">{f.hint}</p>}
                </div>
              )
            case 'video':
              return <TextField key="video" label={label} hint={f.hint} value={v.videoUrl} onChange={set('videoUrl')} dir="ltr" />
            case 'link':
              return (
                <div key="link" className="grid gap-4 sm:grid-cols-3">
                  <TextField label={label} hint={f.hint} value={v.linkUrl} onChange={set('linkUrl')} dir="ltr" className={f.noLinkText ? 'sm:col-span-3' : ''} />
                  {!f.noLinkText && <>
                    <TextField label="Button text (English)" value={v.linkText} maxLength={100} onChange={set('linkText')} />
                    <TextField label="Button text (Arabic)" dir="rtl" value={v.arLinkText} maxLength={100} onChange={set('arLinkText')} />
                  </>}
                </div>
              )
            case 'subtitle':
              if (f.options) return (
                <SelectField key="subtitle" label={label} value={v.subtitle} onChange={set('subtitle')}>
                  <option value="">Choose…</option>
                  {f.options.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
                </SelectField>
              )
              if (f.bilingual === false) return <TextField key="subtitle" label={label} hint={f.hint} value={v.subtitle} maxLength={1000} onChange={set('subtitle')} />
              return (
                <div key="subtitle" className="grid gap-4 sm:grid-cols-2">
                  <TextArea label={`${label} (English)`} rows={2} hint={f.hint} value={v.subtitle} maxLength={1000} onChange={set('subtitle')} />
                  <TextArea label={`${label} (Arabic)`} rows={2} dir="rtl" value={v.arSubtitle} maxLength={1000} onChange={set('arSubtitle')} />
                </div>
              )
            case 'title':
              return (
                <div key="title" className="grid gap-4 sm:grid-cols-2">
                  <TextField label={`${label} (English)`} hint={f.hint} value={v.title} maxLength={300} onChange={set('title')} />
                  <TextField label={`${label} (Arabic)`} dir="rtl" value={v.arTitle} maxLength={300} onChange={set('arTitle')} />
                </div>
              )
            case 'body':
              return (
                <div key="body" className="grid gap-4 sm:grid-cols-2">
                  <TextArea label={`${label} (English${f.plain ? '' : ', HTML'})`} rows={f.plain ? 4 : 8} hint={f.hint ?? (f.plain ? undefined : 'Paragraphs: <p>…</p>, lists: <ul><li>…</li></ul>, bold: <strong>…</strong>.')}
                    value={v.body} onChange={set('body')} className={f.plain ? '' : 'font-mono'} />
                  <TextArea label={`${label} (Arabic${f.plain ? '' : ', HTML'})`} rows={f.plain ? 4 : 8} dir="rtl" value={v.arBody} onChange={set('arBody')} />
                </div>
              )
          }
        })}
        <div className="flex items-center justify-between border-t border-gray-100 pt-4">
          <Checkbox label="Visible on the website" checked={v.isActive} onChange={e => setV(x => ({ ...x, isActive: e.target.checked }))} />
          <Button type="submit" disabled={save.isPending}>{save.isPending ? 'Saving…' : 'Save'}</Button>
        </div>
      </form>
      {picking && <MediaPicker open onClose={() => setPicking(false)} initial={image ? [image] : []} onDone={s => s[0] && setImage(s[0])} />}
    </Modal>
  )
}
