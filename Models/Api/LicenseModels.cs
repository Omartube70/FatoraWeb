namespace SeeCash.Models.Api;

public class LicenseDto
{
    public int LicenseId { get; set; }
    public int ClientId { get; set; }
    public string LicenseKey { get; set; } = string.Empty;
    public int PlanId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;

    /// <summary>"Both" | "Desktop" | "Mobile" — which app this key opens.</summary>
    public string Platform { get; set; } = "Both";

    /// <summary>Whether this shop's devices may link through the server (sync).</summary>
    public bool AllowSync { get; set; } = true;

    /// <summary>The shop's feature list as JSON — null = everything (see <see cref="LicenseFeatures"/>).</summary>
    public string? Features { get; set; }

    public int MaxDevices { get; set; }

    /// <summary>"Legacy" = the old system (also what an older server means by sending nothing); see <see cref="Editions"/>.</summary>
    public string Edition { get; set; } = Editions.Legacy;
    public int? MaxComputers { get; set; }
    public int? MaxMobiles { get; set; }

    /// <summary>Sold before the editions, and not a trial.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsOldPaid => Edition == Editions.Legacy && !IsTrial;

    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsTrial => Type == "Trial";

    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsLifetime => Type == "Lifetime";

    /// <summary>For life and not given a near end by hand: there is no date worth showing.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool NeverEnds => IsLifetime && ExpiryDate > DateTime.UtcNow.AddYears(20);

    [System.Text.Json.Serialization.JsonIgnore]
    public string TypeName => Type switch { "Trial" => "تجربة", "Lifetime" => "مدى الحياة", "Subscription" => "مدة محددة", _ => "—" };

    [System.Text.Json.Serialization.JsonIgnore]
    public string EditionName => Edition == Editions.Legacy && IsTrial ? "تجربة" : Editions.Name(Edition);

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? LastValidationAt { get; set; }
}

public class CreateLicenseRequest
{
    public int ClientId { get; set; }
    public int PlanId { get; set; }
    public DateTime? StartDate { get; set; }
    public string Platform { get; set; } = "Both";
    public bool AllowSync { get; set; } = true;
    public string? Features { get; set; }

    /// <summary>An edition with its devices; null = the old system (create) / leave it as it is (update).</summary>
    public string? Edition { get; set; }
    public int? MaxComputers { get; set; }
    public int? MaxMobiles { get; set; }
}

public class UpdateLicenseRequest
{
    public int PlanId { get; set; }
    public int MaxDevices { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string Platform { get; set; } = "Both";
    public bool AllowSync { get; set; } = true;
    public string? Features { get; set; }

    /// <summary>An edition with its devices; null = the old system (create) / leave it as it is (update).</summary>
    public string? Edition { get; set; }
    public int? MaxComputers { get; set; }
    public int? MaxMobiles { get; set; }
}
