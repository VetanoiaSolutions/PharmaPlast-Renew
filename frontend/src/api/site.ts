import { qs, request } from './client'
import type { PageContent, PostCard, PostDetail, PostKind } from './types'

export const siteApi = {
  content: (page: string, lang?: string) => request<PageContent>('GET', `/api/Site/content/${encodeURIComponent(page)}${qs({ lang })}`),
  posts: (f: { kind?: PostKind; pageNumber?: number; pageSize?: number }) => request<PostCard[]>('GET', `/api/Site/posts${qs(f)}`),
  post: (slug: string) => request<PostDetail>('GET', `/api/Site/posts/${encodeURIComponent(slug)}`),
}
