using Microsoft.Win32;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace PlateEditor;

public partial class MainWindow
{
    private List<int> FilledWells() => Enumerable.Range(0, plan.WellCount).Where(i => plan.Total(i) > 0).ToList();
    private string Conformity(int i) => plan.Total(i) > plan.Capacity ? "! Dépassement" : "Conforme";

    private void ListClick(object sender, RoutedEventArgs e)
    {
        var reagents = plan.Reagents.ToList();
        var rows = FilledWells().Select(i => new RecapRow(i, plan.Id(i),
            reagents.Select(r => plan.Wells[i].TryGetValue(r.Name, out var volume) ? (decimal?)volume : null).ToArray(),
            plan.Total(i), Conformity(i), plan.Total(i) > plan.Capacity)).ToList();
        var totals = plan.ReagentTotals().Select(t => new RecapReagent(
            $"{t.Reagent.Position} · {t.Reagent.Name}",
            $"{PlatePlan.Show(t.Total)} µL dans {t.Wells} puits",
            Dialogs.Solid(t.Reagent.FileColor))).ToList();
        if (RecapWindow.Show(this, reagents, rows, totals, () => CsvClick(this, new()), index => SelectRange([index])))
        {
            PlateHost.Focus();
            RevealWell(anchor);
        }
    }

    private void CsvClick(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { Filter = "CSV pour Excel (*.csv)|*.csv", AddExtension = true, FileName = System.IO.Path.ChangeExtension(plan.Path is null ? "plan.hts" : System.IO.Path.GetFileName(plan.Path), ".csv") };
        if (dialog.ShowDialog(Dialogs.ActiveWindow()) != true) return;
        static string Quote(string s) => s.IndexOfAny([',', '"', '\r', '\n']) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
        try
        {
            var lines = new List<string> { "Puits,Position,Réactif,Volume (µL)" };
            for (int i = 0; i < plan.WellCount; i++)
                lines.AddRange(plan.Deposits(i).Select(d => $"{Quote(plan.Id(i))},{d.Reagent.Position},{Quote(d.Reagent.Name)},{PlatePlan.Volume(d.Volume)}"));
            File.WriteAllLines(dialog.FileName, lines, new UTF8Encoding(true));
            Notify($"CSV exporté · {lines.Count - 1} lignes");
        }
        catch (Exception ex) { Dialogs.Error($"L’export CSV a échoué.\n\n{ex.Message}"); }
    }

    // ---------- Printable sheet ----------

    private void PrintClick(object sender, RoutedEventArgs e) =>
        PrintWindow.Show(this, BuildSheet(MixedRadio.IsChecked == true));

