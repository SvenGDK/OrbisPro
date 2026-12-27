using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using OrbisPro.Core;
using OrbisPro.Emulators;
using OrbisPro.Localization;
using OrbisPro.Models;

namespace OrbisPro.Services;

/// <summary>Looks up in the lists of the emulators how well they run a PS4 or PS5 game.</summary>
internal static partial class CompatibilityService
{
    private const string ShadPs4Search = "https://shadps4.net/scripts/search.php?page=1&q=";
    private const string KytyPs5List = "https://kytyps5.github.io/data/compatibility.json";
    private const string SharpEmuList = "https://sharpemu.app/compatibility/";
    private static readonly TimeSpan ListAge = TimeSpan.FromDays(1);

    public static bool HasListFor(string platform) => platform is GamePlatform.Ps4 or GamePlatform.Ps5;

    /// <summary>For example "KytyPS5: playable", or null when no list contains the game or the PC is offline.</summary>
    public static async Task<string?> DescribeAsync(string platform, string titleId)
    {
        (Emulator Emulator, Task<string?> Status)[] lookups = platform switch
        {
            GamePlatform.Ps4 => [(EmulatorCatalog.ShadPs4, SafeAsync(FindShadPs4Async, titleId))],
            GamePlatform.Ps5 => [(EmulatorCatalog.SharpEmu, SafeAsync(FindSharpEmuAsync, titleId)), (EmulatorCatalog.KytyPs5, SafeAsync(FindKytyPs5Async, titleId))],
            _ => []
        };

        var results = new List<string>();
        foreach (var (emulator, status) in lookups)
        {
            if (await status is { } text)
                results.Add(Loc.F("Format.Pair", emulator.Name, Loc.Choice(text)));
        }

        return results.Count > 0 ? Loc.List(results) : null;
    }

    private static async Task<string?> SafeAsync(Func<string, Task<string?>> find, string titleId)
    {
        try
        {
            return await find(titleId);
        }
        catch (Exception e) when (Http.IsNetworkError(e) || e is JsonException or KeyNotFoundException or InvalidOperationException or UnauthorizedAccessException)
        {
            Log.Warn($"No compatibility information for {titleId}", e);
            return null;
        }
    }

    private static async Task<string?> FindShadPs4Async(string titleId)
    {
        using var document = JsonDocument.Parse(await Http.Client.GetStringAsync(ShadPs4Search + Uri.EscapeDataString(titleId)));
        foreach (var game in document.RootElement.GetProperty("games").EnumerateArray())
        {
            if (game.TryGetProperty("code", out var code) && titleId.Equals(code.GetString(), StringComparison.OrdinalIgnoreCase)
                && game.TryGetProperty("status", out var status) && status.GetString() is { Length: > 0 } text)
                return text;
        }

        return null;
    }

    private static async Task<string?> FindKytyPs5Async(string titleId)
    {
        using var document = JsonDocument.Parse(await LoadListAsync(KytyPs5List, "KytyPS5.json"));
        if (!document.RootElement.TryGetProperty(titleId.ToUpperInvariant(), out var game) || !game.TryGetProperty("status", out var status))
            return null;

        return status.GetString() switch
        {
            "InGame" => "Reached",
            "MainMenu" => "Menus",
            "Logo" => "Boots",
            "DoesntBoot" => "Nothing",
            _ => null
        };
    }

    /// <summary>The list is a website. Every game has its IDs and its status there, and the results for Windows come first.</summary>
    private static async Task<string?> FindSharpEmuAsync(string titleId)
    {
        var page = await LoadListAsync(SharpEmuList, "SharpEmu.html");
        var game = SharpEmuGame().Matches(page).FirstOrDefault(match => match.Groups["ids"].Value.Contains(titleId, StringComparison.OrdinalIgnoreCase));
        return game?.Groups["status"].Value is [var first, .. var rest] ? char.ToUpperInvariant(first) + rest : null;
    }

    /// <summary>Lists with all games are only loaded once per day.</summary>
    private static async Task<string> LoadListAsync(string address, string name)
    {
        var file = Path.Combine(AppPaths.Cache, "Compatibility", name);
        if (File.Exists(file) && DateTime.UtcNow - File.GetLastWriteTimeUtc(file) < ListAge)
            return await File.ReadAllTextAsync(file);

        try
        {
            var text = await Http.Client.GetStringAsync(address);
            await Task.Run(() => AtomicFile.WriteAllText(file, text));
            return text;
        }
        catch (Exception e) when (File.Exists(file) && Http.IsNetworkError(e))
        {
            return await File.ReadAllTextAsync(file);
        }
    }

    [GeneratedRegex("data-search=\"(?<ids>[^\"]*)\" data-status=\"(?<status>[a-z]+)\"")]
    private static partial Regex SharpEmuGame();
}
