using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UaGreen.Site.Api.Infrastructure.Persistence.Migrations
{
    /// SEO copy pass, 2026-12-03 (docs/seo/2026-12-01-content-drafts.md), agreed with the owner:
    /// K5 rotor diameter 4.75 m, turbine weight 300 kg, one-year warranty and 14-day returns are in force.
    /// Search engines and AI answers quote a fact only when the page states it once and consistently.
    ///
    /// Never overwrites back-office edits: a field changes only while it still holds the old text
    /// (`WHERE col = old`), is empty (`COALESCE(NULLIF(col, ''), new)`), or through `replace()` of an exact
    /// fragment — a text that was edited since simply does not match. Safe to run twice.
    /// The blog article is inserted unpublished: the owner reads it and publishes it in the back office.
    /// ponytail: no Down — it would have to guess which texts were edited after this ran.
    [DbContext(typeof(AppDbContext))]
    [Migration("20261203090000_SeoCopy")]
    public partial class SeoCopy : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql(Copy);

        protected override void Down(MigrationBuilder migrationBuilder) { }

        // Dollar quoting ($c$…$c$): the HTML needs no escaping.
        private const string Copy = """"""
-- ── K5: the page for "вітрогенератор 5 кВт" ─────────────────────────────────────────────────────────
UPDATE products SET name_uk = $c$Вертикальний вітрогенератор К5 5 кВт$c$, updated_at = now() WHERE slug = 'k5v1' AND name_uk = $c$Вітрогенератор 5кВт$c$;
UPDATE products SET name_en = $c$K5 vertical wind turbine, 5 kW$c$ WHERE slug = 'k5v1' AND name_en = $c$5kW Wind Turbine$c$;
UPDATE products SET seo_title_uk = $c$Вертикальний вітрогенератор К5 5 кВт — ціна, характеристики$c$ WHERE slug = 'k5v1' AND (COALESCE(seo_title_uk, '') = '' OR seo_title_uk = $c$Вітрогенератор 5кВт$c$);
UPDATE products SET seo_title_en = $c$K5 vertical wind turbine 5 kW — price and specifications$c$ WHERE slug = 'k5v1' AND (COALESCE(seo_title_en, '') = '' OR seo_title_en = $c$5 kW wind turbine$c$);
UPDATE products SET seo_desc_uk = $c$Вертикальний вітрогенератор К5 на 5 кВт 48 В від українського виробника. Старт від 1,5 м/с, шум 38 дБ, середньорічно 1,3–2 кВт. Комплект, щогли 12–24 м, встановлення.$c$ WHERE slug = 'k5v1' AND (COALESCE(seo_desc_uk, '') = '' OR seo_desc_uk LIKE $c$Вертикальні вітрогенератори К5 мають ряд переваг%$c$);
UPDATE products SET short_desc_uk = $c$Вертикальна вітроелектростанція на 5 кВт 48 В для дому та бізнесу: стартує від 1,5 м/с, працює тихо (38 дБ), у комплекті контролер MPPT, баласт і 50 м кабелю.$c$ WHERE slug = 'k5v1' AND short_desc_uk = $c$Потужна вертикальна вітроелекстростанція на 5 кВт!$c$;
UPDATE products SET description_html_uk = replace(replace(replace(replace(replace(description_html_uk,
    $c$вітроелекстростанція$c$, $c$вітроелектростанція$c$),
    $c$<p>Діаметр ротора: 5 метрів</p>$c$, $c$<p>Діаметр ротора: 4,75 метра</p>$c$),
    $c$<p>Висока швидкість обертання горизонтальних станції призводить до більших вібрацій які передаються на мачту. При бетонування мачти серед городу чи поля родючість ґрунтів падає, так як комахи та хробаки які удобрюють його починають виповзати на зовні думаючи що на вулиці йде дощ, що робить їх легкою здобиччю для птахів.</p>$c$,
    $c$<p>Ротор К5 обертається повільно — 125 об/хв, тому на щоглу й фундамент передається менше вібрацій, ніж від швидкохідної горизонтальної станції.</p>$c$),
    $c$Тернопільска$c$, $c$Тернопільська$c$),
    $c$Івано-франківська$c$, $c$Івано-Франківська$c$)
  WHERE slug = 'k5v1';
UPDATE products SET description_html_en = replace(description_html_en, $c$<p>Rotor diameter: 5 metres</p>$c$, $c$<p>Rotor diameter: 4.75 metres</p>$c$) WHERE slug = 'k5v1';
-- The specs table is what the site hands to search engines as product properties: one row, one fact.
UPDATE products SET specs_html_uk = $c$<table><tr><th>Тип</th><td>Вертикальний (вертикальна вісь обертання)</td></tr><tr><th>Номінальна потужність</th><td>5 кВт</td></tr><tr><th>Пікова потужність</th><td>6,5 кВт</td></tr><tr><th>Середньорічна потужність</th><td>1,3–2 кВт</td></tr><tr><th>Номінальна напруга</th><td>48 В</td></tr><tr><th>Генератор</th><td>Трифазний синхронний на постійних магнітах NdFeB, без редуктора</td></tr><tr><th>Стартова швидкість вітру</th><td>1,5 м/с</td></tr><tr><th>Номінальна швидкість вітру</th><td>12 м/с</td></tr><tr><th>Робочий діапазон вітру</th><td>2–25 м/с</td></tr><tr><th>Максимальний вітер</th><td>45 м/с</td></tr><tr><th>Швидкість обертання</th><td>125 об/хв</td></tr><tr><th>Рівень шуму</th><td>38 дБ</td></tr><tr><th>Діаметр ротора</th><td>4,75 м</td></tr><tr><th>Висота ротора</th><td>4,75 м</td></tr><tr><th>Площа ротора</th><td>22 м²</td></tr><tr><th>Кількість лопатей</th><td>3</td></tr><tr><th>Матеріал лопатей</th><td>Склотканинно-епоксидний композит</td></tr><tr><th>Вага турбіни</th><td>300 кг</td></tr><tr><th>Вага генератора</th><td>210 кг</td></tr><tr><th>Обмотка генератора</th><td>Мідь 1,6 мм</td></tr><tr><th>Матеріал статора</th><td>Сталь електротехнічна</td></tr><tr><th>Захист корпусу</th><td>IP54</td></tr><tr><th>Робоча температура</th><td>від −40 до +60 °C</td></tr><tr><th>Захист від сильного вітру</th><td>Гальмування баластним навантаженням</td></tr><tr><th>Контролер</th><td>MPPT, 5 кВт</td></tr><tr><th>Країна-виробник</th><td>Україна</td></tr><tr><th>Бренд</th><td>UA GREEN</td></tr></table>$c$, updated_at = now()
  WHERE slug = 'k5v1' AND specs_html_uk LIKE $c$%Обмотка генератора%$c$ AND specs_html_uk NOT LIKE $c$%Стартова швидкість вітру%$c$;
UPDATE products SET specs_html_en = $c$<table><tr><th>Type</th><td>Vertical axis</td></tr><tr><th>Rated power</th><td>5 kW</td></tr><tr><th>Peak power</th><td>6.5 kW</td></tr><tr><th>Average power over a year</th><td>1.3–2 kW</td></tr><tr><th>Rated voltage</th><td>48 V</td></tr><tr><th>Generator</th><td>Three-phase synchronous, NdFeB permanent magnets, direct drive</td></tr><tr><th>Start-up wind speed</th><td>1.5 m/s</td></tr><tr><th>Rated wind speed</th><td>12 m/s</td></tr><tr><th>Operating wind range</th><td>2–25 m/s</td></tr><tr><th>Survival wind speed</th><td>45 m/s</td></tr><tr><th>Rotor speed</th><td>125 rpm</td></tr><tr><th>Noise level</th><td>38 dB</td></tr><tr><th>Rotor diameter</th><td>4.75 m</td></tr><tr><th>Rotor height</th><td>4.75 m</td></tr><tr><th>Rotor area</th><td>22 m²</td></tr><tr><th>Number of blades</th><td>3</td></tr><tr><th>Blade material</th><td>Glass-fibre epoxy composite</td></tr><tr><th>Turbine weight</th><td>300 kg</td></tr><tr><th>Generator weight</th><td>210 kg</td></tr><tr><th>Enclosure rating</th><td>IP54</td></tr><tr><th>Operating temperature</th><td>−40 to +60 °C</td></tr><tr><th>Storm protection</th><td>Braking with a ballast load</td></tr><tr><th>Controller</th><td>MPPT, 5 kW</td></tr><tr><th>Country of manufacture</th><td>Ukraine</td></tr><tr><th>Brand</th><td>UA GREEN</td></tr></table>$c$
  WHERE slug = 'k5v1' AND COALESCE(specs_html_en, '') = '';

-- ── K1 ──────────────────────────────────────────────────────────────────────────────────────────────
UPDATE products SET name_uk = $c$Вертикальний вітрогенератор К1 1 кВт$c$, updated_at = now() WHERE slug = 'k1v4' AND name_uk = $c$Вітроелектростанція 1кВт$c$;
UPDATE products SET name_en = $c$K1 vertical wind turbine, 1 kW$c$ WHERE slug = 'k1v4' AND name_en = $c$1kW Wind Turbine$c$;
UPDATE products SET seo_title_uk = $c$Вертикальний вітрогенератор К1 1 кВт 24 В — ціна, комплект$c$ WHERE slug = 'k1v4' AND (COALESCE(seo_title_uk, '') = '' OR seo_title_uk = $c$Вітроелектростанція 1кВт | 1000Ват$c$);
UPDATE products SET seo_desc_uk = $c$Вертикальна вітроелектростанція К1 на 1 кВт 24 В від українського виробника: середньорічно 200–300 Вт, у комплекті контролер заряду, баласт і 15 м кабелю.$c$ WHERE slug = 'k1v4' AND (COALESCE(seo_desc_uk, '') = '' OR seo_desc_uk LIKE $c$Вітроелектростанція номінальною потужністю 1 кВт K1v4%$c$);
-- Only what the site already states; wind speeds, noise, size and weight are for the owner to add.
UPDATE products SET specs_html_uk = $c$<table><tr><th>Тип</th><td>Вертикальний (вертикальна вісь обертання)</td></tr><tr><th>Номінальна потужність</th><td>1 кВт</td></tr><tr><th>Пікова потужність</th><td>1,2 кВт</td></tr><tr><th>Середньорічна потужність</th><td>200–300 Вт</td></tr><tr><th>Номінальна напруга</th><td>24 В</td></tr><tr><th>Комплект</th><td>Вітряк 1 кВт 24 В, контролер заряду, баласт, 15 м кабелю, три опори для кріплення</td></tr><tr><th>Країна-виробник</th><td>Україна</td></tr><tr><th>Бренд</th><td>UA GREEN</td></tr></table>$c$, updated_at = now()
  WHERE slug = 'k1v4' AND COALESCE(specs_html_uk, '') = '';
UPDATE products SET specs_html_en = $c$<table><tr><th>Type</th><td>Vertical axis</td></tr><tr><th>Rated power</th><td>1 kW</td></tr><tr><th>Peak power</th><td>1.2 kW</td></tr><tr><th>Average power over a year</th><td>200–300 W</td></tr><tr><th>Rated voltage</th><td>24 V</td></tr><tr><th>Kit</th><td>1 kW 24 V turbine, charge controller, ballast, 15 m of cable, three mounting legs</td></tr><tr><th>Country of manufacture</th><td>Ukraine</td></tr><tr><th>Brand</th><td>UA GREEN</td></tr></table>$c$
  WHERE slug = 'k1v4' AND COALESCE(specs_html_en, '') = '';

-- ── Typos, every product ────────────────────────────────────────────────────────────────────────────
UPDATE products SET faq_html_uk = replace(replace(replace(replace(replace(replace(replace(replace(faq_html_uk,
    $c$Середно-річна$c$, $c$Середньорічна$c$), $c$У зимку$c$, $c$Узимку$c$), $c$тихій хід$c$, $c$тихий хід$c$), $c$Як у будь яке обладнання$c$, $c$Як і будь-яке обладнання,$c$),
    $c$пеоріодичного$c$, $c$періодичного$c$), $c$по всії Україні$c$, $c$по всій Україні$c$), $c$наших стацій$c$, $c$наших станцій$c$), $c$домогосподарст в Україні$c$, $c$домогосподарств в Україні$c$)
  WHERE faq_html_uk IS NOT NULL;
UPDATE products SET
    name_uk = replace(replace(name_uk, $c$гелокоїдн$c$, $c$гелікоїдн$c$), $c$шогла$c$, $c$щогла$c$),
    short_desc_uk = replace(replace(replace(replace(short_desc_uk, $c$гелокоїдн$c$, $c$гелікоїдн$c$), $c$Стальна шогла$c$, $c$Сталева щогла$c$), $c$Трьохфазний$c$, $c$Трифазний$c$), $c$вітроелекстростанція$c$, $c$вітроелектростанція$c$),
    description_html_uk = replace(replace(replace(replace(description_html_uk, $c$гелокоїдн$c$, $c$гелікоїдн$c$), $c$Стальна шогла$c$, $c$Сталева щогла$c$), $c$Трьохфазний$c$, $c$Трифазний$c$), $c$Номіральна$c$, $c$Номінальна$c$);

-- ── Warranty and returns (in force; the terms are spelled out on the contacts page) ─────────────────
UPDATE products SET faq_html_uk = faq_html_uk || $c$<h3>Яка гарантія і чи можна повернути товар?</h3><p>На обладнання діє гарантія один рік з дня покупки. Повернути товар можна протягом 14 днів, якщо він у початковому стані та в оригінальній упаковці; доставку назад оплачує покупець.</p>$c$
  WHERE slug IN ('k5v1', 'k1v4') AND faq_html_uk IS NOT NULL AND faq_html_uk NOT ILIKE $c$%гаранті%$c$;
UPDATE content SET body_html = body_html || $c$<h3>Гарантія і повернення</h3><p>На обладнання діє гарантія один рік з дня покупки: заводський брак замінюємо безкоштовно.</p><p>Повернути товар можна протягом 14 днів з моменту покупки, якщо він у початковому стані та в оригінальній упаковці. Доставку назад оплачує покупець, кошти повертаємо тим самим способом, яким була оплата.</p>$c$, updated_at = now()
  WHERE key = 'page.oplata' AND lang = 'uk' AND body_html NOT ILIKE $c$%гаранті%$c$;
UPDATE content SET body_html = body_html || $c$<h3>Warranty and returns</h3><p>Equipment is covered by a one-year warranty from the date of purchase: a manufacturing defect is replaced free of charge.</p><p>A product can be returned within 14 days of purchase in its original condition and packaging. The customer pays for return shipping; the refund goes to the original payment method.</p>$c$, updated_at = now()
  WHERE key = 'page.oplata' AND lang = 'en' AND body_html NOT ILIKE $c$%warranty%$c$;

-- ── Pages: what contradicts the checkout ────────────────────────────────────────────────────────────
-- One lead time for the 5 kW station: built and delivered in 2–3 months (the pages said 3–5 and 3–6).
UPDATE content SET body_html = replace(body_html, $c$Доставка станцій на 5кВт може зайняти 3-5 місяців так як наразі спостерігається підвищний попит.$c$, $c$Станцію К5 на 5 кВт виготовляємо і доставляємо за 2–3 місяці.$c$) WHERE key = 'page.contacts' AND lang = 'uk';
UPDATE content SET body_html = replace(body_html, $c$Delivery of 5 kW wind power systems may take 3 to 5 months due to currently high demand.$c$, $c$The 5 kW K5 station is built and delivered within 2 to 3 months.$c$) WHERE key = 'page.contacts' AND lang = 'en';
UPDATE content SET body_html = replace(body_html, $c$Dodání větrných elektráren o výkonu 5 kW může kvůli aktuálně vysoké poptávce trvat 3 až 5 měsíců.$c$, $c$Elektrárnu K5 o výkonu 5 kW vyrobíme a doručíme do 2 až 3 měsíců.$c$) WHERE key = 'page.contacts' AND lang = 'cs';
UPDATE content SET body_html = replace(body_html, $c$від 3 до 6 місяців$c$, $c$від 2 до 3 місяців$c$) WHERE key = 'home.faq' AND lang = 'uk';
UPDATE content SET body_html = replace(body_html, $c$3 to 6 months$c$, $c$2 to 3 months$c$) WHERE key = 'home.faq' AND lang = 'en';
UPDATE content SET body_html = replace(body_html, $c$3 až 6 měsíců$c$, $c$2 až 3 měsíců$c$) WHERE key = 'home.faq' AND lang = 'cs';

-- PayPal is not a payment method of the checkout.
UPDATE content SET body_html = replace(body_html, $c$, а також PayPal, Apple Pay і Google Pay$c$, $c$, а також Apple Pay і Google Pay$c$) WHERE key = 'page.contacts' AND lang = 'uk';
UPDATE content SET body_html = replace(body_html, $c$, as well as PayPal, Apple Pay, and Google Pay$c$, $c$, as well as Apple Pay and Google Pay$c$) WHERE key = 'page.contacts' AND lang = 'en';
UPDATE content SET body_html = replace(body_html, $c$PayPal, $c$, '') WHERE key = 'page.contacts' AND lang = 'cs';
-- Delivery is paid to the carrier on receipt (the checkout says so); it is not calculated at checkout.
UPDATE content SET body_html = replace(body_html, $c$Вартість доставки – розраховується при оформленні та залежить від ваги та габаритів.$c$, $c$Доставка за тарифами перевізника, оплачується при отриманні.$c$) WHERE key IN ('page.contacts', 'page.oplata') AND lang = 'uk';
UPDATE content SET body_html = replace(body_html, $c$Shipping costs are calculated during checkout and depend on the weight and dimensions of the order.$c$, $c$Shipping is charged at the carrier's rates and paid on delivery.$c$) WHERE key IN ('page.contacts', 'page.oplata') AND lang = 'en';

UPDATE settings SET value = replace(value, $c$супітнього$c$, $c$супутнього$c$) WHERE key = 'site_description_uk';

-- ── Categories: a name in English, a description and SEO fields (all were empty) ────────────────────
UPDATE categories c SET
    name_en = COALESCE(NULLIF(c.name_en, ''), v.name_en),
    seo_title_uk = COALESCE(NULLIF(c.seo_title_uk, ''), v.title_uk),
    seo_desc_uk = COALESCE(NULLIF(c.seo_desc_uk, ''), v.desc_uk),
    description_html_uk = COALESCE(NULLIF(c.description_html_uk, ''), '<p>' || v.desc_uk || '</p>'),
    seo_title_en = COALESCE(NULLIF(c.seo_title_en, ''), v.title_en),
    seo_desc_en = COALESCE(NULLIF(c.seo_desc_en, ''), v.desc_en),
    description_html_en = COALESCE(NULLIF(c.description_html_en, ''), '<p>' || v.desc_en || '</p>')
FROM (VALUES
    ('vitroelektrostanciyi', $c$Wind turbines$c$, $c$Вертикальні вітрогенератори для дому та бізнесу — ціни$c$, $c$Вертикальні вітрогенератори UA GREEN на 1 і 5 кВт: тихі (38 дБ у К5), стартують зі слабкого вітру, виготовлені в Україні. Ціни, комплектація, щогли та встановлення.$c$, $c$Vertical wind turbines for home and business — prices$c$, $c$UA GREEN vertical wind turbines, 1 and 5 kW: quiet (38 dB for the K5), start in light wind, made in Ukraine. Prices, kits, masts and installation.$c$),
    ('generatori', $c$Generators$c$, $c$Генератори для вітряка на постійних магнітах 1 і 5 кВт$c$, $c$Генератори на постійних магнітах для вітрогенераторів: аксіальний 1 кВт 24 В і трифазний 5 кВт 48 В. Виробництво UA GREEN, Україна.$c$, $c$Permanent-magnet generators for wind turbines, 1 and 5 kW$c$, $c$Permanent-magnet generators for wind turbines: a 1 kW 24 V axial generator and a 5 kW 48 V three-phase generator. Made by UA GREEN in Ukraine.$c$),
    ('lopati', $c$Blades$c$, $c$Лопаті для вітрогенератора: композитні та гелікоїдні$c$, $c$Лопаті для вертикальних вітрогенераторів: композитна 4,75 м для станції 5 кВт і гелікоїдна 2,04 м. Склопластик, власне виробництво.$c$, $c$Wind turbine blades: composite and helical$c$, $c$Blades for vertical wind turbines: a 4.75 m composite blade for the 5 kW turbine and a 2.04 m helical blade. Fibreglass, made in-house.$c$),
    ('machti', $c$Masts$c$, $c$Щогла для вітрогенератора: секційна сталева$c$, $c$Сталеві секційні щогли для вітрогенераторів із закладною під бетонування. Розраховані на генератор до 400 кг.$c$, $c$Wind turbine mast: sectional steel$c$, $c$Sectional steel masts for wind turbines with an embedded base for the concrete foundation. Rated for generators up to 400 kg.$c$),
    ('poslugi', $c$Services$c$, $c$Аудит вітру та послуги для вітрової станції$c$, $c$Аудит вітрового потенціалу ділянки за один день: виїзд фахівця, звіт, рекомендована точка монтажу й тип турбіни.$c$, $c$Wind audit and services for wind power$c$, $c$A one-day wind audit of your site: a specialist's visit, a report, the recommended mounting point and turbine type.$c$)
) AS v(slug, name_en, title_uk, desc_uk, title_en, desc_en)
WHERE c.slug = v.slug;

-- ── Alt text for the photos inside page blocks (the editor used to insert them with none) ───────────
-- A loop, not UPDATE … FROM: a block with several photos must be updated once per photo.
DO $do$
DECLARE v record;
BEGIN
FOR v IN SELECT * FROM (VALUES
    ('66a175f1c2c64781790f65b5.jpg', $c$Складання електроніки вітрогенератора в майстерні UA GREEN$c$, $c$Assembling wind turbine electronics in the UA GREEN workshop$c$),
    ('66a3436304b4e4154071bfd9.jpg', $c$Вертикальний вітрогенератор UA GREEN з контролером заряду на випробуваннях$c$, $c$UA GREEN vertical wind turbine with its charge controller during outdoor testing$c$),
    ('6788446e5c0c7a0c0ed4151b.jpg', $c$Вертикальний вітрогенератор UA GREEN на ґратчастій щоглі$c$, $c$UA GREEN vertical wind turbine on a lattice mast$c$),
    ('66a8207bbd57757b7d11f232.jpg', $c$Схема живлення будинку: міська мережа, інвертор, акумулятори$c$, $c$Home power diagram: grid, inverter and batteries$c$),
    ('678844973318debec79c18bc.jpg', $c$Вітрогенератор UA GREEN на щоглі над дахами будівель$c$, $c$UA GREEN wind turbine on a mast above rooftops$c$),
    ('66a822d4bd57757b7d11f484.jpg', $c$Вітросонячна установка: вертикальний вітрогенератор і сонячні панелі на одній щоглі$c$, $c$Hybrid unit: a vertical wind turbine and solar panels on one mast$c$),
    ('642be1772ab297000d2b92fe.jpg', $c$Офіс: двоє людей працюють за столом$c$, $c$Office: two people working at a table$c$),
    ('642be1d623a10c000dc96067.jpg', $c$Склад: стелажі з товарами та навантажувач$c$, $c$Warehouse: shelves of goods and a forklift$c$),
    ('66a3a0de58916475e2cfd55f.jpg', $c$Ротор вертикального вітрогенератора в цеху UA GREEN$c$, $c$Vertical wind turbine rotor in the UA GREEN workshop$c$),
    ('66a31a9394e0ee54cbf9b482.jpg', $c$Людина тримає макет будинку$c$, $c$A person holding a model house$c$),
    ('66a31beb94e0ee54cbf9b5ce.jpg', $c$Зварювальник за роботою на виробництві$c$, $c$A welder at work on the shop floor$c$),
    ('66b34ae421d898ad1ab5cd17.png', '404', '404')
) AS t(file, uk, en)
LOOP
    UPDATE content SET body_html = replace(body_html, '<img src="/media/' || v.file || '">',
        '<img src="/media/' || v.file || '" alt="' || CASE WHEN lang = 'uk' THEN v.uk ELSE v.en END || '">')
    WHERE body_html LIKE '%<img src="/media/' || v.file || '">%';
END LOOP;
END
$do$;

-- ── Blog article, unpublished: answers "how much does a 5 kW wind turbine really give" ──────────────
INSERT INTO blog_posts (id, slug, title_uk, excerpt_uk, body_html_uk, published_at, seo_title_uk, seo_desc_uk, no_index, no_follow, published, updated_at)
SELECT gen_random_uuid(), 'skilky-realno-daye-vitrohenerator-5-kvt',
    $c$Скільки реально дає вітрогенератор 5 кВт: вітер, площа ротора, кВт·год на рік$c$,
    $c$Вітрогенератор 5 кВт видає номінал лише при вітрі 12 м/с. Рахуємо реальну генерацію К5: 1,3–2 кВт у середньому, 11–17 тис. кВт·год на рік.$c$,
    $c$<p><strong>Коротко.</strong> Вітрогенератор на 5 кВт не виробляє 5 кВт постійно. Номінальну потужність він видає при вітрі 12 м/с, а середньорічна потужність вертикального <a href="/shop/k5v1">К5</a> — 1,3–2 кВт. Це приблизно 11–17 тис. кВт·год на рік.</p><h2>Що означає «5 кВт» у назві</h2><p>5 кВт — номінальна потужність: стільки турбіна видає при номінальному вітрі. У К5 це 12 м/с, пік — 6,5 кВт. При слабшому вітрі потужність менша, тому чесна цифра для планування — середньорічна.</p><h2>Від чого залежить генерація</h2><ul><li><strong>Вітер на вашій ділянці.</strong> К5 рушає від 1,5 м/с і працює в діапазоні 2–25 м/с.</li><li><strong>Площа ротора.</strong> У К5 вона 22 м². Якщо у вітряка «5 кВт» ротор у кілька разів менший, номінал досяжний лише при дуже сильному вітрі — порівнюйте площу, а не цифру в назві.</li><li><strong>Висота щогли.</strong> Що вище, то рівніший і сильніший вітер; для К5 є щогли 12, 18 і 24 м.</li><li><strong>Сезон.</strong> Узимку генерація в середньому на 30 % вища, ніж улітку — навпаки до сонячних панелей.</li></ul><h2>Скільки це в кВт·год</h2><table><tr><th>Модель</th><th>Середня потужність</th><th>За рік</th></tr><tr><td><a href="/shop/k1v4">К1, 1 кВт</a></td><td>200–300 Вт</td><td>приблизно 1,7–2,6 тис. кВт·год</td></tr><tr><td><a href="/shop/k5v1">К5, 5 кВт</a></td><td>1,3–2 кВт</td><td>приблизно 11–17 тис. кВт·год</td></tr></table><h2>Напруга і комплект</h2><p>К5 працює на 48 В. У комплекті контролер заряду MPPT 5 кВт, баластне навантаження 5 кВт і 50 м кабелю. Акумулятори 48 В і гібридний інвертор підбираються під споживання; до того самого інвертора підключаються сонячні панелі.</p><h2>Шум</h2><p>Ротор К5 обертається зі швидкістю 125 об/хв, шум — 38 дБ.</p><h2>Коли окупиться</h2><p>Окупність залежить від тарифу на електроенергію: у середньому 1–2 роки для бізнесу і 5–6 років для домогосподарства. Актуальна ціна — в <a href="/shop/k5v1">картці К5</a>.</p><h2>Як дізнатися цифру для своєї ділянки</h2><p><a href="/audit">Аудит вітру</a>: фахівець за один день оцінює вітровий потенціал ділянки й радить точку монтажу та тип турбіни.</p>$c$,
    now(),
    $c$Скільки реально дає вітрогенератор 5 кВт: кВт·год на рік$c$,
    $c$Вітрогенератор 5 кВт видає номінал лише при вітрі 12 м/с. Рахуємо реальну генерацію К5: 1,3–2 кВт у середньому, 11–17 тис. кВт·год на рік.$c$,
    false, false, false, now()
WHERE NOT EXISTS (SELECT 1 FROM blog_posts WHERE slug = 'skilky-realno-daye-vitrohenerator-5-kvt');
"""""";
    }
}
