using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;

namespace SeeCash.Services.Styles;

/// <summary>
/// The public pages' styles (base.css + site.css) as one minified block, which App.razor puts in the page itself.
/// As two linked files they held back the first paint until both had arrived.
/// </summary>
public sealed partial class SiteStyles(IWebHostEnvironment environment)
{
    private readonly Lazy<MarkupString> _css = new(() => Read(environment));

    // Read again on every request while developing, so that an edited rule shows after a refresh.
    public MarkupString Css => environment.IsDevelopment() ? Read(environment) : _css.Value;

    private static MarkupString Read(IWebHostEnvironment environment) =>
        new(Minify(ReadFile(environment, "base.css") + ReadFile(environment, "site.css")));

    private static string ReadFile(IWebHostEnvironment environment, string name)
    {
        using var reader = new StreamReader(environment.WebRootFileProvider.GetFileInfo(name).CreateReadStream());
        return reader.ReadToEnd();
    }

    // Takes out comments and spare white space, nothing else: the rules stay the ones in the files. Quoted text is left alone.
    private static string Minify(string css) =>
        AroundPunctuation().Replace(CommentsAndSpaces().Replace(css, m => m.Groups["text"].Success ? m.Value : " "), "${text}${end}${mark}${colon}").Trim();

    [GeneratedRegex("""(?<text>"[^"]*"|'[^']*')|(?:\s|/\*[\s\S]*?\*/)+""")]
    private static partial Regex CommentsAndSpaces();

    [GeneratedRegex("""(?<text>"[^"]*"|'[^']*')|[ ;]*(?<end>\}) ?| ?(?<mark>[{;,]) ?|(?<colon>:) """)]
    private static partial Regex AroundPunctuation();
}
