// schema.org JSON-LD builders. Pure functions (no Nuxt) so they can be unit-tested; useJsonLd() puts them in <head>.
// Every node points at the one Organization by @id, so Google and AI answers read the site as a single entity.
import type { Product, ProductCard } from '~/types/api'

/** The wind audit is a catalogue product that is sold on its own page, /audit. */
export const AUDIT_SLUG = 'audit-vitrovih-resursiv'

type Node = Record<string, unknown>
const abs = (site: string, path: string) => new URL(path, site).toString()
export const orgRef = (site: string) => ({ '@id': `${site}/#organization` })

/** HTML → plain text with the common entities decoded. */
export function plainText(html: string | null | undefined): string {
  return (html ?? '')
    .replace(/<[^>]+>/g, ' ')
    .replace(/&nbsp;/g, ' ').replace(/&quot;/g, '"').replace(/&#39;/g, '\'').replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&amp;/g, '&')
    .replace(/\s+/g, ' ').trim()
}

/** Rows of a specs table (`<tr><th>Потужність</th><td>5 кВт</td></tr>`, or two `<td>`) → name/value pairs. */
export function specsToProps(html: string | null | undefined): { name: string; value: string }[] {
  return [...(html ?? '').matchAll(/<tr[^>]*>([\s\S]*?)<\/tr>/gi)].flatMap(([, row]) => {
    const cells = [...row!.matchAll(/<t[hd][^>]*>([\s\S]*?)<\/t[hd]>/gi)].map(c => plainText(c[1]))
    return cells.length === 2 && cells[0] && cells[1] ? [{ name: cells[0], value: cells[1] }] : []
  })
}

/** A back-office FAQ (`<h3>question</h3>` followed by the answer, up to the next `<h3>`) → question/answer pairs. */
export function faqFromHtml(html: string | null | undefined): { q: string; a: string }[] {
  return (html ?? '').split(/<h3[^>]*>/i).slice(1).flatMap((part) => {
    const [q, ...rest] = part.split(/<\/h3>/i)
    const question = plainText(q).replace(/^\d+[.)]\s*/, '') // "1. Скільки…" → "Скільки…"
    const a = plainText(rest.join(' '))
    return question && a ? [{ q: question, a }] : []
  })
}

export function faqLd(items: { q: string; a: string }[]): Node | null {
  return items.length
    ? {
        '@type': 'FAQPage',
        'mainEntity': items.map(i => ({ '@type': 'Question', 'name': i.q, 'acceptedAnswer': { '@type': 'Answer', 'text': i.a } })),
      }
    : null
}

/** crumbs: [name, path] from the home page down to the current page. */
export function breadcrumbLd(site: string, crumbs: [string, string][]): Node {
  return {
    '@type': 'BreadcrumbList',
    'itemListElement': crumbs.map(([name, path], i) => ({ '@type': 'ListItem', 'position': i + 1, name, 'item': abs(site, path) })),
  }
}

export function itemListLd(site: string, products: ProductCard[], path: (slug: string) => string): Node | null {
  return products.length
    ? {
        '@type': 'ItemList',
        'itemListElement': products.map((p, i) => ({ '@type': 'ListItem', 'position': i + 1, 'name': p.name, 'url': abs(site, path(p.slug)) })),
      }
    : null
}

/**
 * Terms of sale for goods (not the audit service), as on the contacts and payment pages: a one-year
 * warranty, returns within 14 days at the buyer's shipping cost. Change the pages and this together.
 */
const goodsTerms = {
  warranty: { '@type': 'WarrantyPromise', 'durationOfWarranty': { '@type': 'QuantitativeValue', 'value': 1, 'unitCode': 'ANN' } },
  hasMerchantReturnPolicy: {
    '@type': 'MerchantReturnPolicy',
    'applicableCountry': 'UA',
    'returnPolicyCategory': 'https://schema.org/MerchantReturnFiniteReturnWindow',
    'merchantReturnDays': 14,
    'returnMethod': 'https://schema.org/ReturnByMail',
    'returnFees': 'https://schema.org/ReturnFeesCustomerResponsibility',
  },
}

/** `price` is the price the page shows (base + the preselected options), so markup and page agree. */
export function productLd(site: string, p: Product, path: string, price: number, goods = true): Node {
  const specs = specsToProps(p.specsHtml)
  return {
    '@type': 'Product',
    '@id': `${abs(site, path)}#product`,
    'name': p.name,
    'sku': p.sku ?? undefined,
    'category': p.categoryName ?? undefined,
    'image': p.images.map(i => abs(site, i.url)),
    'description': p.shortDesc || plainText(p.descriptionHtml).slice(0, 500) || undefined,
    'brand': { '@type': 'Brand', 'name': 'UA GREEN' },
    'manufacturer': orgRef(site),
    'additionalProperty': specs.length ? specs.map(s => ({ '@type': 'PropertyValue', ...s })) : undefined,
    'offers': {
      '@type': 'Offer',
      price,
      'priceCurrency': 'UAH',
      'availability': p.inStock ? 'https://schema.org/InStock' : 'https://schema.org/PreOrder',
      'itemCondition': 'https://schema.org/NewCondition',
      'url': abs(site, path),
      'seller': orgRef(site),
      ...(goods ? goodsTerms : {}),
    },
  }
}
