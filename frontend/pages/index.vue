<script setup lang="ts">
import type { ContentBlock, Page, PostCard, ProductCard, Review } from '~/types/api'

// In parallel: a slow API costs one timeout, not four.
const [featured, { data: blocks }, { data: reviews }, { data: posts }] = await Promise.all([
  useApiFetch<ProductCard[]>('products-featured', '/catalog/products', { featured: true }),
  useApiFetch<ContentBlock[]>('home-blocks', '/content', { keys: 'home.projects,oberig.home' }),
  useApiFetch<Review[]>('reviews', '/reviews'),
  useApiFetch<Page<PostCard>>('posts-latest', '/blog', { pageSize: 3 }),
])

// Without the catalogue the page has no price, no FAQ and no products: better a 503 than an indexed empty home page.
orFail(featured)
const { data: products } = featured
const list = computed(() => products.value ?? [])
const lead = computed(() => list.value.find(p => p.slug === 'k5v1') ?? list.value[0])
const block = (key: string) => blocks.value?.find(b => b.key === key) ?? null

const { t } = useI18n()
const money = useMoney()
const price = lead.value ? money(lead.value.price) : ''
usePageHead({
  title: t('home.seo.title'),
  description: price ? t('home.seo.description', { price }) : null, // no price → site default
  image: lead.value?.image,
})

</script>

<template>
  <div>
    <K5Story :price="price" />
    <FeaturedProducts :products="list" />
    <WhyVertical :image="lead?.image ?? null" />
    <OberigCta variant="home" :block="block('oberig.home')" />
    <ContentBlock :block="block('home.projects')" />
    <Reviews :reviews="reviews ?? []" />
    <LatestPosts :posts="posts?.items ?? []" />
    <HomeFaq v-if="price" :price="price" />
    <ContactCta />
  </div>
</template>
