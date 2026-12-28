using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace SeeCash.Services.Store;

/// <summary>
/// How much of the shops' websites one visitor may ask for. The server sees every visitor come from this site's address, so it
/// cannot tell them apart: without this, one of them could use up what all the shops have. Nothing else on the site is limited.
/// Several people behind one mobile network share an address, so the numbers are far above what a person does; they can be changed
/// under "RateLimiting" in the configuration.
/// </summary>
public static class StoreLimits
{
    public const string Pages = "store-pages", Pin = "store-pin", Panel = "store-panel", SignIn = "store-sign-in", Order = "store-order";

    public static void AddStoreLimits(this IServiceCollection services, IConfiguration configuration) => services.AddRateLimiter(options =>
    {
        void Add(string policy, string key, int fallback)
        {
            int permits = Math.Max(1, configuration.GetValue($"RateLimiting:{key}", fallback));
            options.AddPolicy(policy, http => RateLimitPartition.GetFixedWindowLimiter(http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = permits, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
        }

        Add(Pages, "StorePagesPerMinute", 300);
        Add(Pin, "StorePinPerMinute", 20);
        Add(Panel, "StorePanelPerMinute", 300);
        Add(SignIn, "StoreSignInPerMinute", 20);
        Add(Order, "StoreOrderPerMinute", 12);

        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        options.OnRejected = async (context, ct) =>
        {
            var response = context.HttpContext.Response;
            var wait = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var left) ? left : TimeSpan.FromMinutes(1);
            response.Headers.RetryAfter = Math.Max(1, (int)Math.Ceiling(wait.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
            response.Headers.CacheControl = "no-store";
            response.ContentType = "text/plain; charset=utf-8";
            await response.WriteAsync("طلبات كتير في وقت قصير. جرّب تاني بعد دقيقة.\nToo many requests. Try again in a minute.", ct);
        };
    });
}
