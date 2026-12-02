<script setup lang="ts">
import type { Post } from '~/types/api'

const route = useRoute()
const localePath = useLocalePath()
const slug = String(route.params.slug)

const p = orFail(await useApiFetch<Post>(`post:${slug}`, `/blog/${slug}`))

const description = p.seoDesc || p.excerpt || excerpt(p.bodyHtml)
usePageHead({ title: p.seoTitle || p.title, description, image: p.cover, locales: p.locales })
useSeoMeta({ ogType: 'article', articlePublishedTime: p.publishedAt, articleModifiedTime: p.updatedAt })
const robots = [p.noIndex && 'noindex', p.noFollow && 'nofollow'].filter(Boolean).join(', ')
useSeoMeta({ robots: robots || undefined, keywords: p.keywords || undefined })

// One author for the whole blog (Блог → Налаштування in the admin); a post may override the name.
const settings = useSettings()
const blogAuthor = settings.value?.['blog.author']
const author = p.author || blogAuthor
const avatar = author === blogAuthor ? settings.value?.['blog.author_avatar'] : undefined

const { t, locale } = useI18n()
const site = useRuntimeConfig().public.siteUrl
useJsonLd([
  {
    '@type': 'BlogPosting',
    'headline': p.title,
    description,
    'inLanguage': locale.value,
    'datePublished': p.publishedAt,
    'dateModified': p.updatedAt,
    // A post signed by a person keeps the person; the blog-wide author is the company.
    'author': p.author ? { '@type': 'Person', 'name': p.author } : orgRef(site),
    'publisher': orgRef(site),
    'image': p.cover ? new URL(p.cover, site).toString() : undefined,
    'mainEntityOfPage': new URL(route.path, site).toString(),
  },
  breadcrumbLd(site, [[t('blog.title'), localePath('/blog')], [p.title, route.path]]),
])
</script>

<template>
  <article class="page section-inner post">
    <p class="meta">
      <time :datetime="p.publishedAt">{{ formatDate(p.publishedAt) }}</time>
      <span v-if="author" class="author">·<img v-if="avatar" :src="avatar" alt="" width="24" height="24">{{ author }}</span>
    </p>
    <h1>{{ p.title }}</h1>
    <img v-if="p.cover" :src="p.cover" :alt="p.title" width="1200" height="675" class="cover" fetchpriority="high">
    <div class="prose" v-html="p.bodyHtml" />
    <p class="back"><NuxtLink class="link" :to="localePath('/blog')">{{ $t('blog.back') }}</NuxtLink></p>
  </article>
</template>

<style scoped>
.post { max-width: 860px; }
.meta { color: var(--ink-2); font-size: 14px; margin: 0 0 12px; display: flex; gap: 8px; align-items: center; }
.author { display: inline-flex; gap: 8px; align-items: center; }
.author img { width: 24px; height: 24px; border-radius: 50%; object-fit: cover; }
.post h1 { max-width: 30ch; }
.cover { width: 100%; aspect-ratio: 16 / 9; object-fit: cover; border-radius: 12px; margin: 0 0 40px; background: var(--surface); }
.back { margin-top: 48px; }
</style>
