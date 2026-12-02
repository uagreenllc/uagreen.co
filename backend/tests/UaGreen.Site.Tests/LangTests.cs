using UaGreen.Site.Api.Features;

namespace UaGreen.Site.Tests;

public class LangTests
{
    [Fact]
    public void Czech_falls_back_to_english_then_ukrainian()
    {
        Assert.Equal("cs", Lang.Norm("CS"));
        Assert.Equal("uk", Lang.Norm("de"));
        Assert.Equal("uk", Lang.Norm(null));
        Assert.Equal(["cs", "en", "uk"], Lang.Chain("cs"));
        Assert.Equal("EN", Lang.Pick("UK", "EN", "cs"));
        Assert.Equal("UK", Lang.Pick("UK", " ", "cs"));
        Assert.Equal("UK", Lang.Pick("UK", "EN", "uk"));
        Assert.Equal("CS", Lang.Pick("UK", "EN", "cs", "CS"));
        Assert.Equal("EN", Lang.Pick("UK", "EN", "cs", " "));
        Assert.Equal("EN", Lang.Pick("UK", "EN", "en", "CS"));
    }

    [Fact]
    public void Locales_lists_only_languages_with_their_own_text()
    {
        Assert.Equal(["uk"], Lang.Locales(("Назва", null, null)));
        Assert.Equal(["uk", "en"], Lang.Locales(("Назва", "Name", " "), ("Опис", "Description", null)));
        Assert.Equal(["uk"], Lang.Locales(("Назва", "Name", "Název"), ("Опис", null, null)));   // name translated, body not
        Assert.Equal(["uk", "en", "cs"], Lang.Locales(("Назва", "Name", "Název"), (null, null, null))); // empty UK field needs no translation
    }
}
