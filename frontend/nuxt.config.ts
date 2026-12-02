// Env contract (see README): NUXT_API_BASE = API origin for SSR, NUXT_PUBLIC_API_BASE = origin
// for the browser ("" = same origin, nginx proxies /api/), NUXT_PUBLIC_SITE_URL, NITRO_PORT,
// NUXT_PUBLIC_TURNSTILE_SITE_KEY (Cloudflare captcha; empty = off, pairs with the API's Turnstile:SecretKey).
const siteUrl = process.env.NUXT_PUBLIC_SITE_URL || 'http://localhost:3000'

export default defineNuxtConfig({
  compatibilityDate: '2025-07-15',
  modules: ['@nuxtjs/i18n', '@nuxtjs/sitemap', '@pinia/nuxt', '@nuxtjs/tailwindcss'],
  css: ['@fontsource-variable/commissioner', '~/assets/css/main.css'],
  // Components are named by file (K5Story, SiteHeader, FeaturedProducts), not by folder + file.
  components: [{ path: '~/components', pathPrefix: false }],
  runtimeConfig: {
    apiBase: 'http://localhost:5000',
    public: { apiBase: '', siteUrl, turnstileSiteKey: '' },
  },
  i18n: {
    locales: [
      { code: 'uk', language: 'uk-UA', file: 'uk.json', name: 'Українська' },
      { code: 'en', language: 'en-US', file: 'en.json', name: 'English' },
      { code: 'cs', language: 'cs-CZ', file: 'cs.json', name: 'Čeština' },
    ],
    defaultLocale: 'uk',
    strategy: 'prefix_except_default',
    // First visit to "/" only: browser prefers en over uk → 302 to /en, choice kept in a cookie
    // (the language switch updates it). Deep links and crawlers (no Accept-Language) stay put.
    // Russian counts as Ukrainian: server/middleware/ru-as-uk.ts.
    // ponytail: no fallbackLocale — it would also send Googlebot from / to /en.
    detectBrowserLanguage: { useCookie: true, redirectOn: 'root' },
    baseUrl: siteUrl,
  },
  site: { url: siteUrl },
  sitemap: {
    sources: ['/_sitemap/urls'],
    // Pages with <meta robots noindex>: the cart, the checkout, orders and the audit forms.
    exclude: ['', '/en', '/cs'].flatMap(p => [`${p}/cart`, `${p}/checkout`, `${p}/order/**`, `${p}/audit/book`, `${p}/audit/consultation`]),
  },
  // Dev only: the browser talks to the API and its static media through the Nuxt dev server.
  // Nitro honours `proxy` here (verified), Nuxt's typed subset of route rules just omits it.
  $development: {
    routeRules: {
      // @ts-expect-error proxy is a Nitro route rule
      '/api/**': { proxy: 'http://localhost:5000/api/**' },
      // @ts-expect-error proxy is a Nitro route rule
      '/media/**': { proxy: 'http://localhost:5000/media/**' },
    },
  },
  // HMR websocket on its own port: otherwise it grabs :3000 on the other IP family and plain
  // HTTP there answers "426 Upgrade Required" (localhost → ::1 vs 127.0.0.1 on Windows).
  vite: { server: { hmr: { port: 24678 } } },
  app: {
    head: {
      htmlAttrs: { lang: 'uk' },
      meta: [{ name: 'viewport', content: 'width=device-width, initial-scale=1' }],
      // Icons copied from the original uagreen.co (Weblium) site.
      link: [
        { rel: 'icon', href: '/favicon.ico', sizes: '32x32' }, // browsers and crawlers also ask for /favicon.ico unprompted
        { rel: 'icon', type: 'image/png', sizes: '32x32', href: '/favicon-32x32.png' },
        { rel: 'icon', type: 'image/png', sizes: '96x96', href: '/favicon-96x96.png' },
        { rel: 'apple-touch-icon', sizes: '180x180', href: '/apple-touch-icon.png' },
      ],
    },
  },
})
