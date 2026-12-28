using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Sherex;

public record UpdateRelease(string Tag, string? Hash = null, long Bytes = 0)
{
    public string Page => $"https://github.com/kadudevstudios/Sherex/releases/tag/{Tag}";
    public string Asset => $"https://github.com/kadudevstudios/Sherex/releases/download/{Tag}/Sherex-Setup.exe";
}

public static class Updates
{
    public static readonly string Current = typeof(Updates).Assembly
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion.Split('+')[0];
    const string Feed = "https://api.github.com/repos/kadudevstudios/Sherex/releases?per_page=100";
    const long Limit = 512L * 1024 * 1024;
    static readonly HttpClient Client = new(new HttpClientHandler
    {
        AllowAutoRedirect = false, UseCookies = false
    }) { Timeout = Timeout.InfiniteTimeSpan, MaxResponseContentBufferSize = 4194304 };

    static Version? Parse(string tag)
    {
        var m = Regex.Match(tag, @"\Av(0|[1-9][0-9]{0,7})\.(0|[1-9][0-9]{0,7})\.(0|[1-9][0-9]{0,7})(?:-(alpha|rc)\.([1-9][0-9]{0,7}))?\z");
        if (!m.Success) return null;
        return new Version(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value),
            int.Parse(m.Groups[3].Value), m.Groups[4].Success ? int.Parse(m.Groups[5].Value) + (m.Groups[4].Value == "rc" ? 100_000_000 : 0) : int.MaxValue);
    }

    public static UpdateRelease? Select(string json, string current)
    {
        using var doc = JsonDocument.Parse(json);
        var best = Parse("v" + current) ?? throw new InvalidDataException();
        bool stable = best.Revision == int.MaxValue;
        UpdateRelease? result = null;
        foreach (var item in doc.RootElement.EnumerateArray())
        {
            if (item.GetProperty("draft").GetBoolean()) continue;
            var tag = item.GetProperty("tag_name").GetString() ?? "";
            if (current.Contains("-alpha.") != tag.Contains("-alpha.")) continue;
            var version = Parse(tag);
            if (version == null || version <= best) continue;
            bool candidate = version.Revision != int.MaxValue;
            if ((stable && candidate) || (!candidate && item.GetProperty("prerelease").GetBoolean()))
                continue;
            best = version;
            result = new(tag);
            foreach (var a in item.GetProperty("assets").EnumerateArray())
            {
                if (a.GetProperty("name").GetString() != "Sherex-Setup.exe" ||
                    a.GetProperty("state").GetString() != "uploaded" ||
                    a.GetProperty("browser_download_url").GetString() != result.Asset ||
                    !a.TryGetProperty("digest", out var hash) || hash.GetString() is not string digest ||
                    !Regex.IsMatch(digest, @"\Asha256:[a-fA-F0-9]{64}\z") ||
                    !a.GetProperty("size").TryGetInt64(out var size) || size is <= 0 or > Limit)
                    continue;
                result = new(tag, digest[7..], size);
                break;
            }
        }
        return result;
    }

    static HttpRequestMessage Request(string url)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.UserAgent.ParseAdd("SHEREX/" + Current);
        return request;
    }

    public static async Task<UpdateRelease?> Check(CancellationToken token)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        using var request = Request(Feed);
        using var response = await Client.SendAsync(request, timeout.Token).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        return Select(await response.Content.ReadAsStringAsync(timeout.Token).ConfigureAwait(false), Current);
    }

    public static bool AllowedRedirect(Uri u) => u.IsAbsoluteUri && u.Scheme == "https"
        && u.IsDefaultPort && u.UserInfo == "" && u.Host == "release-assets.githubusercontent.com";

    public static async Task Verify(Stream file, UpdateRelease release, CancellationToken token)
    {
        if (release.Hash == null || release.Bytes is <= 0 or > Limit || file.Length != release.Bytes)
            throw new InvalidDataException();
        file.Position = 0;
        var hash = await SHA256.HashDataAsync(file, token).ConfigureAwait(false);
        if (!Convert.ToHexString(hash).Equals(release.Hash, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException();
    }

    internal static async Task Fetch(UpdateRelease release, string path, IProgress<int> progress, CancellationToken token)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromMinutes(10));
        token = timeout.Token;
        string url = release.Asset;
        for (int attempt = 0; attempt < 2; attempt++)
        {
            using var request = Request(url);
            using var response = await Client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false);
            if ((int)response.StatusCode is 301 or 302 or 303 or 307 or 308 &&
                response.Headers.Location is Uri redirect && AllowedRedirect(redirect))
            {
                url = redirect.AbsoluteUri;
                continue;
            }
            response.EnsureSuccessStatusCode();
            using var input = await response.Content.ReadAsStreamAsync(token).ConfigureAwait(false);
            await using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
            var buffer = new byte[81920];
            long total = 0;
            int n, previous = -1;
            while ((n = await input.ReadAsync(buffer, token).ConfigureAwait(false)) > 0)
            {
                total += n;
                if (total > release.Bytes) throw new InvalidDataException();
                await output.WriteAsync(buffer.AsMemory(0,n), token).ConfigureAwait(false);
                int percent = (int)(100 * total / release.Bytes);
                if (percent != previous) progress.Report(previous = percent);
            }
            if (total != release.Bytes) throw new InvalidDataException();
            return;
        }
        throw new InvalidDataException();
    }
}
