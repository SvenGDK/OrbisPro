using System.IO;
using System.Windows.Media;
using OrbisPro.Controls;
using OrbisPro.Core;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.SystemSetup;

/// <summary>Selects the drives that are searched for games.</summary>
internal sealed partial class DrivesPage : OrbisPage
{
    private readonly bool _isSetup;

    /// <param name="isSetup">False when the page was opened from the library.</param>
    public DrivesPage(bool isSetup = true)
    {
        InitializeComponent();
        _isSetup = isSetup;
        SetHints(new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Cross, "Hint.Check"), new Hint(PadButton.Options, "Hint.Continue"));
    }

    private sealed class Drive(string root, string name, string space, ImageSource? picture) : ObservableObject
    {
        public string Root { get; } = root;
        public string Name { get; } = name;
        public string Space { get; } = space;
        public ImageSource? Picture { get; } = picture;

        public bool IsChecked { get; set => Set(ref field, value); }
    }

    public override async void OnOpened()
    {
        // Sleeping drives and lost network drives answer slowly.
        var system = Path.GetPathRoot(Environment.SystemDirectory);
        var drives = await Task.Run(ReadDrives);
        foreach (var drive in drives)
            drive.IsChecked = drive.Root.Equals(system, StringComparison.OrdinalIgnoreCase);
        Drives.ItemsSource = drives;
        Drives.Select(0);
    }

    public override bool OnButton(PadButton button, bool repeat)
    {
        if (Drives.Navigate(button))
            return true;

        switch (button)
        {
            case PadButton.Cross or PadButton.Triangle when !repeat:
                Toggle();
                return true;
            case PadButton.Options when !repeat:
                Continue();
                return true;
            case PadButton.Circle when !repeat:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    private void OnClicked(OrbisList list) => Toggle();

    private void Toggle()
    {
        if (Drives.SelectedItem is not Drive drive)
            return;

        drive.IsChecked = !drive.IsChecked;
        SoundService.Play(UiSound.Select);
    }

    private void Continue()
    {
        // The drives are still being read.
        if (Drives.ItemsSource is null)
            return;

        SoundService.Play(UiSound.Select);
        string[] roots = [.. Drives.Items.OfType<Drive>().Where(drive => drive.IsChecked).Select(drive => drive.Root)];
        var next = new ScanPage(ScanKind.Games, roots, _isSetup);
        if (_isSetup)
            Shell.Open(next);
        else
            Shell.Replace(next);
    }

    private static List<Drive> ReadDrives()
    {
        var result = new List<Drive>();
        foreach (var drive in DriveInfo.GetDrives())
        {
            try
            {
                if (drive.DriveType is not (DriveType.Fixed or DriveType.Removable or DriveType.Network) || !drive.IsReady)
                    continue;

                var letter = drive.Name.TrimEnd('\\');
                var name = drive.VolumeLabel.Length > 0 ? $"{drive.VolumeLabel} ({TextDirection.Isolate(letter)})" : letter;
                var space = Loc.F("Drives.Space", Format.Size(drive.AvailableFreeSpace, decimals: 0), Format.Size(drive.TotalSize, decimals: 0));
                var picture = Images.Icon(drive.DriveType == DriveType.Removable ? "USBDevice.png" : "Hard-Drive.png");
                result.Add(new Drive(drive.Name, name, space, picture));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                Log.Warn($"Drive {drive.Name} could not be read", e);
            }
        }

        return result;
    }
}
