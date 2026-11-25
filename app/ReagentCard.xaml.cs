using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PlateEditor;

public partial class ReagentCard : UserControl
{
    private sealed record Preset(string Hex, Brush Brush);

    public ReagentCard()
    {
        InitializeComponent();
        PaletteChoices.ItemsSource = ((string[])FindResource("ReagentPalette"))
            .Select(hex => new Preset(hex, Dialogs.Solid(hex))).ToArray();
    }

    private void ChooseColor(object sender, RoutedEventArgs e) => Rgb.Text = ((Preset)((Button)sender).DataContext).Hex;
}
