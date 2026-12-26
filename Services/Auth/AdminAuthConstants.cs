namespace SeeCash.Services.Auth;

public static class AdminAuthConstants
{
    public const string CookieScheme = "SeeCashAdminCookie";
    public const string LoginPath = "/admin/login";
    public const string AccessDeniedPath = "/admin/access-denied";
    public const string ApiTokenClaimType = "seecash_api_token";
}
