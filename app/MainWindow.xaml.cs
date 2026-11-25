using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace PlateEditor;

public partial class MainWindow : Window
{
    private PlatePlan plan = new();
    private Dictionary<string, Reagent?[]> localConfigurations = new(StringComparer.Ordinal);
    private Reagent?[] DefaultReagents(MachineProfile machine) => localConfigurations.TryGetValue(machine.Id, out var slots)
        ? (Reagent?[])slots.Clone() : new Reagent?[machine.SlotCount];
    /// <summary>True while machine.config is the unreadable file found at start-up: it is overwritten only after an explicit warning (20.10.110, 20.10.76).</summary>
    private bool localConfigUnreadable;
    /// <summary>Traceability fields proposed for every plan, from the ContextualDataConfig section of machine.config (requirement 40.10.67).</summary>
    private List<string> contextKeys = [];
    private readonly History history = new();
    private readonly HashSet<int> selected = [0];
    private WellVisual?[] visuals = [];
    private int anchor;
    private int? dragStart;
    private const int FitPercent = 100;
    private const int MaxZoomPercent = 250;
    private const int ZoomStep = 25;
    private int zoomPercent = FitPercent;
    private readonly DispatcherTimer feedbackTimer = new() { Interval = TimeSpan.FromSeconds(6) };
    private PlateClip? clipboard;
    private int version;          // bumped whenever the plan content is replaced or edited
    private string editorKey = "";
    private List<VolumeEntry> volumeFields = [];
    private bool HasDraft => volumeFields.Any(entry => entry.Edited);
    private sealed record PlateClip(Dictionary<string, decimal>[] Wells, int Rows, int Columns, int[] Sources, bool Cut);

    public MainWindow()
    {
        InitializeComponent();
        feedbackTimer.Tick += (_, _) => Notify("");
        Closed += (_, _) => feedbackTimer.Stop();
        VolumeRows.IsKeyboardFocusWithinChanged += (_, _) => UpdateVimStatus();
        PlateHost.IsKeyboardFocusWithinChanged += (_, _) =>
        {
            if (PlateHost.IsKeyboardFocusWithin || !vimPendingG) return;
            vimPendingG = false;
            UpdateVimStatus();
        };
        var configChanges = new List<string>();
        try
        {
            if (File.Exists(Storage.ConfigPath))
            {
                var configuration = Storage.LoadConfig(Storage.ConfigPath, configChanges);
                localConfigurations = configuration.Machines;
                contextKeys = configuration.ContextKeys;
            }
        }
        catch (Exception) { localConfigUnreadable = true; }

        plan.Slots = DefaultReagents(plan.Machine);
        plan.Context = DefaultContextFields();
        BuildPlate();
        Refresh();
        Loaded += (_, _) =>
        {
            PlateHost.Focus();
            if (localConfigUnreadable)
                Dialogs.Warning("Réactifs par défaut", "Impossible de charger les réglages enregistrés. Configurez les réactifs dans chaque plan.");
            else if (configChanges.Count > 0)
                // Requirement 20.10.30: a transparent colour read from machine.config is made opaque with a warning.
                Dialogs.Warning("Configuration par défaut corrigée",
                    "Des couleurs de réactifs ont été rendues opaques :\n" + string.Join("\n", configChanges) +
                    "\n\nLes nouveaux plans utilisent ces couleurs.");
        };

        Shortcut(Key.N, ModifierKeys.Control, () => NewClick(this, new()));
        Shortcut(Key.O, ModifierKeys.Control, () => OpenClick(this, new()));
        Shortcut(Key.S, ModifierKeys.Control, () => SaveRequested(false));
        Shortcut(Key.S, ModifierKeys.Control | ModifierKeys.Shift, () => SaveRequested(true));
        Shortcut(Key.P, ModifierKeys.Control, () => PrintClick(this, new()));
        Shortcut(Key.G, ModifierKeys.Control, () => GradientClick(this, new()), rectangularOnly: true);
        Shortcut(Key.R, ModifierKeys.Control, () => ListClick(this, new()));
        Shortcut(Key.M, ModifierKeys.Control, () => MoveClick(this, new()), rectangularOnly: true);
        Shortcut(Key.D1, ModifierKeys.Control, () => SectorsRadio.IsChecked = true);
        Shortcut(Key.D2, ModifierKeys.Control, () => MixedRadio.IsChecked = true);
        Shortcut(Key.F1, ModifierKeys.None, () => HelpClick(this, new()));
        // These keys keep their text meaning while a volume field has the focus.
        Shortcut(Key.Z, ModifierKeys.Control, Undo, plateOnly: true);
        Shortcut(Key.Y, ModifierKeys.Control, Redo, plateOnly: true);
        Shortcut(Key.C, ModifierKeys.Control, () => Copy(false), plateOnly: true);
        Shortcut(Key.X, ModifierKeys.Control, () => Copy(true), plateOnly: true, rectangularOnly: true);
        Shortcut(Key.V, ModifierKeys.Control, Paste, plateOnly: true);
        Shortcut(Key.A, ModifierKeys.Control, () => SelectAllClick(this, new()), plateOnly: true, rectangularOnly: true);
        Shortcut(Key.Delete, ModifierKeys.None, () => ClearClick(this, new()), plateOnly: true);
    }

    private void Shortcut(Key key, ModifierKeys modifiers, Action action, bool plateOnly = false, bool rectangularOnly = false)
    {
        var command = new RoutedCommand(); command.InputGestures.Add(new KeyGesture(key, modifiers));
        CommandBindings.Add(new CommandBinding(command, (_, _) => action(), (_, e) => e.CanExecute = (!plateOnly || Keyboard.FocusedElement is not TextBoxBase) && (!rectangularOnly || plan.Support.IsRectangle)));
    }

    // ---------- Plate ----------

