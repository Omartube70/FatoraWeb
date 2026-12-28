using System.IO.Compression;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using SeeCash.Components;
using SeeCash.Components.Site;
using SeeCash.Services.Api;
using SeeCash.Services.Auth;
using SeeCash.Services.Formatting;
using SeeCash.Services.Downloads;
using SeeCash.Services.Store;
using SeeCash.Services.Styles;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.ResponseCompression;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add MudBlazor services
builder.Services.AddMudServices();

// ============================================================
// Admin authentication (cookie-based - the JWT from the SeeCash
// API is stored server-side inside the encrypted auth cookie,
// never in browser storage).
// ============================================================
builder.Services.AddCascadingAuthenticationState();
builder.Services
    .AddAuthentication(AdminAuthConstants.CookieScheme)
    .AddCookie(AdminAuthConstants.CookieScheme, options =>
    {
        options.Cookie.Name = "SeeCash.Admin.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.LoginPath = AdminAuthConstants.LoginPath;
        options.AccessDeniedPath = AdminAuthConstants.AccessDeniedPath;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    })
    // The shop owners' sign-in to the panel of their own website (/my-store): a cookie of its own that opens nothing in /admin.
    .AddCookie(StoreEndpoints.Scheme, options =>
    {
        options.Cookie.Name = "SeeCash.Store.Auth";
        options.Cookie.Path = StoreEndpoints.PanelPath;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = false;
    });
builder.Services.AddAuthorization();
builder.Services.AddAntiforgery();

// How long a browser remembers to come here over HTTPS only. A year is what browsers ask for (the default is 30 days).
// Not for subdomains and not for the preload list: the domain above this one belongs to the host.
builder.Services.AddHsts(options => options.MaxAge = TimeSpan.FromDays(365));

// ============================================================
// SeeCash API client (typed HttpClients backed by IHttpClientFactory)
// ============================================================
var apiBaseUrl = builder.Configuration["Api:BaseUrl"]
    ?? throw new InvalidOperationException("Api:BaseUrl is not configured.");

builder.Services.AddHttpClient<AuthService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

builder.Services.AddHttpClient<ClientsService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

builder.Services.AddHttpClient<SupportService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

builder.Services.AddHttpClient<ChangeRequestsService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});
builder.Services.AddScoped<ChangeRequestsBadge>();

builder.Services.AddHttpClient<StoresService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

builder.Services.AddHttpClient<ClientOtpsService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

builder.Services.AddHttpClient<PlansService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

builder.Services.AddHttpClient<LicensesService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

builder.Services.AddHttpClient<ActivationsService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

builder.Services.AddHttpClient<EmailService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

builder.Services.AddHttpClient<AuditLogsService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

builder.Services.AddHttpClient<InsightsService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

builder.Services.AddHttpClient<SyncAdminService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

// The shops' websites (/{address} and /my-store)
builder.Services.AddStoreLimits(builder.Configuration);
builder.Services.AddHttpClient(nameof(StoreSiteService), client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(60);   // the first import of a big shop takes a while
})
.RemoveAllLoggers();   // they write every address that is asked for, and a wholesale link is a secret (StoreSiteService logs what went wrong)
builder.Services.AddSingleton<StoreSiteService>();

// GitHub releases (the public site's desktop download links follow the newest release)
builder.Services.AddHttpClient(nameof(DesktopReleaseService), client =>
{
    client.BaseAddress = new Uri("https://api.github.com/");
    client.Timeout = TimeSpan.FromSeconds(10);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("SeeCash-Web");
    client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
});
builder.Services.AddSingleton<DesktopReleaseService>();

// ============================================================
// Size of the public pages
// ============================================================
builder.Services.AddSingleton<SiteStyles>();

// Arabic goes out as it is written, not as &#x...; codes (8 bytes a letter instead of 2). < > & " ' are still encoded.
builder.Services.AddSingleton(HtmlEncoder.Create(UnicodeRanges.All));

builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.MimeTypes = ["text/html"];
});
builder.Services.Configure<BrotliCompressionProviderOptions>(options => options.Level = CompressionLevel.Optimal);
builder.Services.Configure<GzipCompressionProviderOptions>(options => options.Level = CompressionLevel.Optimal);

builder.Services.AddScoped<CurrentAdminService>();
builder.Services.AddScoped<ShopDirectory>();
builder.Services.AddSingleton<CurrencyService>();
builder.Services.AddScoped<DateService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// Every answer: the browser takes a file for what we say it is, and a page of another site that opened ours has no hold on
// its window. "allow-popups" is for the YouTube player, whose links open windows of their own.
app.Use((context, next) =>
{
    context.Response.Headers.XContentTypeOptions = "nosniff";
    context.Response.Headers["Cross-Origin-Opener-Policy"] = "same-origin-allow-popups";
    return next(context);
});

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

// The host compresses each 4 KB of a page on its own, which sends twice the size. The public pages are compressed here
// instead, as one piece; the admin panel is left to the host.
app.UseWhen(context => !context.Request.Path.StartsWithSegments("/admin", StringComparison.OrdinalIgnoreCase), site => site.UseResponseCompression());

app.UseRateLimiter();   // (the shops' websites only: StoreLimits)
app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();

// The Android app's link from before the new brand still works.
app.MapMethods(SiteInfo.OldApkUrl, ["GET", "HEAD"], () => Results.Redirect(SiteInfo.ApkUrl));

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapAdminAuthEndpoints();

app.MapStoreEndpoints();

app.Run();
