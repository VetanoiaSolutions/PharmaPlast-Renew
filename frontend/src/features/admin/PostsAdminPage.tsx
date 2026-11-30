import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ExternalLink, ImageOff, ImagePlus, Plus, Search, Trash2, X } from 'lucide-react'
import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams, useSearchParams } from 'react-router'
import { contentAdminApi } from '../../api/admin'
import { ApiError, mediaUrl } from '../../api/client'
import type { AdminPost, Media, PostKind } from '../../api/types'
import { Button, ButtonLink } from '../../components/ui/Button'
import { Checkbox, SelectField, TextArea, TextField } from '../../components/ui/Field'
import { Pagination } from '../../components/ui/Pagination'
import { EmptyState, ErrorState, Spinner } from '../../components/ui/States'
import { useToast } from '../../components/ui/Toast'
import { PageHeader } from './AdminLayout'
import { MediaPicker } from './MediaLibrary'
import { fmtDate } from './QuotesPage'

export function PostsAdminPage() {
  const [params, setParams] = useSearchParams()
  const kind = (params.get('kind') as PostKind | null) ?? undefined
  const search = params.get('q') ?? ''
  const page = Number(params.get('page')) || 1
  const [draft, setDraft] = useState(search)
  const q = useQuery({ queryKey: ['admin', 'posts', { kind, search, page }], queryFn: () => contentAdminApi.posts({ kind, search: search || undefined, pageNumber: page }), placeholderData: keepPreviousData })
  const set = (next: Record<string, string | undefined>) => {
    const p = new URLSearchParams(params)
    for (const [k, v] of Object.entries(next)) { if (v) p.set(k, v); else p.delete(k) }
    if (!('page' in next)) p.delete('page')
    setParams(p)
  }

  return (
    <>
      <PageHeader title="Blog & events" actions={<ButtonLink to="/admin/posts/new"><Plus className="size-4" />New post</ButtonLink>} />
      <div className="mb-4 flex flex-wrap items-center gap-2">
        {([undefined, 'Blog', 'Event'] as const).map(k => (
          <button key={k ?? 'all'} type="button" onClick={() => set({ kind: k })}
            className={`rounded-full px-3 py-1.5 text-sm ${kind === k ? 'bg-brand-600 text-white' : 'bg-white text-gray-700 ring-1 ring-gray-200 hover:bg-gray-50'}`}>{k === 'Event' ? 'Events' : k ?? 'All'}</button>
        ))}
        <form className="relative ms-auto min-w-56" onSubmit={e => { e.preventDefault(); set({ q: draft.trim() || undefined }) }}>
          <Search className="pointer-events-none absolute start-3 top-1/2 size-4 -translate-y-1/2 text-gray-400" />
          <input type="search" value={draft} onChange={e => setDraft(e.target.value)} placeholder="Search title" className="w-full rounded-lg border-0 py-2 ps-9 text-sm ring-1 ring-gray-300" />
        </form>
      </div>
      {q.isPending ? <Spinner /> : q.isError ? <ErrorState onRetry={() => q.refetch()} /> : q.data.data.length === 0 ? <EmptyState title="No posts" /> : (
        <ul className="divide-y divide-gray-100 rounded-2xl bg-white ring-1 ring-gray-200">
          {q.data.data.map(p => (
            <li key={p.id} className="flex items-center gap-4 p-3">
              <div className="flex h-14 w-20 shrink-0 items-center justify-center overflow-hidden rounded-lg bg-gray-50">
                {p.imageUrl ? <img src={mediaUrl(p.imageUrl)} alt="" className="size-full object-cover" loading="lazy" /> : <ImageOff className="size-4 text-gray-300" />}
              </div>
              <div className="min-w-0 flex-1">
                <Link to={`/admin/posts/${p.id}`} className="block truncate font-medium text-gray-900 hover:text-brand-700">{p.title}</Link>
                <p className="text-xs text-gray-500">{p.kind === 'Event' ? 'Event' : 'Blog'} · {fmtDate(p.publishedAt)}</p>
              </div>
              {!p.isActive && <span className="rounded-full bg-gray-200 px-2 py-0.5 text-xs text-gray-600">Draft</span>}
            </li>
          ))}
        </ul>
      )}
      <Pagination info={q.data?.paginationHeader} onPage={p => set({ page: String(p) })} />
    </>
  )
}

const toLocalInput = (iso: string) => { const d = new Date(iso); return new Date(d.getTime() - d.getTimezoneOffset() * 60000).toISOString().slice(0, 16) }

