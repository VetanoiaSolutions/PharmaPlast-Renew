// Mirrors the .NET DTOs (System.Text.Json camelCase, enums as strings).

export interface Pagination { currentPage: number; totalPages: number; itemsPerPage: number; totalItems: number }
export interface ApiResult<T> { isSuccess: boolean; data: T; errorMessages: string[]; paginationHeader?: Pagination }

// ── Public catalogue ──────────────────────────────────────────────────────────
export interface CategoryRef { id: number; name: string; arName: string | null; slug: string }
export interface CategoryNode extends CategoryRef {
  description: string | null; arDescription: string | null; imageUrl: string | null; iconUrl: string | null; productCount: number; children: CategoryNode[]
}
export interface CategoryPage { category: CategoryNode; breadcrumb: CategoryRef[] }
export interface ProductCard {
  id: number; name: string; arName: string | null; slug: string
  shortDescription: string | null; arShortDescription: string | null; imageUrl: string | null; isNew: boolean
}
export interface Media {
  id: number; url: string; thumbUrl: string; fileName: string; altText: string | null; arAltText: string | null
  width: number | null; height: number | null; sizeBytes: number
}
export interface InfoSection { key: string; title: string; arTitle: string | null; content: string; arContent: string | null }
export interface ProductDetail extends ProductCard {
  sku: string | null; images: Media[]; categories: CategoryRef[]; sections: InfoSection[]; related: ProductCard[]
}

// ── Public forms ──────────────────────────────────────────────────────────────
export interface SubmitQuote {
  fullName: string; email: string; phone?: string; company?: string; country?: string; message?: string
  items: { productId: number; quantity?: number | null; note?: string }[]
  website?: string
}
export interface SubmitContact { fullName: string; email: string; phone?: string; subject?: string; message: string; website?: string }

// ── Admin ─────────────────────────────────────────────────────────────────────
export interface LoginResponse { id: string; userName: string; email: string | null; fullName: string; token: string; expiresAtUtc: string; roles: string[] }
export interface Dashboard { productsTotal: number; productsVisible: number; categories: number; mediaFiles: number; newQuotes: number; unreadMessages: number }

export interface AdminCategory {
  id: number; name: string; arName: string | null; slug: string; description: string | null; arDescription: string | null
  parentId: number | null; imageId: number | null; imageUrl: string | null; iconId: number | null; iconUrl: string | null
  sortOrder: number; isActive: boolean; productCount: number
}
export interface SaveCategory {
  id?: number; name: string; arName?: string | null; slug?: string | null; description?: string | null; arDescription?: string | null
  parentId?: number | null; imageId?: number | null; iconId?: number | null; sortOrder: number; isActive: boolean
}

export interface AdminProductListItem {
  id: number; name: string; arName: string | null; slug: string; sku: string | null; isActive: boolean; isNew: boolean
  imageUrl: string | null; categoryNames: string[]; modifiedDate: string | null
}
export interface SaveSection { key?: string | null; title: string; arTitle?: string | null; content: string; arContent?: string | null }
export interface AdminProduct {
  id: number; name: string; arName: string | null; slug: string; sku: string | null
  shortDescription: string | null; arShortDescription: string | null; isNew: boolean; sortOrder: number; isActive: boolean
  categoryIds: number[]; mainImage: Media | null; gallery: Media[]; sections: (SaveSection & { id: number })[]
  creationDate: string; modifiedDate: string | null
}
export interface SaveProduct {
  id?: number; name: string; arName?: string | null; slug?: string | null; sku?: string | null
  shortDescription?: string | null; arShortDescription?: string | null; isNew: boolean; sortOrder: number; isActive: boolean
  categoryIds: number[]; mainImageId: number | null; galleryImageIds: number[]; sections: SaveSection[]
}

export type QuoteStatus = 'New' | 'InProgress' | 'Answered' | 'Closed'
export const quoteStatuses: QuoteStatus[] = ['New', 'InProgress', 'Answered', 'Closed']
export interface QuoteListItem {
  id: number; fullName: string; email: string; company: string | null; country: string | null; status: QuoteStatus; itemCount: number; creationDate: string
}
export interface QuoteDetail extends QuoteListItem {
  phone: string | null; message: string | null; adminNote: string | null; modifiedDate: string | null
  items: { productId: number | null; productName: string; productSlug: string | null; quantity: number | null; note: string | null }[]
}
export interface ContactMessage {
  id: number; fullName: string; email: string; phone: string | null; subject: string | null; message: string; isRead: boolean; creationDate: string
}

// ── Site content (editable page sections) and posts ───────────────────────────
export interface ContentItem {
  id: number
  title: string | null; arTitle: string | null
  subtitle: string | null; arSubtitle: string | null
  body: string | null; arBody: string | null
  imageUrl: string | null; thumbUrl: string | null
  videoUrl: string | null
  linkUrl: string | null; linkText: string | null; arLinkText: string | null
}
export type PageContent = Record<string, ContentItem[]>
export interface AdminContentItem extends ContentItem {
  section: string; imageId: number | null; image: Media | null; sortOrder: number; isActive: boolean; modifiedDate: string | null
}
export interface SaveContentItem {
  id?: number; section: string
  title?: string | null; arTitle?: string | null; subtitle?: string | null; arSubtitle?: string | null
  body?: string | null; arBody?: string | null; imageId?: number | null; videoUrl?: string | null
  linkUrl?: string | null; linkText?: string | null; arLinkText?: string | null; isActive: boolean
}

export type PostKind = 'Blog' | 'Event'
export interface PostCard {
  id: number; title: string; arTitle: string | null; slug: string; kind: PostKind
  excerpt: string | null; arExcerpt: string | null; imageUrl: string | null; publishedAt: string
}
export interface PostDetail extends PostCard { body: string | null; arBody: string | null }
export interface AdminPost extends PostDetail { imageId: number | null; image: Media | null; isActive: boolean; modifiedDate: string | null }
export interface SavePost {
  id?: number; title: string; arTitle?: string | null; slug?: string | null; kind: PostKind
  excerpt?: string | null; arExcerpt?: string | null; body?: string | null; arBody?: string | null
  imageId?: number | null; publishedAt?: string | null; isActive: boolean
}
