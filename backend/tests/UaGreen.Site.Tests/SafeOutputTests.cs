using UaGreen.Site.Api.Common;
using UaGreen.Site.Api.Features.Admin;

namespace UaGreen.Site.Tests;

/// Staff input that reaches the public site: HTML (v-html) and the redirect table (301).
public class SafeOutputTests
{
    [Theory]
    [InlineData("<p>ok</p><script>alert(1)</script>", "<script")]
    [InlineData("<img src=\"/media/a.jpg\" onerror=\"alert(1)\">", "onerror")]
    [InlineData("<a href=\"javascript:alert(1)\">x</a>", "javascript:")]
    [InlineData("<iframe src=\"https://evil.example\"></iframe>", "<iframe")]
    [InlineData("<svg><script>alert(1)</script></svg>", "<script")]
    public void Html_loses_script(string html, string gone) =>
        Assert.DoesNotContain(gone, SafeHtml.Of(html), StringComparison.OrdinalIgnoreCase);

    /// What the migrated content and the admin editor actually produce must survive as is.
    [Fact]
    public void Html_keeps_editor_markup()
    {
        const string html = "<h2>Т</h2><p><strong>a</strong> <em>b</em><br></p><ul><li>c</li></ul>"
            + "<p><a href=\"/shop\">d</a> <a href=\"https://x.example/\" target=\"_blank\" rel=\"noopener\">e</a>"
            + " <a href=\"tel:+380501112233\">f</a> <a href=\"mailto:a@b.c\">g</a></p>"
            + "<img src=\"/media/blog/x.jpg\" alt=\"\"><table><tbody><tr><th>h</th><td>i</td></tr></tbody></table>";
        Assert.Equal(html, SafeHtml.Of(html));
    }

    [Fact]
    public void Html_null_and_empty_pass_through()
    {
        Assert.Null(SafeHtml.Of(null));
        Assert.Equal("", SafeHtml.Of(""));
    }

    [Theory]
    [InlineData("/shop", true)]
    [InlineData("/en/blog/post-1", true)]
    [InlineData("//evil.com", false)]
    [InlineData("/\\evil.com", false)]
    [InlineData("/\t/evil.com", false)]
    [InlineData("https://evil.com", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Redirects_stay_on_site(string? path, bool ok) =>
        Assert.Equal(ok, AdminContentEndpoints.IsLocalPath(path));
}
