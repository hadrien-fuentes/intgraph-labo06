using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace PlateEditor;

public sealed record RecapReagent(string Label, string Quantity, Brush Swatch);

public sealed record RecapRow(int Index, string Id, decimal?[] Volumes, decimal Total, string Status, bool Over);

public partial class RecapWindow : Window
{
    private readonly Action export;
    private readonly Func<int, bool> select;

    private RecapWindow(IReadOnlyList<Reagent> reagents, IReadOnlyList<RecapRow> rows, IReadOnlyList<RecapReagent> totals, Action export, Func<int, bool> select)
    {
        this.export = export;
        this.select = select;
        InitializeComponent();
        Width = Math.Min(Width, SystemParameters.WorkArea.Width);
        MaxHeight = SystemParameters.WorkArea.Height - 24;
        WellTable.MaxHeight = Math.Max(160, MaxHeight - 230);
        Summary.Text = $"{rows.Count} puits remplis · {rows.Count(r => r.Over)} en dépassement · volumes en µL. Double-cliquez sur une ligne pour sélectionner le puits.";
        ReagentTotals.ItemsSource = totals;
        var culture = CultureInfo.GetCultureInfo("fr-FR");
        for (int k = 0; k < reagents.Count; k++)
        {
            var reagent = reagents[k];
            string path = $"Volumes[{k}]";
            WellTable.Columns.Insert(k + 1, new DataGridTextColumn
            {
                Header = $"{reagent.Position} · {reagent.Name}",
                Binding = new Binding(path) { StringFormat = "0.0", ConverterCulture = culture },
                SortMemberPath = path,
                Width = new DataGridLength(1, DataGridLengthUnitType.Star),
                ElementStyle = (Style)FindResource("NumericCell")
            });
        }
        WellTable.ItemsSource = rows;
        WellTable.Sorting += SortWells;
    }

    public static bool Show(Window owner, IReadOnlyList<Reagent> reagents, IReadOnlyList<RecapRow> rows,
        IReadOnlyList<RecapReagent> totals, Action export, Func<int, bool> select) =>
        new RecapWindow(reagents, rows, totals, export, select) { Owner = owner }.ShowDialog() == true;

    private void SortWells(object sender, DataGridSortingEventArgs e)
    {
        string path = e.Column.SortMemberPath;
        Comparison<RecapRow> compare;
        if (path.StartsWith("Volumes[", StringComparison.Ordinal))
        {
            int index = int.Parse(path.AsSpan(8, path.Length - 9), CultureInfo.InvariantCulture);
            compare = (a, b) => Nullable.Compare(a.Volumes[index], b.Volumes[index]);
        }
        else
        {
            compare = path switch
            {
                nameof(RecapRow.Total) => (a, b) => a.Total.CompareTo(b.Total),
                nameof(RecapRow.Status) => (a, b) => string.Compare(a.Status, b.Status, StringComparison.CurrentCulture),
                _ => (a, b) => a.Index.CompareTo(b.Index)
            };
        }

        e.Handled = true;
        var view = (ListCollectionView)CollectionViewSource.GetDefaultView(WellTable.ItemsSource);
        bool ascending = e.Column.SortDirection != System.ComponentModel.ListSortDirection.Ascending;
        foreach (var column in WellTable.Columns) column.SortDirection = null;
        view.CustomSort = Comparer<RecapRow>.Create((a, b) =>
        {
            int comparison = ascending ? compare(a, b) : compare(b, a);
            return comparison == 0 ? a.Index.CompareTo(b.Index) : comparison;
        });
        e.Column.SortDirection = ascending ? System.ComponentModel.ListSortDirection.Ascending : System.ComponentModel.ListSortDirection.Descending;
    }

    private void ExportClick(object sender, RoutedEventArgs e) => export();

    private void WellDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source &&
            ItemsControl.ContainerFromElement(WellTable, source) is DataGridRow { Item: RecapRow row } &&
            select(row.Index))
            DialogResult = true;
    }
}
