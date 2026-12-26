namespace SeeCash.Models.Api;

public class SupportPaymentDto
{
    public int PaymentId { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int Years { get; set; }
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public DateTime PaidAt { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AddSupportPaymentRequest
{
    public int ClientId { get; set; }
    public int Years { get; set; } = 1;
    public decimal Amount { get; set; }
    public DateTime? PaidAt { get; set; }
    public string? Notes { get; set; }
}

public class SupportSettingsDto
{
    public decimal YearlyPrice { get; set; }
}
