using System.Windows;

namespace PlateEditor;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        VersionText.Text = $"Version {typeof(App).Assembly.GetName().Version!.ToString(3)}";
    }

    public static bool Show(Window owner) => new AboutWindow { Owner = owner }.ShowDialog() == true;

    private void CloseClick(object sender, RoutedEventArgs e) => DialogResult = true;
}
