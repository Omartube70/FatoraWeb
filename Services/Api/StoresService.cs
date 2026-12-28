using SeeCash.Models.Api;
using Microsoft.AspNetCore.Components.Authorization;

namespace SeeCash.Services.Api;

/// <summary>The shops' websites (api/admin/stores): who asked for one, and the admin's word on it.</summary>
public class StoresService : ApiServiceBase
{
    public StoresService(HttpClient http, AuthenticationStateProvider authStateProvider) : base(http, authStateProvider) { }

    public Task<List<StoreSummaryDto>> GetAllAsync(CancellationToken ct = default)
        => GetAsync<List<StoreSummaryDto>>("api/admin/stores", ct);

    public Task<int> GetNewCountAsync(CancellationToken ct = default)
        => GetAsync<int>("api/admin/stores/new-count", ct);

    /// <returns>False = done, but the e-mail that tells the shop was not sent.</returns>
    public Task<bool> CreateAsync(int clientId, CancellationToken ct = default) => SendAsync(clientId.ToString(), ct);

    /// <inheritdoc cref="CreateAsync"/>
    public Task<bool> AcceptAsync(int shopId, CancellationToken ct = default) => SendAsync($"{shopId}/accept", ct);
    public Task RefuseAsync(int shopId, CancellationToken ct = default) => SendAsync($"{shopId}/refuse", ct);
    public Task StopAsync(int shopId, CancellationToken ct = default) => SendAsync($"{shopId}/stop", ct);

    private async Task<bool> SendAsync(string path, CancellationToken ct)
    {
        try { return await PostAsync<bool>($"api/admin/stores/{path}", ct: ct); }
        catch (ApiException ex) when (ex.StatusCode == 409) { throw new ApiException("حالة الموقع اتغيّرت. حدّث الصفحة وجرّب تاني.", 409); }
    }
}
