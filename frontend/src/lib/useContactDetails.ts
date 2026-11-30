import { site } from '../config/site'
import { useContent } from './useContent'
import { useLocalized } from './useLocalized'

export interface ContactDetails { emails: string[]; phones: string[]; addresses: string[]; mapUrl: string | null }

/**
 * Contact details from the editable "contact.details" section (one item per Address / Phone / Email; the kind is in
 * Subtitle and the values are lines of Body). Falls back to config/site.ts while loading or if the section is empty.
 */
export function useContactDetails(): ContactDetails {
  const { isAr, pick } = useLocalized()
  const content = useContent('contact')
  const items = content.items('contact.details')
  const lines = (kind: string) => items.filter(i => i.subtitle === kind)
    .flatMap(i => pick(i.body, i.arBody).split('\n')).map(l => l.trim()).filter(Boolean)

  const map = content.first('contact.map')?.linkUrl ?? null
  const safeMap = map && /^https:\/\/(maps\.google\.com|www\.google\.com\/maps)\//.test(map) ? map : null

  if (!items.length) return { emails: [site.email], phones: [...site.phones], addresses: site.addresses.map(a => (isAr ? a.ar : a.en)), mapUrl: safeMap }
  return { emails: lines('email'), phones: lines('phone'), addresses: lines('address'), mapUrl: safeMap }
}
