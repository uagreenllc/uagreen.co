// A header, not a robots.txt Disallow: a blocked page is never fetched, so Google would not see the noindex.
export default defineEventHandler((event) => {
  if (!isLiveSite(event)) setResponseHeader(event, 'X-Robots-Tag', 'noindex, nofollow')
})
