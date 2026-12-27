using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows.Media;
using OrbisPro.Core;
using OrbisPro.Emulators;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.Dialogs;

/// <summary>Details about a game, an application, a file or a folder.</summary>
internal sealed partial class InformationPage : OrbisPage
{
    private readonly ObservableCollection<Row> _rows = [];
    private readonly CancellationTokenSource _stop = new();

    private InformationPage(string title, ImageSource? picture)
    {
        InitializeComponent();
        Heading.Text = title;
        Picture.Source = picture;
        Rows.ItemsSource = _rows;
        SetHints(new Hint(PadButton.Circle, "Hint.Back"));
    }

    private sealed class Row(string name, string value) : ObservableObject
    {
        public string Name { get; } = name;

        public string Value { get; set => Set(ref field, value); } = value;
    }

    public static InformationPage For(LibraryItem item)
    {
        var page = new InformationPage(item.Title, item.Icon);
        page.Add("Info.Type", Loc.T(item.IsGame ? "Info.Game" : "Info.Application"));
        if (item.IsGame)
            page.Add("Info.Platform", GamePlatform.FullName(item.Platform));

        var metadata = GameMetadata.ReadFor(item.ExecutablePath);
        if (metadata is not null)
        {
            page.Add("Info.TitleId", metadata.TitleId);
            page.Add("Info.Version", metadata.Version);
        }

        if (item.IsGame && item.Platform != GamePlatform.Pc)
            page.AddEmulator(item, metadata?.TitleId);

        // A console game consists of more than the file that starts it.
        if (item.ExecutablePath.Length > 0)
            page.AddPath(item.ExecutablePath, item.IsGame && item.Platform != GamePlatform.Pc ? Uninstaller.FilesOf(item) : []);
        if (LibraryStore.Current.IsInFolder(item))
            page.Add("Info.Folder", item.Group);
        return page;
    }

    public static InformationPage For(string path, ImageSource? picture)
    {
        var name = Path.GetFileName(Path.TrimEndingDirectorySeparator(path));
        var page = new InformationPage(name.Length > 0 ? name : path, picture);
        page.AddPath(path);
        return page;
    }

    /// <summary>Shows which emulator plays the game and how well it does this.</summary>
    private async void AddEmulator(LibraryItem item, string? titleId)
    {
        if (EmulatorCatalog.For(item.Platform, Path.GetExtension(item.ExecutablePath)) is [var usual, ..] emulators)
            Add("Info.Emulator", (emulators.FirstOrDefault(emulator => emulator.Name == item.Emulator) ?? usual).Name);
        if (string.IsNullOrEmpty(titleId) || !CompatibilityService.HasListFor(item.Platform))
            return;

        var row = Add("Info.Compatibility", Loc.T("Pkg.Searching"))!;
        row.Value = await CompatibilityService.DescribeAsync(item.Platform, titleId) ?? Loc.T("Pkg.Unknown");
    }

    protected override void OnClosed() => _stop.Cancel();

    public override bool OnButton(PadButton button, bool repeat)
    {
        switch (button)
        {
            case PadButton.Up or PadButton.ScrollUp:
                Scroller.ScrollToVerticalOffset(Scroller.VerticalOffset - 80);
                return true;
            case PadButton.Down or PadButton.ScrollDown:
                Scroller.ScrollToVerticalOffset(Scroller.VerticalOffset + 80);
                return true;
            case PadButton.Circle or PadButton.Cross when !repeat:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    private Row? Add(string nameKey, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var row = new Row(Loc.T(nameKey), value);
        _rows.Add(row);
        return row;
    }

    /// <param name="parts">Files and folders that belong together. Their total size is shown instead of the size of one file.</param>
    private void AddPath(string path, IReadOnlyList<string>? parts = null)
    {
        Add("Info.Location", path);
        try
        {
            if (File.Exists(path))
            {
                var file = new FileInfo(path);
                if (parts is { Count: > 0 })
                    AddTotalSize(parts);
                else
                    Add("Info.Size", Format.Size(file.Length));
                Add("Info.Modified", file.LastWriteTime.ToString("g", CultureInfo.CurrentCulture));
                if (file.Extension.Equals(".exe", StringComparison.OrdinalIgnoreCase))
                {
                    var version = FileVersionInfo.GetVersionInfo(path);
                    Add("Info.Version", version.ProductVersion);
                    Add("Info.Publisher", version.CompanyName);
                }
            }
            else if (Directory.Exists(path))
            {
                Add("Info.Modified", Directory.GetLastWriteTime(path).ToString("g", CultureInfo.CurrentCulture));
                AddTotalSize([path]);
            }
            else
            {
                Add("Info.Status", Loc.T("Info.Missing"));
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn($"Details of {path} could not be read", e);
        }
    }

    /// <summary>Counts in the background, because large folders take a while.</summary>
    private async void AddTotalSize(IReadOnlyList<string> paths)
    {
        var row = Add("Info.Size", Loc.T("Info.Counting"))!;
        var parts = await Task.Run(() => paths.Select(path => Directory.Exists(path) ? FolderSize.Measure(path, _stop.Token) : (Size: new FileInfo(path).Length, Files: 1)).ToArray());
        row.Value = Loc.F("Info.FolderSize", Format.Size(parts.Sum(part => part.Size)), parts.Sum(part => part.Files));
    }
}
