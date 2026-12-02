// https://llmstxt.org — a plain-text summary for AI assistants: who we are, what we sell at what price, where to read more.
import { AUDIT_SLUG } from '~~/utils/schema'

export default defineEventHandler(async (event) => {
  const { apiBase, public: { siteUrl } } = useRuntimeConfig(event)
  const get = <T>(path: string) => $fetch<T>(`${apiBase}/api${path}`, { timeout: 4000 }).catch(() => null)
  const [settings, products] = await Promise.all([
    get<Record<string, string>>('/settings/public'),
    get<{ slug: string; name: string; shortDesc: string | null; price: number }[]>('/catalog/products'),
  ])
  setResponseHeader(event, 'Content-Type', 'text/plain; charset=utf-8')
  const page = (path: string, title: string) => `- [${title}](${siteUrl}${path})`
  return [
    '# UA GREEN',
    '',
    `> ${settings?.site_description_uk || 'Український виробник вертикальних вітрогенераторів.'}`,
    '',
    '## Товари (ціни в гривнях)',
    ...(products ?? []).map(p => `${page(p.slug === AUDIT_SLUG ? '/audit' : `/shop/${p.slug}`, p.name)}: ${p.price} UAH${p.shortDesc ? ` — ${p.shortDesc}` : ''}`),
    '',
    '## Сторінки',
    page('/', 'Вертикальний вітрогенератор К5 5 кВт: характеристики, ціна, питання й відповіді'),
    page('/oplata', 'Оплата і доставка'),
    page('/about-us', 'Про компанію'),
    page('/blog', 'Блог'),
    page('/contacts', 'Контакти'),
    '',
    '## Контакти',
    // First phone and e-mail of the comma-joined settings: the public sales contacts.
    ...[settings?.phones?.split(',')[0], settings?.emails?.split(',')[0], settings?.address].filter(Boolean).map(v => `- ${v!.trim()}`),
    '',
  ].join('\n')
})