    private sealed record PlateHeader(string Label, string Tooltip, int[] Indices);

    private void BuildPlate()
    {
        var support = plan.Support;
        visuals = new WellVisual?[plan.WellCount];
        RectangularPlate.Visibility = support.IsRectangle ? Visibility.Visible : Visibility.Collapsed;
        PlateMap.Visibility = support.IsRectangle ? Visibility.Collapsed : Visibility.Visible;
        CutButton.IsEnabled = CutMenu.IsEnabled = MoveButton.IsEnabled = MoveMenu.IsEnabled =
            GradientButton.IsEnabled = GradientMenu.IsEnabled = SelectAllMenu.IsEnabled = support.IsRectangle;
        PlateGrid.Tag = PlateMap.Tag = support;
        if (support.IsRectangle)
        {
            ColumnHeaders.ItemsSource = support.ColumnLabels.Select((label, col) => new PlateHeader(label,
                $"Sélectionner la colonne {label}", Enumerable.Range(0, support.Rows).Select(row => row * support.Columns + col).ToArray())).ToArray();
            RowHeaders.ItemsSource = support.RowLabels.Select((label, row) => new PlateHeader(label,
                $"Sélectionner la ligne {label}", Enumerable.Range(row * support.Columns, support.Columns).ToArray())).ToArray();
        }
        PlateGrid.ItemsSource = support.IsRectangle ? Enumerable.Range(0, plan.WellCount).ToArray() : null;
        PlateMap.ItemsSource = support.IsRectangle ? null : Enumerable.Range(0, plan.WellCount).ToArray();
        SectorsRadio.ToolTip = $"Parts proportionnelles à la capacité ({plan.CapacityLabel}). En cas de dépassement, elles représentent le volume réel (Ctrl+1).";
        BuildLegend();
        CommandManager.InvalidateRequerySuggested();
    }

    private void HeaderClick(object sender, RoutedEventArgs e)
    {
        PlateHost.Focus();
        SelectHeader(((PlateHeader)((Button)sender).DataContext).Indices);
    }

    private void WellLoaded(object sender, RoutedEventArgs e)
    {
        var well = (WellVisual)sender;
        well.Index = (int)well.DataContext;
        visuals[well.Index] = well;
        RefreshWell(well, MixedRadio.IsChecked == true);
    }

    private void WellMouseDown(object sender, MouseButtonEventArgs e)
    {
        var well = (WellVisual)sender;
        int index = well.Index;
        e.Handled = true;
        if (e.ClickCount == 2) { FocusEditor(); return; }
        PlateHost.Focus();
        var modifiers = Keyboard.Modifiers;
        if (plan.Support.IsRectangle && modifiers.HasFlag(ModifierKeys.Shift))
        {
            if (!SelectRectangle(anchor, index)) return;
        }
        else if (modifiers.HasFlag(ModifierKeys.Control))
        {
            var indices = selected.Contains(index) && selected.Count > 1 ? selected.Where(i => i != index) : selected.Append(index).Distinct();
            if (SelectRange(indices))
            {
                anchor = index;
                ResetVimSelectionAt(index);
            }
            return;
        }
        else if (!SelectRange([index])) return;
        ResetVimSelectionAt(index);

        if (!plan.Support.IsRectangle) return;
        dragStart = anchor;
        well.CaptureMouse();
    }

    private void WellMouseMove(object sender, MouseEventArgs e)
    {
        if (dragStart is not int start || e.LeftButton != MouseButtonState.Pressed) return;
        var point = e.GetPosition(PlateGrid);
        int col = Math.Clamp((int)(point.X * plan.Support.Columns / PlateGrid.ActualWidth), 0, plan.Support.Columns - 1);
        int row = Math.Clamp((int)(point.Y * plan.Support.Rows / PlateGrid.ActualHeight), 0, plan.Support.Rows - 1);
        int destination = row * plan.Support.Columns + col;
        if (!SelectRectangle(start, destination))
            ((WellVisual)sender).ReleaseMouseCapture();
        else if (VimEnabled) SetVimCursor(destination);
    }

    private void WellMouseUp(object sender, MouseButtonEventArgs e)
    {
        dragStart = null;
        ((WellVisual)sender).ReleaseMouseCapture();
    }

    private void WellCaptureLost(object sender, MouseEventArgs e) => dragStart = null;

    private void BuildLegend()
    {
        EmptySample.Content = WellVisual.Sample(plan, 0, 30);
        FilledSample.Content = WellVisual.Sample(plan, plan.Capacity, 30);
        OverflowSample.Content = WellVisual.Sample(plan, plan.Capacity + 0.1m, 30);
    }

    private void ViewportSizeChanged(object sender, SizeChangedEventArgs e) => SizePlate();

    private void SizePlate()
    {
        if (zoomPercent == FitPercent)
        {
            PlateHost.Width = double.NaN;
            PlateHost.Height = double.NaN;
            return;
        }

        double scale = zoomPercent / 100.0;
        PlateHost.Width = ViewportFrame.ActualWidth * scale;
        PlateHost.Height = ViewportFrame.ActualHeight * scale;
    }

    private void ZoomInClick(object sender, RoutedEventArgs e) => ZoomFromButton(zoomPercent + ZoomStep);
    private void ZoomOutClick(object sender, RoutedEventArgs e) => ZoomFromButton(zoomPercent - ZoomStep);
    private void FitZoomClick(object sender, RoutedEventArgs e) => ZoomFromButton(FitPercent);

    private void ZoomFromButton(int percent)
    {
        PlateHost.Focus();
        SetZoom(percent);
    }

