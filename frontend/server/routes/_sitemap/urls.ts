// Dynamic sitemap entries from the API. A page is listed only in the languages it is really translated
// into (`locales` from the API) — @nuxtjs/sitemap pairs the /en and /cs entries up as hreflang alternates.
// Lives outside /api because the dev server proxies /api/** to the .NET API.
import { AUDIT_SLUG } from '~~/utils/schema'

interface Row { slug: string; locales?: string[]; updatedAt?: string; image?: string | null; noIndex?: boolean }

export default defineSitemapEventHandler(async (event) => {
  const { apiBase, public: { siteUrl } } = useRuntimeConfig(event)
  const get = async <T>(path: string, fallback: T): Promise<T> => {
    try {
      return await $fetch(`${apiBase}/api${path}`, { timeout: 4000 }) as T
    } catch (e) {
      console.warn(`[sitemap] ${path} → ${(e as Error).message}`)
      return fallback
    }
  }
  const [products, categories, posts, vacancies] = await Promise.all([
    get<Row[]>('/catalog/products', []),
    get<Row[]>('/catalog/categories', []),
    get<{ items: Row[] }>('/blog?pageSize=100', { items: [] }).then(p => p.items.filter(i => !i.noIndex)),
    get<Row[]>('/vacancies', []),
  ])
  const entries = (prefix: string, rows: Row[]) => rows.flatMap(r => (r.locales ?? ['uk']).map(l => asSitemapUrl({
    loc: `${l === 'uk' ? '' : `/${l}`}${prefix}/${r.slug}`,
    lastmod: r.updatedAt,
    images: r.image ? [{ loc: new URL(r.image, siteUrl).toString() }] : undefined,
  })))
  return [
    // The audit is sold on /audit; its shop card redirects there.
    ...entries('/shop', products.filter(p => p.slug !== AUDIT_SLUG)),
    ...entries('/shop/cat', categories),
    ...entries('/blog', posts),
    ...entries('/vacancies', vacancies),
  ]
})
