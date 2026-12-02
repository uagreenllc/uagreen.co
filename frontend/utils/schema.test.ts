import { describe, expect, it } from 'vitest'
import { faqFromHtml, specsToProps } from './schema'

describe('specsToProps', () => {
  it('reads th/td and td/td rows, skips headers and empty cells', () => {
    const html = `<table><tbody>
      <tr><th colspan="2">Генератор</th></tr>
      <tr><th>Потужність</th><td>5&nbsp;кВт</td></tr>
      <tr><td><strong>Шум</strong></td><td>38 дБ</td></tr>
      <tr><th>Порожньо</th><td> </td></tr>
    </tbody></table>`
    expect(specsToProps(html)).toEqual([{ name: 'Потужність', value: '5 кВт' }, { name: 'Шум', value: '38 дБ' }])
    expect(specsToProps(null)).toEqual([])
  })
})

describe('faqFromHtml', () => {
  it('pairs each h3 with everything up to the next h3 and drops the numbering', () => {
    const html = '<p>вступ</p><h3>1. Яка ціна?</h3><p>295 000 ₴.</p><ul><li>з щоглою</li></ul><h3 class="x">Шум?</h3><p>38 дБ</p><h3>Без відповіді</h3>'
    expect(faqFromHtml(html)).toEqual([{ q: 'Яка ціна?', a: '295 000 ₴. з щоглою' }, { q: 'Шум?', a: '38 дБ' }])
    expect(faqFromHtml('')).toEqual([])
  })
})
