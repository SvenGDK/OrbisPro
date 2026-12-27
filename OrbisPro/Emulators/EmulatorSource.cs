using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using OrbisPro.Localization;
using OrbisPro.Services;

namespace OrbisPro.Emulators;

/// <summary>A published version of an emulator.</summary>
/// <param name="Version">Version for the user. Emulators without version numbers have the date of their publication.</param>
/// <param name="Id">Differs for every published file, also when the version stays the same.</param>
/// <param name="Size">Size in bytes, or 0 when it is unknown.</param>
/// <param name="Sha256">Checksum from the publisher, or empty when there is none.</param>
internal sealed record EmulatorRelease(string Version, string Id, string Address, long Size = 0, string Sha256 = "")
{
    public string FileName => Path.GetFileName(new Uri(Address).LocalPath);
}

/// <summary>Place where the newest version of an emulator is published.</summary>
internal abstract class EmulatorSource
{
    /// <exception cref="HttpRequestException">The server cannot be reached.</exception>
    /// <exception cref="InvalidDataException">The page does not contain the emulator any more.</exception>
    public abstract Task<EmulatorRelease> FindAsync(CancellationToken stop);

    protected static InvalidDataException NotFound(string address) => new(Loc.F("Emulators.NoDownload", address));
}

/// <summary>The latest release of a project on GitHub.</summary>
/// <param name="repository">For example "PCSX2/pcsx2".</param>
/// <param name="file">Pattern for the name of the file for Windows.</param>
/// <param name="version">Pattern for the version in the name of the release, or null for projects that only have a date.</param>
internal sealed class GitHubSource(string repository, string file, string? version = @"\d+(\.\d+)+(-\w+(\.\d+)?)?") : EmulatorSource
{
    public override async Task<EmulatorRelease> FindAsync(CancellationToken stop)
    {
        using var response = await Http.Client.GetAsync($"https://api.github.com/repos/{repository}/releases/latest", stop);
        if (response.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests)
            throw new IOException(Loc.T("Emulators.GitHubLimit"));
        response.EnsureSuccessStatusCode();

        using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(stop), cancellationToken: stop);
        var release = document.RootElement;
        foreach (var asset in release.GetProperty("assets").EnumerateArray())
        {
            var name = asset.GetProperty("name").GetString()!;
            if (!Regex.IsMatch(name, file, RegexOptions.IgnoreCase))
                continue;

            const string checksum = "sha256:";
            var digest = asset.TryGetProperty("digest", out var value) ? value.GetString() ?? string.Empty : string.Empty;
            var updated = asset.GetProperty("updated_at").GetDateTime();
            var tag = release.GetProperty("tag_name").GetString()!;
            var number = version is null ? Match.Empty : Regex.Match(tag, version);
            if (version is not null && !number.Success)
                number = Regex.Match(name, version);

            return new EmulatorRelease(number.Success ? number.Value : updated.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                $"{tag} {updated.ToString("s", CultureInfo.InvariantCulture)}", asset.GetProperty("browser_download_url").GetString()!,
                asset.GetProperty("size").GetInt64(), digest.StartsWith(checksum, StringComparison.Ordinal) ? digest[checksum.Length..] : string.Empty);
        }

        throw NotFound($"https://github.com/{repository}/releases");
    }
}

/// <summary>An official page with links to the files.</summary>
/// <param name="pattern">Pattern with the groups "file" and "version". The first match is the newest version.</param>
internal sealed class WebsiteSource(string page, string pattern) : EmulatorSource
{
    public override async Task<EmulatorRelease> FindAsync(CancellationToken stop)
    {
        var match = Regex.Match(await Http.Client.GetStringAsync(page, stop), pattern);
        if (!match.Success)
            throw NotFound(page);

        var version = match.Groups["version"].Value;
        return new EmulatorRelease(version, version, new Uri(new Uri(page), match.Groups["file"].Value).AbsoluteUri);
    }
}

/// <summary>An emulator that gets no new versions any more.</summary>
internal sealed class FinalSource(EmulatorRelease release) : EmulatorSource
{
    public override Task<EmulatorRelease> FindAsync(CancellationToken stop) => Task.FromResult(release);
}
