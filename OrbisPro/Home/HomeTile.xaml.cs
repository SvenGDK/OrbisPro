using System.Windows;
using System.Windows.Controls;
using OrbisPro.Services;

namespace OrbisPro.Home;

/// <summary>Picture of an entry on the Home screen.</summary>
internal sealed partial class HomeTile : UserControl
{
    public HomeTile(HomeEntry entry)
    {
        InitializeComponent();
        DataContext = entry;
        Entry = entry;
        if (entry.Folder is null)
            return;

        FolderFace.Visibility = Visibility.Visible;
        if (entry.Preview.Count == 0)
            FolderPicture.Source = Images.Icon("Folder.png");
    }

    public HomeEntry Entry { get; }
}
