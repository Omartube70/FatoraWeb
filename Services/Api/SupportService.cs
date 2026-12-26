using SeeCash.Models.Api;
using Microsoft.AspNetCore.Components.Authorization;

namespace SeeCash.Services.Api;

/// <summary>The yearly technical support (api/admin/Support): default price, payments and a client's history.</summary>
public class SupportService : ApiServiceBase
{
    public SupportService(HttpClient http, AuthenticationStateProvider authStateProvider) : base(http, authStateProvider) { }

    public Task<SupportSettingsDto> GetSettingsAsync(CancellationToken ct = default)
        => GetAsync<SupportSettingsDto>("api/admin/Support/settings", ct);

    public Task<SupportSettingsDto> SaveSettingsAsync(decimal yearlyPrice, CancellationToken ct = default)
        => PutAsync<SupportSettingsDto>("api/admin/Support/settings", new SupportSettingsDto { YearlyPrice = yearlyPrice }, ct);

    public Task<List<SupportPaymentDto>> GetPaymentsAsync(int? clientId = null, CancellationToken ct = default)
        => GetAsync<List<SupportPaymentDto>>(clientId is null ? "api/admin/Support/payments" : $"api/admin/Support/payments?clientId={clientId}", ct);

    public Task<SupportPaymentDto> AddPaymentAsync(AddSupportPaymentRequest request, CancellationToken ct = default)
        => PostAsync<SupportPaymentDto>("api/admin/Support/payments", request, ct);

    public Task DeletePaymentAsync(int paymentId, CancellationToken ct = default)
        => DeleteRequestAsync($"api/admin/Support/payments/{paymentId}", ct);

    public Task<List<AuditLogDto>> GetHistoryAsync(int clientId, CancellationToken ct = default)
        => GetAsync<List<AuditLogDto>>($"api/admin/Support/history/{clientId}", ct);
}
