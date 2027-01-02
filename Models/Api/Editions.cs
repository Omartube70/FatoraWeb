namespace SeeCash.Models.Api;

/// <summary>The editions as the license server names them, and how the admin panel shows them. What each one opens is the server's
/// (LicenseEditions.cs there); the lines here are only for reading.</summary>
public static class Editions
{
    public const string Legacy = "Legacy", Basic = "Basic", Professional = "Professional", Full = "Full";

    public static readonly (string Key, string Name, string Contents)[] All =
    {
        (Basic, "الأساسية", "كاشير باركود، مخزون، فواتير، مرتجع، ورديات، تقرير اليوم والمخزون، ومستخدمين 2."),
        (Professional, "الاحترافية", "الأساسية + موردين ومشتريات، بيع آجل، مصروفات، عروض، صلاحيات، كل التقارير، Excel وPDF."),
        (Full, "الكاملة", "كل حاجة: التاتش والمطاعم والدليفري، التقسيط، المخازن، الخزن والمحافظ، الزكاة، المرتبات، الصيانة.")
    };

    public static string Name(string? edition) => All.FirstOrDefault(e => e.Key == edition).Name ?? "النظام القديم";
    public static string Contents(string? edition) => All.FirstOrDefault(e => e.Key == edition).Contents ?? "";

    public static readonly (string Key, string Name)[] OnlinePlans =
    {
        ("None", "من غير أونلاين"), ("Two", "جهازين"), ("Five", "من 3 لـ 5 أجهزة"), ("Pro", "أكتر من 5 أجهزة")
    };

    public static string OnlinePlan(string? plan) => OnlinePlans.FirstOrDefault(p => p.Key == plan).Name ?? "—";
    public static string Country(string? country) => country == "SA" ? "السعودية" : "مصر";
}

/// <summary>The country and the two monthly services of a client.</summary>
public class SubscriptionDto
{
    public string Country { get; set; } = "EG";
    public string OnlinePlan { get; set; } = "None";
    public DateTime? OnlineUntil { get; set; }
    public bool OnlineActive { get; set; }
    public DateTime? StoreUntil { get; set; }
    public bool StoreActive { get; set; }
    public int GraceDays { get; set; }
}

public class SubscriptionRequest
{
    public string Country { get; set; } = "EG";
    public string OnlinePlan { get; set; } = "None";
    public DateTime? OnlineUntil { get; set; }
    public DateTime? StoreUntil { get; set; }
    public DateTime? SupportUntil { get; set; }

    public static SubscriptionRequest Of(ClientDto client) => new()
    {
        Country = client.Subscription.Country,
        OnlinePlan = client.Subscription.OnlinePlan,
        OnlineUntil = client.Subscription.OnlineUntil,
        StoreUntil = client.Subscription.StoreUntil,
        SupportUntil = client.SupportUntil
    };
}
