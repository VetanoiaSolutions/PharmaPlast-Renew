import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Check, Search, Upload } from 'lucide-react'
import { useRef, useState } from 'react'
import { adminApi } from '../../api/admin'
import { ApiError, mediaUrl } from '../../api/client'
import type { Media } from '../../api/types'
import { Button } from '../../components/ui/Button'
import { Modal } from '../../components/ui/Modal'
import { Pagination } from '../../components/ui/Pagination'
import { EmptyState, ErrorState, Spinner } from '../../components/ui/States'
import { useToast } from '../../components/ui/Toast'

/** Upload button: sends each chosen file in turn and reports per-file failures. */
export function UploadButton({ onUploaded, multiple = true }: { onUploaded?: (m: Media[]) => void; multiple?: boolean }) {
  const input = useRef<HTMLInputElement>(null)
  const toast = useToast()
  const client = useQueryClient()
  const upload = useMutation({
    mutationFn: async (files: File[]) => {
      const done: Media[] = []
      for (const f of files) {
        try { done.push((await adminApi.uploadImage(f)).data) }
        catch (e) { toast('error', `${f.name}: ${e instanceof ApiError ? e.message : 'upload failed'}`) }
      }
      return done
    },
    onSuccess: done => {
      if (done.length) toast('success', `${done.length} image${done.length > 1 ? 's' : ''} uploaded`)
      void client.invalidateQueries({ queryKey: ['admin', 'media'] })
      onUploaded?.(done)
    },
  })
  return (
    <>
      <input ref={input} type="file" accept="image/jpeg,image/png,image/webp,image/gif" multiple={multiple} hidden
        onChange={e => { const files = Array.from(e.target.files ?? []); e.target.value = ''; if (files.length) upload.mutate(files) }} />
      <Button onClick={() => input.current?.click()} disabled={upload.isPending}><Upload className="size-4" />{upload.isPending ? 'Uploading…' : 'Upload images'}</Button>
    </>
  )
}

/** Paged, searchable grid of images. In picker mode a click selects; otherwise onOpen is called. */
export function MediaGrid({ selectedIds = [], onPick }: { selectedIds?: number[]; onPick: (m: Media) => void }) {
  const [search, setSearch] = useState('')
  const [draft, setDraft] = useState('')
  const [page, setPage] = useState(1)
  const q = useQuery({
    queryKey: ['admin', 'media', { search, page }],
    queryFn: () => adminApi.media({ search: search || undefined, pageNumber: page, pageSize: 36 }),
    placeholderData: keepPreviousData,
  })
  return (
    <div>
      <form className="relative mb-4 max-w-sm" onSubmit={e => { e.preventDefault(); setSearch(draft.trim()); setPage(1) }}>
        <Search className="pointer-events-none absolute start-3 top-1/2 size-4 -translate-y-1/2 text-gray-400" />
        <input type="search" value={draft} onChange={e => setDraft(e.target.value)} placeholder="Search by file name or alt text" className="w-full rounded-lg border-0 py-2 ps-9 text-sm ring-1 ring-gray-300" />
      </form>
      {q.isPending ? <Spinner /> : q.isError ? <ErrorState onRetry={() => q.refetch()} /> : q.data.data.length === 0 ? <EmptyState title="No images found" /> : (
        <>
          <div className="grid grid-cols-3 gap-3 sm:grid-cols-4 lg:grid-cols-6">
            {q.data.data.map(m => {
              const selected = selectedIds.includes(m.id)
              return (
                <button key={m.id} type="button" onClick={() => onPick(m)} title={m.fileName}
                  className={`group relative aspect-square overflow-hidden rounded-xl bg-white ring-2 transition ${selected ? 'ring-brand-500' : 'ring-gray-200 hover:ring-gray-400'}`}>
                  <img src={mediaUrl(m.thumbUrl)} alt={m.altText ?? ''} loading="lazy" className="size-full object-contain p-2" />
                  {selected && <span className="absolute end-1.5 top-1.5 rounded-full bg-brand-600 p-0.5 text-white"><Check className="size-3.5" /></span>}
                  <span className="absolute inset-x-0 bottom-0 truncate bg-white/90 px-1.5 py-0.5 text-[10px] text-gray-600 opacity-0 group-hover:opacity-100">{m.fileName}</span>
                </button>
              )
            })}
          </div>
          <Pagination info={q.data.paginationHeader} onPage={setPage} />
        </>
      )}
    </div>
  )
}

/** Modal to choose one image (main image, category image) or several (gallery). */
export function MediaPicker({ open, onClose, multiple, initial, onDone }: {
  open: boolean; onClose: () => void; multiple?: boolean; initial: Media[]; onDone: (selection: Media[]) => void
}) {
  const [selection, setSelection] = useState<Media[]>(initial)
  const toggle = (m: Media) => {
    if (!multiple) { onDone([m]); onClose(); return }
    setSelection(s => (s.some(x => x.id === m.id) ? s.filter(x => x.id !== m.id) : [...s, m]))
  }
  return (
    <Modal open={open} onClose={onClose} title={multiple ? 'Choose gallery images' : 'Choose an image'} wide>
      <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
        <UploadButton multiple={multiple} onUploaded={done => {
          if (!multiple && done[0]) { onDone([done[0]]); onClose() }
          else setSelection(s => [...s, ...done.filter(d => !s.some(x => x.id === d.id))])
        }} />
        {multiple && <Button onClick={() => { onDone(selection); onClose() }}>Use {selection.length} selected</Button>}
      </div>
      <MediaGrid selectedIds={selection.map(s => s.id)} onPick={toggle} />
    </Modal>
  )
}
