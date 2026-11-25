using System.Windows;
using System.Windows.Controls;

namespace PlateEditor;

public partial class MessageWindow : Window
{
    private sealed record Choice(string Label, int Index, bool IsDefault, bool IsCancel);
    private int result = -1;

    private MessageWindow(Window? owner, string title, string message, Tone tone, string[] labels, int defaultChoice)
    {
        InitializeComponent();
        Owner = owner;
        if (owner is null) WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Title = title;
        MaxHeight = SystemParameters.WorkArea.Height - 24;
        MessageScroll.MaxHeight = MaxHeight - 140;
        Message.Text = message;
        var (glyph, brush) = tone switch
        {
            Tone.Info => ("", "Accent"),
            Tone.Warning => ("", "Warning"),
            Tone.Error => ("", "Danger"),
            _ => ("", "Accent")
        };
        ToneIcon.Text = glyph;
        ToneIcon.Foreground = Dialogs.Brush(brush);
        Actions.ItemsSource = labels.Select((label, i) => new Choice(label, i, i == defaultChoice, i == labels.Length - 1)).ToArray();
    }

    public static int Ask(Window? owner, string title, string message, Tone tone, string[] labels, int defaultChoice = 0)
    {
        var dialog = new MessageWindow(owner, title, message, tone, labels, defaultChoice);
        dialog.ShowDialog();
        return dialog.result;
    }

    private void ActionLoaded(object sender, RoutedEventArgs e)
    {
        if (sender is Button { IsDefault: true } button) button.Focus();
    }

    private void ActionClick(object sender, RoutedEventArgs e)
    {
        result = ((Choice)((Button)sender).DataContext).Index;
        DialogResult = result == 0;
    }
}
