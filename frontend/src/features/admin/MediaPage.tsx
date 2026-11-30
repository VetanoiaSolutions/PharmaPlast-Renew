import { useMutation, useQueryClient } from '@tanstack/react-query'
import { useState } from 'react'
import { adminApi } from '../../api/admin'
import { ApiError, mediaUrl } from '../../api/client'
import type { Media } from '../../api/types'
import { Button } from '../../components/ui/Button'
import { TextField } from '../../components/ui/Field'
import { Modal } from '../../components/ui/Modal'
import { useToast } from '../../components/ui/Toast'
import { PageHeader } from './AdminLayout'
import { MediaGrid, UploadButton } from './MediaLibrary'

export function MediaPage() {
  const [open, setOpen] = useState<Media | null>(null)
  return (
    <>
      <PageHeader title="Media library" actions={<UploadButton />}>
        <p className="mt-1 text-sm text-gray-500">JPG, PNG, WebP or GIF, up to 10 MB. Click an image to edit its alt text or delete it.</p>
      </PageHeader>
      <div className="rounded-2xl bg-white p-4 ring-1 ring-gray-200"><MediaGrid onPick={setOpen} /></div>
      {open && <MediaEditor media={open} onClose={() => setOpen(null)} />}
    </>
  )
}

function MediaEditor({ media, onClose }: { media: Media; onClose: () => void }) {
  const toast = useToast()
  const client = useQueryClient()
  const [alt, setAlt] = useState(media.altText ?? '')
  const [arAlt, setArAlt] = useState(media.arAltText ?? '')
  const done = (text: string) => { toast('success', text); void client.invalidateQueries({ queryKey: ['admin', 'media'] }); onClose() }
  const fail = (e: unknown) => toast('error', e instanceof ApiError ? e.message : 'Failed')
  const save = useMutation({ mutationFn: () => adminApi.editMedia({ id: media.id, altText: alt, arAltText: arAlt }), onSuccess: () => done('Image saved'), onError: fail })
  const remove = useMutation({ mutationFn: () => adminApi.deleteMedia(media.id), onSuccess: () => done('Image deleted'), onError: fail })

  return (
    <Modal open onClose={onClose} title={media.fileName}>
      <div className="flex aspect-video items-center justify-center rounded-xl bg-gray-50"><img src={mediaUrl(media.url)} alt="" className="max-h-full object-contain p-3" /></div>
      <p className="mt-2 text-xs text-gray-500">{media.width && media.height ? `${media.width} × ${media.height}px · ` : ''}{Math.round(media.sizeBytes / 1024)} KB · <a href={mediaUrl(media.url)} target="_blank" rel="noreferrer" className="underline">open</a></p>
      <div className="mt-4 space-y-3">
        <TextField label="Alt text (English)" value={alt} maxLength={300} onChange={e => setAlt(e.target.value)} hint="Describes the image for screen readers and search engines." />
        <TextField label="Alt text (Arabic)" dir="rtl" value={arAlt} maxLength={300} onChange={e => setArAlt(e.target.value)} />
      </div>
      <div className="mt-6 flex justify-between">
        <Button variant="ghost" className="text-red-600" disabled={remove.isPending} onClick={() => { if (confirm('Delete this image permanently?')) remove.mutate() }}>Delete</Button>
        <Button disabled={save.isPending} onClick={() => save.mutate()}>Save</Button>
      </div>
    </Modal>
  )
}
