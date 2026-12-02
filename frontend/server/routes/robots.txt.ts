// Cart, checkout and order pages are kept out with <meta robots noindex>, not here (see middleware/noindex.ts for why).
export default defineEventHandler((event) => {
  setResponseHeader(event, 'Content-Type', 'text/plain; charset=utf-8')
  const lines = ['User-agent: *', 'Disallow: /api/', 'Allow: /api/feeds/']
  if (isLiveSite(event)) lines.push('', `Sitemap: ${useRuntimeConfig(event).public.siteUrl}/sitemap.xml`)
  return lines.join('\n') + '\n'
})
