using SeeCash.Models.Api;
using Microsoft.AspNetCore.Components.Authorization;

namespace SeeCash.Services.Api;

/// <summary>The shops' change requests (api/admin/change-requests).</summary>
public class ChangeRequestsService : ApiServiceBase
{
    public ChangeRequestsService(HttpClient http, AuthenticationStateProvider authStateProvider) : base(http, authStateProvider) { }

    public Task<List<ChangeRequestDto>> GetAllAsync(CancellationToken ct = default)
        => GetAsync<List<ChangeRequestDto>>("api/admin/change-requests", ct);

    public Task<int> GetNewCountAsync(CancellationToken ct = default)
        => GetAsync<int>("api/admin/change-requests/new-count", ct);

    public Task<List<ChangeRequestImageDto>> GetImagesAsync(int id, CancellationToken ct = default)
        => GetAsync<List<ChangeRequestImageDto>>($"api/admin/change-requests/{id}/images", ct);

    public Task UpdateAsync(int id, UpdateChangeRequestRequest request, CancellationToken ct = default)
        => PutAsync<object>($"api/admin/change-requests/{id}", request, ct);

    public Task DeleteAsync(int id, CancellationToken ct = default)
        => DeleteRequestAsync($"api/admin/change-requests/{id}", ct);
}

/// <summary>Lets a page tell the menu that the number of new requests (change requests, website requests) may have changed.</summary>
public class ChangeRequestsBadge
{
    public event Action? Changed;

    public void Refresh() => Changed?.Invoke();
}
