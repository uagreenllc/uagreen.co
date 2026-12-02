/** Title/description/OG from settings (overridable per page), i18n lang + hreflang links, and the site-wide schema.org nodes. */
export function useSiteHead(opts: { title?: string; description?: string } = {}) {
  const settings = useSettings()
  const { locale, t } = useI18n()
  const config = useRuntimeConfig()
  const route = useRoute()
  const site = config.public.siteUrl
  // ?page= stays in the canonical: page 2 of the blog is its own page, not a copy of page 1.
  const i18nHead = useLocaleHead({ dir: true, lang: true, seo: { canonicalQueries: ['page'] } })

  // UK copy is editable in settings; other locales use i18n `site.*`.
  const title = computed(() =>
    opts.title ?? (locale.value === 'uk' ? settings.value?.site_title_uk ?? 'UA GREEN' : t('site.title')),
  )
  const description = computed(() =>
    opts.description ?? (locale.value === 'uk' ? settings.value?.site_description_uk ?? '' : t('site.description')),
  )

  // Languages this page is really translated into (usePageHead); null = all of them.
  const pageLocales = usePageLocales()
  const translated = computed(() => (pageLocales.value?.path === route.path ? pageLocales.value.locales : null))
  const has = (lang: unknown) => !translated.value || translated.value.includes(String(lang).slice(0, 2))

  useHead(() => ({
    htmlAttrs: i18nHead.value.htmlAttrs,
    link: i18nHead.value.link?.filter(l => l.rel !== 'alternate' || l.hreflang === 'x-default' || has(l.hreflang)),
    meta: i18nHead.value.meta?.filter(m => m.property !== 'og:locale:alternate' || has(m.content)),
    titleTemplate: t => (!t || t.includes('UA GREEN') ? t ?? null : `${t} — UA GREEN`),
  }))
  useSeoMeta({
    title,
    description,
    ogTitle: title,
    ogDescription: description,
    ogImage: `${site}/og-default.jpg`,
    ogSiteName: 'UA GREEN',
    ogType: 'website',
    twitterCard: 'summary_large_image',
    // An /en or /cs page that only shows the Ukrainian fallback text would be a duplicate under a wrong language.
    robots: () => (has(locale.value) ? undefined : 'noindex, follow'),
  })

  const address = useLocalSetting('address')
  useJsonLd(() => [
    {
      '@type': 'Organization',
      ...orgRef(site),
      'name': 'UA GREEN',
      'legalName': 'ТОВ «ЮА Грін»',
      'url': site,
      'logo': `${site}/apple-touch-icon.png`,
      'description': description.value || undefined,
      'telephone': splitList(settings.value?.phones)[0],
      'email': splitList(settings.value?.emails)[0],
      'address': address.value ? { '@type': 'PostalAddress', 'streetAddress': address.value, 'addressCountry': 'UA' } : undefined,
      'sameAs': ['instagram', 'tiktok', 'linkedin', 'youtube'].map(n => settings.value?.[`socials.${n}`]).filter(Boolean),
    },
    { '@type': 'WebSite', '@id': `${site}/#website`, 'url': site, 'name': 'UA GREEN', 'inLanguage': i18nHead.value.htmlAttrs?.lang, 'publisher': orgRef(site) },
  ])
}
