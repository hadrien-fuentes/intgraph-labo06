using System.Windows;
using System.Windows.Controls;

namespace PlateEditor;

public partial class NewPlanWindow : Window
{
    private readonly Func<MachineProfile, int> defaultReagentCount;

    private NewPlanWindow(PlatePlan current, Func<MachineProfile, int> defaultReagentCount)
    {
        this.defaultReagentCount = defaultReagentCount;
        InitializeComponent();
        MaxHeight = SystemParameters.WorkArea.Height - 24;
        var catalog = ProfileCatalog.Bundled;
        Supports.ItemsSource = catalog.Supports.OrderBy(s => s.Geometry).ThenBy(s => s.Positions.Count).ToArray();
        Machines.ItemsSource = catalog.Machines.OrderBy(machine => machine.SlotCount).ToArray();
        Supports.SelectedItem = current.Support;
        if (Supports.SelectedIndex < 0) Supports.SelectedIndex = 0;
        Machines.SelectedItem = current.Machine;
        if (Machines.SelectedIndex < 0) Machines.SelectedIndex = 0;
    }

    public static PlatePlan? Choose(Window owner, PlatePlan current, Func<MachineProfile, int> defaultReagentCount)
    {
        var dialog = new NewPlanWindow(current, defaultReagentCount) { Owner = owner };
        return dialog.ShowDialog() == true &&
            dialog.Supports.SelectedItem is SupportProfile support && dialog.Machines.SelectedItem is MachineProfile machine
            ? new PlatePlan(support, machine) : null;
    }

    private void SupportChanged(object sender, SelectionChangedEventArgs e) => UpdateProfileDetails();

    private void MachineChanged(object sender, SelectionChangedEventArgs e) => UpdateProfileDetails();

    private void UpdateProfileDetails()
    {
        var support = Supports.SelectedItem as SupportProfile;
        var machine = Machines.SelectedItem as MachineProfile;
        CreateButton.IsEnabled = support is not null && machine is not null;
        ProfileDetails.Text = support is null ? "" : $"Capacité par position · {PlatePlan.Show(support.Capacity)} µL";
        if (machine is null) return;
        int count = defaultReagentCount(machine);
        ProfileDetails.Text += count switch
        {
            0 => "\nAucun réactif par défaut pour cette machine.",
            1 => "\n1 réactif par défaut sera chargé.",
            _ => $"\n{count} réactifs par défaut seront chargés."
        };
    }

    private void CreateClick(object sender, RoutedEventArgs e) => DialogResult = true;
}
