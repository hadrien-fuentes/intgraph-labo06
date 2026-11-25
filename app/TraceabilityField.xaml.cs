using System.Windows.Controls;

namespace PlateEditor;

public partial class TraceabilityField : UserControl
{
    public TraceabilityField(string key, string value)
    {
        InitializeComponent();
        FieldName.Text = key;
        FieldValue.Text = value;
    }
}
