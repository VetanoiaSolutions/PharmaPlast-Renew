import { useMutation } from '@tanstack/react-query'
import { CheckCircle2, ImageOff, Trash2 } from 'lucide-react'
import { useState } from 'react'
import { Link } from 'react-router'
import { useTranslation } from 'react-i18next'
import { inquiryApi } from '../../api/catalog'
import { ApiError, mediaUrl } from '../../api/client'
import { Button, ButtonLink } from '../../components/ui/Button'
import { TextArea, TextField } from '../../components/ui/Field'
import { Honeypot } from '../../components/ui/Honeypot'
import { EmptyState } from '../../components/ui/States'
import { isEmail, useForm } from '../../lib/useForm'
import { quoteStore, useQuoteItems } from '../../lib/quoteStore'
import { useLocalized } from '../../lib/useLocalized'
import { usePageTitle } from '../../lib/usePageTitle'

export function QuotePage() {
  const { t } = useTranslation()
  const { pick, path } = useLocalized()
  usePageTitle(t('quote.title'))
  const items = useQuoteItems()
  const [trap, setTrap] = useState('')
  const [sentId, setSentId] = useState<number | null>(null)

  const form = useForm({ fullName: '', email: '', phone: '', company: '', country: '', message: '' }, v => ({
    fullName: v.fullName.trim() ? undefined : t('form.required'),
    email: !v.email.trim() ? t('form.required') : isEmail(v.email) ? undefined : t('form.invalidEmail'),
  }))

  const send = useMutation({
    mutationFn: () => inquiryApi.quote({
      ...form.values,
      items: items.map(i => ({ productId: i.id, quantity: i.quantity, note: i.note || undefined })),
      website: trap,
    }),
    onSuccess: res => { setSentId(res.data); quoteStore.clear(); form.reset() },
  })

  if (sentId !== null) {
    return (
      <div className="mx-auto flex max-w-xl flex-col items-center px-4 py-24 text-center">
        <CheckCircle2 className="size-14 text-mint-500" aria-hidden />
        <h1 className="mt-5 text-2xl font-bold text-gray-900">{t('quote.successTitle')}</h1>
        <p className="mt-2 text-gray-600">{t('quote.successText', { id: sentId })}</p>
        <ButtonLink to={path('/products')} className="mt-8">{t('home.browse')}</ButtonLink>
      </div>
    )
  }

  return (
    <div className="mx-auto max-w-7xl px-4 py-10 sm:px-6">
      <h1 className="text-3xl font-bold text-brand-900 sm:text-4xl">{t('quote.title')}</h1>

      {items.length === 0 ? (
        <EmptyState title={t('quote.empty')} text={t('quote.emptyText')} action={<ButtonLink to={path('/products')}>{t('home.browse')}</ButtonLink>} />
      ) : (
        <div className="mt-8 grid gap-10 lg:grid-cols-[1fr_26rem]">
          <ul className="divide-y divide-gray-100 rounded-2xl ring-1 ring-gray-200">
            {items.map(item => (
              <li key={item.id} className="flex flex-col gap-4 p-4 sm:flex-row sm:items-start">
                <Link to={path(`/product/${item.slug}`)} className="flex size-20 shrink-0 items-center justify-center rounded-xl bg-gray-50 ring-1 ring-gray-100">
                  {item.imageUrl ? <img src={mediaUrl(item.imageUrl)} alt="" className="size-full object-contain p-1.5" /> : <ImageOff className="size-6 text-gray-300" aria-hidden />}
                </Link>
                <div className="flex-1">
                  <Link to={path(`/product/${item.slug}`)} className="font-semibold text-gray-900 hover:text-brand-700">{pick(item.name, item.arName)}</Link>
                  <div className="mt-3 grid gap-3 sm:grid-cols-[8rem_1fr]">
                    <TextField
                      label={t('quote.quantity')} type="number" min={1} inputMode="numeric" value={item.quantity ?? ''}
                      onChange={e => quoteStore.update(item.id, { quantity: e.target.value ? Math.max(1, Number(e.target.value)) : null })}
                    />
                    <TextField label={t('quote.note')} value={item.note} maxLength={500} onChange={e => quoteStore.update(item.id, { note: e.target.value })} />
                  </div>
                </div>
                <button type="button" onClick={() => quoteStore.remove(item.id)} className="inline-flex items-center gap-1 self-start rounded-lg px-2 py-1.5 text-sm text-gray-500 hover:bg-red-50 hover:text-red-700">
                  <Trash2 className="size-4" aria-hidden />{t('quote.remove')}
                </button>
              </li>
            ))}
          </ul>

          <form
            noValidate className="relative h-fit space-y-4 rounded-2xl bg-gray-50 p-6 ring-1 ring-gray-200"
            onSubmit={e => { e.preventDefault(); if (form.check()) send.mutate() }}
          >
            <div>
              <h2 className="text-lg font-semibold text-gray-900">{t('quote.formTitle')}</h2>
              <p className="mt-1 text-sm text-gray-600">{t('quote.formText')}</p>
            </div>
            <TextField label={t('form.fullName')} autoComplete="name" required {...form.bind('fullName')} />
            <TextField label={t('form.email')} type="email" autoComplete="email" required dir="ltr" {...form.bind('email')} />
            <div className="grid gap-4 sm:grid-cols-2">
              <TextField label={t('form.phone')} type="tel" autoComplete="tel" dir="ltr" {...form.bind('phone')} />
              <TextField label={t('form.country')} autoComplete="country-name" {...form.bind('country')} />
            </div>
            <TextField label={t('form.company')} autoComplete="organization" {...form.bind('company')} />
            <TextArea label={t('form.message')} maxLength={4000} {...form.bind('message')} />
            <Honeypot value={trap} onChange={setTrap} />
            {send.error && <p role="alert" className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-700">{errorText(send.error, t)}</p>}
            <Button type="submit" className="w-full py-3" disabled={send.isPending}>{send.isPending ? t('quote.sending') : t('quote.send')}</Button>
            <p className="text-center text-xs text-gray-500">{t('quote.items', { count: items.length })}</p>
          </form>
        </div>
      )}
    </div>
  )
}

export function errorText(error: unknown, t: (k: string) => string) {
  if (error instanceof ApiError) return error.status === 429 ? t('form.tooMany') : error.status === 0 || error.status >= 500 ? t('common.error') : error.message
  return t('common.error')
}
