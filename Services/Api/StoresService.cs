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

    public Task CreateAsync(int clientId, CancellationToken ct = default)
        => PostAsync($"api/admin/stores/{clientId}", ct: ct);

    public Task AcceptAsync(int shopId, CancellationToken ct = default) => SetAsync(shopId, "accept", ct);
    public Task RefuseAsync(int shopId, CancellationToken ct = default) => SetAsync(shopId, "refuse", ct);
    public Task StopAsync(int shopId, CancellationToken ct = default) => SetAsync(shopId, "stop", ct);

    private async Task SetAsync(int shopId, string step, CancellationToken ct)
    {
        try { await PostAsync($"api/admin/stores/{shopId}/{step}", ct: ct); }
        catch (ApiException ex) when (ex.StatusCode == 409) { throw new ApiException("حالة الموقع اتغيّرت. حدّث الصفحة وجرّب تاني.", 409); }
    }
}
