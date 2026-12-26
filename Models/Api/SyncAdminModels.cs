using System.Text.Json;

namespace SeeCash.Models.Api;

// What GET api/admin/sync/* returns (the license server's AdminSyncDtos.cs). Every date is UTC. Payloads are the stored JSON with
// credentials already replaced by "***" on the server; a shop's ShopName is its business name (null when the client no longer exists).
// A server that predates these endpoints answers 404 and the sync pages say so.

/// <summary>One page of a list. <see cref="Total"/> is counted up to a limit: <see cref="TotalIsCapped"/> means "this many or more".</summary>
public sealed class AdminSyncPageDto<T>
{
    public List<T> Items { get; set; } = new();
    public long Total { get; set; }
    public bool TotalIsCapped { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public bool HasMore { get; set; }
}

public sealed record AdminSyncCountDto(string Name, long Count);

// ─── overview ───────────────────────────────────────────────────────────────

public sealed class AdminSyncSettingsDto
{
    /// <summary>Sync:AllowLegacyHashLogin - false means the SHA-256 / plain password sign-in is already refused.</summary>
    public bool AllowLegacyHashLogin { get; set; }
    public bool StripLegacyHashFromUserPayloads { get; set; }
    public bool UserChangesOnlyForManagers { get; set; }
}

public sealed class AdminSyncTotalsDto
{
    public int ShopsWithDevices { get; set; }
    /// <summary>Clients whose license includes syncing.</summary>
    public int ShopsWithSyncLicense { get; set; }
    public int Devices { get; set; }
    public int ActiveDevices { get; set; }
    public int DesktopDevices { get; set; }
    public int MobileDevices { get; set; }
    public DateTime? LastSeenAt { get; set; }
    public long Changes { get; set; }
    public long LatestChangeId { get; set; }
    public DateTime? LastChangeAt { get; set; }
    public long Entities { get; set; }
    public long Invoices { get; set; }
    public long InvoiceItems { get; set; }
    public long StockMovements { get; set; }
    public long Operations { get; set; }
    public long Conflicts { get; set; }
    public int PendingConflicts { get; set; }
    public int Users { get; set; }
    public int UsersWithSyncKey { get; set; }
    public int UsersWithLegacyHash { get; set; }
    public long Counters { get; set; }
    public long Invoices24h { get; set; }
    public long Invoices30d { get; set; }
    public decimal InvoiceAmount30d { get; set; }
}

public sealed class AdminSyncShopDto
{
    public int ShopId { get; set; }
    public string? ShopName { get; set; }
    public string? ClientName { get; set; }
    public string? ClientStatus { get; set; }
    /// <summary>The client holds a live license that includes syncing.</summary>
    public bool SyncEnabled { get; set; }
    public int Devices { get; set; }
    public int ActiveDevices { get; set; }
    public int DesktopDevices { get; set; }
    public int MobileDevices { get; set; }
    public DateTime? LastSeenAt { get; set; }
    public long Changes { get; set; }
    public long LatestChangeId { get; set; }
    /// <summary>Changes the most-behind active device still has to pull (20,001 = more than 20,000).</summary>
    public long PendingForSlowest { get; set; }
    public long Invoices { get; set; }
    public DateTime? LastInvoiceAt { get; set; }
    public long Invoices30d { get; set; }
    public decimal InvoiceAmount30d { get; set; }
    public int Users { get; set; }
    public int UsersWithSyncKey { get; set; }
    public int UsersWithLegacyHash { get; set; }
    public int PendingConflicts { get; set; }
    public int Conflicts { get; set; }
}

public sealed class AdminSyncDayDto
{
    /// <summary>A calendar day in the admin's zone (the request's tzOffsetMinutes).</summary>
    public DateTime Date { get; set; }
    public long Invoices { get; set; }
    public decimal Amount { get; set; }
}

public sealed class AdminSyncOverviewDto
{
    public DateTime GeneratedAt { get; set; }
    public int TzOffsetMinutes { get; set; }
    public AdminSyncSettingsDto Settings { get; set; } = new();
    public AdminSyncTotalsDto Totals { get; set; } = new();
    public List<AdminSyncShopDto> Shops { get; set; } = new();
    /// <summary>Invoices received per day, last 30 days (oldest first).</summary>
    public List<AdminSyncDayDto> Daily { get; set; } = new();
    /// <summary>Sync sign-ins of the last 30 days by credential: legacyHash / syncKey.</summary>
    public List<AdminSyncCountDto> SignIns { get; set; } = new();
    /// <summary>The newest sync problems (conflicts, uploads with failed operations).</summary>
    public List<AdminSyncProblemDto> Problems { get; set; } = new();
}

// ─── devices ────────────────────────────────────────────────────────────────

public sealed class AdminSyncDeviceDto
{
    public int ShopId { get; set; }
    public string? ShopName { get; set; }
    public string DeviceId { get; set; } = string.Empty;
    public string DeviceType { get; set; } = string.Empty;
    public string? DeviceName { get; set; }
    public string? AppVersion { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastSeenAt { get; set; }
    /// <summary>Seconds since the device last talked to the sync API (null = never).</summary>
    public long? SecondsSinceSeen { get; set; }
    /// <summary>The last change this device acknowledged, and the newest change of its shop.</summary>
    public long LastSyncChangeId { get; set; }
    public long ShopLatestChangeId { get; set; }
    /// <summary>Changes of the shop's other devices this one has not pulled yet (20,001+ = more than 20,000).</summary>
    public long PendingChanges { get; set; }
    public long Operations24h { get; set; }

    // ─── device trust and what the admin did to it ───
    /// <summary>Active | Blocked | Removed</summary>
    public string Status { get; set; } = "Active";
    /// <summary>EmailCode | AdminCode | null (linked the old way, with a shop user's password).</summary>
    public string? LinkMethod { get; set; }
    public bool IsTrusted { get; set; }
    public DateTime? TrustedAt { get; set; }
    public string? TrustedBy { get; set; }
    public string? DisplayName { get; set; }
    public string? AdminNote { get; set; }
    public DateTime? RemovedAt { get; set; }
    public string? BlockedReason { get; set; }
    public DateTime? ResyncRequestedAt { get; set; }
    public DateTime? ResyncDoneAt { get; set; }
    public bool ResyncPending { get; set; }

    /// <summary>The name the admin sees: the admin's own name, else the app's, else "(بدون اسم)".</summary>
    public string Label => !string.IsNullOrWhiteSpace(DisplayName) ? DisplayName! : !string.IsNullOrWhiteSpace(DeviceName) ? DeviceName! : "(بدون اسم)";
}

// ─── managing sync devices (api/admin/sync/devices/*) ────────────────────────

public sealed class AdminInviteCreatedDto
{
    public int InviteId { get; set; }
    public int ShopId { get; set; }
    /// <summary>ABCDE-12345 - shown once; the server keeps only a hash.</summary>
    public string Code { get; set; } = string.Empty;
    public string? DeviceType { get; set; }
    public string? Label { get; set; }
    public DateTime ExpiresAt { get; set; }
}

public sealed class AdminInviteDto
{
    public int InviteId { get; set; }
    public int ShopId { get; set; }
    public string? DeviceType { get; set; }
    public string? Label { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public int FailedAttempts { get; set; }
    public DateTime? UsedAt { get; set; }
    public string? UsedByDeviceId { get; set; }
    public DateTime? RevokedAt { get; set; }
    /// <summary>Open | Used | Revoked | Expired | Locked</summary>
    public string Status { get; set; } = string.Empty;
}

public sealed class AdminShopLinkingDto
{
    public int ShopId { get; set; }
    /// <summary>Open | AdminOnly | Locked</summary>
    public string LinkPolicy { get; set; } = "Open";
    public int? MaxDevices { get; set; }
    public int Devices { get; set; }
    public int ActiveDevices { get; set; }
}

public sealed class AdminPurgeDeviceResultDto
{
    public int Operations { get; set; }
    public int Conflicts { get; set; }
    public int KeepDays { get; set; }
}

// ─── change feed ────────────────────────────────────────────────────────────

public sealed class AdminSyncChangeDto
{
    public long ChangeId { get; set; }
    public int ShopId { get; set; }
    public string? ShopName { get; set; }
    public string DeviceId { get; set; } = string.Empty;
    public string? DeviceType { get; set; }
    public string? DeviceName { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public string Operation { get; set; } = string.Empty;
    public int Version { get; set; }
    public DateTime CreatedAt { get; set; }
    public int PayloadChars { get; set; }
    /// <summary>The record's name (product, customer, user ...) when its payload has one.</summary>
    public string? Label { get; set; }
}

public sealed class AdminSyncChangeDetailDto
{
    public AdminSyncChangeDto Change { get; set; } = new();
    public Guid? OperationId { get; set; }
    /// <summary>The payload with passwordHash / syncKey / authHash / accessToken and similar fields replaced by "***".</summary>
    public JsonElement? Payload { get; set; }
    public bool PayloadWasRedacted { get; set; }
    public bool PayloadUnreadable { get; set; }
}

// ─── conflicts ──────────────────────────────────────────────────────────────

public sealed class AdminSyncConflictDto
{
    public int ConflictId { get; set; }
    public int ShopId { get; set; }
    public string? ShopName { get; set; }
    public Guid OperationId { get; set; }
    public string DeviceId { get; set; } = string.Empty;
    public string? DeviceType { get; set; }
    public string? DeviceName { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public string Operation { get; set; } = string.Empty;
    public int? ClientVersion { get; set; }
    public int? ServerVersion { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public string? Resolution { get; set; }
    public int? CurrentVersion { get; set; }
    public bool? CurrentIsDeleted { get; set; }
    public string? Label { get; set; }
}

public sealed class AdminSyncConflictsDto
{
    public List<AdminSyncCountDto> ByStatus { get; set; } = new();
    public AdminSyncPageDto<AdminSyncConflictDto> Page { get; set; } = new();
}

public sealed class AdminSyncConflictDetailDto
{
    public AdminSyncConflictDto Conflict { get; set; } = new();
    /// <summary>What the device sent.</summary>
    public JsonElement? ClientPayload { get; set; }
    /// <summary>The server's copy at the moment of the conflict.</summary>
    public JsonElement? ServerPayload { get; set; }
    /// <summary>The server's copy now.</summary>
    public JsonElement? CurrentPayload { get; set; }
    public string? CurrentDeviceId { get; set; }
    public string? CurrentDeviceType { get; set; }
    public string? CurrentDeviceName { get; set; }
}

// ─── operations ─────────────────────────────────────────────────────────────

public sealed class AdminSyncOperationDto
{
    public Guid OperationId { get; set; }
    public int ShopId { get; set; }
    public string? ShopName { get; set; }
    public string DeviceId { get; set; } = string.Empty;
    public string? DeviceType { get; set; }
    public string? DeviceName { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public string Operation { get; set; } = string.Empty;
    public DateTime ProcessedAt { get; set; }
    public string Result { get; set; } = string.Empty;
    public int? ServerVersion { get; set; }
    public long? ChangeId { get; set; }
    public int? ConflictId { get; set; }
    public string? Message { get; set; }
}

public sealed class AdminSyncOperationsDto
{
    public List<AdminSyncCountDto> ByResult { get; set; } = new();
    public AdminSyncPageDto<AdminSyncOperationDto> Page { get; set; } = new();
}

// ─── invoices ───────────────────────────────────────────────────────────────

public sealed class AdminSyncShopDayDto
{
    public int ShopId { get; set; }
    public string? ShopName { get; set; }
    public long Invoices { get; set; }
    public decimal Amount { get; set; }
}

public sealed class AdminSyncInvoiceSummaryDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public long Invoices { get; set; }
    public decimal Amount { get; set; }
    public decimal Discount { get; set; }
    public List<AdminSyncDayDto> Daily { get; set; } = new();
    public List<AdminSyncShopDayDto> ByShop { get; set; } = new();
    public List<AdminSyncPaymentMethodDto> ByPaymentMethod { get; set; } = new();
}

public sealed class AdminSyncPaymentMethodDto
{
    public string PaymentMethod { get; set; } = string.Empty;
    public long Invoices { get; set; }
    public decimal Amount { get; set; }
}

public sealed class AdminSyncInvoiceDto
{
    public int ShopId { get; set; }
    public string? ShopName { get; set; }
    public Guid InvoiceId { get; set; }
    public string DeviceId { get; set; } = string.Empty;
    public string? DeviceType { get; set; }
    public string? DeviceName { get; set; }
    /// <summary>The date on the invoice (set by the app).</summary>
    public DateTime InvoiceDate { get; set; }
    /// <summary>When the server received it.</summary>
    public DateTime CreatedAt { get; set; }
    public string? PaymentMethod { get; set; }
    public decimal? TotalAmount { get; set; }
    public decimal? DiscountAmount { get; set; }
    public Guid? CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public Guid? UserId { get; set; }
    public string? UserName { get; set; }
    public string? LocationName { get; set; }
    public long ChangeId { get; set; }
    public int Items { get; set; }
}

public sealed class AdminSyncInvoiceItemDto
{
    public int LineNumber { get; set; }
    public Guid ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? UnitName { get; set; }
    public decimal Quantity { get; set; }
    public decimal ConversionFactor { get; set; }
    public decimal BaseQuantity { get; set; }
    public decimal? Price { get; set; }
    public decimal? TotalAmount { get; set; }
}

public sealed class AdminSyncInvoiceDetailDto
{
    public AdminSyncInvoiceDto Invoice { get; set; } = new();
    public List<AdminSyncInvoiceItemDto> Items { get; set; } = new();
    public JsonElement? Payload { get; set; }
}

// ─── stock ──────────────────────────────────────────────────────────────────

public sealed class AdminSyncStockLevelDto
{
    public int ShopId { get; set; }
    public string? ShopName { get; set; }
    public Guid ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? LocationName { get; set; }
    public decimal QuantityBase { get; set; }
    public long Movements { get; set; }
    public long LastChangeId { get; set; }
}

public sealed class AdminSyncStockLevelsDto
{
    /// <summary>(product, location) pairs matched.</summary>
    public long Products { get; set; }
    public long Negative { get; set; }
    public long Zero { get; set; }
    public long Movements { get; set; }
    public AdminSyncPageDto<AdminSyncStockLevelDto> Page { get; set; } = new();
}

public sealed class AdminSyncStockMovementDto
{
    public int ShopId { get; set; }
    public string? ShopName { get; set; }
    public Guid MovementId { get; set; }
    public Guid ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? LocationName { get; set; }
    public string MovementType { get; set; } = string.Empty;
    public decimal QuantityBase { get; set; }
    public string? ReferenceType { get; set; }
    public Guid? ReferenceId { get; set; }
    public string? Reason { get; set; }
    public string DeviceId { get; set; } = string.Empty;
    public string? DeviceType { get; set; }
    public string? DeviceName { get; set; }
    public long ChangeId { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ─── records, users, counters ───────────────────────────────────────────────

public sealed class AdminSyncEntitySummaryDto
{
    public int ShopId { get; set; }
    public string? ShopName { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public long Total { get; set; }
    public long Deleted { get; set; }
    public DateTime? LastUpdatedAt { get; set; }
}

public sealed class AdminSyncEntityDto
{
    public int ShopId { get; set; }
    public string? ShopName { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public int Version { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? UpdatedByDevice { get; set; }
    public string? Label { get; set; }
    public int PayloadChars { get; set; }
}

public sealed class AdminSyncCounterFieldDto
{
    public string Field { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public sealed class AdminSyncEntityDetailDto
{
    public AdminSyncEntityDto Entity { get; set; } = new();
    public JsonElement? Payload { get; set; }
    public bool PayloadWasRedacted { get; set; }
    public List<AdminSyncCounterFieldDto> Counters { get; set; } = new();
}

/// <summary>A shop user. The credentials are only ever "has one: yes / no".</summary>
public sealed class AdminSyncUserDto
{
    public int ShopId { get; set; }
    public string? ShopName { get; set; }
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public int Permissions { get; set; }
    /// <summary>-1 = every permission.</summary>
    public bool HasAllPermissions { get; set; }
    public bool IsActive { get; set; }
    public bool HasSyncKey { get; set; }
    public bool HasLegacyHash { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public sealed class AdminSyncCounterDto
{
    public int ShopId { get; set; }
    public string? ShopName { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public string? Label { get; set; }
    public bool EntityDeleted { get; set; }
    public string Field { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public DateTime UpdatedAt { get; set; }
}

// ─── sign-ins (legacy hash vs syncKey) ──────────────────────────────────────

public sealed class AdminSyncSignInShopDto
{
    public int ShopId { get; set; }
    public string? ShopName { get; set; }
    public long LegacyHash { get; set; }
    public long SyncKey { get; set; }
    /// <summary>Sign-ins in which a syncKey was stored for the first time (upgrade on login).</summary>
    public long SyncKeyEnrolled { get; set; }
    public DateTime? LastLegacyAt { get; set; }
    public DateTime? LastSyncKeyAt { get; set; }
    public long LegacyLast14Days { get; set; }
    /// <summary>Distinct users that signed in with the legacy hash in the window.</summary>
    public List<string> LegacyUsers { get; set; } = new();
    public int ActiveUsers { get; set; }
    public int UsersWithoutSyncKey { get; set; }
    public List<string> UsersWithoutSyncKeyNames { get; set; } = new();
    /// <summary>true = nobody in this shop needs the legacy hash any more.</summary>
    public bool SafeToDisableLegacy { get; set; }
    /// <summary>Why not (empty when safe): "users_without_syncKey", "recent_legacy_sign_in", "no_sign_ins".</summary>
    public List<string> Blockers { get; set; } = new();
}

public sealed class AdminSyncSignInDayDto
{
    public DateTime Date { get; set; }
    public long LegacyHash { get; set; }
    public long SyncKey { get; set; }
}

public sealed class AdminSyncSignInsDto
{
    public int Days { get; set; }
    public bool AllowLegacyHashLogin { get; set; }
    public long LegacyHash { get; set; }
    public long SyncKey { get; set; }
    public bool SafeToDisableLegacy { get; set; }
    public List<AdminSyncSignInShopDto> Shops { get; set; } = new();
    public List<AdminSyncSignInDayDto> Daily { get; set; } = new();
}

// ─── storage ────────────────────────────────────────────────────────────────

public sealed class AdminSyncTableDto
{
    public string Table { get; set; } = string.Empty;
    public long Rows { get; set; }
    public double ReservedMb { get; set; }
    public double DataMb { get; set; }
    public double IndexMb { get; set; }
    /// <summary>Share of all the sync tables, 0-100.</summary>
    public double SharePercent { get; set; }
    public double BytesPerRow { get; set; }
    public long? Added24h { get; set; }
    public long? Added7d { get; set; }
    public long? Added30d { get; set; }
    /// <summary>Estimated growth per day (last 7 days x bytes per row); null where growth is not measured.</summary>
    public double? GrowthMbPerDay { get; set; }
}

public sealed class AdminSyncStorageDto
{
    public bool Available { get; set; }
    public string? Reason { get; set; }
    public DateTime GeneratedAt { get; set; }
    public double CapMb { get; set; }
    public double SyncMb { get; set; }
    public double OtherTablesMb { get; set; }
    public double DataFileMb { get; set; }
    public double LogFileMb { get; set; }
    /// <summary>Sync tables as a share of the cap, 0-100.</summary>
    public double SyncPercentOfCap { get; set; }
    /// <summary>The data file(s) as a share of the cap, 0-100.</summary>
    public double DatabasePercentOfCap { get; set; }
    public double GrowthMbPerDay { get; set; }
    /// <summary>Days until the data file reaches the cap at the current growth; null when it does not grow.</summary>
    public double? DaysToCap { get; set; }
    public List<AdminSyncTableDto> Tables { get; set; } = new();
}

// ─── problems ───────────────────────────────────────────────────────────────

public sealed class AdminSyncProblemDto
{
    public int AuditLogId { get; set; }
    public string Action { get; set; } = string.Empty;
    public int? ShopId { get; set; }
    public string? ShopName { get; set; }
    public string? DeviceId { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class AdminSyncErrorsDto
{
    public int PendingConflicts { get; set; }
    public List<AdminSyncProblemDto> Events { get; set; } = new();
    /// <summary>Operations whose result is neither Success nor AlreadyProcessed, newest first.</summary>
    public List<AdminSyncOperationDto> Operations { get; set; } = new();
    /// <summary>Requests to the sync API that ended in a 5xx, per day (admin's zone), last 14 days.</summary>
    public List<AdminSyncDayDto> ServerErrorsDaily { get; set; } = new();
}
