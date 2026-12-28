namespace SeeCash.Components.Site;

/// <summary>Contact details and helpers shared by the public site's components.</summary>
public static class SiteInfo
{
    public const string BaseUrl = "https://see-cash.com";

    /// <summary>The pages search engines may list; the same ones are in wwwroot/sitemap.xml.</summary>
    public static readonly string[] PublicPages = ["/", "/screens", "/privacy"];

    /// <summary>The one address of a page in a language: Arabic is the plain address, English carries ?lang=en.</summary>
    public static string PageUrl(string path, string lang)
        => BaseUrl + path + (lang == SiteLanguage.English ? "?lang=en" : "");

    public const string WhatsAppNumber = "201080197811";
    public const string WhatsAppDisplay = "+20 108 019 7811";

    // By the channel's id, not its @handle: the link keeps working when the handle is renamed.
    public const string YouTubeUrl = "https://www.youtube.com/channel/UCRvO1mikgB-cdwnqAtbb6Gw";
    public const string FacebookUrl = "https://www.facebook.com/profile.php?id=61591933348971";
    public const string TikTokUrl = "https://www.tiktok.com/@seecasheg";

    /// <summary>The APK in wwwroot, served at <see cref="ApkUrl"/>.</summary>
    public const string ApkPath = "downloads/SeeCash.apk";
    public const string ApkUrl = "/" + ApkPath;

    /// <summary>The app's link before the new brand: it is in old messages, so it leads to <see cref="ApkUrl"/>.</summary>
    public const string OldApkUrl = "/downloads/FatoraMobile.apk";

    // By the app's number only: the store's own link carries the app's name, this one keeps working when it is renamed.
    public const string AppStoreUrl = "https://apps.apple.com/app/id6850359418";

    public static string WhatsApp(string message)
        => $"https://wa.me/{WhatsAppNumber}?text={Uri.EscapeDataString(message)}";
}

/// <summary>
/// Language handling for the public site. The choice lives in a cookie so the very first
/// (server-rendered) HTML already has the right language and direction - no flash on load.
/// </summary>
public static class SiteLanguage
{
    public const string CookieName = "fx-lang";
    public const string Arabic = "ar";
    public const string English = "en";

    public static string Normalize(string? value)
        => string.Equals(value, English, StringComparison.OrdinalIgnoreCase) ? English : Arabic;

    public static string FromRequest(HttpContext? context)
    {
        // ?lang=en|ar wins over the cookie, so a link can open a page in a given language (the stores' privacy policy link).
        var asked = context?.Request.Query["lang"].ToString();
        return Normalize(string.IsNullOrEmpty(asked) ? context?.Request.Cookies[CookieName] : asked);
    }

    public static string DirectionOf(string lang) => lang == English ? "ltr" : "rtl";
}