    private void PlateMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (!Keyboard.Modifiers.HasFlag(ModifierKeys.Control)) return;
        e.Handled = true;
        SetZoom(zoomPercent + Math.Sign(e.Delta) * ZoomStep, e.GetPosition(PlateViewport));
    }

    private void SetZoom(int percent, Point? focus = null)
    {
        int next = Math.Clamp(percent, FitPercent, MaxZoomPercent);
        if (next == zoomPercent) return;

        var point = focus ?? new Point(PlateViewport.ViewportWidth / 2, PlateViewport.ViewportHeight / 2);
        double ratio = (double)next / zoomPercent;
        double left = (PlateViewport.HorizontalOffset + point.X) * ratio - point.X;
        double top = (PlateViewport.VerticalOffset + point.Y) * ratio - point.Y;
        zoomPercent = next;
        var scrollBars = next == FitPercent ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto;
        PlateViewport.HorizontalScrollBarVisibility = PlateViewport.VerticalScrollBarVisibility = scrollBars;
        SizePlate();
        PlateViewport.UpdateLayout();
        PlateViewport.ScrollToHorizontalOffset(next == FitPercent ? 0 : left);
        PlateViewport.ScrollToVerticalOffset(next == FitPercent ? 0 : top);
        ZoomLevel.Text = $"{zoomPercent} %";
        ZoomOut.IsEnabled = FitZoom.IsEnabled = next > FitPercent;
        ZoomIn.IsEnabled = next < MaxZoomPercent;
    }

    private void RevealWell(int index)
    {
        if (zoomPercent > FitPercent) visuals[index]?.BringIntoView();
    }

    private void SelectHeader(IEnumerable<int> indices)
    {
        if (SelectRange(Keyboard.Modifiers.HasFlag(ModifierKeys.Control) ? selected.Union(indices) : indices))
            ResetVimSelectionAt(selected.Min());
    }
    private bool SelectRange(IEnumerable<int> indices)
    {
        var list = indices.ToList();
        if (list.Count == 0 || (!selected.SetEquals(list) && !ConfirmDraft())) return false;
        if (selected.SetEquals(list)) return true;
        selected.Clear(); foreach (int i in list) selected.Add(i);
        if (list.Count == 1)
        {
            anchor = list[0];
            if (!VimSelecting) vimCursor = anchor;
        }
        Refresh();
        return true;
    }
    private bool SelectRectangle(int a, int b)
    {
        int r1 = Math.Min(a / plan.Support.Columns, b / plan.Support.Columns), r2 = Math.Max(a / plan.Support.Columns, b / plan.Support.Columns), c1 = Math.Min(a % plan.Support.Columns, b % plan.Support.Columns), c2 = Math.Max(a % plan.Support.Columns, b % plan.Support.Columns);
        return SelectRange(Enumerable.Range(r1, r2 - r1 + 1)
            .SelectMany(r => Enumerable.Range(c1, c2 - c1 + 1).Select(c => r * plan.Support.Columns + c)));
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        if (e.Handled || !PlateHost.IsKeyboardFocusWithin) return;
        if (VimEnabled && HandleVimPlateKey(e.Key))
        {
            e.Handled = true;
            return;
        }
        int dr = e.Key switch { Key.Up => -1, Key.Down => 1, _ => 0 }, dc = e.Key switch { Key.Left => -1, Key.Right => 1, _ => 0 };
        if (dr != 0 || dc != 0)
        {
            // Move the selection before the scroll viewer handles the arrows.
            e.Handled = true;
            bool extend = plan.Support.IsRectangle && Keyboard.Modifiers.HasFlag(ModifierKeys.Shift);
            if (VimEnabled)
            {
                vimPendingG = false;
                if (VimSelecting || !extend)
                {
                    StepVim(dr, dc);
                    UpdateVimStatus();
                    return;
                }
            }
            // Arrow keys move like in Excel; Shift extends the rectangle from the anchor.
            int cursor = extend ? SelectionCorner() : anchor;
            int nextCell = PlateOperations.StepPosition(plan.Support, cursor, dr, dc);
            if (extend ? SelectRectangle(anchor, nextCell) : SelectRange([nextCell]))
            {
                if (VimEnabled) SetVimCursor(nextCell);
                RevealWell(nextCell);
            }
        }
        else if (e.Key is Key.Enter or Key.F2)
        {
            vimPendingG = false;
            FocusEditor();
            UpdateVimStatus();
            e.Handled = true;
        }
    }
    /// <summary>Corner of the selection opposite to the anchor.</summary>
    private int SelectionCorner()
    {
        int r = selected.Min() / plan.Support.Columns == anchor / plan.Support.Columns ? selected.Max() / plan.Support.Columns : selected.Min() / plan.Support.Columns;
        int c = selected.Min(i => i % plan.Support.Columns) == anchor % plan.Support.Columns ? selected.Max(i => i % plan.Support.Columns) : selected.Min(i => i % plan.Support.Columns);
        return r * plan.Support.Columns + c;
    }

    // ---------- Display ----------

    private string FileName => plan.Path is null ? "Sans titre" : System.IO.Path.GetFileName(plan.Path);

    private void Refresh()
    {
        string dirtyMark = plan.Dirty ? " *" : "";
        Title = plan.Path is null
            ? $"NexLab — {plan.Support.Name}{dirtyMark}"
            : $"NexLab — {FileName}{dirtyMark} — {plan.Support.Name}";
        PlateTitle.Text = plan.Path is null ? plan.Support.Name : $"{plan.Support.Name} · {FileName}";
        PlateTitle.ToolTip = $"{PlateTitle.Text} · {plan.Machine.Name}";
        bool mixed = MixedRadio.IsChecked == true;
        SectorsMenu.IsChecked = !mixed; MixedMenu.IsChecked = mixed;
        foreach (var well in visuals)
            if (well is not null) RefreshWell(well, mixed);
        RefreshSelection();
        RefreshReagents();

        int filled = Enumerable.Range(0, plan.WellCount).Count(i => plan.Total(i) > 0), over = plan.OverflowWells().Count;
        FilledCount.Text = $"{filled} / {plan.WellCount} rempli{(filled > 1 ? "s" : "")}";
        OverflowCount.Text = over > 0 ? $"{over} en dépassement" : "Aucun dépassement";
        OverflowCount.Foreground = Dialogs.Brush(over > 0 ? "Danger" : "MutedInk");

        UndoButton.IsEnabled = UndoMenu.IsEnabled = history.CanUndo;
        RedoButton.IsEnabled = RedoMenu.IsEnabled = history.CanRedo;
        PasteButton.IsEnabled = PasteMenu.IsEnabled = clipboard is not null;
        UpdateVimStatus();
    }

    private void RefreshWell(WellVisual well, bool mixed)
    {
        well.Plan = plan;
        well.Selected = selected.Contains(well.Index);
        well.VimCursor = VimEnabled && well.Index == vimCursor;
        well.Mixed = mixed;
        well.Label = plan.Support.IsRectangle ? null : plan.Id(well.Index);
        well.ToolTip = WellTooltip(well.Index);
        well.InvalidateVisual();
    }

    private void Notify(string message)
    {
        feedbackTimer.Stop();
        ActionFeedback.Text = message;
        if (message.Length > 0) feedbackTimer.Start();
    }

    private string WellTooltip(int index)
    {
        var lines = plan.Deposits(index).Select(d => $"{d.Reagent.Name} : {PlatePlan.Show(d.Volume)} µL").ToList();
        string head = $"{plan.Id(index)} — {StateLabel(index)}";
        return lines.Count == 0 ? head : $"{head}\n{string.Join("\n", lines)}\nTotal : {PlatePlan.Show(plan.Total(index))} / {plan.CapacityLabel}";
    }
    private string StateLabel(int index) => plan.Status(index) switch { "Vide" => "vide", "Rempli" => "rempli", _ => "dépassement" };

    private string Describe(IReadOnlyCollection<int> wells)
    {
        if (wells.Count == 1) return plan.Id(wells.First());
        if (wells.Count == plan.WellCount) return "Tout le support";
        if (plan.Support.IsRectangle && IsRectangle(wells, out int row, out int col, out int rows, out int cols))
            return rows == 1 && cols == plan.Support.Columns ? $"Ligne {plan.Support.RowLabels[row]}" : rows == plan.Support.Rows && cols == 1 ? $"Colonne {plan.Support.ColumnLabels[col]}" : $"{plan.Id(wells.Min())} → {plan.Id((row + rows - 1) * plan.Support.Columns + col + cols - 1)}";
        return "Sélection multiple";
    }

    private void RefreshSelection()
    {
        int first = selected.Min();
        int filled = selected.Count(i => plan.Total(i) > 0), over = selected.Count(i => plan.Total(i) > plan.Capacity);
        if (selected.Count == 1)
        {
            string label = plan.Support.Geometry == SupportGeometry.Rotor ? "Position" : "Puits";
            SelectionTitle.Text = $"{label} {plan.Id(first)}";
            SelectionSubtitle.Text = "";
        }
        else
        {
            string label = plan.Support.Geometry == SupportGeometry.Rotor ? "positions" : "puits";
            SelectionTitle.Text = $"{selected.Count} {label}";
            SelectionSubtitle.Text = Describe(selected);
        }
        SelectionSubtitle.Visibility = selected.Count > 1 ? Visibility.Visible : Visibility.Collapsed;
        StateChip.Visibility = selected.Count == 1 || over > 0 ? Visibility.Visible : Visibility.Collapsed;
        string state = selected.Count == 1 ? plan.Status(first) : over > 0 ? "Dépassement" : filled > 0 ? "Rempli" : "Vide";
        StateChipText.Text = state == "Dépassement" ? "! Dépassement" : state == "Rempli" ? "Rempli" : "Vide";
        StateChip.Background = Dialogs.Brush(state == "Dépassement" ? "DangerSoft" : state == "Rempli" ? "AccentSoft" : "AppBackground");
        StateChipText.Foreground = Dialogs.Brush(state == "Dépassement" ? "Danger" : state == "Rempli" ? "Accent" : "MutedInk");

        string key = $"{version}|{string.Join(",", selected.Order())}";
        if (key != editorKey) { editorKey = key; BuildEditor(); }
    }

    private static bool SameComposition(IReadOnlyDictionary<string, decimal> a, IReadOnlyDictionary<string, decimal> b) =>
        a.Count == b.Count && a.All(x => b.TryGetValue(x.Key, out var v) && v == x.Value);

    private void BuildEditor()
    {
        var reagents = plan.Reagents.ToList();
        NoReagentPanel.Visibility = reagents.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        EditorPanel.Visibility = reagents.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        var reference = plan.Wells[selected.Min()];
        bool same = selected.All(i => SameComposition(plan.Wells[i], reference));
        MixedHint.Visibility = same ? Visibility.Collapsed : Visibility.Visible;
        MixedHintText.Text = "Les volumes saisis remplaceront ceux de la sélection.";
        volumeFields = reagents.Select(r => new VolumeEntry(r, plan.Capacity,
            same && reference.TryGetValue(r.Name, out var value) ? PlatePlan.Show(value) : "")).ToList();
        foreach (var field in volumeFields)
            field.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(VolumeEntry.Text)) UpdateTotal(); };
        VolumeRows.ItemsSource = volumeFields;
        VolumeScroll.ScrollToTop();
        UpdateTotal();
    }

    private void UpdateTotal()
    {
        var values = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        decimal total = 0;
        string? error = null;
        foreach (var field in volumeFields)
        {
            try
            {
                var volume = field.Volume;
                total += volume;
                values.Add(field.Name, volume);
            }
            catch (Exception ex) when (ex is OverflowException or InvalidDataException)
            {
                error ??= ex is InvalidDataException ? ex.Message : $"Le total dépasse {plan.CapacityLabel}.";
            }
        }

        bool over = total > plan.Capacity;
        if (over) error ??= $"Le total dépasse {plan.CapacityLabel}.";
        ApplyButton.IsEnabled = error is null;
        DraftNotice.Visibility = HasDraft ? Visibility.Visible : Visibility.Collapsed;
        ShowEditorError(HasDraft ? error ?? "" : "");
        EditorTotal.Text = values.Count != volumeFields.Count ? "Saisie invalide" : $"{PlatePlan.Show(total)} / {plan.CapacityLabel}";
        EditorTotal.Foreground = Dialogs.Brush(error is null ? "Ink" : "Danger");
        double ratio = (double)Math.Min(total / plan.Capacity, 1);
        TotalBar.ColumnDefinitions[0].Width = new GridLength(ratio, GridUnitType.Star);
        TotalBar.ColumnDefinitions[1].Width = new GridLength(1 - ratio, GridUnitType.Star);
        TotalFill.Background = Dialogs.Brush(over ? "Danger" : "Accent");
        // Existing over-capacity compositions can still be previewed when the inputs fit in decimal.
        var (r, g, b) = values.Count == volumeFields.Count
            ? plan.MixedColor(plan.Reagents.Select(reagent => (reagent, values[reagent.Name])), total)
            : PlatePlan.MixBackground;
        MixPreview.Background = new SolidColorBrush(Color.FromRgb(r, g, b));
    }

    private void VolumeFocused(object sender, KeyboardFocusChangedEventArgs e)
    {
        var box = (TextBox)sender;
        box.SelectAll();
        box.BringIntoView();
    }

    private void VolumeMouseDown(object sender, MouseButtonEventArgs e)
    {
        var box = (TextBox)sender;
        if (box.IsKeyboardFocusWithin) return;
        box.Focus();
        e.Handled = true;
    }

    private void VolumeKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Enter:
                ApplyEditor(advance: !Keyboard.Modifiers.HasFlag(ModifierKeys.Shift));
                break;
            case Key.Escape:
                BuildEditor();
                PlateHost.Focus();
                break;
            case Key.Up:
            case Key.Down:
                var field = (VolumeEntry)((TextBox)sender).DataContext;
                int index = volumeFields.IndexOf(field) + (e.Key == Key.Down ? 1 : -1);
                FindVolumeBox(index)?.Focus();
                break;
            default:
                return;
        }
        e.Handled = true;
    }

    private TextBox? FindVolumeBox(int index)
    {
        if (index < 0 || index >= volumeFields.Count) return null;
        VolumeRows.UpdateLayout();
        if (VolumeRows.ItemContainerGenerator.ContainerFromIndex(index) is not ContentPresenter content) return null;
        return VolumeRows.ItemTemplate.FindName("VolumeBox", content) as TextBox;
    }

    private bool ConfirmDraft() => !HasDraft || MessageWindow.Ask(Dialogs.ActiveWindow(), "Saisie en attente",
        "Les volumes saisis n’ont pas été appliqués à la sélection. Voulez-vous les abandonner ?",
        Tone.Warning, ["Abandonner la saisie", "Continuer la saisie"], defaultChoice: 1) == 0;

    private void ShowEditorError(string message) { EditorError.Text = message; EditorErrorBox.Visibility = string.IsNullOrEmpty(message) ? Visibility.Collapsed : Visibility.Visible; }

    private void AfterApply(bool advance)
    {
        if (advance && selected.Count == 1 && selected.First() < plan.WellCount - 1)
        {
            int next = selected.First() + 1;
            if (SelectRange([next])) RevealWell(next);
            FocusEditor();
        }
        else PlateHost.Focus();
    }

    /// <summary>Typing a volume while the plate has the focus opens the entry on the first reagent, like typing in an Excel cell (requirement 30.10.35).</summary>
    protected override void OnPreviewTextInput(TextCompositionEventArgs e)
    {
        base.OnPreviewTextInput(e);
        if (e.Handled || !PlateHost.IsKeyboardFocusWithin || !IsActive || e.Text.Length != 1) return;
        if (VimEnabled && HandleVimText(e.Text[0]))
        {
            e.Handled = true;
            return;
        }
        if (volumeFields.Count == 0 || !(char.IsDigit(e.Text[0]) || e.Text[0] is ',' or '.')) return;
        var box = FindVolumeBox(0);
        if (box is null) return;
        EndVimSelection(keepSelection: true);
        box.Focus();
        box.Text = e.Text; box.CaretIndex = box.Text.Length;
        e.Handled = true;
    }

    private void FocusEditor()
    {
        EndVimSelection(keepSelection: true);
        if (volumeFields.Count == 0) { if (plan.Reagents.Any()) return; ConfigClick(this, new()); return; }
        FindVolumeBox(0)?.Focus();
    }

    /// <param name="advance">After success on a single well, select the next well (A1 → A2 … A12 → B1) and keep typing.</param>
    private void ApplyEditor(bool advance = false)
    {
        if (!ApplyButton.IsEnabled || volumeFields.Count == 0) return;
        try
        {
            var values = volumeFields.Where(field => field.Volume > 0)
                .ToDictionary(field => field.Name, field => field.Volume, StringComparer.OrdinalIgnoreCase);
            decimal total = values.Values.Sum();
            if (total > plan.Capacity)
                throw new InvalidDataException($"Total de {PlatePlan.Show(total)} µL : un puits ne peut pas dépasser {plan.CapacityLabel}.");
            if (selected.All(i => SameComposition(plan.Wells[i], values))) { BuildEditor(); AfterApply(advance); return; }
            var targets = selected.ToList();
            if (TryChange(() => plan.SetComposition(targets, values), out string? error))
            {
                if (targets.Count > 1) Notify($"Volumes appliqués à {targets.Count} positions.");
                AfterApply(advance);
            }
            else ShowEditorError(error!);
        }
        catch (InvalidDataException ex) { ShowEditorError(ex.Message + " Aucun puits n’a été modifié."); }
    }

    private sealed record Beaker(int Position, string Name, string Quantity, Brush Swatch, string Tooltip);

    private void RefreshReagents()
    {
        var totals = plan.ReagentTotals().ToDictionary(t => t.Reagent.Position, t => (t.Wells, t.Total));
        ReagentSlots.Tag = plan.Machine;
        ReagentSlots.ItemsSource = plan.Machine.Layout.Select(position =>
        {
            if (position == 0) return new Beaker(0, "", "", Brushes.Transparent, "");
            var reagent = plan.Slots[position - 1];
            if (reagent is null) return new Beaker(position, "Libre", "—", Brushes.Transparent, "Emplacement libre");
            var (wells, total) = totals[position];
            string quantity = $"{PlatePlan.Show(total)} µL · {wells} puits";
            return new Beaker(position, reagent.Name, quantity, Dialogs.Solid(reagent.FileColor),
                $"{reagent.Label}\nÀ préparer : {quantity} (sans volume mort)");
        }).ToList();
    }

    // ---------- Changes and history ----------

    private bool TryChange(Action action, out string? error)
    {
        var before = plan.Clone();
        try { action(); history.Record(before); plan.Dirty = true; version++; Refresh(); error = null; return true; }
        catch (Exception ex) { plan = before; Refresh(); error = ex.Message; return false; }
    }
    private bool Change(Action action)
    {
        if (!ConfirmDraft()) return false;
        if (TryChange(action, out string? error)) return true;
        Dialogs.Error(error!); return false;
    }
    private void Undo()
    {
        if (!history.CanUndo || !ConfirmDraft()) return;
        string? path = plan.Path;
        plan = history.Undo(plan); plan.Path = path; plan.Dirty = true; version++; Refresh(); Notify("Opération annulée.");
    }
    private void Redo()
    {
        if (!history.CanRedo || !ConfirmDraft()) return;
        string? path = plan.Path;
        plan = history.Redo(plan); plan.Path = path; plan.Dirty = true; version++; Refresh(); Notify("Opération rétablie.");
    }
    private void ResetDocument()
    {
        history.Clear(); clipboard = null; version++; anchor = 0; Notify("");
        vimCursor = 0;
        vimSelectionOrigin = null;
        vimPendingG = false;
        HideVimCommand();
        selected.Clear(); selected.Add(0); SetZoom(FitPercent); BuildPlate(); Refresh(); PlateHost.Focus();
    }

    private void UndoClick(object sender, RoutedEventArgs e) => Undo();
    private void RedoClick(object sender, RoutedEventArgs e) => Redo();
    private void ApplyClick(object sender, RoutedEventArgs e) => ApplyEditor();
    private void EditClick(object sender, RoutedEventArgs e) => FocusEditor();
    private void SelectAllClick(object sender, RoutedEventArgs e)
    {
        if (plan.Support.IsRectangle && SelectRange(Enumerable.Range(0, plan.WellCount)))
        {
            ResetVimSelectionAt(anchor);
            PlateHost.Focus();
        }
    }
    private void ViewChanged(object sender, RoutedEventArgs e) { if (visuals.Length > 0) Refresh(); }
    private void SectorsMenuClick(object sender, RoutedEventArgs e) => SectorsRadio.IsChecked = true;
    private void MixedMenuClick(object sender, RoutedEventArgs e) => MixedRadio.IsChecked = true;
    private void ClearClick(object sender, RoutedEventArgs e)
    {
        var targets = selected.Where(i => plan.Total(i) > 0).ToList();
        if (targets.Count == 0) { Notify("Les puits sélectionnés sont déjà vides."); return; }
        if (Change(() => { foreach (int i in targets) plan.Wells[i].Clear(); })) Notify($"{targets.Count} puits vidé{(targets.Count > 1 ? "s" : "")}.");
    }

    // ---------- Document ----------

    private bool ConfirmDirty()
    {
        if (!plan.Dirty) return true;
        int answer = Dialogs.Ask("Modifications non enregistrées", $"Enregistrer les modifications de {FileName} ?", Tone.Question, "Enregistrer", "Ignorer", "Annuler");
        return answer switch { 0 => Save(false), 1 => true, _ => false };
    }
    private void NewClick(object sender, RoutedEventArgs e)
    {
        var next = NewPlanWindow.Choose(this, plan, machine =>
            localConfigurations.TryGetValue(machine.Id, out var reagents) ? reagents.Count(reagent => reagent is not null) : 0);
        if (next is null || !ConfirmDraft() || !ConfirmDirty()) return;
        next.Slots = DefaultReagents(next.Machine);
        next.Context = DefaultContextFields();
        plan = next;
        ResetDocument();
    }
    private void OpenClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "Plans de criblage (*.hts)|*.hts", DefaultExt = ".hts" };
        if (dialog.ShowDialog(this) != true) return;
        Storage.OpenReport loaded;
        try { loaded = Storage.LoadPlan(dialog.FileName); }
        catch (Exception ex) { Dialogs.Error($"Impossible d’ouvrir {System.IO.Path.GetFileName(dialog.FileName)}.\n\n{ex.Message}\n\nLe plan en cours n’a pas été modifié."); return; }
        if (!ConfirmDraft() || !ConfirmDirty()) return;
        plan = loaded.Plan; ResetDocument(); Notify($"{FileName} ouvert.");
        var notes = new List<string>();
        // Corrections made while reading are listed and the plan is marked modified (requirement 40.10.84).
        if (loaded.Changes.Count > 0)
        {
            var parts = new List<string> { "Le fichier a été corrigé à l’ouverture. Il ne sera modifié sur le disque qu’à l’enregistrement." };
            // A deposit rounded to zero disappears: it is always listed in full, first (requirement 40.10.84).
            int removed = loaded.RemovedDeposits.Count;
            if (removed > 0)
                parts.Add($"⚠ {removed} dépôt{(removed > 1 ? "s" : "")} arrondi{(removed > 1 ? "s" : "")} à 0,0 µL {(removed > 1 ? "ont été supprimés" : "a été supprimé")} : {string.Join(", ", loaded.RemovedDeposits)}.");
            if (loaded.RoundedWells.Count > 0)
                parts.Add($"Volumes arrondis au dixième de µL dans {loaded.RoundedWells.Count} puits : {plan.WellList(loaded.RoundedWells.Order().ToList())}."); 
            if (loaded.IgnoredItems.Count > 0)
                parts.Add($"Éléments hors du format .hts, ignorés et non réenregistrés : {string.Join(", ", loaded.IgnoredItems)}.");
            if (loaded.OpaqueReagents.Count > 0)
                parts.Add($"Couleurs rendues opaques pour {loaded.OpaqueReagents.Count} réactif{(loaded.OpaqueReagents.Count > 1 ? "s" : "")} : {string.Join(", ", loaded.OpaqueReagents)}.");
            parts.Add("Détail :\n" + string.Join("\n", loaded.Changes.Take(10)) + (loaded.Changes.Count > 10 ? $"\n… et {loaded.Changes.Count - 10} autres." : ""));
            notes.Add(string.Join("\n\n", parts));
        }
        var over = plan.OverflowWells();
        if (over.Count > 0 && notes.Count > 0)
            notes.Add($"{plan.OverflowMessage(over.Count)} : {plan.WellList(over)}.\nLes volumes restent visibles sur la plaque et le plan peut être enregistré tel quel.");
        if (notes.Count > 0) Dialogs.Warning("Points à contrôler", string.Join("\n\n", notes));
    }
    private bool Save(bool asNew)
    {
        // Overflowing wells can be saved, after a warning giving their number (requirement 40.10.100).
        // The warning comes before the file dialog, so that cancelling does not waste the choice of a path.
        var over = plan.OverflowWells();
        if (over.Count > 0 && !Dialogs.Confirm("Puits en dépassement",
                $"{plan.OverflowMessage(over.Count)} : {plan.WellList(over)}.\n\nLe plan peut être enregistré tel quel ; les volumes sont conservés.",
                "Enregistrer quand même", tone: Tone.Warning))
            return false;
        string? path = plan.Path;
        if (asNew || path is null)
        {
            var dialog = new SaveFileDialog { Filter = "Plans de criblage (*.hts)|*.hts", DefaultExt = ".hts", AddExtension = true, FileName = path is null ? "plan.hts" : System.IO.Path.GetFileName(path) };
            if (dialog.ShowDialog(this) != true) return false;
            path = dialog.FileName;
        }
        try { Storage.SavePlan(plan, path); plan.Path = path; plan.Dirty = false; Refresh(); Notify("Plan enregistré."); return true; }
        catch (Exception ex) { Dialogs.Error($"L’enregistrement a échoué. Le fichier existant n’a pas été modifié.\n\n{ex.Message}"); return false; }
    }
    private bool SaveRequested(bool asNew)
    {
        if (HasDraft)
        {
            Dialogs.Info("Saisie en attente", "Appliquez ou abandonnez les volumes saisis avant d’enregistrer le plan.");
            FocusEditor();
            return false;
        }
        return Save(asNew);
    }

    private void SaveClick(object sender, RoutedEventArgs e) => SaveRequested(false);
    private void SaveAsClick(object sender, RoutedEventArgs e) => SaveRequested(true);
    private void QuitClick(object sender, RoutedEventArgs e) => Close();
    private void OnClosing(object? sender, System.ComponentModel.CancelEventArgs e) { if (!ConfirmDraft() || !ConfirmDirty()) e.Cancel = true; }

    // ---------- Clipboard, move ----------

    private bool IsRectangle(IReadOnlyCollection<int> wells, out int row, out int col, out int rows, out int cols)
    {
        row = wells.Min() / plan.Support.Columns; col = wells.Min(i => i % plan.Support.Columns);
        int maxRow = wells.Max() / plan.Support.Columns, maxCol = wells.Max(i => i % plan.Support.Columns);
        rows = maxRow - row + 1; cols = maxCol - col + 1;
        return wells.Count == rows * cols;
    }
    private PlateClip? Capture(bool cut)
    {
        if (!plan.Support.IsRectangle)
        {
            if (cut) return null;
            if (selected.Count != 1)
            {
                Dialogs.Info("Copier", "Sélectionnez une seule position source. Vous pourrez la coller sur plusieurs positions.");
                return null;
            }
            int index = selected.Single();
            return new PlateClip([new(plan.Wells[index], StringComparer.OrdinalIgnoreCase)], 1, 1, [index], false);
        }
        if (!IsRectangle(selected, out int row, out int col, out int rows, out int cols))
        {
            Dialogs.Info(cut ? "Couper" : "Copier", "Sélectionnez un puits ou un rectangle de puits voisins.");
            return null;
        }
        var sources = Enumerable.Range(row, rows).SelectMany(r => Enumerable.Range(col, cols).Select(c => r * plan.Support.Columns + c)).ToArray();
        return new PlateClip(sources.Select(i => new Dictionary<string, decimal>(plan.Wells[i], StringComparer.OrdinalIgnoreCase)).ToArray(), rows, cols, sources, cut);
    }
    private bool Copy(bool cut)
    {
        var clip = Capture(cut);
        if (clip is null) return false;
        clipboard = clip; Refresh();
        string destination = clip.Wells.Length == 1 ? "les positions de destination" : "le coin supérieur gauche de la destination";
        string pasteKey = VimEnabled ? "p ou Ctrl+V" : "Ctrl+V";
        Notify($"{Describe(clip.Sources)} {(cut ? "coupé" : "copié")}. Sélectionnez {destination} puis {pasteKey}.");
        return true;
    }

    private bool PasteClip(PlateClip clip, IReadOnlyCollection<int> anchors, Action<string> report)
    {
        Dictionary<int, Dictionary<string, decimal>> targets;
        try
        {
            targets = PlateOperations.PasteDestinations(plan.Support, clip.Rows, clip.Columns, anchors)
                .ToDictionary(destination => destination.Key, destination => clip.Wells[destination.Value]);
        }
        catch (InvalidDataException ex) { report(ex.Message); return false; }

        int overwritten = targets.Keys.Count(i => plan.Total(i) > 0 && !(clip.Cut && clip.Sources.Contains(i)) && !SameComposition(plan.Wells[i], targets[i]));
        if (overwritten > 0 && Dialogs.Ask("Écrasement de puits", $"L’opération remplacera {overwritten} puits déjà rempli{(overwritten > 1 ? "s" : "")}.", Tone.Warning, "Remplacer", "Annuler") != 0)
            return false;
        bool done = Change(() =>
        {
            foreach (var item in targets) plan.SetComposition([item.Key], item.Value);
            if (clip.Cut) foreach (int source in clip.Sources.Except(targets.Keys)) plan.Wells[source].Clear();
        });
        if (done && SelectRange(targets.Keys)) ResetVimSelectionAt(targets.Keys.First());
        return done;
    }
    private void Paste() => PasteAt(selected.ToArray());

    private void PasteAt(IReadOnlyCollection<int> destinations)
    {
        if (clipboard is null) { Notify("Rien à coller : copiez ou coupez d’abord une zone."); return; }
        var clip = clipboard;
        if (PasteClip(clip, destinations, Dialogs.Error))
        {
            if (clip.Cut) clipboard = null;
            Refresh(); Notify(clip.Cut ? "Zone déplacée." : "Zone collée.");
        }
    }
    private void CopyClick(object sender, RoutedEventArgs e) => Copy(false);
    private void CutClick(object sender, RoutedEventArgs e) => Copy(true);
    private void PasteClick(object sender, RoutedEventArgs e) => Paste();

    private void MoveClick(object sender, RoutedEventArgs e)
    {
        if (!plan.Support.IsRectangle) return;
        var clip = Capture(cut: true);
        if (clip is null) return;
        int destination = 0;
        if (MoveWindow.Show(this, plan, $"{Describe(clip.Sources)} sera déplacé. Les puits d’origine seront vidés.", (index, report) =>
        {
            destination = index;
            return PasteClip(clip, [index], report);
        }))
            Notify($"Zone déplacée vers {plan.Id(destination)}.");
    }

    // ---------- Gradient ----------

    /// <summary>Zone used by the gradient: the selected rectangle when it holds at least two wells, otherwise the whole plate (requirement 30.10.125).</summary>
    private GradientZone SelectedZone() =>
        selected.Count >= 2 && IsRectangle(selected, out int row, out int col, out int rows, out int cols) ? new GradientZone(plan.Support, row, col, rows, cols) : GradientZone.Entire(plan.Support);

    private void GradientClick(object sender, RoutedEventArgs e)
    {
        if (!plan.Support.IsRectangle) return;
        if (selected.Count >= 2 && !IsRectangle(selected, out _, out _, out _, out _))
        {
            Dialogs.Info("Dégradé", "Le dégradé s’applique à un rectangle de puits voisins.\n\nSélectionnez un rectangle, une ligne, une colonne ou un seul puits (le dégradé couvre alors toute la plaque).");
            return;
        }
        if (GradientWindow.Show(this, plan, SelectedZone(), out var zone, out var output) &&
            Change(() => plan.Wells = output))
            Notify($"Dégradé appliqué sur {zone.Label}. Ctrl+Z pour revenir en arrière.");
    }

    private void AboutClick(object sender, RoutedEventArgs e) => AboutWindow.Show(this);

    private void HelpClick(object sender, RoutedEventArgs e)
    {
        string geometry = plan.Support.IsRectangle
            ? "Glisser ou Maj+clic sélectionne un rectangle. Cliquer sur un repère sélectionne une ligne ou une colonne. ◢ et Ctrl+A sélectionnent toute la plaque.\n\n" +
              "Ctrl+X coupe un puits ou un bloc. Pour coller un bloc, choisissez son nouveau coin supérieur gauche. Ctrl+M déplace la zone.\n\n" +
              "Ctrl+G ouvre le dégradé. Remplissez les coins supérieur gauche, supérieur droit et inférieur gauche de la zone ou de la plaque."
            : "Les positions suivent la géométrie du support. Les commandes rectangulaires (bloc, déplacement et dégradé) sont réservées aux plaques en grille.";
        Dialogs.Info("Gestes et raccourcis",
            "Clic pour sélectionner une position. Ctrl+clic ajoute ou retire une position. Les flèches déplacent la sélection.\n\n" +
            "Taper un chiffre, Entrée, F2 ou un double-clic ouvre la saisie. Tab ou ↑ / ↓ change de réactif. Entrée applique et passe à la position suivante. Maj+Entrée applique sur place. Échap abandonne.\n\n" +
            "Ctrl+C copie une position et Ctrl+V la colle sur chaque position sélectionnée. Suppr vide la sélection. Ctrl+Z et Ctrl+Y annulent et rétablissent.\n\n" +
            geometry + "\n\nCtrl+N : nouveau  •  Ctrl+O : ouvrir  •  Ctrl+S : enregistrer  •  Ctrl+Maj+S : enregistrer sous" + VimHelp);
    }
}
