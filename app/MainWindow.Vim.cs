using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace PlateEditor;

public partial class MainWindow
{
    private int vimCursor;
    private int? vimSelectionOrigin;
    private bool vimPendingG;

    private bool VimEnabled => VimMenu.IsChecked;
    private bool VimSelecting => vimSelectionOrigin.HasValue;

    private void VimModeClick(object sender, RoutedEventArgs e)
    {
        HideVimCommand();
        ResetVimSelectionAt(anchor);
        Refresh();
        Dispatcher.InvokeAsync(() => PlateHost.Focus(), DispatcherPriority.Input);
    }

    private void UpdateVimStatus()
    {
        VimStatus.Visibility = VimEnabled ? Visibility.Visible : Visibility.Collapsed;
        if (!VimEnabled) return;

        string mode = VolumeRows.IsKeyboardFocusWithin ? "Saisie" : VimSelecting ? "Sélection" : "Normal";
        string pending = vimPendingG ? " · g…" : "";
        VimStatus.Text = $"Vim · {mode} · {plan.Id(vimCursor)}{pending}";
    }

    private void SetVimCursor(int index)
    {
        int previous = vimCursor;
        vimCursor = index;
        if (!VimEnabled) return;

        if (visuals[previous] is { } former) RefreshWell(former, MixedRadio.IsChecked == true);
        if (previous != index && visuals[index] is { } current) RefreshWell(current, MixedRadio.IsChecked == true);
        UpdateVimStatus();
    }

    private void ResetVimSelectionAt(int index)
    {
        vimSelectionOrigin = null;
        vimPendingG = false;
        SetVimCursor(selected.Contains(index) ? index : selected.Min());
    }

    private void NavigateVimTo(int destination)
    {
        if (vimSelectionOrigin is int origin)
        {
            if (plan.Support.IsRectangle && !SelectRectangle(origin, destination)) return;
        }
        else if (!SelectRange([destination])) return;

        SetVimCursor(destination);
        RevealWell(destination);
    }

    private void StepVim(int rowDelta, int columnDelta) =>
        NavigateVimTo(PlateOperations.StepPosition(plan.Support, vimCursor, rowDelta, columnDelta));

    private void EndVimSelection(bool keepSelection)
    {
        if (!VimSelecting) return;
        if (!keepSelection && !SelectRange([vimCursor])) return;

        vimSelectionOrigin = null;
        UpdateVimStatus();
    }

    private void ToggleVimSelection()
    {
        if (VimSelecting)
        {
            EndVimSelection(keepSelection: false);
            return;
        }

        if (plan.Support.IsRectangle && !SelectRange([vimCursor])) return;
        vimSelectionOrigin = vimCursor;
        UpdateVimStatus();
    }

    private bool HandleVimText(char key)
    {
        if (key == 'g')
        {
            if (vimPendingG)
            {
                vimPendingG = false;
                NavigateVimTo(0);
            }
            else vimPendingG = true;
            UpdateVimStatus();
            return true;
        }

        if (vimPendingG)
        {
            vimPendingG = false;
            UpdateVimStatus();
        }

        switch (key)
        {
            case 'h': StepVim(0, -1); break;
            case 'j': StepVim(1, 0); break;
            case 'k': StepVim(-1, 0); break;
            case 'l': StepVim(0, 1); break;
            case 'G': NavigateVimTo(plan.WellCount - 1); break;
            case 'i': FocusEditor(); break;
            case 'v': ToggleVimSelection(); break;
            case 'y':
                if (Copy(false)) EndVimSelection(keepSelection: false);
                break;
            case 'p':
                PasteAt(VimSelecting ? selected.ToArray() : [vimCursor]);
                break;
            case 'u': Undo(); break;
            case ':':
                VimCommandBox.Clear();
                VimCommandBar.Visibility = Visibility.Visible;
                VimCommandBox.Focus();
                break;
            default: return false;
        }
        return true;
    }

    private bool HandleVimPlateKey(Key key)
    {
        if (vimPendingG && (Keyboard.Modifiers & (ModifierKeys.Control | ModifierKeys.Alt | ModifierKeys.Windows)) != ModifierKeys.None)
        {
            vimPendingG = false;
            UpdateVimStatus();
        }

        if (key == Key.Escape)
        {
            vimPendingG = false;
            EndVimSelection(keepSelection: false);
            UpdateVimStatus();
            return true;
        }

        if (key != Key.Space || Keyboard.Modifiers != ModifierKeys.None || !VimSelecting || plan.Support.IsRectangle)
            return false;

        vimPendingG = false;
        if (selected.Contains(vimCursor))
        {
            if (selected.Count > 1) SelectRange(selected.Where(index => index != vimCursor));
        }
        else SelectRange(selected.Append(vimCursor));
        UpdateVimStatus();
        return true;
    }

    private void HideVimCommand()
    {
        VimCommandBar.Visibility = Visibility.Collapsed;
        VimCommandBox.Clear();
    }

    private void VimCommandLostFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (VimCommandBar.IsVisible) HideVimCommand();
    }

    private void VimCommandKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key is not (Key.Enter or Key.Escape)) return;

        e.Handled = true;
        string text = VimCommandBox.Text;
        HideVimCommand();
        PlateHost.Focus();
        if (e.Key == Key.Enter) ExecuteVimCommand(text);
    }

    private void ExecuteVimCommand(string text)
    {
        var words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        switch (words)
        {
            case []:
                return;
            case ["w"]:
                SaveRequested(false);
                return;
            case ["q"]:
                Close();
                return;
            case ["wq"]:
                if (SaveRequested(false)) Close();
                return;
            case ["goto", var id]:
                if (plan.Support.IsRectangle) id = id.ToUpperInvariant();
                try { NavigateVimTo(plan.Index(id)); }
                catch (InvalidDataException ex) { Notify(ex.Message); }
                return;
            default:
                Notify("Commande Vim inconnue. F1 affiche les commandes disponibles.");
                return;
        }
    }

    private const string VimHelp =
        "\n\nMode Vim (Affichage)\n" +
        "• h j k l : se déplacer · gg / G : première / dernière position\n" +
        "• i : saisir · v : sélectionner · Échap : revenir à Normal\n" +
        "• Sur le nid d’abeilles et le rotor, déplacez le curseur en mode Sélection puis appuyez sur Espace pour ajouter ou retirer une position.\n" +
        "• y : copier · p : coller · u : annuler · Ctrl+Y : rétablir\n" +
        "• :goto <repère> : rejoindre une position · :w : enregistrer · :q : fermer · :wq : enregistrer puis fermer";
}
