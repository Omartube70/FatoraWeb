using System.Globalization;
using System.Text;
using Fatora.Models.Api;
using Microsoft.AspNetCore.Components.Authorization;

namespace Fatora.Services.Api;

/// <summary>
/// The sync pages (api/admin/sync/*): read-only. Each method is one request; a page makes one or two of them
/// (the server allows the panel 60 requests a minute from this one address), never one per row.
/// Dates go out as UTC instants.
/// </summary>
public class SyncAdminService : ApiServiceBase
{
    public SyncAdminService(HttpClient http, AuthenticationStateProvider authStateProvider) : base(http, authStateProvider) { }

    public Task<AdminSyncOverviewDto> GetOverviewAsync(int tzOffsetMinutes, CancellationToken ct = default)
        => GetAsync<AdminSyncOverviewDto>(Url("overview", ("tzOffsetMinutes", tzOffsetMinutes)), ct);

    public Task<AdminSyncPageDto<AdminSyncDeviceDto>> GetDevicesAsync(int? shopId, string? deviceType, bool? isActive, int page, int pageSize, CancellationToken ct = default)
        => GetAsync<AdminSyncPageDto<AdminSyncDeviceDto>>(Url("devices/status", ("shopId", shopId), ("deviceType", deviceType), ("isActive", isActive), ("page", page), ("pageSize", pageSize)), ct);

    public Task<AdminSyncPageDto<AdminSyncChangeDto>> GetChangesAsync(int? shopId, string? deviceId, string? entityType, string? operation,
        DateTime? fromUtc, DateTime? toUtc, int page, int pageSize, CancellationToken ct = default)
        => GetAsync<AdminSyncPageDto<AdminSyncChangeDto>>(Url("changes", ("shopId", shopId), ("deviceId", deviceId), ("entityType", entityType),
            ("operation", operation), ("from", fromUtc), ("to", toUtc), ("page", page), ("pageSize", pageSize)), ct);

    public Task<AdminSyncChangeDetailDto> GetChangeAsync(long changeId, CancellationToken ct = default)
        => GetAsync<AdminSyncChangeDetailDto>($"api/admin/sync/changes/{changeId}", ct);

    public Task<AdminSyncConflictsDto> GetConflictsAsync(int? shopId, string? status, string? entityType, int page, int pageSize, CancellationToken ct = default)
        => GetAsync<AdminSyncConflictsDto>(Url("conflicts", ("shopId", shopId), ("status", status), ("entityType", entityType), ("page", page), ("pageSize", pageSize)), ct);

    public Task<AdminSyncConflictDetailDto> GetConflictAsync(int conflictId, CancellationToken ct = default)
        => GetAsync<AdminSyncConflictDetailDto>($"api/admin/sync/conflicts/{conflictId}", ct);

    public Task<AdminSyncOperationsDto> GetOperationsAsync(int? shopId, string? deviceId, string? result, string? entityType,
        DateTime? fromUtc, DateTime? toUtc, int page, int pageSize, CancellationToken ct = default)
        => GetAsync<AdminSyncOperationsDto>(Url("operations", ("shopId", shopId), ("deviceId", deviceId), ("result", result), ("entityType", entityType),
            ("from", fromUtc), ("to", toUtc), ("page", page), ("pageSize", pageSize)), ct);

    public Task<AdminSyncInvoiceSummaryDto> GetInvoiceSummaryAsync(DateTime? fromUtc, DateTime? toUtc, int tzOffsetMinutes, int? shopId, CancellationToken ct = default)
        => GetAsync<AdminSyncInvoiceSummaryDto>(Url("invoices/summary", ("from", fromUtc), ("to", toUtc), ("tzOffsetMinutes", tzOffsetMinutes), ("shopId", shopId)), ct);

    public Task<AdminSyncPageDto<AdminSyncInvoiceDto>> GetInvoicesAsync(int? shopId, string? deviceId, string? paymentMethod,
        DateTime? fromUtc, DateTime? toUtc, int page, int pageSize, CancellationToken ct = default)
        => GetAsync<AdminSyncPageDto<AdminSyncInvoiceDto>>(Url("invoices", ("shopId", shopId), ("deviceId", deviceId), ("paymentMethod", paymentMethod),
            ("from", fromUtc), ("to", toUtc), ("page", page), ("pageSize", pageSize)), ct);

    public Task<AdminSyncInvoiceDetailDto> GetInvoiceAsync(int shopId, Guid invoiceId, CancellationToken ct = default)
        => GetAsync<AdminSyncInvoiceDetailDto>($"api/admin/sync/invoices/{shopId}/{invoiceId}", ct);

    public Task<AdminSyncStockLevelsDto> GetStockLevelsAsync(int? shopId, string? search, bool onlyNegative, int page, int pageSize, CancellationToken ct = default)
        => GetAsync<AdminSyncStockLevelsDto>(Url("stock/levels", ("shopId", shopId), ("search", search), ("onlyNegative", onlyNegative ? true : null), ("page", page), ("pageSize", pageSize)), ct);

