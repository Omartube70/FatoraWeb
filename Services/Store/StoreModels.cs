namespace SeeCash.Services.Store;

// The answers of api/store (the license server's docs/SHOP_WEBSITES.md).

public sealed record StoreInfo(string Slug, string Name, string? About, string? WhatsApp, string? Phone, string? Address,
    string? Logo, string Currency, bool Orders, int ShopId, List<StoreCategoryInfo> Categories);

public sealed record StoreCategoryInfo(Guid Id, string Name, int Products);

public sealed record StoreUnitInfo(string Name, decimal Factor, decimal? Price);

public sealed record StoreProductInfo(Guid Id, string Name, string? Details, string? Image, bool Available, List<StoreUnitInfo> Units);

public sealed record StoreProductList(List<StoreProductInfo> Items, int Total, int Page, int PageSize)
{
    public int Pages => Math.Max(1, (Total + PageSize - 1) / Math.Max(1, PageSize));
}

/// <summary>What the visitor is told about an order the shop has.</summary>
public sealed record StoreOrderReceipt(int Number, decimal Total);

public sealed record StoreSessionInfo(string Token, DateTime ExpiresAt);

/// <summary>What the visitor asked the list for (?q=…&amp;c=…&amp;sort=…&amp;p=…).</summary>
public sealed record StoreQuery(string? Search, Guid? Category, string? Sort, int Page)
{
    public static StoreQuery From(HttpRequest request)
    {
        string? Text(string name) => string.IsNullOrWhiteSpace(request.Query[name]) ? null : request.Query[name].ToString().Trim();
        var search = Text("q");
        return new StoreQuery(search?.Length > 100 ? search[..100] : search, Guid.TryParse(Text("c"), out var category) ? category : null,
            Text("sort") is "cheap" or "dear" or "new" ? Text("sort") : null, int.TryParse(Text("p"), out var page) ? Math.Clamp(page, 1, 1000) : 1);
    }

    /// <summary>The same list with something changed, as a query string.</summary>
    public string Link(string path, Guid? category, string? sort, int page)
    {
        var parts = new List<string>();
        if (Search != null) parts.Add("q=" + Uri.EscapeDataString(Search));
        if (category != null) parts.Add("c=" + category);
        if (sort != null) parts.Add("sort=" + sort);
        if (page > 1) parts.Add("p=" + page);
        return parts.Count == 0 ? path : path + "?" + string.Join('&', parts);
    }
}
