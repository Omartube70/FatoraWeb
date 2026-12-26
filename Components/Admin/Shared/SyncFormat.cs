namespace SeeCash.Components.Admin.Shared;

/// <summary>Small display rules shared by the sync pages.</summary>
public static class SyncFormat
{
    public static DateTime ToUtc(DateTime t) =>
        t.Kind == DateTimeKind.Local ? t.ToUniversalTime() : DateTime.SpecifyKind(t, DateTimeKind.Utc);

    /// <summary>"محدّث" / "14 تغيير" / "+20,000 تغيير". The server stops counting at 20,001.</summary>
    public static string LagText(long pending) => pending switch
    {
        <= 0 => "محدّث",
        > 20_000 => "+20,000 تغيير",
        _ => $"{pending:N0} تغيير"
    };

    /// <summary>ad-lag--0 (level) | ad-lag--few | ad-lag--many</summary>
    public static string LagClass(long pending) => pending <= 0 ? "ad-lag--0" : pending < 50 ? "ad-lag--few" : "ad-lag--many";

    /// <summary>live / day / week / old / never — the colour of the dot beside a last-seen time.</summary>
    public static string Seen(DateTime? lastSeen) =>
        lastSeen is { } t && DateTime.UtcNow - ToUtc(t) < TimeSpan.FromMinutes(15) ? "live" : AdminLabels.Freshness(lastSeen, false);

    /// <summary>Tone class suffix for a pill (ok | warn | bad | info | brand | "").</summary>
    public static string Pill(string tone) => string.IsNullOrEmpty(tone) ? "ad-pill" : $"ad-pill ad-pill--{tone}";

    /// <summary>A short, readable form of a GUID for a table cell.</summary>
    public static string ShortId(Guid id) => id.ToString("N")[..8];

    /// <summary>"3.5" / "3" / "0.125" - the quantity without trailing zeros.</summary>
    public static string Qty(decimal value) => value.ToString("#,##0.###", System.Globalization.CultureInfo.InvariantCulture);

    public static string Money(decimal value) => value == Math.Floor(value)
        ? value.ToString("N0", System.Globalization.CultureInfo.InvariantCulture)
        : value.ToString("N2", System.Globalization.CultureInfo.InvariantCulture);
}
