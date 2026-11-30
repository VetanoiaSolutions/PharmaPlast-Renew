import { ImageOff } from 'lucide-react'
import { Link } from 'react-router'
import { useTranslation } from 'react-i18next'
import { mediaUrl } from '../../api/client'
import type { ProductCard as Card } from '../../api/types'
import { useLocalized } from '../../lib/useLocalized'

export function ProductCard({ product }: { product: Card }) {
  const { t } = useTranslation()
  const { pick, path } = useLocalized()
  const name = pick(product.name, product.arName)
  return (
    <Link
      to={path(`/product/${product.slug}`)}
      className="group flex flex-col overflow-hidden rounded-2xl bg-white ring-1 ring-gray-200 transition hover:-translate-y-0.5 hover:shadow-lg hover:ring-brand-200"
    >
      <div className="relative aspect-[4/3] bg-gradient-to-b from-gray-50 to-white">
        {product.imageUrl ? (
          <img src={mediaUrl(product.imageUrl)} alt={name} loading="lazy" className="absolute inset-0 size-full object-contain p-5 transition group-hover:scale-[1.03]" />
        ) : (
          <div className="absolute inset-0 flex items-center justify-center text-gray-300"><ImageOff className="size-8" aria-hidden /></div>
        )}
        {product.isNew && (
          <span className="absolute start-3 top-3 rounded-full bg-mint-500 px-2.5 py-0.5 text-xs font-semibold text-white">{t('catalog.isNew')}</span>
        )}
      </div>
      <div className="flex flex-1 flex-col gap-1.5 border-t border-gray-100 p-4">
        <h3 className="font-semibold text-gray-900 group-hover:text-brand-700">{name}</h3>
        {product.shortDescription && (
          <p className="line-clamp-2 text-sm text-gray-500">{pick(product.shortDescription, product.arShortDescription)}</p>
        )}
      </div>
    </Link>
  )
}

export function ProductGrid({ products }: { products: Card[] }) {
  return (
    <div className="grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">
      {products.map(p => <ProductCard key={p.id} product={p} />)}
    </div>
  )
}
