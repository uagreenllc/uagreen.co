<script setup lang="ts">
const route = useRoute()
const slug = String(route.params.slug)
const { categories, products, current } = await useCatalog(slug)
const c = current!
const { t } = useI18n()
const localePath = useLocalePath()
usePageHead({
  title: c.seoTitle || c.name,
  description: c.seoDesc || excerpt(c.descriptionHtml) || t('shop.catDescription', { name: c.name }),
  image: c.image,
  locales: c.locales,
})
const site = useRuntimeConfig().public.siteUrl
useJsonLd([
  itemListLd(site, products.value, s => localePath(`/shop/${s}`)),
  breadcrumbLd(site, [[t('shop.title'), localePath('/shop')], [c.name, route.path]]),
])
</script>

<template>
  <div class="page section-inner">
    <p class="crumbs"><NuxtLink :to="localePath('/shop')">{{ $t('shop.title') }}</NuxtLink></p>
    <h1>{{ c.name }}</h1>
    <CategoryNav :categories="categories" :active="slug" />
    <div v-if="c.descriptionHtml" class="prose" v-html="c.descriptionHtml" />
    <ProductList v-if="products.length" :products="products" />
    <p v-else class="empty">{{ $t('shop.empty') }}</p>
  </div>
</template>

<style scoped>
.empty { color: var(--ink-2); }
.crumbs { color: var(--ink-2); font-size: 14px; margin: 0 0 20px; }
.crumbs a { color: inherit; text-decoration: none; }
.crumbs a:hover { color: var(--green); }
.prose { margin-bottom: 2rem; }
</style>
