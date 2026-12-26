using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace SeeCash.Services.Downloads;

public record DesktopRelease(string Version, string Name, DateTime PublishedAt, string PageUrl, string InstallerUrl);

// The desktop installer's download links come from the newest GitHub release of the public
// releases repo, so publishing a new release is enough - the site never has to be edited to
// follow the version number. The list is cached (GitHub allows only 60 anonymous calls an
// hour per IP); when GitHub can't be reached the last good list is kept, and with none the
// pages fall back to the repo's "latest release" page.
public partial class DesktopReleaseService
{
    private static readonly TimeSpan CacheTime = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan RetryTime = TimeSpan.FromMinutes(1);
    private const int MaxReleases = 10;

    private readonly HttpClient _http;
    private readonly string _repo;
    private readonly ILogger<DesktopReleaseService> _logger;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private (IReadOnlyList<DesktopRelease> Releases, DateTime ValidUntil) _cache = ([], DateTime.MinValue);

    public DesktopReleaseService(IHttpClientFactory httpClientFactory, IConfiguration configuration, ILogger<DesktopReleaseService> logger)
    {
        _http = httpClientFactory.CreateClient(nameof(DesktopReleaseService));
        _repo = configuration["Releases:Repository"]
            ?? throw new InvalidOperationException("Releases:Repository is not configured.");
        _logger = logger;
    }

    public string RepositoryUrl => $"https://github.com/{_repo}";

    public string LatestReleasePageUrl => $"{RepositoryUrl}/releases/latest";

    public async Task<DesktopRelease?> GetLatestAsync(CancellationToken ct = default)
        => (await GetReleasesAsync(ct)).FirstOrDefault();

    /// <summary>Published releases that have a Windows installer, newest first.</summary>
    public async Task<IReadOnlyList<DesktopRelease>> GetReleasesAsync(CancellationToken ct = default)
    {
        if (DateTime.UtcNow < _cache.ValidUntil) return _cache.Releases;

        // An old list is shown once more while the new one is on its way: waiting for GitHub held back the whole page for
        // the first visitor after every quiet spell. Only the first page after a start has nothing to show yet and waits.
        var refresh = RefreshAsync();
        if (_cache.Releases.Count == 0) await refresh.WaitAsync(ct);

        return _cache.Releases;
    }

    private async Task RefreshAsync()
    {
        await _lock.WaitAsync();
        try
        {
            if (DateTime.UtcNow < _cache.ValidUntil) return;

            _cache = (await FetchAsync(), DateTime.UtcNow + CacheTime);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not read the releases of {Repo} from GitHub.", _repo);
            _cache = (_cache.Releases, DateTime.UtcNow + RetryTime);
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<IReadOnlyList<DesktopRelease>> FetchAsync()
    {
        var releases = await _http.GetFromJsonAsync<List<GitHubRelease>>($"repos/{_repo}/releases?per_page={MaxReleases}")
            ?? [];

        var result = new List<DesktopRelease>();
        foreach (var release in releases.Where(r => !r.Draft && !r.Prerelease).OrderByDescending(r => r.PublishedAt))
        {
            // Same pick as the desktop auto-updater: the .exe named after the product, by its old or its new name
            // (a release can also carry other .exe files, e.g. the SQL Server Express installer).
            // When a release has both names (the old one is there for shops with an old updater), the visitor gets the new one.
            // The offline setup (about 260 MB, it carries SQL Server) is only taken when there is no other.
            var installer = release.Assets
                .OrderBy(a => a.Name.Contains("offline", StringComparison.OrdinalIgnoreCase))
                .ThenByDescending(a => a.Name.Contains("seecash", StringComparison.OrdinalIgnoreCase))
                .FirstOrDefault(a =>
                a.Name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) &&
                (a.Name.Contains("fatora", StringComparison.OrdinalIgnoreCase) || a.Name.Contains("seecash", StringComparison.OrdinalIgnoreCase)));
            if (installer is null) continue;

            var version = release.TagName.TrimStart('v', 'V');
            result.Add(new DesktopRelease(version, OldName().Replace(release.Name ?? $"v{version}", "SeeCash"), release.PublishedAt, release.HtmlUrl, installer.DownloadUrl));
        }

        return result;
    }

    // Releases from before the new brand carry the old name in their titles.
    [GeneratedRegex(@"Fatora(\s+POS)?", RegexOptions.IgnoreCase)]
    private static partial Regex OldName();

    private sealed class GitHubRelease
    {
        [JsonPropertyName("tag_name")] public string TagName { get; set; } = "";
        [JsonPropertyName("name")] public string? Name { get; set; }
        [JsonPropertyName("html_url")] public string HtmlUrl { get; set; } = "";
        [JsonPropertyName("published_at")] public DateTime PublishedAt { get; set; }
        [JsonPropertyName("draft")] public bool Draft { get; set; }
        [JsonPropertyName("prerelease")] public bool Prerelease { get; set; }
        [JsonPropertyName("assets")] public List<GitHubAsset> Assets { get; set; } = [];
    }

    private sealed class GitHubAsset
    {
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("browser_download_url")] public string DownloadUrl { get; set; } = "";
    }
}
