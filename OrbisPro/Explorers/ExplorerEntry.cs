using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using OrbisPro.Core;
using OrbisPro.Models;
using OrbisPro.Services;

namespace OrbisPro.Explorers;

internal enum EntryKind
{
    Folder,
    Program,
    Game,
    Package,
    Video,
    Audio,
    Picture,
    Other
}

/// <summary>File or folder in the file browser.</summary>
internal sealed class ExplorerEntry : ObservableObject
{
    private const int PictureWidth = 180;

    /// <summary>Reading many pictures at once would only slow down the drive.</summary>
    private static readonly SemaphoreSlim Loader = new(4);

    private ImageSource? _picture;
    private bool _pictureRequested;

    public ExplorerEntry(string path, bool isFolder)
    {
        Path = path;
        Kind = isFolder ? EntryKind.Folder : KindOf(path);
    }

    public string Path { get; }

    public EntryKind Kind { get; private set => Set(ref field, value); }

    public string Name => System.IO.Path.GetFileName(Path);

    public bool IsFolder => Kind == EntryKind.Folder;

    /// <summary>True when the entry is a folder on the drive, also when it contains a game.</summary>
    public bool IsDirectory { get; init; }

    /// <summary>Games and pictures are recognised in the background, as soon as the row becomes visible.</summary>
    public ImageSource? Picture
    {
        get
        {
            if (!_pictureRequested)
            {
                _pictureRequested = true;
                _picture = IsDirectory ? Images.Icon("Folder.png") : Images.ForExtension(System.IO.Path.GetExtension(Path));
                if (IsDirectory || Kind is EntryKind.Program or EntryKind.Picture)
                    LoadPicture();
            }

            return _picture;
        }
        private set => Set(ref _picture, value);
    }

    /// <summary>Sorts "Episode 2" before "Episode 10", like Windows.</summary>
    public static StringComparer NameOrder { get; } = StringComparer.Create(CultureInfo.CurrentCulture, CompareOptions.IgnoreCase | CompareOptions.NumericOrdering);

    public static bool IsVideo(string path) => System.IO.Path.GetExtension(path).ToLowerInvariant() is
        ".mp4" or ".mpeg" or ".mpg" or ".flv" or ".webm" or ".mkv" or ".mov" or ".avi" or ".wmv" or ".m4v" or ".3gp" or ".3g2" or ".f4v" or ".mts" or ".ts" or ".m2ts" or ".vob" or ".ogv";

    public static bool IsAudio(string path) => System.IO.Path.GetExtension(path).ToLowerInvariant() is
        ".mp3" or ".wav" or ".ogg" or ".oga" or ".opus" or ".flac" or ".m4a" or ".aac" or ".wma" or ".aiff" or ".aif";

    public static bool IsPicture(string path) => System.IO.Path.GetExtension(path).ToLowerInvariant() is
        ".jpg" or ".jpeg" or ".jfif" or ".png" or ".webp" or ".bmp" or ".tif" or ".tiff" or ".gif" or ".apng" or ".heif" or ".heic" or ".avif" or ".ico";

    private static EntryKind KindOf(string path)
    {
        if (System.IO.Path.GetExtension(path).ToLowerInvariant() is ".exe" or ".lnk" or ".bat" or ".cmd" or ".url")
            return EntryKind.Program;
        if (path.EndsWith(".pkg", StringComparison.OrdinalIgnoreCase))
            return EntryKind.Package;
        if (IsVideo(path))
            return EntryKind.Video;
        if (IsAudio(path))
            return EntryKind.Audio;
        if (IsPicture(path))
            return EntryKind.Picture;
        return GameFile.IsGameFile(path) ? EntryKind.Game : EntryKind.Other;
    }

    private async void LoadPicture()
    {
        await Loader.WaitAsync();
        try
        {
            if (IsDirectory)
            {
                if (await Task.Run(() => GameFile.Inspect(Path)) is not { } game)
                    return;
                Kind = EntryKind.Game;
                Picture = Images.Icon(game.Platform switch
                {
                    GamePlatform.Ps3 => "rpcs3.png",
                    GamePlatform.Ps4 => "Shadps4.png",
                    GamePlatform.Ps5 => "PS5Connect.png",
                    _ => "ControllerWhite.png"
                });
            }
            else
            {
                var picture = await Task.Run(() => Kind == EntryKind.Picture ? Images.FromFile(Path, PictureWidth) : Images.FromShell(Path));
                if (picture is not null)
                    Picture = picture;
            }
        }
        finally
        {
            Loader.Release();
        }
    }
}
