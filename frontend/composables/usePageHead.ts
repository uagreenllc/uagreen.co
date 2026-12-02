/**
 * Per-page title/description/OG image on top of the site defaults set in app.vue.
 * `locales` (from the API): the languages this page is really translated into — useSiteHead drops the
 * other hreflang links and marks an untranslated /en or /cs page noindex.
 */
export function usePageHead(o: { title?: string | null; description?: string | null; image?: string | null; locales?: string[] | null }) {
  const config = useRuntimeConfig()
  const image = o.image ? new URL(o.image, config.public.siteUrl).toString() : undefined
  if (o.locales) usePageLocales().value = { path: useRoute().path, locales: o.locales }
  useSeoMeta({
    title: o.title ?? undefined,
    ogTitle: o.title ?? undefined,
    description: o.description ?? undefined,
    ogDescription: o.description ?? undefined,
    ogImage: image,
  })
}

/** Keyed by path, so a page that sets nothing (static, fully translated) is not affected by the previous one. */
export const usePageLocales = () => useState<{ path: string; locales: string[] } | null>('page-locales', () => null)
