using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using UaGreen.Site.Api.Common;
using UaGreen.Site.Api.Features.Orders;
using UaGreen.Site.Api.Infrastructure.Payments;
using UaGreen.Site.Api.Infrastructure.Persistence;
using UaGreen.Site.Api.Infrastructure.Storage;

namespace UaGreen.Site.Api.Features.Content;

/// Locales: langs this key has its own row in (public endpoints only).
public sealed record ContentDto(string Key, string Lang, string? Title, string BodyHtml, string[]? Locales = null);
public sealed record ReviewDto(string? Photo, string Text, string Author);
public sealed record RedirectDto(string From, string To);

/// Editable text blocks, public settings and the old-URL redirect table.
public static class ContentEndpoints
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api").AllowAnonymous().CacheOutput("public");

        // ?keys=home.hero,home.services — one call for a whole page.
        g.MapGet("/content", async (string? keys, string? lang, AppDbContext db, CancellationToken ct) =>
        {
            var chain = Lang.Chain(Lang.Norm(lang));
            var wanted = (keys ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var q = db.Content.AsNoTracking();
            if (wanted.Length > 0) q = q.Where(c => wanted.Contains(c.Key));
            var rows = await q.ToListAsync(ct);
            // Per key, the best lang in the chain (CS → EN → UK).
            return rows.GroupBy(c => c.Key)
                .Select(grp => (All: grp, Best: grp.Where(c => chain.Contains(c.Lang)).MinBy(c => Array.IndexOf(chain, c.Lang))))
                .Where(x => x.Best is not null)
                .Select(x => new ContentDto(x.Best!.Key, x.Best.Lang, x.Best.Title, SafeHtml.Of(x.Best.BodyHtml), [.. x.All.Select(c => c.Lang)]));
        });

        g.MapGet("/content/{key}", async (string key, string? lang, AppDbContext db, CancellationToken ct) =>
        {
            var chain = Lang.Chain(Lang.Norm(lang));
            var rows = await db.Content.AsNoTracking().Where(x => x.Key == key).ToListAsync(ct);
            var c = rows.Where(x => chain.Contains(x.Lang)).MinBy(x => Array.IndexOf(chain, x.Lang)) ?? throw ProblemException.NotFound("Content not found");
            return new ContentDto(c.Key, c.Lang, c.Title, SafeHtml.Of(c.BodyHtml), [.. rows.Select(x => x.Lang)]);
        });

        g.MapGet("/reviews", async (string? lang, AppDbContext db, CancellationToken ct) =>
        {
            var l = Lang.Norm(lang);
            var rows = await db.Reviews.AsNoTracking().Where(r => r.Published).OrderBy(r => r.Sort).ToListAsync(ct);
            return rows.Select(r => new ReviewDto(r.PhotoKey is null ? null : FileStorage.Url(r.PhotoKey),
                Lang.PickReq(r.TextUk, r.TextEn, l, r.TextCs), Lang.PickReq(r.AuthorUk, r.AuthorEn, l, r.AuthorCs)));
        });

        // `admin.*` keys are back-office switches (CRM feeds) — not for the public site.
        // A payment method without its bank keys on the server reads as switched off.
        g.MapGet("/settings/public", async (AppDbContext db, IOptions<MonobankOptions> card, IOptions<MonoPartsOptions> parts, CancellationToken ct) =>
        {
            var s = await db.Settings.AsNoTracking().Where(s => !s.Key.StartsWith("admin.")).ToDictionaryAsync(s => s.Key, s => s.Value, ct);
            foreach (var m in PaymentSettings.Unconfigured(card.Value, parts.Value)) s[PaymentSettings.OffKey(m)] = PaymentSettings.Off;
            return s;
        });

        g.MapGet("/redirects", async (AppDbContext db, CancellationToken ct) =>
            await db.Redirects.AsNoTracking().Select(r => new RedirectDto(r.FromPath, r.ToPath)).ToListAsync(ct));
    }
}
