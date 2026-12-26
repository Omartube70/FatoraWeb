using System.Globalization;
using SeeCash.Models.Api;
using SeeCash.Services.Api;
using SeeCash.Services.Formatting;
using Microsoft.AspNetCore.Components;

namespace SeeCash.Components.Admin.Shared;

/// <summary>
/// What every sync page shares: loading with the REAL reason when a call fails (status code, "too many requests, try in a minute"),
/// answers that arrive late are dropped instead of overwriting newer ones, typing in a filter waits for a pause before it asks the
/// server (the panel is allowed 60 requests a minute from one address), and the number / date formats.
/// </summary>
public abstract class SyncPageBase : AdminComponentBase
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    [Inject] protected SyncAdminService Sync { get; set; } = default!;
    [Inject] protected ShopDirectory ShopDir { get; set; } = default!;
    [Inject] protected DateService DateFmt { get; set; } = default!;

    /// <summary>The reason the last load failed, or null.</summary>
    protected string? Error { get; set; }

    /// <summary>True until the first answer (or failure) arrived.</summary>
    protected bool Loading { get; set; } = true;

    /// <summary>True while any load is running (the refresh button spins).</summary>
    protected bool Busy { get; set; }

    protected IReadOnlyList<ShopDirectory.ShopItem> Shops { get; private set; } = Array.Empty<ShopDirectory.ShopItem>();

    private int _version;
    private CancellationTokenSource? _debounce;

    /// <summary>Loads the shop list for the filter drop-downs; a failure only leaves the list empty (the page itself reports its own).</summary>
    protected async Task LoadShopsAsync()
    {
        try { Shops = await ShopDir.GetAsync(); }
        catch (ApiException ex) when (ex.StatusCode is 401 or 403) { HandleError(ex); }
        catch (ApiException) { }
    }

    /// <summary>
    /// Runs <paramref name="fetch"/> and hands its result to <paramref name="apply"/>. A newer load makes an older answer irrelevant.
    /// <paramref name="silent"/> (the automatic refresh) keeps the page as it is while waiting and keeps the old numbers on a failure.
    /// </summary>
    protected async Task LoadAsync<T>(Func<Task<T>> fetch, Action<T> apply, bool silent = false)
    {
        var version = ++_version;
        Busy = true;
        if (!silent) Error = null;
        StateHasChanged();

        try
        {
            var result = await fetch();
            if (version != _version) return;

            apply(result);
            Error = null;
        }
        catch (ApiException ex)
        {
            if (version != _version) return;
            if (ex.StatusCode is 401 or 403) HandleError(ex);
            else Error = ex.Message;
        }
        catch (Exception ex) when (ex is TaskCanceledException or OperationCanceledException)
        {
            if (version != _version) return;
            Error = "السيرفر تأخر في الرد ولم يُكمل الطلب — ضيّق الفلتر وحاول مرة أخرى";
        }
        finally
        {
            if (version == _version)
            {
                Loading = false;
                Busy = false;
                StateHasChanged();
            }
        }
    }

    /// <summary>Runs <paramref name="action"/> after the user stops changing a filter for a moment.</summary>
    protected void Debounce(Func<Task> action, int milliseconds = 450)
    {
        _debounce?.Cancel();
        _debounce?.Dispose();
        var cts = _debounce = new CancellationTokenSource();

        _ = InvokeAsync(async () =>
        {
            try
            {
                await Task.Delay(milliseconds, cts.Token);
                await action();
            }
            catch (OperationCanceledException) { }
        });
    }

    public override void Dispose()
    {
        _debounce?.Cancel();
        _debounce?.Dispose();
        base.Dispose();
    }

    // ─── formats ────────────────────────────────────────────────────────────

    protected static string N(long value) => value.ToString("N0", Inv);
    protected static string N(int value) => value.ToString("N0", Inv);
    protected static string N(decimal value, int digits = 2) => value.ToString("N" + digits, Inv);
    protected static string N(double value, int digits = 1) => value.ToString("N" + digits, Inv);

    /// <summary>A quantity: no trailing zeros (3, 2.5, 0.125).</summary>
    protected static string Qty(decimal value) => value.ToString("#,##0.###", Inv);

    /// <summary>A total of money: thousands separators, two decimals unless whole.</summary>
    protected static string Money(decimal value) => value == Math.Floor(value) ? value.ToString("N0", Inv) : value.ToString("N2", Inv);

    /// <summary>A count the server stopped at ("20,001" means more than 20,000).</summary>
    protected static string Capped(long value, bool capped) => capped ? $"{N(Math.Max(0, value - 1))}+" : N(value);

    protected static string ShopLabel(int shopId, string? name) => string.IsNullOrWhiteSpace(name) ? $"محل #{shopId}" : name;

    protected static string DeviceLabel(string? name, string deviceId) =>
        string.IsNullOrWhiteSpace(name) ? Short(deviceId, 14) : name;

    protected static string Short(string? value, int max) =>
        string.IsNullOrEmpty(value) ? "" : value.Length <= max ? value : value[..max] + "…";

    /// <summary>"منذ 5 دقائق" for a number of seconds.</summary>
    protected string Since(long? seconds)
    {
        if (seconds is null) return "لم يظهر بعد";
        return DateFmt.FormatRelative(DateTime.UtcNow.AddSeconds(-seconds.Value));
    }

    /// <summary>The start of the chosen local day as a UTC instant, or null when no day is chosen.</summary>
    protected DateTime? DayStartUtc(string? isoDate) =>
        DateTime.TryParse(isoDate, Inv, DateTimeStyles.None, out var day) ? DateFmt.StartOfLocalDayUtc(day) : null;

    /// <summary>The start of the day AFTER the chosen one (the end of the chosen day, exclusive).</summary>
    protected DateTime? DayEndUtc(string? isoDate) =>
        DateTime.TryParse(isoDate, Inv, DateTimeStyles.None, out var day) ? DateFmt.StartOfLocalDayUtc(day.AddDays(1)) : null;

    /// <summary>Today on the admin's clock as yyyy-MM-dd (what a date input holds).</summary>
    protected string TodayIso(int addDays = 0) => DateFmt.LocalNow.Date.AddDays(addDays).ToString("yyyy-MM-dd", Inv);

    protected static int? ToInt(string? value) => int.TryParse(value, out var i) ? i : null;
}
