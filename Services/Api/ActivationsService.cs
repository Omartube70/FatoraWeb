using Microsoft.AspNetCore.Components.Authorization;

namespace SeeCash.Services.Api;

public class ActivationsService : ApiServiceBase
{
    public ActivationsService(HttpClient http, AuthenticationStateProvider authStateProvider) : base(http, authStateProvider) { }

    public Task ReactivateAsync(int activationId, CancellationToken ct = default)
        => PostAsync($"api/admin/AdminLicenses/activations/{activationId}/reactivate", null, ct);

    public Task RevokeAsync(int activationId, CancellationToken ct = default)
        => PostAsync($"api/admin/AdminLicenses/activations/{activationId}/revoke", null, ct);

    /// <summary>Deletes the activation for good (revoke only switches it off).</summary>
    public Task DeleteAsync(int activationId, CancellationToken ct = default)
        => DeleteRequestAsync($"api/admin/AdminLicenses/activations/{activationId}", ct);
}
