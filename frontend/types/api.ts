// Shapes of the public API (backend/src/UaGreen.Site.Api/Features/*), camelCase as serialized.
export interface ProductCard {
  slug: string
  sku: string | null
  name: string
  shortDesc: string | null
  price: number
  oldPrice: number | null
  inStock: boolean
  isFeatured: boolean
  image: string | null
  categorySlug: string | null
  categoryName: string | null
  locales: string[]
  updatedAt: string
}

/** `locales`, here and below: the languages the item has its own text in ("uk" always) — see usePageHead. */
export interface Category {
  slug: string
  name: string
  image: string | null
  productCount: number
  descriptionHtml: string | null
  seoTitle: string | null
  seoDesc: string | null
  locales: string[]
}

export interface OptionValue { id: string; value: string; priceDelta: number }
export interface ProductOption { id: string; name: string; values: OptionValue[] }

export interface Product {
  id: string
  slug: string
  sku: string | null
  name: string
  shortDesc: string | null
  price: number
  oldPrice: number | null
  inStock: boolean
  isFeatured: boolean
  categorySlug: string | null
  categoryName: string | null
  descriptionHtml: string | null
  specsHtml: string | null
  faqHtml: string | null
  images: { url: string; alt: string | null }[]
  files: { url: string; title: string }[]
  options: ProductOption[]
  seoTitle: string | null
  seoDesc: string | null
  /** Shows the "Оберіг" monitoring block (turbines, not spare parts). */
  oberigMonitoring: boolean
  locales: string[]
  updatedAt: string
}

export interface PostCard {
  slug: string
  title: string
  excerpt: string | null
  cover: string | null
  author: string | null
  publishedAt: string
  noIndex: boolean
  locales: string[]
  updatedAt: string
}

export interface Post extends PostCard {
  bodyHtml: string
  seoTitle: string | null
  seoDesc: string | null
  keywords: string | null
  noFollow: boolean
}

export interface Vacancy {
  slug: string
  title: string
  department: string
  employmentType: string
  city: string
  experience: string | null
  language: string | null
  requirementsHtml: string | null
  niceToHaveHtml: string | null
  conditionsHtml: string | null
  publishedAt: string
  locales: string[]
  updatedAt: string
}

export interface Page<T> {
  items: T[]
  total: number
  pageNumber: number
  pageSize: number
}

export interface ContentBlock {
  key: string
  lang: string
  title: string | null
  bodyHtml: string
  locales?: string[]
}

export interface Review {
  photo: string | null
  text: string
  author: string
}

export interface Redirect { from: string; to: string }

/** The API's error body ({ code, message }); ofetch exposes it as `error.data`. */
export interface ApiError { code: string; message: string }

export type DeliveryMethod = 'NovaPoshta' | 'Ukrposhta' | 'Pickup'
export type PaymentMethod = 'Card' | 'Invoice' | 'Credit' | 'MonoParts'

export interface CreateOrder {
  customer: { name: string; phone: string; email: string | null }
  delivery: { method: DeliveryMethod; city: string | null; warehouse: string | null }
  paymentMethod: PaymentMethod
  /** MonoParts only: the number of payments the customer picked (3..pay_parts_max). */
  parts: number | null
  comment: string | null
  items: { productId: string; qty: number; optionValueIds: string[] }[]
  lang: string
  website: string
  captcha: string
}

export interface OrderItem { productName: string; optionsText: string | null; qty: number; unitPrice: number; lineTotal: number }

export interface Order {
  id: string
  number: number
  status: string
  paymentMethod: PaymentMethod
  subtotal: number
  deliveryCost: number
  total: number
  createdAt: string
  items: OrderItem[]
  /** monobank hosted payment page of a Card order (null = none yet; POST /orders/{id}/pay makes one). */
  payUrl: string | null
  /** Bank-side state: acquiring status or pay-in-parts `STATE/SUB_STATE`. */
  paymentStatus: string | null
  /** Site audit orders only (ISO date); null on shop orders. */
  auditDate: string | null
  auditAddress: string | null
  /** True once Gospodar booked the chosen day; false/null = a manager confirms the date. */
  auditConfirmed: boolean | null
}

/** GET /api/audit/slots — free days inside the booking window (ISO dates, Kyiv calendar). */
export interface AuditSlots {
  from: string
  to: string
  dates: string[]
  price: number
  oldPrice: number | null
  /** Gospodar could not be asked (no key, down): show the fallback, not an empty calendar. */
  unavailable: boolean
}

export interface AuditBookingRequest {
  name: string
  phone: string
  email: string | null
  address: string
  comment: string | null
  date: string
  offerAccepted: boolean
  lang: string
  website: string
  captcha: string
}
