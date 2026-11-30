import { ArrowRight, Download } from 'lucide-react'
import { useTranslation } from 'react-i18next'
import { mediaUrl } from '../../api/client'
import type { ContentItem } from '../../api/types'
import { SectionHeading } from '../../components/site/SectionHeading'
import { SmartLink } from '../../components/site/SmartLink'
import { Video } from '../../components/site/Video'
import { SafeHtml } from '../../components/ui/SafeHtml'
import { useLocalized } from '../../lib/useLocalized'

const wrap = 'mx-auto max-w-7xl px-4 sm:px-6'

/** "home.facility": photo strip of the factory, scrolls sideways on small screens. */
export function FacilityStrip({ items }: { items: ContentItem[] }) {
  const { t } = useTranslation()
  const { pick } = useLocalized()
  if (!items.length) return null
  return (
    <section className={`${wrap} py-20`}>
      <SectionHeading eyebrow={t('home.eyebrow')} title={t('site.inside')} text={t('site.insideText')} />
      <div className="mt-10 flex snap-x snap-mandatory gap-5 overflow-x-auto pb-4 md:grid md:grid-cols-3 md:overflow-visible lg:grid-cols-5">
        {items.map(i => (
          <figure key={i.id} className="group relative aspect-[3/4] w-64 shrink-0 snap-start overflow-hidden rounded-2xl bg-brand-100 md:w-auto">
            {i.imageUrl && <img src={mediaUrl(i.thumbUrl ?? i.imageUrl)} alt="" loading="lazy" className="absolute inset-0 size-full object-cover transition duration-500 group-hover:scale-105" />}
            <figcaption className="absolute inset-x-0 bottom-0 bg-gradient-to-t from-brand-900/90 to-transparent p-4 pt-16 font-semibold text-white">{pick(i.title, i.arTitle)}</figcaption>
          </figure>
        ))}
      </div>
    </section>
  )
}

/** "home.event" (one item: heading + banner) and "home.event-gallery" (photos). */
export function EventBanner({ event, gallery }: { event?: ContentItem; gallery: ContentItem[] }) {
  const { t } = useTranslation()
  const { pick } = useLocalized()
  if (!event && !gallery.length) return null
  const title = event ? pick(event.title, event.arTitle) : t('site.events')
  return (
    <section className="bg-gradient-to-b from-brand-50 to-white py-20">
      <div className={wrap}>
        <SectionHeading eyebrow={t('site.events')} title={title} text={event ? pick(event.subtitle, event.arSubtitle) : null} center />
        {event?.imageUrl && (
          <div className="mt-10 overflow-hidden rounded-3xl shadow-xl ring-1 ring-brand-100">
            {event.linkUrl
              ? <SmartLink to={event.linkUrl}><img src={mediaUrl(event.imageUrl)} alt={title} loading="lazy" className="w-full" /></SmartLink>
              : <img src={mediaUrl(event.imageUrl)} alt={title} loading="lazy" className="w-full" />}
          </div>
        )}
        {gallery.length > 0 && (
          <div className="mt-6 grid grid-cols-1 gap-4 sm:grid-cols-3">
            {gallery.map(g => g.imageUrl && (
              <img key={g.id} src={mediaUrl(g.thumbUrl ?? g.imageUrl)} alt={pick(g.title, g.arTitle)} loading="lazy" className="aspect-[4/3] w-full rounded-2xl bg-white object-cover ring-1 ring-brand-100" />
            ))}
          </div>
        )}
      </div>
    </section>
  )
}

