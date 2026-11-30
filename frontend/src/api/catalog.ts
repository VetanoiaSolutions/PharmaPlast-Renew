import { request, qs } from './client'
import type { CategoryNode, CategoryPage, ProductCard, ProductDetail, SubmitContact, SubmitQuote } from './types'

export const catalogApi = {
  /** lang: names in that language (English fallback). Omit for English + Arabic columns. */
  categories: (lang?: string) => request<CategoryNode[]>('GET', `/api/Catalog/categories${qs({ lang })}`),
  category: (slug: string) => request<CategoryPage>('GET', `/api/Catalog/categories/${encodeURIComponent(slug)}`),
  products: (f: { search?: string; category?: string; isNew?: boolean; pageNumber?: number; pageSize?: number; lang?: string }) =>
    request<ProductCard[]>('GET', `/api/Catalog/products${qs(f)}`),
  product: (slug: string) => request<ProductDetail>('GET', `/api/Catalog/products/${encodeURIComponent(slug)}`),
}

export const inquiryApi = {
  quote: (body: SubmitQuote) => request<number>('POST', '/api/Inquiry/quote', body),
  contact: (body: SubmitContact) => request<number>('POST', '/api/Inquiry/contact', body),
}
