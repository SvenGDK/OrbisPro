using OrbisPro.Models;

namespace OrbisPro.Services;

/// <summary>Creates library entries for game files.</summary>
internal static class LibraryItems
{
    /// <summary>Uses the title and cover from the internet for PS1 and PS2 discs, when they are available.</summary>
    /// <param name="game">Game with a known console.</param>
    public static async Task<LibraryItem> CreateAsync(GameFileInfo game)
    {
        var platform = game.Platform ?? throw new ArgumentException("The console is unknown.", nameof(game));
        var cover = game.GameId.Length > 0 ? await TitleDatabase.FindCoverAsync(platform, game.GameId) : null;
        return new LibraryItem
        {
            Kind = LibraryKind.Game,
            Name = game.Title,
            ExecutablePath = game.Path,
            IconPath = cover ?? GameMetadata.FindIconFile(game.Path) ?? string.Empty,
            BackgroundPath = GameMetadata.FindBackgroundFile(game.Path) ?? string.Empty,
            Platform = platform
        };
    }
}
