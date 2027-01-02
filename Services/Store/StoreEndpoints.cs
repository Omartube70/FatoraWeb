using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using SeeCash.Components.Site;
using SeeCash.Components.Store;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace SeeCash.Services.Store;

/// <summary>
/// The shops' websites: /{address} (retail), /{address}/w/{key} (wholesale) and /my-store, the owner's control panel. They are pages of
/// their own (Components/Store), not of SeeCash's site: a visitor sees the shop's name and talks to the shop.
/// </summary>
public static partial class StoreEndpoints
{
    /// <summary>The owner's sign-in. Not the admin's cookie, which would open the admin pages.</summary>
    public const string Scheme = "SeeCashStoreCookie";
    public const string PanelPath = "/my-store", LoginPath = "/my-store/login";
    private const string TokenClaim = "seecash_store_token", ScriptHeader = "X-My-Store";

    // the site's own pages win over this one: they are written out, this is a pattern
    private const string Slug = "{slug:regex(^[A-Za-z0-9-]{{3,40}}$)}", Key = "{key:regex(^[a-f0-9]{{20}}$)}";

    public static void MapStoreEndpoints(this WebApplication app)
    {
        var pages = app.MapGroup("").AddEndpointFilter(async (context, next) =>
        {
            // the pages' files by their fingerprinted names, as in the rest of the site
            WithAssets(context.HttpContext);
            return await next(context);
        }).RequireRateLimiting(StoreLimits.Pages);
        pages.MapGet("/" + Slug, RetailAsync);
        pages.MapGet("/" + Slug + "/w/" + Key, WholesaleAsync);
        pages.MapPost("/" + Slug + "/w/" + Key, UnlockAsync).DisableAntiforgery()   // a PIN form without a session: nothing to forge
            .RequireRateLimiting(StoreLimits.Pin).WithMetadata(new RequestSizeLimitAttribute(16 * 1024));
        // (the prices are the server's and there is no session to use: nothing to forge. Not part of the pages: they have a limit of their own)
        foreach (var address in new[] { "/" + Slug + "/order", "/" + Slug + "/w/" + Key + "/order" })
            app.MapPost(address, OrderAsync).DisableAntiforgery().RequireRateLimiting(StoreLimits.Order)
                .WithMetadata(new SkipStatusCodePagesAttribute(), new RequestSizeLimitAttribute(48 * 1024));
        pages.MapGet(PanelPath, (Delegate)PanelAsync);
        pages.MapGet(LoginPath, (Delegate)LoginAsync);

        // for the script: a refusal is only its number, not the site's "not found" page
        // (1 MB: a picture of 700 KB in base64, the largest thing the server takes)
        var calls = app.MapGroup(PanelPath).WithMetadata(new SkipStatusCodePagesAttribute(), new RequestSizeLimitAttribute(1024 * 1024))
            .RequireRateLimiting(StoreLimits.Panel);
        calls.MapPost("/session", SignInAsync).RequireRateLimiting(StoreLimits.SignIn);
        calls.MapPost("/sign-out", (Delegate)SignOutAsync);
        calls.MapMethods("/api/{**path}", ["GET", "POST", "PUT"], ForwardAsync);
    }

    // ─── the shop's page ───────────────────────────────────────────────────

    private static async Task<IResult> RetailAsync(HttpContext http, string slug, StoreSiteService stores, CancellationToken ct) =>
        slug != slug.ToLowerInvariant()
            ? Results.Redirect("/" + slug.ToLowerInvariant() + http.Request.QueryString, permanent: true)
            : await ShopAsync(http, slug, null, null, stores, ct);

    private static Task<IResult> WholesaleAsync(HttpContext http, string slug, string key, StoreSiteService stores, CancellationToken ct) =>
        ShopAsync(http, slug.ToLowerInvariant(), key, http.Request.Cookies[PassCookie(key)], stores, ct);

