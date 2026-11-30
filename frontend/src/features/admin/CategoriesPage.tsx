import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ImageOff, ImagePlus, Plus, X } from 'lucide-react'
import { useState } from 'react'
import { adminApi } from '../../api/admin'
import { ApiError, mediaUrl } from '../../api/client'
import type { AdminCategory, Media } from '../../api/types'
import { Button } from '../../components/ui/Button'
import { Checkbox, SelectField, TextArea, TextField } from '../../components/ui/Field'
import { Modal } from '../../components/ui/Modal'
import { ErrorState, Spinner } from '../../components/ui/States'
import { useToast } from '../../components/ui/Toast'
import { PageHeader } from './AdminLayout'
import { categoryOptions } from './categoryOptions'
import { MediaPicker } from './MediaLibrary'

export function CategoriesPage() {
  const q = useQuery({ queryKey: ['admin', 'categories'], queryFn: adminApi.categories })
  const [editing, setEditing] = useState<AdminCategory | 'new' | null>(null)
  if (q.isPending) return <Spinner />
  if (q.isError) return <ErrorState onRetry={() => q.refetch()} />
  const options = categoryOptions(q.data.data)

  return (
    <>
      <PageHeader title="Categories" actions={<Button onClick={() => setEditing('new')}><Plus className="size-4" />New category</Button>}>
        <p className="mt-1 text-sm text-gray-500">Hidden categories (and everything under them) do not appear on the website. Empty categories are not shown either.</p>
      </PageHeader>
      <div className="overflow-x-auto rounded-2xl bg-white ring-1 ring-gray-200">
        <table className="w-full text-sm">
          <thead className="bg-gray-50 text-xs text-gray-500 uppercase">
            <tr><th className="w-14 px-4 py-3" /><th className="px-4 py-3 text-start">Name</th><th className="px-4 py-3 text-start">Slug</th><th className="px-4 py-3 text-end">Products</th><th className="px-4 py-3 text-start">Status</th></tr>
          </thead>
          <tbody className="divide-y divide-gray-100">
            {options.map(({ category: c, depth }) => (
              <tr key={c.id} className="cursor-pointer hover:bg-gray-50" onClick={() => setEditing(c)}>
                <td className="px-4 py-2">
                  <div className="flex size-10 items-center justify-center rounded-lg bg-gray-50">{c.imageUrl ? <img src={mediaUrl(c.imageUrl)} alt="" className="size-full object-contain p-1" loading="lazy" /> : <ImageOff className="size-4 text-gray-300" />}</div>
                </td>
                <td className="px-4 py-2" style={{ paddingInlineStart: 16 + depth * 20 }}>
                  <button type="button" className="text-start font-medium text-gray-900 hover:text-brand-700">{depth > 0 && <span className="text-gray-300">└ </span>}{c.name}</button>
                  {c.arName && <span className="ms-2 text-gray-500" dir="rtl">{c.arName}</span>}
                </td>
                <td className="px-4 py-2 text-gray-500">{c.slug}</td>
                <td className="px-4 py-2 text-end text-gray-700">{c.productCount}</td>
                <td className="px-4 py-2"><span className={`rounded-full px-2 py-0.5 text-xs font-medium ${c.isActive ? 'bg-mint-50 text-mint-500' : 'bg-gray-100 text-gray-600'}`}>{c.isActive ? 'Visible' : 'Hidden'}</span></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      {editing && <CategoryEditor category={editing === 'new' ? null : editing} all={q.data.data} onClose={() => setEditing(null)} />}
    </>
  )
}

function CategoryEditor({ category, all, onClose }: { category: AdminCategory | null; all: AdminCategory[]; onClose: () => void }) {
  const toast = useToast()
  const client = useQueryClient()
  const [d, setD] = useState({
    name: category?.name ?? '', arName: category?.arName ?? '', slug: category?.slug ?? '',
    description: category?.description ?? '', arDescription: category?.arDescription ?? '',
    parentId: category?.parentId ?? null as number | null, sortOrder: category?.sortOrder ?? 0, isActive: category?.isActive ?? true,
  })
  const [image, setImage] = useState<Pick<Media, 'id' | 'thumbUrl'> | null>(category?.imageId ? { id: category.imageId, thumbUrl: category.imageUrl ?? '' } : null)
  const [picking, setPicking] = useState(false)
  const [icon, setIcon] = useState<Pick<Media, 'id' | 'thumbUrl'> | null>(category?.iconId ? { id: category.iconId, thumbUrl: category.iconUrl ?? '' } : null)
  const [pickingIcon, setPickingIcon] = useState(false)

  const done = (msg: string) => { toast('success', msg); void client.invalidateQueries({ queryKey: ['admin'] }); void client.invalidateQueries({ queryKey: ['categories'] }); onClose() }
  const fail = (e: unknown) => toast('error', e instanceof ApiError ? e.messages.join(' · ') : 'Failed')
  const save = useMutation({
    mutationFn: () => {
      const body = { ...d, id: category?.id, arName: d.arName || null, slug: d.slug || null, description: d.description || null, arDescription: d.arDescription || null, imageId: image?.id ?? null, iconId: icon?.id ?? null }
      return category ? adminApi.editCategory(body) : adminApi.addCategory(body)
    },
    onSuccess: () => done('Category saved'), onError: fail,
  })
  const remove = useMutation({ mutationFn: () => adminApi.deleteCategory(category!.id), onSuccess: () => done('Category deleted'), onError: fail })

  // A category cannot move under itself or its own descendants.
  const blocked = new Set<number>()
  if (category) {
    const visit = (id: number) => { blocked.add(id); all.filter(c => c.parentId === id).forEach(c => visit(c.id)) }
    visit(category.id)
  }

  return (
    <Modal open onClose={onClose} title={category ? `Edit ${category.name}` : 'New category'}>
      <form className="space-y-4" onSubmit={e => { e.preventDefault(); save.mutate() }}>
        <div className="grid gap-4 sm:grid-cols-2">
          <TextField label="Name (English)" required value={d.name} maxLength={200} onChange={e => setD({ ...d, name: e.target.value })} />
          <TextField label="Name (Arabic)" dir="rtl" value={d.arName} maxLength={200} onChange={e => setD({ ...d, arName: e.target.value })} />
          <TextField label="URL slug" value={d.slug} onChange={e => setD({ ...d, slug: e.target.value })} hint="Empty = generated from the name" />
          <SelectField label="Parent" value={d.parentId ?? ''} onChange={e => setD({ ...d, parentId: e.target.value ? Number(e.target.value) : null })}>
            <option value="">— None (top level) —</option>
            {categoryOptions(all).filter(o => !blocked.has(o.category.id)).map(o => <option key={o.category.id} value={o.category.id}>{'\u00A0\u00A0'.repeat(o.depth)}{o.category.name}</option>)}
          </SelectField>
          <TextArea label="Description (English)" rows={3} value={d.description} onChange={e => setD({ ...d, description: e.target.value })} />
          <TextArea label="Description (Arabic)" dir="rtl" rows={3} value={d.arDescription} onChange={e => setD({ ...d, arDescription: e.target.value })} />
          <TextField label="Sort order" type="number" value={d.sortOrder} onChange={e => setD({ ...d, sortOrder: Number(e.target.value) || 0 })} />
          <div className="flex items-end pb-2"><Checkbox label="Visible on the website" checked={d.isActive} onChange={e => setD({ ...d, isActive: e.target.checked })} /></div>
        </div>
        <div className="flex items-center gap-3">
          <div className="flex size-16 items-center justify-center rounded-lg bg-gray-50 ring-1 ring-gray-100">{image ? <img src={mediaUrl(image.thumbUrl)} alt="" className="size-full object-contain p-1" /> : <ImageOff className="size-5 text-gray-300" />}</div>
          <Button variant="secondary" onClick={() => setPicking(true)}><ImagePlus className="size-4" />{image ? 'Change image' : 'Choose image'}</Button>
          {image && <Button variant="ghost" onClick={() => setImage(null)}><X className="size-4" />Remove</Button>}
        </div>
        <div className="flex items-center gap-3">
          <div className="flex size-16 items-center justify-center rounded-lg bg-gray-50 ring-1 ring-gray-100">{icon ? <img src={mediaUrl(icon.thumbUrl)} alt="" className="size-10 object-contain" /> : <ImageOff className="size-5 text-gray-300" />}</div>
          <Button variant="secondary" onClick={() => setPickingIcon(true)}><ImagePlus className="size-4" />{icon ? 'Change menu icon' : 'Choose menu icon'}</Button>
          {icon && <Button variant="ghost" onClick={() => setIcon(null)}><X className="size-4" />Remove</Button>}
        </div>
        <p className="-mt-2 text-xs text-gray-500">The menu icon is shown next to top-level categories in the "Browse Categories" menu. A small line icon (transparent PNG) works best.</p>
        <div className="flex justify-between border-t border-gray-100 pt-4">
          {category ? <Button variant="ghost" className="text-red-600" disabled={remove.isPending} onClick={() => { if (confirm('Delete this category?')) remove.mutate() }}>Delete</Button> : <span />}
          <Button type="submit" disabled={save.isPending}>{save.isPending ? 'Saving…' : 'Save'}</Button>
        </div>
      </form>
      {pickingIcon && <MediaPicker open onClose={() => setPickingIcon(false)} initial={[]} onDone={s => s[0] && setIcon(s[0])} />}
      {picking && <MediaPicker open onClose={() => setPicking(false)} initial={[]} onDone={s => s[0] && setImage(s[0])} />}
    </Modal>
  )
}
