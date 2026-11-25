using System.Windows;
using System.Windows.Documents;

namespace PlateEditor;

public partial class PrintWindow : Window
{
    private PrintWindow(FlowDocument document)
    {
        InitializeComponent();
        Width = Math.Min(Width, SystemParameters.WorkArea.Width);
        Height = Math.Min(850, SystemParameters.WorkArea.Height - 24);
        Reader.Document = document;
    }

    public static bool Show(Window owner, FlowDocument document) =>
        new PrintWindow(document) { Owner = owner }.ShowDialog() == true;

    private void PrintClick(object sender, RoutedEventArgs e) => Reader.Print();
}
