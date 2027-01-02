namespace SeeCash.Models.Api;

public class ClientDto
{
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    /// <summary>Set when the shop asked from the app for its account to be deleted.</summary>
    public DateTime? DeletionRequestedAt { get; set; }

    // Sale and yearly technical support (an older server sends none of these)
    public decimal? SalePrice { get; set; }
    public decimal? SupportPrice { get; set; }
    public bool SupportMandatory { get; set; }
    public DateTime? SupportUntil { get; set; }
    public bool UpdatesEnabled { get; set; } = true;
    public bool SupportLapsed { get; set; }

    /// <summary>False = the old system: linking and the website are open without a subscription.</summary>
    public bool EditionSystem { get; set; }
    public SubscriptionDto Subscription { get; set; } = new();
}

public class ClientSupportRequest
{
    public decimal? SalePrice { get; set; }
    public decimal? SupportPrice { get; set; }
    public bool Mandatory { get; set; }
    public DateTime? Until { get; set; }
    public bool UpdatesEnabled { get; set; } = true;
}

public class CreateClientRequest
{
    public ClientSupportRequest? Support { get; set; }

    public string ClientName { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class UpdateClientRequest
{
    public ClientSupportRequest? Support { get; set; }

    public string ClientName { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
