import type { H3Event } from 'h3'

/** Only the live domain may be indexed: staging (new.uagreen.co), previews and localhost are noindex. */
export function isLiveSite(event: H3Event): boolean {
  return new URL(useRuntimeConfig(event).public.siteUrl).hostname === 'uagreen.co'
}
