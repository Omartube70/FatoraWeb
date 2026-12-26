using SeeCash.Models.Api;
using MudBlazor;

namespace SeeCash.Components.Admin.Shared;

/// <summary>The Arabic names and colours of a change request's state.</summary>
public static class ChangeRequestLabels
{
    public static string Name(ChangeRequestStatus status) => status switch
    {
        ChangeRequestStatus.New => "جديد",
        ChangeRequestStatus.InProgress => "شغالين عليه",
        ChangeRequestStatus.Done => "اتعمل",
        ChangeRequestStatus.Rejected => "مرفوض",
        _ => status.ToString()
    };

    public static Color ColorOf(ChangeRequestStatus status) => status switch
    {
        ChangeRequestStatus.New => Color.Error,
        ChangeRequestStatus.InProgress => Color.Warning,
        ChangeRequestStatus.Done => Color.Success,
        _ => Color.Default
    };

    /// <summary>The client's yearly support, as it stands today.</summary>
    public static string Support(DateTime? until) => until is null ? "غير محدد"
        : until.Value.Date >= DateTime.Today ? $"ساري حتى {until:yyyy/MM/dd}"
        : $"منتهي من {until:yyyy/MM/dd}";
}
