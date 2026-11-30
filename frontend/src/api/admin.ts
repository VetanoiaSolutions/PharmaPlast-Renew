import { request, qs } from './client'
import type {
  AdminCategory, AdminProduct, AdminProductListItem, ContactMessage, Dashboard, LoginResponse, Media,
  QuoteDetail, QuoteListItem, QuoteStatus, SaveCategory, SaveProduct,
} from './types'

export const adminApi = {
  login: (email: string, password: string) => request<LoginResponse>('POST', '/api/Authentication/login', { email, password }),
  dashboard: () => request<Dashboard>('GET', '/api/Dashboard/GetSummary'),

  categories: () => request<AdminCategory[]>('GET', '/api/Category/GetAllCategories'),
  addCategory: (c: SaveCategory) => request<number>('POST', '/api/Category/AddCategory', c),
  editCategory: (c: SaveCategory) => request<number>('PUT', '/api/Category/EditCategory', c),
  deleteCategory: (id: number) => request<boolean>('DELETE', `/api/Category/DeleteCategory/${id}`),

  products: (f: { search?: string; categoryId?: number; isActive?: boolean; pageNumber?: number; pageSize?: number }) =>
    request<AdminProductListItem[]>('GET', `/api/Product/GetProducts${qs(f)}`),
  product: (id: number) => request<AdminProduct>('GET', `/api/Product/GetProductById/${id}`),
  addProduct: (p: SaveProduct) => request<number>('POST', '/api/Product/AddProduct', p),
  editProduct: (p: SaveProduct) => request<number>('PUT', '/api/Product/EditProduct', p),
  deleteProduct: (id: number) => request<boolean>('DELETE', `/api/Product/DeleteProduct/${id}`),

  media: (f: { search?: string; pageNumber?: number; pageSize?: number }) => request<Media[]>('GET', `/api/Media/GetMedia${qs(f)}`),
  uploadImage: (file: File) => {
    const form = new FormData()
    form.append('file', file)
    return request<Media>('POST', '/api/Media/UploadImage', form)
  },
  editMedia: (m: { id: number; altText?: string | null; arAltText?: string | null }) => request<number>('PUT', '/api/Media/EditMedia', m),
  deleteMedia: (id: number) => request<boolean>('DELETE', `/api/Media/DeleteMedia/${id}`),

  quotes: (f: { status?: QuoteStatus; search?: string; pageNumber?: number }) => request<QuoteListItem[]>('GET', `/api/Quote/GetQuotes${qs(f)}`),
  quote: (id: number) => request<QuoteDetail>('GET', `/api/Quote/GetQuoteById/${id}`),
  updateQuote: (q: { id: number; status: QuoteStatus; adminNote?: string | null }) => request<number>('PUT', '/api/Quote/UpdateQuote', q),
  messages: (f: { isRead?: boolean; pageNumber?: number }) => request<ContactMessage[]>('GET', `/api/Quote/GetMessages${qs(f)}`),
  setMessageRead: (id: number, isRead: boolean) => request<boolean>('PUT', `/api/Quote/SetMessageRead/${id}${qs({ isRead })}`),
}

import type { AdminContentItem, AdminPost, PostKind, SaveContentItem, SavePost } from './types'

export const contentAdminApi = {
  sectionItems: (section: string) => request<AdminContentItem[]>('GET', `/api/Content/GetSectionItems${qs({ section })}`),
  sectionCounts: () => request<Record<string, number>>('GET', '/api/Content/GetSectionCounts'),
  add: (item: SaveContentItem) => request<number>('POST', '/api/Content/AddItem', item),
  edit: (item: SaveContentItem) => request<number>('PUT', '/api/Content/EditItem', item),
  reorder: (section: string, ids: number[]) => request<boolean>('PUT', '/api/Content/Reorder', { section, ids }),
  remove: (id: number) => request<boolean>('DELETE', `/api/Content/DeleteItem/${id}`),

  posts: (f: { kind?: PostKind; search?: string; pageNumber?: number }) => request<AdminPost[]>('GET', `/api/Post/GetPosts${qs(f)}`),
  post: (id: number) => request<AdminPost>('GET', `/api/Post/GetPostById/${id}`),
  addPost: (p: SavePost) => request<number>('POST', '/api/Post/AddPost', p),
  editPost: (p: SavePost) => request<number>('PUT', '/api/Post/EditPost', p),
  deletePost: (id: number) => request<boolean>('DELETE', `/api/Post/DeletePost/${id}`),
}
