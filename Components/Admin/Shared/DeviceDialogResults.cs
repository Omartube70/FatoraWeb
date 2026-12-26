namespace SeeCash.Components.Admin.Shared;

/// <summary>What the rename dialog returns (the name empty = back to the app's own name).</summary>
public sealed record DeviceRenameResult(string? DisplayName, string? AdminNote);

/// <summary>What the purge dialog returns.</summary>
public sealed record DevicePurgeChoice(int KeepDays, bool IncludePendingConflicts);
