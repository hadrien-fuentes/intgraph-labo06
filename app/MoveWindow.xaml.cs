using System.Windows;

namespace PlateEditor;

public partial class MoveWindow : Window
{
    private readonly PlatePlan plan;
    private readonly Func<int, Action<string>, bool> move;

    private MoveWindow(PlatePlan plan, string description, Func<int, Action<string>, bool> move)
    {
        this.plan = plan;
        this.move = move;
        InitializeComponent();
        DescriptionText.Text = description;
        Loaded += (_, _) => Destination.Focus();
    }

    public static bool Show(Window owner, PlatePlan plan, string description, Func<int, Action<string>, bool> move) =>
        new MoveWindow(plan, description, move) { Owner = owner }.ShowDialog() == true;

    private void MoveClick(object sender, RoutedEventArgs e)
    {
        int index;
        string id = Destination.Text.Trim();
        if (plan.Support == ProfileCatalog.HistoricalSupport) id = id.ToUpperInvariant();
        try { index = plan.Index(id); }
        catch (InvalidDataException)
        {
            ErrorText.Text = $"Indiquez un puits de {plan.Id(0)} à {plan.Id(plan.WellCount - 1)}.";
            return;
        }

        ErrorText.Text = "";
        if (move(index, message => ErrorText.Text = message)) DialogResult = true;
    }
}
