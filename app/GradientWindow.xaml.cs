using System.Windows;
using System.Windows.Controls;

namespace PlateEditor;

public partial class GradientWindow : Window
{
    private sealed record Reference(string Well, string Role, string Composition);

    private readonly PlatePlan plan;
    private GradientZone zone;
    private Dictionary<string, decimal>[] output = [];
    private List<int> overflowing = [];

    private GradientWindow(PlatePlan plan, GradientZone initialZone)
    {
        this.plan = plan;
        zone = initialZone;
        InitializeComponent();
        Zones.ItemsSource = initialZone.IsPlate ? new[] { initialZone } : [initialZone, GradientZone.Entire(plan.Support)];
        Zones.SelectedIndex = 0;
    }

    public static bool Show(Window owner, PlatePlan plan, GradientZone initialZone,
        out GradientZone zone, out Dictionary<string, decimal>[] output)
    {
        var dialog = new GradientWindow(plan, initialZone) { Owner = owner };
        bool accepted = dialog.ShowDialog() == true;
        zone = dialog.zone;
        output = dialog.output;
        return accepted;
    }

    private void ZoneChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Zones.SelectedItem is not GradientZone selectedZone) return;
        zone = selectedZone;
        int[] references = zone.References;
        bool hasReference = references.Any(i => plan.Total(i) > 0);
        output = PlateOperations.Gradient(plan, zone);
        overflowing = zone.Wells.Where(i => output[i].Values.Sum() > plan.Capacity).ToList();
        int replaced = zone.Wells.Count(i => !references.Contains(i) && plan.Total(i) > 0);
        bool over = overflowing.Count > 0;

        DescriptionText.Text = $"Zone de {zone.Rows} × {zone.Columns} puits. Les volumes varient entre les puits de référence. Les valeurs sont arrondies au dixième et les valeurs négatives sont ramenées à zéro.";
        References.ItemsSource = references.Select(i => new Reference(
            plan.Id(i),
            i == zone.TopLeft ? "Départ" : i == zone.TopRight ? "Fin de ligne" : "Fin de colonne",
            plan.Total(i) == 0 ? "Vide" : string.Join(" · ", plan.Deposits(i)
                .Select(d => $"{d.Reagent.Name} {PlatePlan.Show(d.Volume)} µL")))).ToList();
        SummaryBox.Background = Dialogs.Brush(!hasReference ? "WarningSoft" : over ? "DangerSoft" : "AccentSoft");
        Summary.Text = !hasReference ? "Saisissez les volumes des puits de référence avant de lancer le dégradé."
            : over ? $"{plan.OverflowMessage(overflowing.Count)}. L’ajustement proportionnel ramènera ces puits à {plan.CapacityLabel}."
            : "Aucun dépassement.";
        if (hasReference && replaced > 0)
            Summary.Text += replaced == 1 ? "\nUn autre puits rempli sera remplacé." : $"\n{replaced} autres puits remplis seront remplacés.";
        Apply.Content = over ? "Ajuster et appliquer" : "Appliquer";
        Apply.IsEnabled = hasReference;
    }

    private void ApplyClick(object sender, RoutedEventArgs e)
    {
        foreach (int index in overflowing) PlateOperations.Fit(output[index], plan.Slots, plan.Capacity);
        DialogResult = true;
    }
}
