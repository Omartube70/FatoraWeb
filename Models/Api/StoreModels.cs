namespace SeeCash.Models.Api;

public enum StoreApproval : byte { NotAsked = 0, Asked = 1, Accepted = 2, Refused = 3, Stopped = 4 }

/// <summary>A shop's website in the admin's list (api/admin/stores).</summary>
public class StoreSummaryDto
{
    public int ShopId { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public StoreApproval Approval { get; set; }
    public DateTime? RequestedAt { get; set; }

    /// <summary>The owner's own switch. Customers see the website only when it is accepted and the client is active as well.</summary>
    public bool IsEnabled { get; set; }

    public bool WholesaleEnabled { get; set; }
    public int Products { get; set; }
    public int CashierProducts { get; set; }
    public DateTime? RefreshedAt { get; set; }
    public DateTime CreatedAt { get; set; }

    public string ClientName { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool ClientActive { get; set; }

    public bool IsLive => Approval == StoreApproval.Accepted && IsEnabled && ClientActive;
}
