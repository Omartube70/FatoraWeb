using SeeCash.Models.Api;
using Microsoft.AspNetCore.Components.Authorization;

namespace SeeCash.Services.Api;

public class ClientsService : ApiServiceBase
{
    public ClientsService(HttpClient http, AuthenticationStateProvider authStateProvider) : base(http, authStateProvider) { }

    public Task<List<ClientDto>> GetAllAsync(CancellationToken ct = default)
        => GetAsync<List<ClientDto>>("api/admin/Clients", ct);

    public Task<ClientDto> GetByIdAsync(int id, CancellationToken ct = default)
        => GetAsync<ClientDto>($"api/admin/Clients/{id}", ct);

    public Task<ClientDto> CreateAsync(CreateClientRequest request, CancellationToken ct = default)
        => PostAsync<ClientDto>("api/admin/Clients", request, ct);

    public Task<ClientDto> UpdateAsync(int id, UpdateClientRequest request, CancellationToken ct = default)
        => PutAsync<ClientDto>($"api/admin/Clients/{id}", request, ct);

    /// <summary>The country, the online service, the website add-on and the support date, all of them as they should be.</summary>
    public Task<ClientDto> SetSubscriptionAsync(int id, SubscriptionRequest request, CancellationToken ct = default)
        => PutAsync<ClientDto>($"api/admin/Clients/{id}/subscription", request, ct);

    /// <summary>Dismisses the shop's request to delete its account: the account is kept.</summary>
    public Task DismissDeletionRequestAsync(int id, CancellationToken ct = default)
        => DeleteRequestAsync($"api/admin/Clients/{id}/deletion-request", ct);

    public Task BlockAsync(int id, CancellationToken ct = default)
        => PostAsync($"api/admin/Clients/{id}/block", null, ct);

    public Task UnblockAsync(int id, CancellationToken ct = default)
        => PostAsync($"api/admin/Clients/{id}/unblock", null, ct);

    /// <summary>Deletes the client for good with its licenses and their activations (block only switches it off).</summary>
    public Task DeleteAsync(int id, CancellationToken ct = default)
        => DeleteRequestAsync($"api/admin/Clients/{id}", ct);
}