    private static async Task<IResult> ShopAsync(HttpContext http, string slug, string? key, string? pass, StoreSiteService stores, CancellationToken ct)
    {
        if (key != null)
            Private(http);

        var query = StoreQuery.From(http.Request);
        var info = stores.GetInfoAsync(slug, key, pass, ct);
        var products = stores.GetProductsAsync(slug, key, pass, query, ct);
        await Task.WhenAll(info, products);

        var answer = info.Result.Answer != StoreAnswer.Found ? info.Result.Answer : products.Result.Answer;
        return answer switch
        {
            StoreAnswer.Found => Page<StorePage>(new { Lang = LangOf(http), Store = info.Result.Value, List = products.Result.Value, Query = query, Key = key }),
            StoreAnswer.PinRequired => Page<StorePin>(new { Lang = LangOf(http) }),
            StoreAnswer.NotFound => Results.NotFound(),
            StoreAnswer.Paused => Page<StoreMessage>(new { Lang = LangOf(http), Paused = true }, StatusCodes.Status503ServiceUnavailable),
            _ => Page<StoreMessage>(new { Lang = LangOf(http) }, StatusCodes.Status503ServiceUnavailable)
        };
    }

    private static async Task<IResult> UnlockAsync(HttpContext http, string slug, string key, StoreSiteService stores, CancellationToken ct)
    {
        Private(http);
        var pin = http.Request.HasFormContentType ? (await http.Request.ReadFormAsync(ct))["pin"].ToString() : "";
        var (answer, pass) = await stores.UnlockAsync(slug.ToLowerInvariant(), key, pin.Length > 20 ? "" : pin, ct);
        switch (answer)
        {
            case StoreAnswer.Found:
                // for this page only, and as long as the server keeps the pass (StoreService.PassDays)
                http.Response.Cookies.Append(PassCookie(key), pass!, new CookieOptions
                {
                    HttpOnly = true, Secure = true, SameSite = SameSiteMode.Lax, MaxAge = TimeSpan.FromDays(60), IsEssential = true, Path = http.Request.Path
                });
                return Results.Redirect(http.Request.Path);
            case StoreAnswer.NotFound:
                return Results.NotFound();
            case StoreAnswer.Paused:
                return Page<StoreMessage>(new { Lang = LangOf(http), Paused = true }, StatusCodes.Status503ServiceUnavailable);
            default:
                return Page<StorePin>(new { Lang = LangOf(http), Answer = answer });
        }
    }

    /// <summary>The page's basket, sent by its script at the moment WhatsApp opens.</summary>
    private static async Task<IResult> OrderAsync(HttpContext http, string slug, string? key, StoreSiteService stores, CancellationToken ct)
    {
        Private(http);
        if (!http.Request.HasJsonContentType())
            return Results.BadRequest();
        var (receipt, error) = await stores.SendOrderAsync(slug.ToLowerInvariant(), key, key == null ? null : http.Request.Cookies[PassCookie(key)], http.Request.Body, ct);
        return receipt != null ? Results.Json(receipt) : Results.Json(new { errorCode = error }, statusCode: StatusCodes.Status409Conflict);
    }

