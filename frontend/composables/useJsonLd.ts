/** One `<script type="application/ld+json">` with the given schema.org nodes (see utils/schema.ts); null nodes are dropped. */
export function useJsonLd(nodes: MaybeRefOrGetter<(Record<string, unknown> | null)[]>) {
  useHead(() => ({
    script: [{
      type: 'application/ld+json',
      innerHTML: JSON.stringify({ '@context': 'https://schema.org', '@graph': toValue(nodes).filter(Boolean) }).replace(/</g, '\\u003c'),
    }],
  }))
}
