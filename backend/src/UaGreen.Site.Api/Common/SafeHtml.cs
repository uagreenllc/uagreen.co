using System.Diagnostics.CodeAnalysis;
using Ganss.Xss;

namespace UaGreen.Site.Api.Common;

/// Staff-written HTML (products, categories, blog, vacancies, content blocks) goes out to the
/// public site, which renders it with v-html. Script there is Admin-only (Сторонній код), so
/// Sales/Editor/Hr HTML is stripped of script, event handlers and javascript: links.
/// Done on read, so rows saved before this existed are covered too (responses are output-cached).
public static class SafeHtml
{
    private static readonly HtmlSanitizer Sanitizer = Create();

    private static HtmlSanitizer Create()
    {
        var s = new HtmlSanitizer(); // thread-safe once configured
        s.AllowedSchemes.Add("mailto");
        s.AllowedSchemes.Add("tel");
        s.AllowedAttributes.Add("class");
        s.AllowedAttributes.Add("target");
        s.AllowedAttributes.Add("rel");
        return s;
    }

    [return: NotNullIfNotNull(nameof(html))]
    public static string? Of(string? html) => string.IsNullOrEmpty(html) ? html : Sanitizer.Sanitize(html);
}
