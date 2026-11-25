using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace PlateEditor;

public partial class MainWindow
{
    private sealed record SlotEditor(ReagentCard View)
    {
        public string? Origin;
        public TextBox Name => View.ReagentName;
        public TextBox Description => View.Description;
        public TextBox Color => View.Rgb;
    }

    private static void ShowMenu(Button button, params (string Label, Action Click)[] items)
    {
        var menu = new ContextMenu { PlacementTarget = button, Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom };
        foreach (var (label, click) in items)
        {
            var item = new MenuItem { Header = label };
            item.Click += (_, _) => click();
            menu.Items.Add(item);
        }
        menu.IsOpen = true;
    }

    private void ConfigClick(object sender, RoutedEventArgs e)
    {
        var window = new ConfigurationWindow(this) { Title = $"Configuration des réactifs — {plan.Machine.Name}" };
        window.Cards.Columns = plan.Machine.LayoutColumns;
        var palette = (string[])FindResource("ReagentPalette");
        var error = window.ErrorText;
        var cards = new SlotEditor[plan.SlotCount];
        void Inform(string text)
        {
            window.Notice.Text = text;
            window.InfoBox.Visibility = Visibility.Visible;
        }

        static bool ValidColor(string text) => Regex.IsMatch(text.Trim(), "^#[0-9A-Fa-f]{6}$");
        string FreeColor() => palette.FirstOrDefault(c => cards.All(x => x is null || !string.Equals(x.Color.Text.Trim(), c, StringComparison.OrdinalIgnoreCase))) ?? palette[0];
        void Load(int i, string? origin, string name, string description, string color)
        {
            cards[i].Origin = origin; cards[i].Name.Text = name; cards[i].Description.Text = description;
            cards[i].Color.Text = color.Length > 0 ? color : FreeColor();
            UpdateCard(i);
        }
        void UpdateCard(int i)
        {
            var card = cards[i];
            string name = card.Name.Text.Trim();
            bool empty = name.Length == 0;
            int used = card.Origin is null ? 0 : plan.Wells.Count(w => w.ContainsKey(card.Origin));
            card.View.CardTitle.Text = empty ? "Emplacement libre" : name;
            card.View.CardTitle.Foreground = Dialogs.Brush(empty ? "MutedInk" : "Ink");
            card.View.Usage.Text = $"Emplacement {i + 1} · " + (empty ? (card.Origin is null ? "saisir un nom pour l’utiliser" : $"{card.Origin} sera retiré de {used} puits")
                : card.Origin is null ? "nouveau réactif"
                : !string.Equals(card.Origin, name, StringComparison.Ordinal) ? $"renommé, était {card.Origin} · {used} puits"
                : used == 0 ? "pas encore utilisé" : $"utilisé dans {used} puits");
            card.View.Usage.Foreground = Dialogs.Brush(empty && card.Origin is not null && used > 0 ? "Danger" : "MutedInk");
            var visibility = empty ? Visibility.Hidden : Visibility.Visible;
            card.View.DescriptionLabel.Visibility = card.View.Description.Visibility =
                card.View.ColorLabel.Visibility = card.View.ColorControls.Visibility = visibility;
            card.View.ClearButton.IsEnabled = !empty;
            card.View.Card.Background = empty ? Dialogs.Brush("AppBackground") : Dialogs.Brush("Surface");
            bool colorOk = ValidColor(card.Color.Text);
            card.View.Strip.Background = empty || !colorOk ? Dialogs.Brush("Line") : Dialogs.Solid(card.Color.Text.Trim());
            card.View.Swatch.Background = colorOk ? Dialogs.Solid(card.Color.Text.Trim()) : Dialogs.Brush("Surface");
            card.Color.BorderBrush = Dialogs.Brush(colorOk ? "InputLine" : "Danger");
            // Duplicate names are shown immediately on every card concerned.
            for (int k = 0; k < plan.SlotCount; k++)
            {
                if (cards[k] is null) continue;
                string other = cards[k].Name.Text.Trim();
                bool duplicate = other.Length > 0 && cards.Where((c, n) => n != k && c is not null).Any(c => string.Equals(c.Name.Text.Trim(), other, StringComparison.OrdinalIgnoreCase));
                cards[k].Name.BorderBrush = Dialogs.Brush(duplicate ? "Danger" : "InputLine");
                cards[k].Name.ToolTip = duplicate ? "Ce nom est déjà utilisé dans un autre emplacement (majuscules et minuscules sont équivalentes)." : null;
            }
        }
        void Swap(int a, int b)
        {
            var x = cards[a]; var y = cards[b];
            (string? origin, string name, string desc, string color) saved = (x.Origin, x.Name.Text, x.Description.Text, x.Color.Text);
            Load(a, y.Origin, y.Name.Text, y.Description.Text, y.Color.Text);
            Load(b, saved.origin, saved.name, saved.desc, saved.color);
        }

        for (int i = 0; i < plan.SlotCount; i++)
        {
            int slot = i;
            var view = new ReagentCard();
            cards[i] = new SlotEditor(view);
            view.ClearButton.Click += (_, _) => Load(slot, null, "", "", "");
            view.SwapButton.Click += (_, _) => ShowMenu(view.SwapButton,
                Enumerable.Range(0, plan.SlotCount).Where(k => k != slot)
                    .Select(k => ($"Échanger avec l’emplacement {k + 1}" +
                        (cards[k].Name.Text.Trim() is { Length: > 0 } name ? $" ({name})" : " (libre)"),
                        (Action)(() => Swap(slot, k)))).ToArray());
            view.ReagentName.TextChanged += (_, _) => UpdateCard(slot);
            view.Rgb.TextChanged += (_, _) => UpdateCard(slot);
        }
        foreach (int position in plan.Machine.Layout)
            window.Cards.Children.Add(position == 0 ? new Border() : cards[position - 1].View);
        for (int i = 0; i < plan.SlotCount; i++) { var r = plan.Slots[i]; Load(i, r?.Name, r?.Name ?? "", r?.Description ?? "", r?.Rgb ?? ""); }

        Reagent?[] ReadCards()
        {
            var slots = new Reagent?[plan.SlotCount];
            for (int i = 0; i < plan.SlotCount; i++)
            {
                string name = cards[i].Name.Text.Trim();
                if (name.Length > 0 && !ValidColor(cards[i].Color.Text)) throw new InvalidDataException($"Emplacement {i + 1} : indiquez une couleur au format #RRGGBB.");
                if (name.Length > 0) slots[i] = new Reagent(i + 1, name, cards[i].Description.Text.Trim(), Reagent.ParseColor("#FF" + cards[i].Color.Text.Trim().TrimStart('#')));
            }
            PlatePlan.ValidateSlots(slots, plan.SlotCount);
            return slots;
        }
        void LoadCards(Reagent?[] source)
        {
            // Cards whose name matches a reagent of the plan keep that reagent's volumes.
            for (int i = 0; i < plan.SlotCount; i++)
            {
                var r = source[i];
                string? origin = r is null ? null : plan.Reagents.FirstOrDefault(p => string.Equals(p.Name, r.Name, StringComparison.OrdinalIgnoreCase))?.Name;
                Load(i, origin, r?.Name ?? "", r?.Description ?? "", r?.Rgb ?? "");
            }
            error.Text = "";
        }
        bool TryRead(out Reagent?[] slots)
        {
            error.Text = ""; slots = [];
            try { slots = ReadCards(); return true; }
            catch (InvalidDataException ex) { error.Text = ex.Message; return false; }
        }

        var defaults = window.DefaultsButton;
        defaults.Click += (_, _) => ShowMenu(defaults,
            ("Charger la configuration par défaut dans ce plan", () =>
            {
                var localConfig = DefaultReagents(plan.Machine);
                // Requirement 20.10.75: confirmation first; Valider then applies the rules 20.10.80 to 20.10.100.
                if (localConfig.All(r => r is null)) { Inform("La configuration par défaut est vide : rien n’a été chargé."); return; }
                if (!Dialogs.Confirm("Configuration par défaut", $"Remplacer les emplacements affichés par la configuration par défaut de {plan.Machine.Name} ?\n\nLes réactifs de même nom gardent leurs volumes. Le plan n’est modifié qu’après Valider ; un réactif utilisé qui disparaîtrait fera l’objet d’un avertissement.", "Charger")) return;
                LoadCards(localConfig);
                Inform("Configuration par défaut chargée. Valider pour l’appliquer au plan.");
            }),
            ("Enregistrer ces réactifs comme configuration par défaut", () =>
            {
                if (!TryRead(out var slots)) return;
                if (SaveAsDefault(slots, "Le plan en cours n’est pas modifié tant que vous ne validez pas.") is string message) Inform(message);
            }));

        window.ValidateButton.Click += (_, _) =>
        {
            if (!TryRead(out var slots)) return;
            var origins = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < plan.SlotCount; i++) if (cards[i].Origin is string origin && slots[i] is Reagent target) origins[origin] = target.Name;
            var mapping = plan.MatchReagents(slots, origins);
            string? refused = ConfirmRemovals(mapping);
            if (refused is not null) { error.Text = $"Rien n’a été modifié. Pour garder « {refused} », remettez-le dans un emplacement."; return; }
            if (plan.IsSameConfiguration(slots, mapping)) { window.DialogResult = true; return; }
            if (Change(() => plan.ApplyConfiguration(slots, mapping)))
            { window.DialogResult = true; Notify("Configuration des réactifs mise à jour."); }
        };
        window.Loaded += (_, _) => (cards.FirstOrDefault(c => c.Name.Text.Length == 0) ?? cards[0]).Name.Focus();
        window.ShowDialog();
    }

    /// <summary>Warns about each used reagent that the mapping removes (20.10.100). Returns the reagent the operator kept, or null to go on.</summary>
    private string? ConfirmRemovals(IReadOnlyDictionary<string, string> mapping)
    {
        foreach (var (name, count) in plan.RemovedInUse(mapping))
            if (Dialogs.Ask("Réactif utilisé", $"« {name} » est utilisé dans {count} puits.\nLe retirer supprimera ses volumes dans ces puits.", Tone.Warning,
                    "Retirer le réactif et ses volumes", "Renoncer") != 0)
                return name;
        return null;
    }

    /// <summary>Outils → Appliquer la configuration par défaut au plan (requirement 20.10.75), in one confirmed, undoable step.</summary>
    private void ApplyDefaultClick(object sender, RoutedEventArgs e)
    {
        var localConfig = DefaultReagents(plan.Machine);
        if (localConfig.All(r => r is null)) { Dialogs.Info("Configuration par défaut", "La configuration par défaut est vide : rien n’a été chargé."); return; }
        var mapping = plan.MatchReagents(localConfig);
        if (plan.IsSameConfiguration(localConfig, mapping)) { Dialogs.Info("Configuration par défaut", "Le plan utilise déjà la configuration par défaut."); return; }
        var lines = new List<string>();
        foreach (var r in localConfig.Where(x => x is not null).Select(x => x!))
        {
            var old = plan.Reagents.FirstOrDefault(p => mapping.TryGetValue(p.Name, out var n) && n == r.Name);
            if (old is null) lines.Add($"+  {r.Name} ajouté en position {r.Position}");
            else if (old.Position != r.Position) lines.Add($"⇄  {r.Name} passe de la position {old.Position} à {r.Position} (volumes conservés)");
            else if (old != r) lines.Add($"✎  {r.Name} : nom, description ou couleur mis à jour (volumes conservés)");
        }
        foreach (var r in plan.Reagents.Where(p => !mapping.ContainsKey(p.Name)))
        {
            int used = plan.Wells.Count(w => w.ContainsKey(r.Name));
            lines.Add($"−  {r.Name} retiré" + (used > 0 ? $" — utilisé dans {used} puits" : ""));
        }
        if (!Dialogs.Confirm("Appliquer la configuration par défaut",
                "Réactifs par défaut de la machine :\n\n" + string.Join("\n", lines) + "\n\nLes réactifs de même nom gardent leurs volumes. Ctrl+Z annule l’opération.", "Appliquer"))
            return;
        if (ConfirmRemovals(mapping) is string kept) { Notify($"Rien n’a été modifié : « {kept} » est conservé."); return; }
        if (Change(() => plan.ApplyConfiguration(localConfig, mapping))) Notify("Configuration par défaut appliquée au plan.");
    }

    /// <summary>Writes machine.config after a confirmation that summarises what changes (requirement 20.10.76).
    /// An unreadable machine.config found at start-up is overwritten only after an explicit warning (20.10.110). Returns the outcome message, or null when nothing was written.</summary>
    private string? SaveAsDefault(Reagent?[] slots, string note = "")
    {
        var localConfig = DefaultReagents(plan.Machine);
        if (!localConfigUnreadable && slots.SequenceEqual(localConfig))
        {
            Dialogs.Info("Configuration par défaut", "Ces réactifs sont déjà la configuration par défaut.");
            return null;
        }
        var lines = new List<string>();
        for (int i = 0; i < plan.SlotCount; i++)
        {
            Reagent? before = localConfig[i], after = slots[i];
            if (before == after) continue;
            lines.Add(before is null ? $"Position {i + 1} : {after!.Name} ajouté"
                : after is null ? $"Position {i + 1} : {before.Name} retiré"
                : before.Name != after.Name ? $"Position {i + 1} : {before.Name} → {after.Name}"
                : $"Position {i + 1} : {after.Name} (description ou couleur modifiée)");
        }
        string message = (localConfigUnreadable
                ? "⚠ Les réglages enregistrés sont illisibles. Cette action les remplacera.\n\n"
                : "") +
            $"La configuration par défaut de {plan.Machine.Name} sera remplacée :\n\n" + string.Join("\n", lines) +
            "\n\nLes plans existants ne sont pas modifiés." + (note.Length > 0 ? "\n" + note : "");
        if (!Dialogs.Confirm("Enregistrer comme configuration par défaut", message, localConfigUnreadable ? "Remplacer le fichier illisible" : "Enregistrer",
                tone: localConfigUnreadable ? Tone.Warning : Tone.Question))
            return null;
        var configurations = new Dictionary<string, Reagent?[]>(localConfigurations, StringComparer.Ordinal)
        {
            [plan.Machine.Id] = (Reagent?[])slots.Clone()
        };
        try { Storage.SaveConfig(new(configurations, contextKeys), Storage.ConfigPath); }
        catch (Exception ex) { Dialogs.Error($"La configuration par défaut n’a pas pu être enregistrée ; l’ancienne est conservée.\n\n{ex.Message}"); return null; }
        localConfigurations = configurations;
        localConfigUnreadable = false;
        Notify("Configuration par défaut enregistrée : les nouveaux plans l’utiliseront.");
        return "Configuration par défaut enregistrée : les nouveaux plans l’utiliseront.";
    }

    /// <summary>Outils → Enregistrer la configuration du plan comme configuration par défaut (requirement 20.10.76).</summary>
    private void SaveDefaultClick(object sender, RoutedEventArgs e)
    {
        if (plan.Slots.All(r => r is null)) { Dialogs.Info("Configuration par défaut", "Le plan n’a aucun réactif configuré : rien n’a été enregistré."); return; }
        SaveAsDefault(plan.Slots);
    }

    // ---------- Traceability (requirements 40.10.65 and 40.10.67) ----------

    private static readonly string[] ContextSuggestions = ["Opérateur", "Lot", "Projet", "Date", "Remarque"];
    /// <summary>Default traceability fields, with empty values, for a new plan or "Charger les champs par défaut".</summary>
    private List<KeyValuePair<string, string>> DefaultContextFields() => contextKeys.Select(k => new KeyValuePair<string, string>(k, "")).ToList();

    private void ShowContextReadOnly()
    {
        string message = plan.ContextOriginals.Count > 1
            ? $"Ce fichier contient {plan.ContextOriginals.Count} sections ContextualData. Elles sont conservées dans leur ordre à l’enregistrement et sont affichées ici en lecture seule."
            : "La section ContextualData est affichée en lecture seule et conservée intacte à l’enregistrement.";
        TraceabilityWindow.ShowReadOnly(this, message, string.Join("\n\n", plan.ContextOriginals.Select(x => x.ToString())));
    }

    /// <summary>Traceability window (requirement 40.10.67): fields and values of the plan, edited together. Filling them is optional.
    /// Like the reagents, "Par défaut ▾" loads the default fields from machine.config or saves the displayed fields as the default ones;
    /// the plan itself changes only with Valider, in one undoable step.</summary>
    private void TraceabilityClick(object sender, RoutedEventArgs e)
    {
        if (!plan.ContextEditable) { ShowContextReadOnly(); return; }
        var window = new TraceabilityWindow(this);
        window.Introduction.Text = "Informations facultatives pour votre suivi interne : opérateur, lot, projet… Elles sont enregistrées dans le plan et ignorées par la machine.";
        void Inform(string text)
        {
            window.Notice.Text = text;
            window.InfoBox.Visibility = Visibility.Visible;
        }
        var list = window.Fields;
        var rows = new List<TraceabilityField>();
        var chips = window.Suggestions;
        var error = window.ErrorText;

        void RefreshChips()
        {
            window.Empty.Visibility = rows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            chips.Children.Clear();
            foreach (string suggestion in ContextSuggestions.Where(x => rows.All(r => !string.Equals(r.FieldName.Text.Trim(), x, StringComparison.OrdinalIgnoreCase))))
            {
                var chip = Dialogs.Button("+ " + suggestion, () => Add(suggestion, "", focusValue: true));
                chip.MinWidth = 0; chip.Padding = new Thickness(10, 4, 10, 4); chip.Margin = new Thickness(0, 0, 6, 6);
                chips.Children.Add(chip);
            }
        }
        void Add(string key, string value, bool focusValue = false)
        {
            var row = new TraceabilityField(key, value);
            row.RemoveButton.Click += (_, _) =>
            {
                list.Children.Remove(row);
                rows.Remove(row);
                RefreshChips();
            };
            list.Children.Add(row);
            rows.Add(row);
            row.FieldName.TextChanged += (_, _) => RefreshChips();
            RefreshChips();
            if (focusValue) row.FieldValue.Focus();
            else if (key.Length == 0) row.FieldName.Focus();
        }
        void LoadRows(IEnumerable<KeyValuePair<string, string>> entries) { list.Children.Clear(); rows.Clear(); foreach (var x in entries) Add(x.Key, x.Value); RefreshChips(); error.Text = ""; }
        bool TryRead(out List<KeyValuePair<string, string>> entries)
        {
            entries = rows.Where(r => r.FieldName.Text.Trim().Length > 0 || r.FieldValue.Text.Trim().Length > 0)
                          .Select(r => new KeyValuePair<string, string>(r.FieldName.Text.Trim(), r.FieldValue.Text.Trim())).ToList();
            try { PlatePlan.ValidateContextKeys(entries.Select(x => x.Key)); error.Text = ""; return true; }
            catch (InvalidDataException ex) { error.Text = ex.Message + " (Une valeur doit avoir un nom de champ.)"; return false; }
        }

        LoadRows(plan.Context);
        window.AddButton.Click += (_, _) => Add("", "");
        var defaults = window.DefaultsButton;
        defaults.Click += (_, _) => ShowMenu(defaults,
            ("Charger les noms de champs par défaut dans ce plan", () =>
            {
                if (contextKeys.Count == 0) { Inform("Aucun champ par défaut n’est enregistré : rien n’a été chargé."); return; }
                if (!Dialogs.Confirm("Champs par défaut", "Remplacer les champs affichés par les noms de champs par défaut ?\n\nLes champs par défaut n’ont pas de valeur : les valeurs déjà saisies dans les champs de même nom sont conservées, les autres champs arrivent vides. Le plan n’est modifié qu’après Valider.", "Charger")) return;
                var current = rows.Select(r => (Key: r.FieldName.Text.Trim(), Value: r.FieldValue.Text)).ToList();
                LoadRows(contextKeys.Select(k => new KeyValuePair<string, string>(k, current.FirstOrDefault(c => string.Equals(c.Key, k, StringComparison.OrdinalIgnoreCase)).Value ?? "")));
                Inform("Noms de champs par défaut chargés. Valider pour les appliquer au plan.");
            }),
            ("Enregistrer les noms de ces champs comme champs par défaut (sans les valeurs)", () =>
            {
                if (!TryRead(out var entries)) return;
                var keys = entries.Select(x => x.Key).ToList();
                if (!localConfigUnreadable && keys.SequenceEqual(contextKeys)) { Inform("Ces noms de champs sont déjà les champs par défaut."); return; }
                string message = (localConfigUnreadable ? "⚠ Les réglages enregistrés sont illisibles. Cette action les remplacera.\n\n" : "") +
                    "Seuls les noms des champs sont enregistrés comme champs par défaut. Les valeurs saisies restent propres à ce plan et ne sont pas enregistrées dans la configuration par défaut.\n\n" +
                    "Noms de champs par défaut :\n" + (keys.Count == 0 ? "(aucun)" : string.Join(", ", keys)) +
                    "\n\nAvant : " + (contextKeys.Count == 0 ? "(aucun)" : string.Join(", ", contextKeys)) +
                    "\n\nLes nouveaux plans recevront ces champs, vides. Les plans existants ne sont pas modifiés.";
                if (!Dialogs.Confirm("Enregistrer les noms de champs par défaut", message, localConfigUnreadable ? "Remplacer le fichier illisible" : "Enregistrer",
                        tone: localConfigUnreadable ? Tone.Warning : Tone.Question)) return;
                try { Storage.SaveConfig(new(localConfigurations, keys), Storage.ConfigPath); }
                catch (Exception ex) { error.Text = $"Les champs par défaut n’ont pas pu être enregistrés ; l’ancienne configuration est conservée. {ex.Message}"; return; }
                contextKeys = keys; localConfigUnreadable = false;
                Inform("Noms de champs enregistrés comme champs par défaut : les nouveaux plans les recevront, vides. Les valeurs de ce plan n’ont pas été enregistrées dans la configuration par défaut.");
            }));

        window.ValidateButton.Click += (_, _) =>
        {
            if (!TryRead(out var entries)) return;
            var lost = plan.Context.Where(c => c.Value.Length > 0 && !entries.Any(x => string.Equals(x.Key, c.Key, StringComparison.OrdinalIgnoreCase))).ToList();
            if (lost.Count > 0 && !Dialogs.Confirm("Champs remplis retirés",
                    "Ces champs contiennent une valeur qui sera retirée du plan :\n" + string.Join("\n", lost.Select(l => $"{l.Key} : {l.Value}")) + "\n\nCtrl+Z annule l’opération.", "Retirer", tone: Tone.Warning))
                return;
            if (entries.SequenceEqual(plan.Context)) { window.DialogResult = true; return; }
            if (Change(() => plan.Context = entries)) { window.DialogResult = true; Notify("Traçabilité du plan mise à jour."); }
        };
        window.Loaded += (_, _) =>
        {
            var first = rows.FirstOrDefault(r => r.FieldValue.Text.Length == 0) ?? rows.FirstOrDefault();
            first?.FieldValue.Focus();
        };
        window.ShowDialog();
    }
}
