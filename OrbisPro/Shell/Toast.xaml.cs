using System.Windows.Controls;

namespace OrbisPro.Shell;

/// <summary>Notification that slides in from the left side.</summary>
internal sealed partial class Toast : UserControl
{
    public Toast(Notice notice)
    {
        InitializeComponent();
        Picture.Source = notice.Icon;
        Heading.Text = notice.Title;
        Detail.Text = notice.Text;
    }
}
