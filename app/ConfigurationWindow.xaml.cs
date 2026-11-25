using System.Windows;

namespace PlateEditor;

public partial class ConfigurationWindow : Window
{
    public ConfigurationWindow(Window owner)
    {
        InitializeComponent();
        Owner = owner;
        Width = Math.Min(Width, SystemParameters.WorkArea.Width);
        MaxHeight = SystemParameters.WorkArea.Height - 24;
    }
}
