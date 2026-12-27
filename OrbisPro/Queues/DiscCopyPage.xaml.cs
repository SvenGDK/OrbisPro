using System.IO;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Services;
using OrbisPro.Shell;
using OrbisPro.Tasks;

namespace OrbisPro.Queues;

/// <summary>Offers to copy a disc that no emulator can read from the drive.</summary>
internal sealed partial class DiscCopyPage : OrbisPage
{
    private readonly InsertedDisc _disc;

    public DiscCopyPage(InsertedDisc disc)
    {
        InitializeComponent();
        _disc = disc;
        Picture.Source = disc.Picture;
        Heading.Text = disc.Title;
        Description.Text = Loc.F("Disc.CopyText", GamePlatform.FullName(disc.Platform), Path.GetDirectoryName(DiscCopyTask.SheetFor(disc)));
        SetHints(new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Cross, "Disc.Copy"));
    }

    public override bool OnButton(PadButton button, bool repeat)
    {
        if (repeat)
            return false;

        switch (button)
        {
            case PadButton.Cross:
                Copy();
                return true;
            case PadButton.Circle:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    private void Copy()
    {
        SoundService.Play(UiSound.Select);
        var sheet = DiscCopyTask.SheetFor(_disc);
        var task = TaskCenter.Find<DiscCopyTask>(task => task.Sheet == sheet);
        if (task is null)
        {
            task = new DiscCopyTask(_disc);
            TaskCenter.Start(task);
        }

        Shell.Replace(new TaskPage(task, "Disc.CopyTitle"));
    }
}
