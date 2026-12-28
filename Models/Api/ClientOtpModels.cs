namespace SeeCash.Models.Api;

public enum ClientOtpPurpose { Register = 1, SignIn = 2 }

/// <summary>An e-mail code that works right now (api/admin/client-otps). The code itself is asked for separately.</summary>
public class ActiveClientOtpDto
{
    public long OtpId { get; set; }
    public string Email { get; set; } = string.Empty;
    public ClientOtpPurpose Purpose { get; set; }
    public DateTime CreatedAt { get; set; }
    public int SecondsLeft { get; set; }
    public int AttemptsLeft { get; set; }

    /// <summary>Null = the address is not a client's yet (a new registration).</summary>
    public int? ClientId { get; set; }
    public string? ClientName { get; set; }
    public string? BusinessName { get; set; }
    public string? Phone { get; set; }
}
