using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Media;
using OrbisPro.Core;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Shell;
using OrbisPro.Tasks;

namespace OrbisPro.Services;

/// <summary>Game disc in a disc drive.</summary>
internal sealed class InsertedDisc(string root, DiscInfo info) : ObservableObject
{
    /// <summary>Root folder of the drive, for example "E:\".</summary>
    public string Root { get; } = root;

    public DiscInfo Info { get; } = info;

    public string Platform => Info.Platform;

    public string Title { get; set => Set(ref field, value); } = NameOf(info);

    public ImageSource? Picture { get; set => Set(ref field, value); } = Images.Icon(info.Platform switch
    {
        GamePlatform.Ps1 => "Media-PS1-icon.png",
        GamePlatform.Ps2 or GamePlatform.Ps3 or GamePlatform.Xbox or GamePlatform.Xbox360 => "Media-DVD-icon.png",
        _ => "Media-CD-icon.png"
    });

    /// <summary>Entry for the running game. Every insertion has its own, because a drive can contain another disc later.</summary>
    public LibraryItem Item
    {
        get
        {
            if (field is null)
            {
                field = new LibraryItem { Kind = LibraryKind.Game, Name = Title, ExecutablePath = Root, Platform = Platform };
                field.UseIcon(Picture);
            }

            return field;
        }
    }

    /// <summary>True when the game was started from this disc or from its copy.</summary>
    public bool IsRunning => GameSession.Current.Item is { } running
        && (ReferenceEquals(running, Item) || running.ExecutablePath.Equals(DiscCopyTask.SheetFor(this), StringComparison.OrdinalIgnoreCase));

    private static string NameOf(DiscInfo info)
    {
        var title = info.Title.Length > 0 ? info.Title : GamePlatform.FullName(info.Platform);
        return info.Number.Length > 0 ? $"{title} (Disc {info.Number})" : title;
    }

    public string Description => Info.GameId.Length > 0 ? $"{GamePlatform.FullName(Platform)}  {Info.GameId}" : GamePlatform.FullName(Platform);
}

/// <summary>Recognises game discs in all disc drives and offers them on the Home screen.</summary>
internal sealed class DiscService
{
    private readonly List<InsertedDisc> _discs = [];
    private bool _searched;

    private DiscService()
    {
    }

    public static DiscService Current { get; } = new();

    /// <summary>Raised on the interface thread after a disc was inserted or removed.</summary>
    public event Action? Changed;

    public IReadOnlyList<InsertedDisc> Discs => _discs;

    /// <summary>Looks for discs that were in a drive before OrbisPro started.</summary>
    public async void LookForDiscs()
    {
        if (_searched)
            return;

        _searched = true;
        foreach (var drive in DriveInfo.GetDrives().Where(drive => drive.DriveType == DriveType.CDRom))
            await AddAsync(drive.Name, announce: false);
    }

    /// <summary>A disc drive that is plugged in or removed as a whole can also contain a disc.</summary>
    public async void HandleChange(DriveChange change)
    {
        if (!change.Arrived)
        {
            if (_discs.RemoveAll(disc => disc.Root == change.Root) > 0)
                Changed?.Invoke();
            return;
        }

        if (!change.IsDisc && new DriveInfo(change.Root).DriveType != DriveType.CDRom)
            return;

        if (!await AddAsync(change.Root, announce: true) && change.IsDisc)
            ShellWindow.Current.Toasts.Show(Loc.F("Disc.Inserted", change.Root), Loc.T("Disc.Unknown"), Images.Icon("CDDrive.png"));
    }

    public static async Task EjectAsync(InsertedDisc disc)
    {
        if (!await Task.Run(() => OpticalDrive.Eject(disc.Root)))
            await ShellWindow.Current.ShowMessageAsync(Loc.T("Disc.Eject"), Loc.F("Disc.EjectFailed", disc.Root));
    }

    /// <returns>False when the drive is empty or the disc does not contain a game.</returns>
    private async Task<bool> AddAsync(string root, bool announce)
    {
        var info = await Task.Run(() => Read(root));
        if (info is null)
            return false;

        var disc = new InsertedDisc(root, info);
        _discs.RemoveAll(other => other.Root == root);
        _discs.Add(disc);
        Changed?.Invoke();

        // The title and the cover need a moment. The tile changes as soon as they are available.
        if (info.GameId.Length > 0)
        {
            if (info.Title.Length == 0 && await TitleDatabase.FindTitleAsync(info.Platform, info.GameId) is { Length: > 0 } title)
                disc.Title = title;
            if (await TitleDatabase.FindCoverAsync(info.Platform, info.GameId) is { } cover && await Task.Run(() => Images.FromFile(cover)) is { } picture)
                disc.Picture = picture;
        }

        if (announce)
            ShellWindow.Current.Toasts.Show(disc.Title, disc.Description, disc.Picture);
        return true;
    }

    /// <summary>The positions of the tracks tell discs apart that have neither a title nor a serial number.</summary>
    private static string FingerprintOf(IEnumerable<DiscTrack> tracks)
    {
        var positions = string.Join(' ', tracks.Select(track => track.Start));
        return Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(positions)))[..8];
    }

    /// <summary>Returns null for empty drives and for discs without a game.</summary>
    private static DiscInfo? Read(string root)
    {
        try
        {
            using var handle = OpticalDrive.Open(root);
            OpticalDrive.AllowCompleteAccess(handle);
            using var stream = new FileStream(handle, FileAccess.Read, SectorReader.SectorSize);

            // Most discs begin with the data track. PC Engine discs begin with an audio track.
            var tracks = OpticalDrive.ReadTracks(handle);
            foreach (var track in tracks.Where(track => track.IsData && track.Number != OpticalDrive.LeadOut).DefaultIfEmpty(new DiscTrack(1, 0, true)))
            {
                if (DiscImage.InspectAt(stream, track.Start * SectorReader.SectorSize) is { } info)
                    return info with { Fingerprint = FingerprintOf(tracks) };
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn($"The disc in drive {root} could not be read", e);
        }

        return null;
    }
}
