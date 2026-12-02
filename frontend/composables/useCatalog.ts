import type { Category, ProductCard } from '~/types/api'

/** Categories + products for /shop and /shop/cat/[slug]; an unknown category is a 404, an API outage a 503. */
export async function useCatalog(category?: string) {
  const [cats, prods] = await Promise.all([
    useApiFetch<Category[]>('categories', '/catalog/categories'),
    useApiFetch<ProductCard[]>(`products:${category ?? 'all'}`, '/catalog/products', { category }),
  ])
  orFail(prods)
  const current = category ? orFail(cats).find(c => c.slug === category) : undefined
  if (category && !current) throw createError({ statusCode: 404 })
  return { categories: computed(() => cats.data.value ?? []), products: computed(() => prods.data.value ?? []), current }
}
