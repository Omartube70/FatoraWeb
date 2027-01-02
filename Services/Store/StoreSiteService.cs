using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using SeeCash.Models.Api;
using Microsoft.Extensions.Caching.Memory;

namespace SeeCash.Services.Store;

public enum StoreAnswer { Found, NotFound, Paused, PinRequired, WrongPin, TooManyAttempts, NoAccount, Failed }

/// <summary>
/// Asks the server for what the shops' pages show. A retail answer is kept for some seconds, so a busy page asks once for all of its
/// visitors, and the last good one is shown for some minutes when the server does not answer. Wholesale answers are never kept: every
/// one is asked for with the visitor's own pass, so a new PIN or a new link closes the page at once.
/// </summary>
public sealed class StoreSiteService(IHttpClientFactory clients, IConfiguration configuration, ILogger<StoreSiteService> logger) : IDisposable
{
    // of its own and with an end: an address, a category or a page number that somebody makes up is an answer to keep as well
    private readonly MemoryCache _cache = new(new MemoryCacheOptions { SizeLimit = 1000 });

    public const string PassHeader = "X-Store-Pass";
    private static readonly TimeSpan Fresh = TimeSpan.FromSeconds(15), Kept = TimeSpan.FromMinutes(10);
    private static readonly JsonSerializerOptions Json = JsonSerializerOptions.Web;

    /// <summary>The server's address, for what the browser asks it directly: the pictures and the e-mail codes.</summary>
    public string ApiUrl { get; } = (configuration["Api:BaseUrl"] ?? string.Empty).TrimEnd('/');

    public string? PictureUrl(int shopId, string? name) => name == null ? null : $"{ApiUrl}/api/store/image/{shopId}/{name}";

    /// <param name="key">The secret part of the wholesale link; null = the retail page.</param>
    public Task<(StoreAnswer Answer, StoreInfo? Value)> GetInfoAsync(string slug, string? key, string? pass, CancellationToken ct) =>
        GetAsync<StoreInfo>(Path(slug, key), pass, keep: key == null, ct);

    public Task<(StoreAnswer Answer, StoreProductList? Value)> GetProductsAsync(string slug, string? key, string? pass, StoreQuery q, CancellationToken ct)
    {
        var url = $"{Path(slug, key)}/products?page={q.Page}";
        if (q.Search != null) url += "&q=" + Uri.EscapeDataString(q.Search);
        if (q.Category != null) url += "&category=" + q.Category;
        if (q.Sort != null) url += "&sort=" + q.Sort;
        // (what is typed in the search box is endless: not kept)
        return GetAsync<StoreProductList>(url, pass, keep: key == null && q.Search == null, ct);
    }

    public async Task<(StoreAnswer Answer, string? Pass)> UnlockAsync(string slug, string key, string pin, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, Path(slug, key) + "/unlock") { Content = JsonContent.Create(new { pin }) };
        return await SendAsync<string>(request, ct);
    }

    public async Task<(StoreAnswer Answer, StoreSessionInfo? Session)> SignInAsync(string proof, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "api/store/session") { Content = JsonContent.Create(new { otpProof = proof }) };
        return await SendAsync<StoreSessionInfo>(request, ct);
    }

    /// <summary>Hands a visitor's order to the shop. Without a receipt, <c>Error</c> is the server's reason; "failed" when it did not answer.</summary>
    /// <param name="order">As the page wrote it: the server reads it, and the prices are its own.</param>
    public async Task<(StoreOrderReceipt? Receipt, string? Error)> SendOrderAsync(string slug, string? key, string? pass, Stream order, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, Path(slug, key) + "/orders") { Content = new StreamContent(order) };
        request.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
        if (pass != null)
            request.Headers.TryAddWithoutValidation(PassHeader, pass);
        try
        {
            using var response = await clients.CreateClient(nameof(StoreSiteService)).SendAsync(request, ct);
            if (response.IsSuccessStatusCode)
                return ((await response.Content.ReadFromJsonAsync<ApiResult<StoreOrderReceipt>>(Json, ct))?.Data, "failed");
            if (response.StatusCode == HttpStatusCode.TooManyRequests)
                return (null, "too_many_orders");
            using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            return (null, body.RootElement.TryGetProperty("errorCode", out var code) ? code.GetString() ?? "failed" : "failed");
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            logger.LogWarning(ex, "The server did not take a shop website's order");
            return (null, "failed");
        }
    }

    private static string Path(string slug, string? key) =>
        $"api/store/site/{Uri.EscapeDataString(slug)}" + (key == null ? "" : $"/wholesale/{Uri.EscapeDataString(key)}");

    private sealed record Copy(object Value, DateTime At);

    private async Task<(StoreAnswer, T?)> GetAsync<T>(string url, string? pass, bool keep, CancellationToken ct) where T : class
    {
        var copy = keep ? _cache.Get<Copy>(url) : null;
        if (copy != null && DateTime.UtcNow - copy.At < Fresh)
            return (StoreAnswer.Found, (T)copy.Value);

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        if (pass != null)
            request.Headers.TryAddWithoutValidation(PassHeader, pass);
        var (answer, value) = await SendAsync<T>(request, ct);

        if (answer == StoreAnswer.Found && keep)
            _cache.Set(url, new Copy(value!, DateTime.UtcNow), new MemoryCacheEntryOptions { Size = 1, AbsoluteExpirationRelativeToNow = Kept });
        else if (answer is StoreAnswer.NotFound or StoreAnswer.Paused && copy != null)
            _cache.Remove(url);   // closed, or at another address now
        else if (answer == StoreAnswer.Failed && copy != null)
            return (StoreAnswer.Found, (T)copy.Value);
        return (answer, value);
    }

    private async Task<(StoreAnswer, T?)> SendAsync<T>(HttpRequestMessage request, CancellationToken ct) where T : class
    {
        try
        {
            using var response = await clients.CreateClient(nameof(StoreSiteService)).SendAsync(request, ct);
            if (response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadFromJsonAsync<ApiResult<T>>(Json, ct);
                return body?.Data == null ? (StoreAnswer.Failed, null) : (StoreAnswer.Found, body.Data);
            }
            // also what a server without the shop websites answers
            if (response.StatusCode == HttpStatusCode.NotFound)
                return ((await response.Content.ReadAsStringAsync(ct)).Contains("\"store_paused\"") ? StoreAnswer.Paused : StoreAnswer.NotFound, null);
            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
                return (body.RootElement.TryGetProperty("errorCode", out var code) ? code.GetString() : null) switch
                {
                    "pin_required" => (StoreAnswer.PinRequired, null),
                    "wrong_pin" => (StoreAnswer.WrongPin, null),
                    "too_many_attempts" => (StoreAnswer.TooManyAttempts, null),
                    "no_account" => (StoreAnswer.NoAccount, null),
                    _ => (StoreAnswer.Failed, null)
                };
            }
            if (response.StatusCode == HttpStatusCode.TooManyRequests && request.Method == HttpMethod.Post)
                return (StoreAnswer.TooManyAttempts, null);
            logger.LogWarning("The server answered {Status} to a shop website's request", (int)response.StatusCode);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            logger.LogWarning(ex, "The server did not answer a shop website's request");
        }
        return (StoreAnswer.Failed, null);
    }

    public void Dispose() => _cache.Dispose();
}
