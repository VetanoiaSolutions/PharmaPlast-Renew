import { useMutation } from '@tanstack/react-query'
import { CheckCircle2, Mail, MapPin, Phone } from 'lucide-react'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { inquiryApi } from '../../api/catalog'
import { Button } from '../../components/ui/Button'
import { TextArea, TextField } from '../../components/ui/Field'
import { Honeypot } from '../../components/ui/Honeypot'
import { useContactDetails } from '../../lib/useContactDetails'
import { isEmail, useForm } from '../../lib/useForm'
import { usePageTitle } from '../../lib/usePageTitle'
import { errorText } from '../quote/QuotePage'

export function ContactPage() {
  const { t } = useTranslation()

  const contact = useContactDetails()
  usePageTitle(t('contact.title'))
  const [trap, setTrap] = useState('')
  const [sent, setSent] = useState(false)

  const form = useForm({ fullName: '', email: '', phone: '', subject: '', message: '' }, v => ({
    fullName: v.fullName.trim() ? undefined : t('form.required'),
    email: !v.email.trim() ? t('form.required') : isEmail(v.email) ? undefined : t('form.invalidEmail'),
    message: v.message.trim() ? undefined : t('form.required'),
  }))
  const send = useMutation({
    mutationFn: () => inquiryApi.contact({ ...form.values, website: trap }),
    onSuccess: () => { setSent(true); form.reset() },
  })

  return (
    <div className="mx-auto max-w-7xl px-4 py-12 sm:px-6">
      <div className="max-w-2xl">
        <h1 className="text-3xl font-bold text-brand-900 sm:text-4xl">{t('contact.title')}</h1>
        <p className="mt-3 text-lg text-gray-600">{t('contact.text')}</p>
      </div>

      <div className="mt-10 grid gap-10 lg:grid-cols-[1fr_22rem]">
        {sent ? (
          <div role="status" className="flex flex-col items-center rounded-2xl bg-mint-50 px-6 py-16 text-center">
            <CheckCircle2 className="size-12 text-mint-500" aria-hidden />
            <p className="mt-4 text-xl font-semibold text-gray-900">{t('contact.successTitle')}</p>
            <p className="mt-1 text-gray-600">{t('contact.successText')}</p>
          </div>
        ) : (
          <form noValidate className="relative space-y-4 rounded-2xl p-6 ring-1 ring-gray-200" onSubmit={e => { e.preventDefault(); if (form.check()) send.mutate() }}>
            <div className="grid gap-4 sm:grid-cols-2">
              <TextField label={t('form.fullName')} autoComplete="name" required {...form.bind('fullName')} />
              <TextField label={t('form.email')} type="email" autoComplete="email" dir="ltr" required {...form.bind('email')} />
              <TextField label={t('form.phone')} type="tel" autoComplete="tel" dir="ltr" {...form.bind('phone')} />
              <TextField label={t('form.subject')} {...form.bind('subject')} />
            </div>
            <TextArea label={t('form.message')} rows={6} maxLength={4000} required {...form.bind('message')} />
            <Honeypot value={trap} onChange={setTrap} />
            {send.error && <p role="alert" className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-700">{errorText(send.error, t)}</p>}
            <Button type="submit" disabled={send.isPending} className="px-6 py-3">{send.isPending ? t('contact.sending') : t('contact.send')}</Button>
          </form>
        )}

        <aside className="h-fit space-y-6 rounded-2xl bg-brand-50 p-6">
          <h2 className="font-semibold text-brand-900">{t('contact.details')}</h2>
          <div className="flex gap-3"><Mail className="mt-0.5 size-5 shrink-0 text-brand-600" aria-hidden />
            <div><p className="text-xs text-gray-500">{t('contact.emailUs')}</p>{contact.emails.map(e => <a key={e} href={`mailto:${e}`} className="block text-sm font-medium text-gray-900 hover:text-brand-700">{e}</a>)}</div>
          </div>
          <div className="flex gap-3"><Phone className="mt-0.5 size-5 shrink-0 text-brand-600" aria-hidden />
            <div><p className="text-xs text-gray-500">{t('contact.callUs')}</p>
              {contact.phones.map(p => <a key={p} dir="ltr" href={`tel:${p.replace(/[^+\d]/g, '')}`} className="block text-sm font-medium text-gray-900 hover:text-brand-700">{p}</a>)}
            </div>
          </div>
          <div className="flex gap-3"><MapPin className="mt-0.5 size-5 shrink-0 text-brand-600" aria-hidden />
            <div><p className="text-xs text-gray-500">{t('contact.visitUs')}</p>
              {contact.addresses.map(a => <p key={a} className="text-sm text-gray-900">{a}</p>)}
            </div>
          </div>
        </aside>
      </div>

      {contact.mapUrl && (
        <iframe title={t('site.map')} src={contact.mapUrl} loading="lazy" referrerPolicy="no-referrer-when-downgrade"
          className="mt-12 h-96 w-full rounded-2xl border-0 ring-1 ring-gray-200" />
      )}
    </div>
  )
}
