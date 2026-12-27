using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Media;
using OrbisPro.Emulators;
using OrbisPro.Localization;

namespace OrbisPro.Services;

internal enum PackageKind
{
    Game,
    Update,
    AddOn
}

/// <summary>A PKG file with a PS4 or PS5 game, an update or an add-on.</summary>
internal abstract partial class GamePackage(string path) : IDisposable
{
    public string FilePath { get; } = path;

    public long Size { get; } = new FileInfo(path).Length;

    public abstract string Platform { get; }

    /// <summary>Emulator that has to be installed first.</summary>
    public abstract Emulator Emulator { get; }

    public string ContentId { get; protected init; } = string.Empty;

    /// <summary>Identifies the game, for example CUSA00001.</summary>
    public string TitleId { get; protected init; } = string.Empty;

    public string Title { get; protected init; } = string.Empty;

    public string Version { get; protected init; } = string.Empty;

    public PackageKind Kind { get; protected init; }

    /// <summary>Folder of the installed game.</summary>
    public abstract string GameFolder { get; }

    /// <summary>Folder in which the emulator expects the content of this package.</summary>
    public abstract string TargetFolder { get; }

    /// <summary>True when updates and add-ons can only be installed after the game itself.</summary>
    public abstract bool NeedsGameFirst { get; }

    /// <summary>The files of the update replace those of the game. Other updates have their own folder.</summary>
    public bool ChangesGame => Kind == PackageKind.Update && TargetFolder == GameFolder;

    /// <summary>Last part of the content ID, which is the name of an add-on.</summary>
    protected string Label => ContentId[(ContentId.LastIndexOf('-') + 1)..];

    /// <exception cref="InvalidDataException">The file is not a PS4 or PS5 package, it is damaged, or a part is missing.</exception>
    public static GamePackage Open(string path)
    {
        var start = new byte[4];
        using (var stream = File.OpenRead(path))
            stream.ReadAtLeast(start, start.Length, throwOnEndOfStream: false);

        try
        {
            return start.AsSpan().SequenceEqual("\u007FCNT"u8) ? new Ps4Package(path)
                : start.AsSpan().SequenceEqual("\u007FFIH"u8) ? new Ps5Package(path)
                : throw new InvalidDataException(Loc.T("Pkg.NotSupported"));
        }
        catch (InvalidDataException) when (PartName().IsMatch(path))
        {
            throw new InvalidDataException(Loc.T("Pkg.Part"));
        }
    }

    /// <summary>The IDs become names of folders, so they must not be empty or lead to another place.</summary>
    /// <exception cref="InvalidDataException">An ID has other characters than those of the console.</exception>
    protected void CheckIds()
    {
        if (!Id().IsMatch(TitleId) || !Id().IsMatch(ContentId) || Kind == PackageKind.AddOn && Label.Length == 0)
            throw new InvalidDataException(Loc.T("Pkg.Damaged"));
    }

    public abstract ImageSource? ReadIcon();

    /// <summary>Returns false for packages that only a real console can open.</summary>
    public abstract bool Unlock();

    /// <summary>Extracts all files. <see cref="Unlock"/> has to succeed first.</summary>
    /// <param name="progress">Receives the extracted and the expected number of bytes.</param>
    public abstract Task ExtractAsync(string folder, Action<long, long> progress, CancellationToken stop);

    public virtual void Dispose()
    {
    }

    /// <summary>Consoles download large packages in parts, for example "..._0.pkg", "..._1.pkg" and "..._sc.pkg".</summary>
    [GeneratedRegex(@"_(\d{1,2}|sc)\.pkg$", RegexOptions.IgnoreCase)]
    private static partial Regex PartName();

    [GeneratedRegex("^[A-Za-z0-9_-]{4,64}$")]
    private static partial Regex Id();
}
