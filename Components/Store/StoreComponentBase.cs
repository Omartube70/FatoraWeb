using System.Globalization;
using Microsoft.AspNetCore.Components;
using SeeCash.Components.Site;

namespace SeeCash.Components.Store;

/// <summary>Base of the shops' pages: the language and the way a price is written.</summary>
public abstract class StoreComponentBase : ComponentBase
{
    [Parameter, EditorRequired] public string Lang { get; set; } = SiteLanguage.Arabic;

    protected bool Ar => Lang == SiteLanguage.Arabic;

    protected string T(string ar, string en) => Ar ? ar : en;

    protected static string Money(decimal value) => value.ToString("#,0.##", CultureInfo.InvariantCulture);

    /// <summary>A number for the page's script.</summary>
    protected static string Raw(decimal value) => value.ToString("0.##", CultureInfo.InvariantCulture);
}
