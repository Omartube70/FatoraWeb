namespace SeeCash.Models.Api;

/// <summary>Where a shop's change request stands (the server's numbers).</summary>
public enum ChangeRequestStatus
{
    New = 0,
    InProgress = 1,
    Done = 2,
    Rejected = 3
}

public class ChangeRequestDto
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string? BusinessName { get; set; }
    public string? ClientPhone { get; set; }
    public string? ClientEmail { get; set; }
    public DateTime? SupportUntil { get; set; }
    public string? ContactPhone { get; set; }
    public string? Username { get; set; }
    public string? AppVersion { get; set; }
    public string? MachineName { get; set; }
    public string Message { get; set; } = string.Empty;
    public ChangeRequestStatus Status { get; set; }
    public string? Reply { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? RepliedAt { get; set; }
    public int ImageCount { get; set; }
}

public class ChangeRequestImageDto
{
    public string ContentType { get; set; } = string.Empty;
    public string Base64 { get; set; } = string.Empty;
}

public class UpdateChangeRequestRequest
{
    public ChangeRequestStatus Status { get; set; }
    public string? Reply { get; set; }
}
