using System.Windows;

namespace PlateEditor;

public partial class TraceabilityWindow : Window
{
    public TraceabilityWindow(Window owner)
    {
        InitializeComponent();
        Owner = owner;
        MaxHeight = SystemParameters.WorkArea.Height - 24;
    }

    public static bool ShowReadOnly(Window owner, string message, string content)
    {
        var dialog = new TraceabilityWindow(owner);
        dialog.Introduction.Text = message;
        dialog.Preview.Text = content;
        dialog.Preview.Visibility = Visibility.Visible;
        dialog.Editor.Visibility = dialog.EditActions.Visibility = dialog.EditTools.Visibility = Visibility.Collapsed;
        dialog.CloseButton.Visibility = Visibility.Visible;
        dialog.CloseButton.IsCancel = dialog.CloseButton.IsDefault = true;
        return dialog.ShowDialog() == true;
    }
}
