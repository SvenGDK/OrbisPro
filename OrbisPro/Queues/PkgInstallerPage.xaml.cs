using System.IO;
using System.Windows;
using OrbisPro.Core;
using OrbisPro.EmulatorSetup;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Services;
using OrbisPro.Shell;
using OrbisPro.Tasks;

namespace OrbisPro.Queues;

/// <summary>Shows what a PS4 or PS5 package contains and installs it.</summary>
internal sealed partial class PkgInstallerPage : OrbisPage
{
    private readonly string _path;
    private GamePackage? _package;
    private bool _isUnlocked;

    public PkgInstallerPage(string path)
    {
        InitializeComponent();
        _path = path;
        SetHints(new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Cross, "Pkg.Install") { IsVisible = false });
    }

    public override async void OnOpened()
    {
        GamePackage package;
        try
        {
            package = await Task.Run(() => GamePackage.Open(_path));
        }
        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            Log.Warn($"{_path} could not be opened", e);
            await Shell.ShowMessageAsync(Loc.T("Pkg.Title"), e.Message);
            Shell.Close(this);
            return;
        }

        if (IsClosed)
        {
            package.Dispose();
            return;
        }

        _package = package;
        Picture.Source = package.ReadIcon() ?? Images.Icon(GamePlatform.Icon(package.Platform));
        Heading.Text = package.Title;
        Waiting.Visibility = Visibility.Collapsed;
        Details.Visibility = Visibility.Visible;

        _isUnlocked = await Task.Run(package.Unlock);
        ShowDescription(package, Loc.T("Pkg.Searching"));
        UpdateHint(PadButton.Cross, _isUnlocked ? "Pkg.Install" : null);
        if (_isUnlocked)
            ShowDescription(package, await CompatibilityService.DescribeAsync(package.Platform, package.TitleId) ?? Loc.T("Pkg.Unknown"));
    }

    protected override void OnClosed() => _package?.Dispose();

    public override bool OnButton(PadButton button, bool repeat)
    {
        switch (button)
        {
            case PadButton.Cross when !repeat && _isUnlocked:
                Run(InstallAsync);
                return true;
            case PadButton.Circle when !repeat:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    private void ShowDescription(GamePackage package, string compatibility)
    {
        var lines = new List<string>
        {
            Loc.F("Pkg.Details", Loc.T($"Pkg.{package.Kind}"), package.TitleId, package.Version, Format.Size(package.Size)),
            _isUnlocked ? Loc.F("Pkg.Compatibility", compatibility) : Loc.F("Pkg.Locked", package.Platform)
        };
        Description.Text = string.Join('\n', lines);
    }

    private async Task InstallAsync()
    {
        var package = _package!;
        if (!package.Emulator.IsInstalled)
        {
            await EmulatorInstaller.OfferAsync(package.Emulator);
            return;
        }

        if (TaskCenter.Find<InstallPackageTask>(task => task.TargetFolder == package.TargetFolder) is { } running)
        {
            Shell.Replace(new TaskPage(running, "Pkg.Title"));
            return;
        }

        if (GameSession.Current.Item is { } game && InstalledPrograms.IsBelow(game.ExecutablePath, package.GameFolder))
        {
            await Shell.ShowMessageAsync(Loc.T("Pkg.Title"), Loc.F("Item.StillRunning", game.Title));
            return;
        }

        if (package.Kind != PackageKind.Game && package.NeedsGameFirst && !Directory.Exists(package.GameFolder))
        {
            await Shell.ShowMessageAsync(Loc.T("Pkg.Title"), Loc.F("Pkg.GameMissing", package.TitleId));
            return;
        }

        // An update changes the installed game. This only needs a question when the game is newer already.
        if (Directory.Exists(package.TargetFolder) && !(package.ChangesGame && IsNewer(package))
            && !await Shell.ConfirmAsync(Loc.T("Pkg.Title"), Loc.F("Pkg.Replace", package.Title), "Pkg.Install"))
            return;

        // The task closes the package.
        var task = new InstallPackageTask(package, Picture.Source);
        _package = null;
        SoundService.Play(UiSound.Select);
        TaskCenter.Start(task);
        Shell.Replace(new TaskPage(task, "Pkg.Title"));
    }

    private static bool IsNewer(GamePackage update) =>
        string.CompareOrdinal(update.Version, GameMetadata.ReadFor(Path.Combine(update.GameFolder, "eboot.bin"))?.Version ?? string.Empty) > 0;
}