    // (named after the link's hash: a cookie's name is no place for half of a secret)
    private static string PassCookie(string key) => "SeeCash.Shop." + Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(key)))[..12];

    // ─── the control panel ─────────────────────────────────────────────────

    private static async Task<IResult> PanelAsync(HttpContext http)
    {
        Private(http);
        return await TokenAsync(http) == null ? Results.Redirect(LoginPath) : Page<StorePanelPage>(new { Lang = LangOf(http) });
    }

    private static async Task<IResult> LoginAsync(HttpContext http)
    {
        Private(http);
        return await TokenAsync(http) != null ? Results.Redirect(PanelPath) : Page<StoreLogin>(new { Lang = LangOf(http) });
    }

    private sealed record SignInRequest(string? Proof);

    /// <summary>The browser proves the e-mail to the server itself (its limits count each visitor) and brings the proof here.</summary>
    private static async Task<IResult> SignInAsync(HttpContext http, SignInRequest request, StoreSiteService stores, CancellationToken ct)
    {
        if (!FromOurScript(http) || string.IsNullOrEmpty(request.Proof))
            return Results.BadRequest();

        var (answer, session) = await stores.SignInAsync(request.Proof, ct);
        if (session == null)
            return Results.Json(new { errorCode = answer == StoreAnswer.NoAccount ? "no_account" : "failed" }, statusCode: StatusCodes.Status403Forbidden);

        await http.SignInAsync(Scheme, new ClaimsPrincipal(new ClaimsIdentity([new Claim(TokenClaim, session.Token)], Scheme)),
            new AuthenticationProperties { IsPersistent = true, ExpiresUtc = new DateTimeOffset(DateTime.SpecifyKind(session.ExpiresAt, DateTimeKind.Utc)) });
        return Results.NoContent();
    }

    private static async Task<IResult> SignOutAsync(HttpContext http)
    {
        if (!FromOurScript(http))
            return Results.BadRequest();
        await http.SignOutAsync(Scheme);
        return Results.NoContent();
    }

    /// <summary>Passes the panel's calls on with the owner's token, which never reaches the browser's scripts.</summary>
    private static async Task ForwardAsync(HttpContext http, string? path, IHttpClientFactory clients)
    {
        Private(http);
        if (!FromOurScript(http) || !PanelCall().IsMatch(path ?? ""))
        {
            http.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }
        if (await TokenAsync(http) is not { } token)
        {
            await http.SignOutAsync(Scheme);
            http.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        using var request = new HttpRequestMessage(new HttpMethod(http.Request.Method), "api/store/panel" + (string.IsNullOrEmpty(path) ? "" : "/" + path) + http.Request.QueryString);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (!HttpMethods.IsGet(http.Request.Method))
        {
            request.Content = new StreamContent(http.Request.Body);
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        }

        HttpResponseMessage response;
        try { response = await clients.CreateClient(nameof(StoreSiteService)).SendAsync(request, HttpCompletionOption.ResponseHeadersRead, http.RequestAborted); }
        catch (Exception ex) when (ex is HttpRequestException || (ex is TaskCanceledException && !http.RequestAborted.IsCancellationRequested))
        {
            http.Response.StatusCode = StatusCodes.Status502BadGateway;
            return;
        }

        using (response)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                await http.SignOutAsync(Scheme);
            http.Response.StatusCode = (int)response.StatusCode;
            http.Response.ContentType = "application/json; charset=utf-8";
            await response.Content.CopyToAsync(http.Response.Body, http.RequestAborted);
        }
    }

    [GeneratedRegex("^[a-z0-9/-]{0,120}$")]
    private static partial Regex PanelCall();

    /// <summary>A page of another site cannot send this header with the owner's cookie.</summary>
    private static bool FromOurScript(HttpContext http) => http.Request.Headers.ContainsKey(ScriptHeader);

    private static async Task<string?> TokenAsync(HttpContext http) =>
        (await http.AuthenticateAsync(Scheme)).Principal?.FindFirst(TokenClaim)?.Value;

    // ─── plumbing ──────────────────────────────────────────────────────────

    private static string LangOf(HttpContext http) => SiteLanguage.FromRequest(http);

    private static RazorComponentResult Page<T>(object parameters, int status = StatusCodes.Status200OK) where T : IComponent =>
        new(typeof(T), parameters) { StatusCode = status };

    private static void Private(HttpContext http)
    {
        http.Response.Headers.CacheControl = "no-store";
        http.Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
        http.Response.Headers.XFrameOptions = "DENY";               // no other site shows the panel, or the PIN's page, inside its own
        http.Response.Headers["Referrer-Policy"] = "no-referrer";   // the secret link is told to nobody, not even to our own server's log
    }

    private static ResourceAssetCollection? _assets;

    // @Assets reads the list off the page's endpoint; only the Blazor pages' endpoints carry it
    private static void WithAssets(HttpContext http)
    {
        _assets ??= http.RequestServices.GetRequiredService<EndpointDataSource>().Endpoints
            .Select(e => e.Metadata.GetMetadata<ResourceAssetCollection>()).FirstOrDefault(a => a != null);
        if (_assets != null && http.GetEndpoint() is { } endpoint)
            http.SetEndpoint(new Endpoint(endpoint.RequestDelegate, new EndpointMetadataCollection([.. endpoint.Metadata, _assets]), endpoint.DisplayName));
    }
}
