using System.IO;
using System.Windows;
using System.Windows.Media;
using OrbisPro.Models;

namespace OrbisPro.Services;

/// <summary>Pictures of library entries.</summary>
internal static class ItemPictures
{
    private const int IconWidth = 512;

    public static ImageSource? ForSystemApp(SystemApp app) => Images.Icon(app switch
    {
        SystemApp.X => "Twitter.png",
        SystemApp.WebBrowser => "Browser.png",
        SystemApp.Gallery => "gallery.png",
        SystemApp.Library => "Library.png",
        SystemApp.FileBrowser => "Explorer.png",
        SystemApp.Settings => "Settings.png",
        SystemApp.Update => "OrbisUpdate.png",
        _ => "DiscApp.png"
    });

    /// <summary>Loads the picture on a worker thread and hands it over on the interface thread.</summary>
    public static void LoadIcon(LibraryItem item, Action<ImageSource?> done)
    {
        Task.Run(() =>
        {
            var icon = FindIcon(item);
            Application.Current?.Dispatcher.BeginInvoke(() => done(icon));
        });
    }

    public static ImageSource? FindIcon(LibraryItem item)
    {
        if (item.IconPath.Length > 0 && File.Exists(item.IconPath) && Images.FromFile(item.IconPath, IconWidth) is { } own)
            return own;

        if (GameAssets.FindIcon(item.ExecutablePath, item.Name) is { } asset && Images.FromFile(asset) is { } cover)
            return cover;

        if (item.IsGame && item.Platform != GamePlatform.Pc)
            return GameMetadata.FindIconFile(item.ExecutablePath) is { } embedded && Images.FromFile(embedded, IconWidth) is { } picture
                ? picture
                : Images.Icon(GamePlatform.Icon(item.Platform));

        return Images.FromShell(item.ExecutablePath) ?? Images.Icon("DiscApp.png");
    }

    /// <summary>Background shown on Home while the entry is selected, or null.</summary>
    public static string? FindBackground(LibraryItem item)
    {
        if (item.BackgroundPath.Length > 0 && File.Exists(item.BackgroundPath))
            return item.BackgroundPath;

        return item.SystemApp != SystemApp.None
            ? null
            : GameAssets.FindBackground(item.ExecutablePath, item.Name) ?? GameMetadata.FindBackgroundFile(item.ExecutablePath);
    }
}
