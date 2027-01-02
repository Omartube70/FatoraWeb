namespace SeeCash.Models.Api;

public class PlanDto
{
    /// <summary>The same rule as the server's License.GetPlanType.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsLifetime => DurationDays >= 36500 || string.Equals(Name.Trim(), "Lifetime", StringComparison.OrdinalIgnoreCase);

    /// <summary>The one kind of license that is sold: for life, with the yearly support beside it. Null = the server has none that is active.</summary>
    public static PlanDto? Lifetime(IEnumerable<PlanDto> plans) => plans.Where(p => p is { IsActive: true, IsLifetime: true })
        .OrderByDescending(p => string.Equals(p.Name.Trim(), "Lifetime", StringComparison.OrdinalIgnoreCase)).ThenBy(p => p.PlanId).FirstOrDefault();

    public int PlanId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationDays { get; set; }
    public int MaxDevices { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreatePlanRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationDays { get; set; }
    public int MaxDevices { get; set; }
    public decimal Price { get; set; }
}

public class UpdatePlanRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationDays { get; set; }
    public int MaxDevices { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
}
