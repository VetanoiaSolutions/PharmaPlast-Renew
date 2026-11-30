import { useQuery } from '@tanstack/react-query'
import { Check, ClipboardPlus, ImageOff } from 'lucide-react'
import { useState } from 'react'
import { Link, useParams } from 'react-router'
import { useTranslation } from 'react-i18next'
import { catalogApi } from '../../api/catalog'
import { ApiError, mediaUrl } from '../../api/client'
import { Breadcrumb } from '../../components/catalog/Breadcrumb'
import { ProductGrid } from '../../components/catalog/ProductCard'
import { Button, ButtonLink } from '../../components/ui/Button'
import { SafeHtml } from '../../components/ui/SafeHtml'
import { ErrorState, Spinner } from '../../components/ui/States'
import { quoteStore, useQuoteItems } from '../../lib/quoteStore'
import { useLocalized } from '../../lib/useLocalized'
import { usePageTitle } from '../../lib/usePageTitle'
import { NotFoundPage } from '../NotFoundPage'

export function ProductPage() {
  const { slug } = useParams()
  const { t } = useTranslation()
  const { pick, path, isAr } = useLocalized()
  const query = useQuery({ queryKey: ['product', slug], queryFn: () => catalogApi.product(slug!), retry: false })
  const product = query.data?.data
  const inQuote = useQuoteItems().some(i => i.id === product?.id)
  const [imageIndex, setImageIndex] = useState(0)
  const [tab, setTab] = useState(0)
  usePageTitle(product ? pick(product.name, product.arName) : undefined)

  if (query.isPending) return <Spinner />
  if (query.error instanceof ApiError && query.error.status === 404) return <NotFoundPage />
  if (!product) return <div className="py-16"><ErrorState onRetry={() => query.refetch()} /></div>

  const name = pick(product.name, product.arName)
  const image = product.images[Math.min(imageIndex, product.images.length - 1)]
  const section = product.sections[Math.min(tab, product.sections.length - 1)]
  const firstCategory = product.categories[0]

  return (
    <div className="mx-auto max-w-7xl px-4 py-10 sm:px-6">
      <Breadcrumb items={[
        { label: t('nav.home'), to: path('/') },
        { label: t('nav.products'), to: path('/products') },
        ...(firstCategory ? [{ label: pick(firstCategory.name, firstCategory.arName), to: path(`/category/${firstCategory.slug}`) }] : []),
        { label: name },
      ]} />

      <div className="mt-8 grid gap-10 lg:grid-cols-2 lg:gap-16">
        <div>
          <div className="relative flex aspect-square items-center justify-center overflow-hidden rounded-3xl bg-gradient-to-b from-gray-50 to-white ring-1 ring-gray-200">
            {image ? (
              <img src={mediaUrl(image.url)} alt={pick(image.altText, image.arAltText) || name} className="size-full object-contain p-8" />
            ) : (
              <div className="flex flex-col items-center gap-2 text-gray-300"><ImageOff className="size-10" aria-hidden /><span className="text-sm">{t('product.noImage')}</span></div>
            )}
          </div>
          {product.images.length > 1 && (
            <div className="mt-4 flex gap-3 overflow-x-auto pb-1">
              {product.images.map((img, i) => (
                <button
                  key={img.id} type="button" onClick={() => setImageIndex(i)} aria-label={`${name} ${i + 1}`} aria-pressed={i === imageIndex}
                  className={`size-20 shrink-0 overflow-hidden rounded-xl bg-white ring-2 ${i === imageIndex ? 'ring-brand-500' : 'ring-gray-200 hover:ring-gray-300'}`}
                >
                  <img src={mediaUrl(img.thumbUrl)} alt="" loading="lazy" className="size-full object-contain p-1.5" />
                </button>
              ))}
            </div>
          )}
        </div>

        <div className="flex flex-col">
          {product.isNew && <span className="mb-3 w-fit rounded-full bg-mint-50 px-3 py-1 text-xs font-semibold text-mint-500">{t('catalog.isNew')}</span>}
          <h1 className="text-3xl font-bold text-brand-900 sm:text-4xl">{name}</h1>
          {product.sku && <p className="mt-2 text-sm text-gray-500">{t('product.code')}: <span dir="ltr" className="font-medium text-gray-700">{product.sku}</span></p>}
          {product.shortDescription && <p className="mt-5 text-lg text-gray-600">{pick(product.shortDescription, product.arShortDescription)}</p>}

          <div className="mt-8 flex flex-wrap items-center gap-3">
            {inQuote ? (
              <>
                <span className="inline-flex items-center gap-2 rounded-lg bg-mint-50 px-4 py-2.5 text-sm font-semibold text-mint-500"><Check className="size-4" aria-hidden />{t('product.inQuote')}</span>
                <ButtonLink to={path('/quote')} variant="secondary">{t('product.viewQuote')}</ButtonLink>
              </>
            ) : (
              <Button className="px-6 py-3 text-base" onClick={() => quoteStore.add({ id: product.id, slug: product.slug, name: product.name, arName: product.arName, imageUrl: product.images[0]?.thumbUrl ?? null })}>
                <ClipboardPlus className="size-5" aria-hidden />{t('product.addToQuote')}
              </Button>
            )}
          </div>

          {product.categories.length > 0 && (
            <div className="mt-8 border-t border-gray-100 pt-6">
              <p className="text-xs font-semibold tracking-wide text-gray-500 uppercase">{t('product.categories')}</p>
              <div className="mt-2 flex flex-wrap gap-2">
                {product.categories.map(c => (
                  <Link key={c.id} to={path(`/category/${c.slug}`)} className="rounded-full bg-gray-100 px-3 py-1 text-sm text-gray-700 hover:bg-brand-50 hover:text-brand-700">{pick(c.name, c.arName)}</Link>
                ))}
              </div>
            </div>
          )}
        </div>
      </div>

      {section && (
        <section className="mt-16" aria-labelledby="info-heading">
          <h2 id="info-heading" className="sr-only">{t('product.information')}</h2>
          <div role="tablist" className="flex gap-1 overflow-x-auto border-b border-gray-200">
            {product.sections.map((s, i) => (
              <button
                key={s.key} type="button" role="tab" id={`tab-${s.key}`} aria-selected={i === tab} aria-controls={`panel-${s.key}`} onClick={() => setTab(i)}
                className={`shrink-0 border-b-2 px-4 py-3 text-sm font-semibold whitespace-nowrap transition-colors ${i === tab ? 'border-brand-600 text-brand-700' : 'border-transparent text-gray-500 hover:text-gray-800'}`}
              >
                {pick(s.title, s.arTitle)}
              </button>
            ))}
          </div>
          <div role="tabpanel" id={`panel-${section.key}`} aria-labelledby={`tab-${section.key}`} className="max-w-4xl py-8">
            {isAr && !section.arContent && <p className="mb-4 rounded-lg bg-amber-50 px-4 py-2 text-sm text-amber-800">{t('product.englishOnly')}</p>}
            <div dir={isAr && section.arContent ? 'rtl' : 'ltr'}><SafeHtml html={pick(section.content, section.arContent)} /></div>
          </div>
        </section>
      )}

      {product.related.length > 0 && (
        <section className="mt-16">
          <h2 className="text-2xl font-bold text-brand-900">{t('product.related')}</h2>
          <div className="mt-8"><ProductGrid products={product.related} /></div>
        </section>
      )}
    </div>
  )
}
