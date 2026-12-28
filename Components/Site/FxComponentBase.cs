using Microsoft.AspNetCore.Components;

namespace SeeCash.Components.Site;

/// <summary>
/// Base class of the public site's components. The current language is cascaded down from
/// MainLayout; because it is a plain string, every component re-renders when it changes.
/// </summary>
public abstract class FxComponentBase : ComponentBase
{
    [CascadingParameter(Name = "FxLang")]
    public string Lang { get; set; } = SiteLanguage.Arabic;

    protected bool Ar => Lang == SiteLanguage.Arabic;

    /// <summary>Picks the Arabic or English text for the active language.</summary>
    protected string T(string ar, string en) => Ar ? ar : en;

    /// <summary>A picture of the program in the page's language. <paramref name="name"/> is "desktop/cashier", the theme light or dark.</summary>
    protected string ScreenUrl(string name, string theme, int width)
    {
        var cut = name.IndexOf('/');
        return Assets[$"images/screens/{name[..cut]}/{Lang}/{theme}/{name[(cut + 1)..]}-{width}.avif"];
    }

    /// <summary>The light copies of a picture in wwwroot/images, for a srcset. tools/optimize-images.py makes them.</summary>
    protected string Srcset(string picture, params int[] widths) =>
        string.Join(", ", widths.Distinct().Select(width => $"{Assets[$"images/{picture}-{width}.avif"]} {width}w"));
}