    private FlowDocument BuildSheet(bool mixed)
    {
        var doc = new FlowDocument
        {
            PageWidth = 794, PageHeight = 1123, PagePadding = new Thickness(48), ColumnWidth = 2000,
            FontFamily = (FontFamily)FindResource("BodyFont"), FontSize = 11.5,
            Foreground = Dialogs.Brush("Ink"), Background = Dialogs.Brush("Surface")
        };
        Typography.SetNumeralAlignment(doc, FontNumeralAlignment.Tabular);
        var filled = FilledWells();
        int over = plan.OverflowWells().Count;
        doc.Blocks.Add(new BlockUIContainer(new Border
        {
            BorderBrush = Dialogs.Brush("Accent"),
            BorderThickness = new Thickness(0, 0, 0, 96.0 / 25.4),
            Padding = new Thickness(0, 0, 0, 8),
            Child = new Image
            {
                Source = (ImageSource)FindResource("NexLabLogo"),
                Width = 152,
                HorizontalAlignment = HorizontalAlignment.Left
            }
        }) { Margin = new Thickness(0, 0, 0, 12) });
        doc.Blocks.Add(new Paragraph(new Run($"Plan de criblage — {FileName}"))
        {
            FontFamily = (FontFamily)FindResource("DisplayFont"), FontSize = 20,
            FontWeight = FontWeights.SemiBold, Margin = new Thickness(0)
        });
        doc.Blocks.Add(new Paragraph(new Run($"Imprimé le {DateTime.Now:dd.MM.yyyy à HH:mm} · {filled.Count} puits remplis · {over} en dépassement · capacité {plan.CapacityLabel} par puits")) { Foreground = Dialogs.Brush("MutedInk"), Margin = new Thickness(0, 2, 0, 10) });

        doc.Blocks.Add(Heading($"{plan.Support.Name} · {plan.Machine.Name}"));
        doc.Blocks.Add(new BlockUIContainer(PlateImage(mixed)));

        doc.Blocks.Add(Heading("Légende"));
        var states = new WrapPanel();
        foreach (var (volume, label) in new[] { (0m, "Vide"), (plan.Capacity, "Rempli"), (plan.Capacity + 0.1m, $"Dépassement ! (> {plan.CapacityLabel})") })
        {
            states.Children.Add(WellVisual.Sample(plan, volume, 26, mixed));
            states.Children.Add(new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 18, 0), FontSize = 11.5 });
        }
        doc.Blocks.Add(new BlockUIContainer(states));
        var reagentTable = SheetTable(40, 130, 420);
        reagentTable.RowGroups[0].Rows.Add(SheetRow(true, "", "Réactif", "Description"));
        foreach (var r in plan.Reagents) reagentTable.RowGroups[0].Rows.Add(SheetRow(false, ColorRun(r.FileColor), r.Name, r.Description));
        doc.Blocks.Add(reagentTable);

        // Each slot shows the reagent to install and the quantity to prepare in its beaker (requirements 50.10.15 and 50.10.20).
        doc.Blocks.Add(Heading("Configuration à installer et quantités à préparer"));
        int layoutColumns = plan.Machine.LayoutColumns;
        var config = SheetTable(Enumerable.Repeat(698d / layoutColumns, layoutColumns).ToArray());
        var totals = plan.ReagentTotals().ToDictionary(t => t.Reagent.Position, t => (t.Wells, t.Total));
        Inline Slot(int position)
        {
            if (position == 0) return new Run();
            int i = position - 1;
            if (plan.Slots[i] is not Reagent r) return new Run($"{i + 1}.  — libre —") { Foreground = Dialogs.Brush("MutedInk") };
            var (wells, total) = totals[r.Position];
            var span = new Span();
            span.Inlines.Add(new Run($"{i + 1}.  "));
            span.Inlines.Add(ColorRun(r.FileColor));
            span.Inlines.Add(new Run($" {r.Name}") { FontWeight = FontWeights.SemiBold });
            if (!string.IsNullOrWhiteSpace(r.Description)) span.Inlines.Add(new Run($" — {r.Description}"));
            span.Inlines.Add(new Run($"  ({r.Rgb})") { Foreground = Dialogs.Brush("MutedInk") });
            span.Inlines.Add(new LineBreak());
            span.Inlines.Add(new Run($"      À préparer : {PlatePlan.Show(total)} µL pour {wells} puits") { FontWeight = FontWeights.SemiBold });
            return span;
        }
        foreach (var positions in plan.Machine.Layout.Chunk(layoutColumns))
        {
            var row = SheetRow(false, positions.Select(Slot).ToArray());
            for (int column = 0; column < positions.Length; column++)
            {
                int position = positions[column];
                if (position == 0) continue;
                var cell = row.Cells[column];
                if (plan.Slots[position - 1] is null)
                    cell.Background = Dialogs.Brush("AppBackground");
                else
                {
                    cell.BorderBrush = Dialogs.Brush("Accent");
                    cell.BorderThickness = new Thickness(2, 0, 0, 0);
                }
            }
            config.RowGroups[0].Rows.Add(row);
        }
        doc.Blocks.Add(config);
        doc.Blocks.Add(new Paragraph(new Run("Quantités : volumes exacts déposés sur la plaque, sans volume mort ni marge de préparation.")) { Foreground = Dialogs.Brush("MutedInk"), FontSize = 10, Margin = new Thickness(0, 4, 0, 0) });

        doc.Blocks.Add(Heading("Puits remplis"));
        if (filled.Count == 0) doc.Blocks.Add(new Paragraph(new Run("Aucun puits rempli.")));
        else
        {
            var list = SheetTable(50, 430, 90, 120);
            list.RowGroups[0].Rows.Add(SheetRow(true, "Puits", "Réactifs (µL)", "Total (µL)", "Statut"));
            foreach (int i in filled)
                list.RowGroups[0].Rows.Add(SheetRow(false, plan.Id(i), string.Join(" · ", plan.Deposits(i).Select(d => $"{d.Reagent.Name} {PlatePlan.Show(d.Volume)}")), PlatePlan.Show(plan.Total(i)), Conformity(i)));
            doc.Blocks.Add(list);
        }
        return doc;
    }

    private UIElement PlateImage(bool mixed)
    {
        if (!plan.Support.IsRectangle)
        {
            var map = new SupportPanel
            {
                Profile = plan.Support, Width = 640, Height = Math.Min(640, 640 * plan.Support.LayoutHeight / plan.Support.LayoutWidth),
                HorizontalAlignment = HorizontalAlignment.Left
            };
            for (int i = 0; i < plan.WellCount; i++)
                map.Children.Add(new WellVisual { Plan = plan, Index = i, Mixed = mixed, Label = plan.Id(i) });
            return map;
        }
        const double header = 28;
        double cell = Math.Min(50, (698 - header) / plan.Support.Columns);
        var grid = new Grid { Width = header + plan.Support.Columns * cell, Height = header + plan.Support.Rows * cell, HorizontalAlignment = HorizontalAlignment.Left };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(header) });
        for (int c = 0; c < plan.Support.Columns; c++) grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(cell) });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(header) });
        for (int r = 0; r < plan.Support.Rows; r++) grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(cell) });
        TextBlock Label(string text) => new() { Text = text, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, FontSize = 12 };
        for (int c = 0; c < plan.Support.Columns; c++) { var l = Label(plan.Support.ColumnLabels[c]); Grid.SetColumn(l, c + 1); grid.Children.Add(l); }
        for (int r = 0; r < plan.Support.Rows; r++) { var l = Label(plan.Support.RowLabels[r]); Grid.SetRow(l, r + 1); grid.Children.Add(l); }
        for (int i = 0; i < plan.WellCount; i++)
        {
            var well = new WellVisual { Plan = plan, Index = i, Mixed = mixed };
            Grid.SetColumn(well, i % plan.Support.Columns + 1); Grid.SetRow(well, i / plan.Support.Columns + 1); grid.Children.Add(well);
        }
        return grid;
    }

    private static Paragraph Heading(string text) => new(new Run(text)) { FontSize = 14, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 16, 0, 6) };
    private static Run ColorRun(string color) => new("■") { Foreground = Dialogs.Solid(color), FontSize = 14 };
    private static Table SheetTable(params double[] widths)
    {
        var table = new Table { CellSpacing = 0, BorderBrush = Dialogs.Brush("Line"), BorderThickness = new Thickness(0, 0, 0, 1) };
        foreach (double w in widths) table.Columns.Add(new TableColumn { Width = new GridLength(w) });
        table.RowGroups.Add(new TableRowGroup());
        return table;
    }
    private static TableRow SheetRow(bool header, params object[] cells)
    {
        var row = new TableRow { Background = header ? Dialogs.Brush("AccentSoft") : Dialogs.Brush("Surface") };
        foreach (var content in cells)
        {
            var paragraph = content is Inline inline ? new Paragraph(inline) : new Paragraph(new Run((string)content));
            paragraph.Margin = new Thickness(6, 3, 6, 3);
            if (header) paragraph.FontWeight = FontWeights.SemiBold;
            row.Cells.Add(new TableCell(paragraph) { BorderBrush = Dialogs.Brush("Line"), BorderThickness = new Thickness(0, 1, 0, 0) });
        }
        return row;
    }
}
