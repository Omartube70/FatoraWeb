using SeeCash.Models.Api;

namespace SeeCash.Components.Admin.Shared;

/// <summary>One search box for every admin screen: a client's code, or part of the name / shop / phone / e-mail.</summary>
public static class ClientSearch
{
    /// <summary>The client code the text asks for: "#12", or a short number (a longer one is part of a phone number).</summary>
    public static int? CodeOf(string? text)
    {
        var q = Normalize(text);
        var digits = q.StartsWith('#') ? q[1..].Trim() : q;
        return (q.StartsWith('#') || digits.Length <= 5) && int.TryParse(digits, out var code) ? code : null;
    }

    public static bool Matches(ClientDto? client, string? text)
    {
        var q = Normalize(text);
        if (q.Length == 0) return true;
        if (client is null) return false;
        if (CodeOf(q) is { } code) return client.ClientId == code;

        return Has(client.ClientName, q) || Has(client.BusinessName, q) || Has(client.Phone, q) || Has(client.Email, q);
    }

    /// <summary>Trimmed, with Arabic-Indic digits written as 0-9.</summary>
    public static string Normalize(string? text) =>
        string.Concat((text ?? string.Empty).Trim().Select(c => c is >= '\u0660' and <= '\u0669' ? (char)('0' + (c - '\u0660')) : c));

    private static bool Has(string? value, string needle) =>
        value is not null && value.Contains(needle, StringComparison.OrdinalIgnoreCase);
}
