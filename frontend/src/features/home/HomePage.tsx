import { useQuery } from '@tanstack/react-query'
import { ArrowRight } from 'lucide-react'
import { Link } from 'react-router'
import { useTranslation } from 'react-i18next'
import { catalogApi } from '../../api/catalog'
import { mediaUrl } from '../../api/client'
import { ProductGrid } from '../../components/catalog/ProductCard'
import { CallToAction } from '../../components/site/CallToAction'
import { SectionHeading } from '../../components/site/SectionHeading'
import { ButtonLink } from '../../components/ui/Button'
import { Skeleton } from '../../components/ui/States'
import { useContent } from '../../lib/useContent'
import { useLocalized } from '../../lib/useLocalized'
import { usePageTitle } from '../../lib/usePageTitle'
import { HeroSlider } from '../site/HeroSlider'
import { BestSellers, CatalogueDownloads, EventBanner, FacilityStrip, FeaturedSpotlight, StatsBand } from '../site/HomeSections'

/** Home page. Every block except categories/new products comes from the editable "home.*" sections (admin > Site content). */
export function HomePage() {
  const { t } = useTranslation()
  const { pick, path, lang } = useLocalized()
  usePageTitle(t('home.title'))
  const content = useContent('home')
  const categories = useQuery({ queryKey: ['categories', lang], queryFn: () => catalogApi.categories(lang) })
  const newProducts = useQuery({ queryKey: ['products', { isNew: true, pageSize: 8, lang }], queryFn: () => catalogApi.products({ isNew: true, pageSize: 8, lang }) })
  const hero = content.items('home.hero')

  return (
    <>
      {content.isPending ? <Skeleton className="h-[calc(100svh-var(--header-h,4rem))] min-h-[28rem] w-full rounded-none" />
        : hero.length ? <HeroSlider slides={hero} /> : <StaticHero />}

      <FacilityStrip items={content.items('home.facility')} />
      <EventBanner event={content.first('home.event')} gallery={content.items('home.event-gallery')} />
      <FeaturedSpotlight item={content.first('home.featured')} />
      <BestSellers items={content.items('home.best-sellers')} />

      <section className="mx-auto max-w-7xl px-4 py-20 sm:px-6">
        <SectionHeading title={t('home.categoriesTitle')} text={t('home.categoriesText')}
          action={<Link to={path('/products')} className="text-sm font-semibold text-brand-600 hover:text-brand-800">{t('common.viewAll')} →</Link>} />
        <div className="mt-10 grid grid-cols-2 gap-4 sm:grid-cols-3 lg:grid-cols-4">
          {categories.isPending && Array.from({ length: 8 }, (_, i) => <Skeleton key={i} className="aspect-[4/3]" />)}
          {categories.data?.data.slice(0, 12).map(c => (
            <Link key={c.id} to={path(`/category/${c.slug}`)} className="group relative flex aspect-[4/3] flex-col justify-end overflow-hidden rounded-2xl bg-brand-50 ring-1 ring-brand-100 transition hover:ring-brand-300">
              {c.imageUrl && <img src={mediaUrl(c.imageUrl)} alt="" loading="lazy" className="absolute inset-0 size-full object-contain p-6 opacity-90 transition group-hover:scale-105" />}
              <div className="relative bg-gradient-to-t from-white via-white/95 to-white/0 p-4 pt-10">
                <p className="font-semibold text-brand-900">{pick(c.name, c.arName)}</p>
                <p className="text-xs text-gray-500">{t('catalog.results', { count: c.productCount })}</p>
              </div>
            </Link>
          ))}
        </div>
      </section>

      <CatalogueDownloads items={content.items('home.catalogues')} />
      <StatsBand items={content.items('home.stats')} />

      {!!newProducts.data?.data.length && (
        <section className="mx-auto max-w-7xl px-4 py-20 sm:px-6">
          <SectionHeading title={t('home.newTitle')} />
          <div className="mt-10"><ProductGrid products={newProducts.data.data} /></div>
        </section>
      )}

      <div className="pt-4"><CallToAction /></div>
    </>
  )
}

/** Shown only when no banner slides exist. */
function StaticHero() {
  const { t } = useTranslation()
  const { path } = useLocalized()
  return (
    <section className="bg-gradient-to-br from-brand-50 via-white to-mint-50">
      <div className="mx-auto max-w-7xl px-4 py-24 sm:px-6">
        <p className="text-sm font-semibold tracking-wide text-mint-500 uppercase">{t('home.eyebrow')}</p>
        <h1 className="mt-4 max-w-3xl text-4xl font-bold tracking-tight text-brand-900 sm:text-5xl">{t('home.title')}</h1>
        <p className="mt-6 max-w-2xl text-lg text-gray-600">{t('home.subtitle')}</p>
        <ButtonLink to={path('/products')} className="mt-10 px-6 py-3 text-base">{t('home.browse')}<ArrowRight className="size-4 rtl:rotate-180" /></ButtonLink>
      </div>
    </section>
  )
}
