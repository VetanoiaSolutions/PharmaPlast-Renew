import { useQuery } from '@tanstack/react-query'
import { siteApi } from '../api/site'
import type { ContentItem } from '../api/types'
import { useLocalized } from './useLocalized'

/** All editable sections of one page ("home", "about"...). items("home.hero") is [] while loading or when empty. */
export function useContent(page: string) {
  const { lang } = useLocalized()
  const query = useQuery({ queryKey: ['content', page, lang], queryFn: () => siteApi.content(page, lang), staleTime: 5 * 60_000 })
  const data = query.data?.data ?? {}
  return {
    ...query,
    items: (section: string): ContentItem[] => data[section] ?? [],
    first: (section: string): ContentItem | undefined => data[section]?.[0],
  }
}
