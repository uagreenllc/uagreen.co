import type { ContentBlock } from '~/types/api'

/** A back-office page (page.about, page.oplata, …): fetched at page level so a missing key is a real 404. */
export async function useContentPage(key: string, fallbackTitle: string): Promise<ContentBlock> {
  const block = orFail(await useApiFetch<ContentBlock>(`content:${key}`, `/content/${key}`))
  usePageHead({ title: block.title || fallbackTitle, description: excerpt(block.bodyHtml), locales: block.locales })
  return block
}
