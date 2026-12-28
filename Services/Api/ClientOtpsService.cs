using SeeCash.Models.Api;
using Microsoft.AspNetCore.Components.Authorization;

namespace SeeCash.Services.Api;

/// <summary>The e-mail codes that work right now (api/admin/client-otps), for a client whose e-mail does not arrive.</summary>
public class ClientOtpsService : ApiServiceBase
{
    public ClientOtpsService(HttpClient http, AuthenticationStateProvider authStateProvider) : base(http, authStateProvider) { }

    public Task<List<ActiveClientOtpDto>> GetActiveAsync(CancellationToken ct = default)
        => GetAsync<List<ActiveClientOtpDto>>("api/admin/client-otps", ct);

    /// <summary>The code. The server writes in the audit log who looked at it.</summary>
    public async Task<string> ShowAsync(long otpId, CancellationToken ct = default)
    {
        try { return await PostAsync<string>($"api/admin/client-otps/{otpId}/show", ct: ct); }
        catch (ApiException ex) when (ex.StatusCode == 404) { throw new ApiException("الكود ده اتستخدم أو انتهى.", 404); }
        catch (ApiException ex) when (ex.StatusCode == 410) { throw new ApiException("السيرفر اتعمله Restart بعد ما الكود اتبعت، فمش ممكن يتعرض. خلي العميل يطلب كود جديد.", 410); }
    }
}