export function PostEditPage() {
  const { id } = useParams()
  const isNew = id === 'new'
  const postId = isNew ? 0 : Number(id)
  const navigate = useNavigate()
  const toast = useToast()
  const client = useQueryClient()
  const q = useQuery({ queryKey: ['admin', 'post', postId], queryFn: () => contentAdminApi.post(postId), enabled: !isNew })
  const [v, setV] = useState({ title: '', arTitle: '', slug: '', kind: 'Blog' as PostKind, excerpt: '', arExcerpt: '', body: '', arBody: '', publishedAt: toLocalInput(new Date().toISOString()), isActive: true })
  const [image, setImage] = useState<Media | null>(null)
  const [picking, setPicking] = useState(false)
  useEffect(() => {
    const p: AdminPost | undefined = q.data?.data
    if (!p) return
    setV({ title: p.title, arTitle: p.arTitle ?? '', slug: p.slug, kind: p.kind, excerpt: p.excerpt ?? '', arExcerpt: p.arExcerpt ?? '', body: p.body ?? '', arBody: p.arBody ?? '', publishedAt: toLocalInput(p.publishedAt), isActive: p.isActive })
    setImage(p.image)
  }, [q.data])
  const set = (k: keyof typeof v) => (e: { target: { value: string } }) => setV(x => ({ ...x, [k]: e.target.value }))

  const save = useMutation({
    mutationFn: () => {
      const body = { ...v, id: postId || undefined, slug: v.slug || null, imageId: image?.id ?? null, publishedAt: new Date(v.publishedAt).toISOString() }
      return isNew ? contentAdminApi.addPost(body) : contentAdminApi.editPost(body)
    },
    onSuccess: res => { toast('success', 'Post saved'); void client.invalidateQueries({ queryKey: ['admin'] }); void client.invalidateQueries({ queryKey: ['posts'] }); if (isNew) navigate(`/admin/posts/${res.data}`, { replace: true }) },
    onError: e => toast('error', e instanceof ApiError ? e.messages.join(' · ') : 'Save failed'),
  })
  const remove = useMutation({
    mutationFn: () => contentAdminApi.deletePost(postId),
    onSuccess: () => { toast('success', 'Post deleted'); void client.invalidateQueries({ queryKey: ['admin'] }); navigate('/admin/posts') },
    onError: e => toast('error', e instanceof ApiError ? e.message : 'Delete failed'),
  })

  if (!isNew && q.isPending) return <Spinner />
  if (!isNew && q.isError) return <ErrorState onRetry={() => q.refetch()} />

  return (
    <form onSubmit={e => { e.preventDefault(); save.mutate() }}>
      <PageHeader title={isNew ? 'New post' : v.title || 'Post'} actions={<>
        {!isNew && q.data?.data.isActive && <a href={`/en/news/${q.data.data.slug}`} target="_blank" rel="noreferrer" className="inline-flex items-center gap-1 rounded-lg px-3 py-2 text-sm text-gray-600 hover:bg-gray-100"><ExternalLink className="size-4" />View</a>}
        {!isNew && <Button variant="ghost" className="text-red-600" onClick={() => { if (confirm('Delete this post?')) remove.mutate() }}><Trash2 className="size-4" />Delete</Button>}
        <Button type="submit" disabled={save.isPending || !v.title.trim()}>{save.isPending ? 'Saving…' : 'Save'}</Button>
      </>}><Link to="/admin/posts" className="text-sm text-gray-500 hover:text-gray-800">← All posts</Link></PageHeader>

      <div className="grid gap-6 xl:grid-cols-[1fr_20rem]">
        <section className="grid gap-4 rounded-2xl bg-white p-5 ring-1 ring-gray-200 sm:grid-cols-2">
          <TextField label="Title (English) *" required value={v.title} maxLength={300} onChange={set('title')} />
          <TextField label="Title (Arabic)" dir="rtl" value={v.arTitle} maxLength={300} onChange={set('arTitle')} />
          <TextArea label="Summary (English)" rows={3} value={v.excerpt} maxLength={1000} onChange={set('excerpt')} hint="Shown on the list page." />
          <TextArea label="Summary (Arabic)" dir="rtl" rows={3} value={v.arExcerpt} maxLength={1000} onChange={set('arExcerpt')} />
          <TextArea label="Article (English, HTML)" rows={16} className="font-mono" value={v.body} onChange={set('body')} />
          <TextArea label="Article (Arabic, HTML)" dir="rtl" rows={16} value={v.arBody} onChange={set('arBody')} />
        </section>
        <div className="space-y-6">
          <section className="space-y-4 rounded-2xl bg-white p-5 ring-1 ring-gray-200">
            <SelectField label="Type" value={v.kind} onChange={set('kind')}><option value="Blog">Blog article</option><option value="Event">Event / news</option></SelectField>
            <TextField label="Date" type="datetime-local" value={v.publishedAt} onChange={set('publishedAt')} hint="A future date keeps the post hidden until then." />
            <TextField label="URL slug" value={v.slug} maxLength={250} onChange={set('slug')} hint="Empty = generated from the title." />
            <Checkbox label="Published" checked={v.isActive} onChange={e => setV(x => ({ ...x, isActive: e.target.checked }))} />
          </section>
          <section className="rounded-2xl bg-white p-5 ring-1 ring-gray-200">
            <h2 className="mb-3 font-semibold text-gray-900">Image</h2>
            {image && <div className="relative"><img src={mediaUrl(image.url)} alt="" className="w-full rounded-lg" /><button type="button" onClick={() => setImage(null)} className="absolute end-2 top-2 rounded-full bg-white p-1 shadow" aria-label="Remove image"><X className="size-4" /></button></div>}
            <Button variant="secondary" className="mt-3 w-full" onClick={() => setPicking(true)}><ImagePlus className="size-4" />{image ? 'Change' : 'Choose image'}</Button>
          </section>
        </div>
      </div>
      {picking && <MediaPicker open onClose={() => setPicking(false)} initial={image ? [image] : []} onDone={s => s[0] && setImage(s[0])} />}
    </form>
  )
}