/** "home.featured": product spotlight with a video. */
export function FeaturedSpotlight({ item }: { item?: ContentItem }) {
  const { t } = useTranslation()
  const { pick, isAr } = useLocalized()
  if (!item) return null
  const title = pick(item.title, item.arTitle)
  const body = pick(item.body, item.arBody)
  return (
    <section className={`${wrap} py-20`}>
      <div className="grid items-center gap-10 lg:grid-cols-2 lg:gap-16">
        {item.videoUrl ? <Video url={item.videoUrl} title={title} className="shadow-xl" />
          : item.imageUrl ? <img src={mediaUrl(item.imageUrl)} alt={title} loading="lazy" className="w-full rounded-2xl" /> : null}
        <div>
          <p className="text-sm font-semibold tracking-wide text-mint-500 uppercase">{pick(item.subtitle, item.arSubtitle)}</p>
          <h2 className="mt-2 text-3xl font-bold text-brand-900 sm:text-4xl">{title}</h2>
          {body && <div dir={isAr && !item.arBody ? 'ltr' : undefined}><SafeHtml html={body} className="mt-5 text-lg" /></div>}
          {item.linkUrl && (
            <SmartLink to={item.linkUrl} className="mt-8 inline-flex items-center gap-2 rounded-lg bg-brand-600 px-6 py-3 text-sm font-semibold text-white hover:bg-brand-700">
              {pick(item.linkText, item.arLinkText) || t('site.readMore')}<ArrowRight className="size-4 rtl:rotate-180" />
            </SmartLink>
          )}
        </div>
      </div>
    </section>
  )
}

/** "home.best-sellers": image tiles that link to a product or category. */
export function BestSellers({ items }: { items: ContentItem[] }) {
  const { t } = useTranslation()
  const { pick } = useLocalized()
  if (!items.length) return null
  return (
    <section className="bg-gray-50/70 py-20">
      <div className={wrap}>
        <SectionHeading title={t('site.bestSellers')} />
        <div className="mt-10 grid grid-cols-2 gap-5 lg:grid-cols-4">
          {items.map(i => {
            const card = (
              <>
                <div className="flex aspect-square items-center justify-center bg-white p-6">
                  {i.imageUrl && <img src={mediaUrl(i.thumbUrl ?? i.imageUrl)} alt="" loading="lazy" className="max-h-full object-contain transition group-hover:scale-105" />}
                </div>
                <p className="border-t border-gray-100 p-4 text-center font-semibold text-gray-900 group-hover:text-brand-700">{pick(i.title, i.arTitle)}</p>
              </>
            )
            const cls = 'group overflow-hidden rounded-2xl bg-white ring-1 ring-gray-200 transition hover:-translate-y-0.5 hover:shadow-lg'
            return i.linkUrl ? <SmartLink key={i.id} to={i.linkUrl} className={cls}>{card}</SmartLink> : <div key={i.id} className={cls}>{card}</div>
          })}
        </div>
      </div>
    </section>
  )
}

/** "home.catalogues": download buttons (PDF / Google Drive links). */
export function CatalogueDownloads({ items }: { items: ContentItem[] }) {
  const { t } = useTranslation()
  const { pick } = useLocalized()
  const links = items.filter(i => i.linkUrl)
  if (!links.length) return null
  return (
    <section className={`${wrap} py-16`}>
      <div className="flex flex-col items-start gap-6 rounded-3xl bg-brand-50 px-8 py-10 ring-1 ring-brand-100 sm:px-12 lg:flex-row lg:items-center lg:justify-between">
        <div><h2 className="text-2xl font-bold text-brand-900">{t('site.catalogues')}</h2><p className="mt-1 text-gray-600">{t('site.cataloguesText')}</p></div>
        <div className="flex flex-wrap gap-3">
          {links.map(i => (
            <SmartLink key={i.id} to={i.linkUrl!} className="inline-flex items-center gap-2 rounded-lg bg-brand-600 px-5 py-3 text-sm font-semibold text-white hover:bg-brand-700">
              <Download className="size-4" aria-hidden />{pick(i.title, i.arTitle)}
            </SmartLink>
          ))}
        </div>
      </div>
    </section>
  )
}

/** "home.stats": big numbers (subtitle = the number, title = the label). */
export function StatsBand({ items }: { items: ContentItem[] }) {
  const { t } = useTranslation()
  const { pick } = useLocalized()
  if (!items.length) return null
  return (
    <section aria-label={t('site.numbers')} className="bg-brand-800 py-16 text-white">
      <dl className={`${wrap} grid grid-cols-2 gap-8 lg:grid-cols-4`}>
        {items.map(i => (
          <div key={i.id} className="flex flex-col-reverse text-center">
            <dt className="mt-1 text-sm tracking-wide text-brand-200 uppercase">{pick(i.title, i.arTitle)}</dt>
            <dd className="text-5xl font-bold" dir="ltr">{pick(i.subtitle, i.arSubtitle)}</dd>
          </div>
        ))}
      </dl>
    </section>
  )
}
