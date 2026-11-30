/**
 * Company details shown in the footer and on the contact page.
 * Copied from the old WordPress site's footer/contact content on 30 Nov 2026 - VERIFY before going live.
 */
export const site = {
  name: 'Pharmaplast',
  tagline: 'Modern Wound Management',
  email: 'sales@pharmaplast-online.com',
  phones: ['+20 3 450 0263', '+20 3 450 0264'],
  addresses: [
    { en: 'Amria Free Zone 23512, Alexandria, Egypt', ar: 'المنطقة الحرة بالعامرية 23512، الإسكندرية، مصر' },
    { en: 'Kafr El-Zayat, P.O. Box 38, Egypt', ar: 'كفر الزيات، ص.ب 38، مصر' },
  ],
} as const

export { isLang, languages, type Lang } from './languages'
