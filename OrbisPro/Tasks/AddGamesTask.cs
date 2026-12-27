using System.IO;
using System.Windows;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Services;

namespace OrbisPro.Tasks;

/// <summary>Adds all console games of a folder to the library.</summary>
internal sealed class AddGamesTask : BackgroundTask
{
    private readonly string _folder;

    public AddGamesTask(string folder) : base(Path.GetFileName(Path.TrimEndingDirectorySeparator(folder)), Images.Icon("Folder.png"))
    {
        _folder = folder;
        Detail = folder;
    }

    protected override async Task WorkAsync(CancellationToken stop)
    {
        var games = new List<GameFileInfo>();
        BackupScanner.Scan(_folder, game =>
        {
            games.Add(game);
            Status = Loc.F("AddGames.Found", games.Count);
        }, stop);

        var items = new List<LibraryItem>();
        foreach (var game in games)
        {
            stop.ThrowIfCancellationRequested();
            items.Add(await LibraryItems.CreateAsync(game));
            Status = Loc.F("AddGames.Reading", items.Count, games.Count);
        }

        var added = Application.Current.Dispatcher.Invoke(() => LibraryStore.Current.AddRange(items));
        Detail = Loc.F("AddGames.Result", added, games.Count);
    }
}