    public Task<AdminSyncPageDto<AdminSyncStockMovementDto>> GetStockMovementsAsync(int? shopId, Guid? productId, string? movementType,
        DateTime? fromUtc, DateTime? toUtc, int page, int pageSize, CancellationToken ct = default)
        => GetAsync<AdminSyncPageDto<AdminSyncStockMovementDto>>(Url("stock/movements", ("shopId", shopId), ("productId", productId), ("movementType", movementType),
            ("from", fromUtc), ("to", toUtc), ("page", page), ("pageSize", pageSize)), ct);

    public Task<List<AdminSyncEntitySummaryDto>> GetEntitySummaryAsync(int? shopId, CancellationToken ct = default)
        => GetAsync<List<AdminSyncEntitySummaryDto>>(Url("entities/summary", ("shopId", shopId)), ct);

    public Task<AdminSyncPageDto<AdminSyncEntityDto>> GetEntitiesAsync(int? shopId, string? entityType, string? search, bool includeDeleted, int page, int pageSize, CancellationToken ct = default)
        => GetAsync<AdminSyncPageDto<AdminSyncEntityDto>>(Url("entities", ("shopId", shopId), ("entityType", entityType), ("search", search),
            ("includeDeleted", includeDeleted ? true : null), ("page", page), ("pageSize", pageSize)), ct);

    public Task<AdminSyncEntityDetailDto> GetEntityAsync(int shopId, string entityType, Guid entityId, CancellationToken ct = default)
        => GetAsync<AdminSyncEntityDetailDto>($"api/admin/sync/entities/{shopId}/{Uri.EscapeDataString(entityType)}/{entityId}", ct);

    public Task<AdminSyncPageDto<AdminSyncUserDto>> GetUsersAsync(int? shopId, int page, int pageSize, CancellationToken ct = default)
        => GetAsync<AdminSyncPageDto<AdminSyncUserDto>>(Url("users", ("shopId", shopId), ("page", page), ("pageSize", pageSize)), ct);

    public Task<AdminSyncPageDto<AdminSyncCounterDto>> GetCountersAsync(int? shopId, string? entityType, string? search, int page, int pageSize, CancellationToken ct = default)
        => GetAsync<AdminSyncPageDto<AdminSyncCounterDto>>(Url("counters", ("shopId", shopId), ("entityType", entityType), ("search", search), ("page", page), ("pageSize", pageSize)), ct);

    public Task<AdminSyncSignInsDto> GetSignInsAsync(int days, int tzOffsetMinutes, CancellationToken ct = default)
        => GetAsync<AdminSyncSignInsDto>(Url("signins", ("days", days), ("tzOffsetMinutes", tzOffsetMinutes)), ct);

    public Task<AdminSyncStorageDto> GetStorageAsync(CancellationToken ct = default)
        => GetAsync<AdminSyncStorageDto>("api/admin/sync/storage", ct);

    public Task<AdminSyncErrorsDto> GetErrorsAsync(int tzOffsetMinutes, CancellationToken ct = default)
        => GetAsync<AdminSyncErrorsDto>(Url("errors", ("tzOffsetMinutes", tzOffsetMinutes)), ct);

    /// <summary>api/admin/sync/{path}?a=1&amp;b=x — null and empty values are left out.</summary>
    private static string Url(string path, params (string Key, object? Value)[] query)
    {
        var sb = new StringBuilder("api/admin/sync/").Append(path);
        char sep = '?';
        foreach (var (key, value) in query)
        {
            string? text = value switch
            {
                null => null,
                string s => string.IsNullOrWhiteSpace(s) ? null : s.Trim(),
                bool b => b ? "true" : "false",
                DateTime d => (d.Kind == DateTimeKind.Local ? d.ToUniversalTime() : DateTime.SpecifyKind(d, DateTimeKind.Utc)).ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture),
                IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
                _ => value.ToString()
            };
            if (text is null) continue;

            sb.Append(sep).Append(key).Append('=').Append(Uri.EscapeDataString(text));
            sep = '&';
        }
        return sb.ToString();
    }
}

/// <summary>
/// The shops (clients) for the filter drop-downs of every sync page, read once and kept for a few minutes, so opening
/// a page does not cost a request for the list. One per browser connection.
/// </summary>
public class ShopDirectory
{
    private static readonly TimeSpan Fresh = TimeSpan.FromMinutes(5);

    private readonly ClientsService _clients;
    private List<ShopItem>? _shops;
    private DateTime _loadedAt;

    public ShopDirectory(ClientsService clients) => _clients = clients;

    public sealed record ShopItem(int Id, string Name);

    public async Task<IReadOnlyList<ShopItem>> GetAsync(CancellationToken ct = default)
    {
        if (_shops is not null && DateTime.UtcNow - _loadedAt < Fresh)
            return _shops;

        var all = await _clients.GetAllAsync(ct);
        _shops = all
            .Select(c => new ShopItem(c.ClientId, string.IsNullOrWhiteSpace(c.BusinessName) ? c.ClientName : c.BusinessName))
            .OrderBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
        _loadedAt = DateTime.UtcNow;
        return _shops;
    }

    public string NameOf(int shopId) => _shops?.FirstOrDefault(s => s.Id == shopId)?.Name ?? $"#{shopId}";
}
