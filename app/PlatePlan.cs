using System.Globalization;

namespace PlateEditor;

public sealed class PlatePlan
{
    public SupportProfile Support { get; }
    public MachineProfile Machine { get; }
    public int WellCount => Support.Positions.Count;
    public int SlotCount => Machine.SlotCount;
    public decimal Capacity => Support.Capacity;
    public string CapacityLabel => $"{Show(Capacity)} µL";
    public string OverflowMessage(int count) => $"{count} position{(count == 1 ? "" : "s")} dépasse{(count == 1 ? "" : "nt")} {CapacityLabel}";
    public Reagent?[] Slots { get; set; }
    public Dictionary<string, decimal>[] Wells { get; set; }

    public PlatePlan() : this(ProfileCatalog.HistoricalSupport, ProfileCatalog.HistoricalMachine) { }

    public PlatePlan(SupportProfile support, MachineProfile machine)
    {
        Support = support;
        Machine = machine;
        Slots = new Reagent?[machine.SlotCount];
        Wells = Enumerable.Range(0, support.Positions.Count)
            .Select(_ => new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)).ToArray();
    }

    public List<KeyValuePair<string, string>> Context { get; set; } = [];
    /// <summary>Every ContextualData section exactly as read from the file, in order; written back unchanged unless the lines of a single editable section are edited (requirement 40.10.65).</summary>
    public List<System.Xml.Linq.XElement> ContextOriginals { get; set; } = [];
    /// <summary>Key/value lines as read, used to detect whether the operator changed them.</summary>
    public List<KeyValuePair<string, string>> ContextLoaded { get; set; } = [];
    /// <summary>False when the file holds several sections, or one that is not made only of Entry key/value lines: they are then kept as is and not editable.</summary>
    public bool ContextEditable { get; set; } = true;
    public string? Path { get; set; }
    public bool Dirty { get; set; }

    public string Id(int index) => Support.Positions[index].Id;
    public int Index(string id) => Support.Index(id);
    public IEnumerable<Reagent> Reagents => Slots.Where(x => x is not null).Select(x => x!);
    public IEnumerable<(Reagent Reagent, decimal Volume)> Deposits(int index) =>
        Reagents.Where(r => Wells[index].GetValueOrDefault(r.Name) > 0).Select(r => (r, Wells[index][r.Name]));
    public decimal Total(int index) => Wells[index].Values.Sum();
    public string Status(int index) => Total(index) == 0 ? "Vide" : Total(index) > Capacity ? "Dépassement" : "Rempli";
    public PlatePlan Clone() => new(Support, Machine)
    {
        Slots = (Reagent?[])Slots.Clone(),
        Wells = Wells.Select(w => new Dictionary<string, decimal>(w, StringComparer.OrdinalIgnoreCase)).ToArray(),
        Context = Context.ToList(),
        ContextOriginals = ContextOriginals.Select(x => new System.Xml.Linq.XElement(x)).ToList(),
        ContextLoaded = ContextLoaded, ContextEditable = ContextEditable,
        Path = Path, Dirty = Dirty
    };
    public static void ValidateSlots(Reagent?[] slots, int slotCount)
    {
        if (slots.Length != slotCount) throw new InvalidDataException($"{slotCount} positions sont requises.");
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < slotCount; i++)
        {
            var r = slots[i];
            if (r is null) continue;
            if (r.Position != i + 1) throw new InvalidDataException($"Position {i + 1} incohérente.");
            if (string.IsNullOrWhiteSpace(r.Name)) throw new InvalidDataException($"Position {i + 1} : le nom du réactif est obligatoire.");
            if (NameProblem(r.Name) is string problem) throw new InvalidDataException($"Position {i + 1} : {problem}");
            if (!names.Add(r.Name)) throw new InvalidDataException($"Le nom « {r.Name} » est utilisé deux fois (majuscules et minuscules sont équivalentes).");
            if (r.Color.A != 255)
                throw new InvalidDataException($"Position {i + 1} : la couleur « {r.FileColor} » doit être opaque, au format #FFRRGGBB.");
        }
    }
    /// <summary>Longest reagent name accepted (requirement 20.10.45).</summary>
    public const int NameMaxLength = 40;
    /// <summary>Returns why a reagent name is refused, or null: 1 to 40 printable characters, without leading or trailing space.</summary>
    public static string? NameProblem(string name)
    {
        if (name.Length == 0) return "le nom du réactif est obligatoire.";
        if (name.Length > NameMaxLength) return $"le nom « {name[..20]}… » dépasse {NameMaxLength} caractères.";
        if (name != name.Trim()) return $"le nom « {name} » ne doit pas commencer ni finir par une espace.";
        if (name.Any(char.IsControl)) return "le nom contient un caractère de contrôle (tabulation, retour à la ligne…).";
        return null;
    }
    /// <summary>Names of traceability fields: non-empty, at most 40 characters, unique ignoring case (requirement 40.10.67).</summary>
    public static void ValidateContextKeys(IEnumerable<string> keys)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string key in keys)
        {
            if (string.IsNullOrWhiteSpace(key)) throw new InvalidDataException("Le nom d’un champ de traçabilité est obligatoire.");
            if (key.Length > NameMaxLength || key != key.Trim() || key.Any(char.IsControl)) throw new InvalidDataException($"Le nom de champ « {key} » doit faire 1 à {NameMaxLength} caractères imprimables.");
            if (!seen.Add(key)) throw new InvalidDataException($"Le champ « {key} » existe déjà (majuscules et minuscules sont équivalentes).");
        }
    }
    /// <summary>Per-reagent totals over the whole plate, in machine position order (requirement 50.10.15).</summary>
    public IEnumerable<(Reagent Reagent, int Wells, decimal Total)> ReagentTotals() =>
        Reagents.Select(r => (r, Wells.Count(w => w.GetValueOrDefault(r.Name) > 0), Wells.Sum(w => w.GetValueOrDefault(r.Name))));
    /// <summary>Matches the plan reagents with a new configuration (old name → new name). Explicit origins from the editor come first
    /// (renaming, 20.10.80); any other reagent keeps its volumes when the new configuration has the same name, ignoring case, wherever its position (20.10.90).
    /// A plan reagent absent from the result is removed (20.10.100).</summary>
    public Dictionary<string, string> MatchReagents(Reagent?[] slots, IReadOnlyDictionary<string, string>? origins = null)
    {
        var mapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (origins is not null) foreach (var o in origins) mapping[o.Key] = o.Value;
        foreach (var old in Reagents.Where(r => !mapping.ContainsKey(r.Name)))
        {
            var same = slots.FirstOrDefault(s => s is not null && string.Equals(s.Name, old.Name, StringComparison.OrdinalIgnoreCase) && !mapping.Values.Contains(s.Name, StringComparer.OrdinalIgnoreCase));
            if (same is not null) mapping[old.Name] = same.Name;
        }
        return mapping;
    }
    /// <summary>Plan reagents that the mapping removes while they are used, with their number of wells.</summary>
    public List<(string Name, int Wells)> RemovedInUse(IReadOnlyDictionary<string, string> mapping) =>
        Reagents.Where(r => !mapping.ContainsKey(r.Name)).Select(r => (r.Name, Wells.Count(w => w.ContainsKey(r.Name)))).Where(x => x.Item2 > 0).ToList();
    /// <summary>True when applying the configuration would change nothing.</summary>
    public bool IsSameConfiguration(Reagent?[] slots, IReadOnlyDictionary<string, string> mapping) =>
        slots.SequenceEqual(Slots) && mapping.All(m => m.Key == m.Value) && mapping.Count == Reagents.Count();
    /// <summary>Replaces the configuration of the plan; volumes follow the mapping and the reagents left out lose their deposits.</summary>
    public void ApplyConfiguration(Reagent?[] slots, IReadOnlyDictionary<string, string> mapping)
    {
        ValidateSlots(slots, SlotCount);
        foreach (var well in Wells)
        {
            var kept = well.Where(x => mapping.ContainsKey(x.Key)).Select(x => (Name: mapping[x.Key], x.Value)).ToList();
            well.Clear(); foreach (var (name, value) in kept) well[name] = value;
        }
        Slots = (Reagent?[])slots.Clone();
        Dirty = true;
    }
    public void SetComposition(IEnumerable<int> targets, IReadOnlyDictionary<string, decimal> volumes)
    {
        var validNames = Slots.Where(x => x is not null).Select(x => x!.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (volumes.Count > SlotCount || volumes.Any(x => !validNames.Contains(x.Key) || x.Value < 0 || x.Value != decimal.Round(x.Value, 1)))
            throw new InvalidDataException("Réactif ou volume invalide. Saisir des dixièmes de µL positifs.");
        if (volumes.Values.Sum() > Capacity) throw new InvalidDataException($"La capacité de {CapacityLabel} est dépassée.");
        int[] destinations = targets.ToArray();
        if (destinations.Any(target => target < 0 || target >= WellCount))
            throw new InvalidDataException("Une destination se trouve en dehors du support.");
        var copy = volumes.Where(x => x.Value > 0).ToDictionary(x => x.Key, x => x.Value, StringComparer.OrdinalIgnoreCase);
        foreach (int target in destinations) Wells[target] = new(copy, StringComparer.OrdinalIgnoreCase);
        Dirty = true;
    }
    /// <summary>Background of the mixed-colour view: white, like the printed sheet (requirement 30.10.50).</summary>
    public static readonly (byte R, byte G, byte B) MixBackground = (255, 255, 255);
    /// <summary>Colour of a well in the mixed view (requirement 30.10.50): RGB average of its reagents weighted by volume,
    /// laid over the white background with opacity min(total / capacité ; 1); halves are rounded up.</summary>
    public (byte R, byte G, byte B) MixedColor(int index)
        => MixedColor(Deposits(index), Total(index));

    public (byte R, byte G, byte B) MixedColor(IEnumerable<(Reagent Reagent, decimal Volume)> deposits, decimal total)
    {
        if (total <= 0) return MixBackground;
        decimal r = 0, g = 0, b = 0;
        decimal divisor = total > decimal.MaxValue / 256 ? total : 1;
        foreach (var (reagent, volume) in deposits)
        {
            decimal weight = volume / divisor;
            r += reagent.Color.R * weight;
            g += reagent.Color.G * weight;
            b += reagent.Color.B * weight;
        }
        decimal alpha = Math.Min(total / Capacity, 1);
        byte Mix(decimal channel, byte background) => (byte)Math.Round(background * (1 - alpha) + channel / (total / divisor) * alpha, MidpointRounding.AwayFromZero);
        return (Mix(r, MixBackground.R), Mix(g, MixBackground.G), Mix(b, MixBackground.B));
    }
    /// <summary>Indices of the wells above the support capacity, in support order (requirements 10.10.80 and 40.10.100).</summary>
    public List<int> OverflowWells() => Enumerable.Range(0, WellCount).Where(i => Total(i) > Capacity).ToList();
    /// <summary>Well identifiers for a message: at most <paramref name="max"/>, followed by "… et N autres".</summary>
    public string WellList(IReadOnlyList<int> wells, int max = 12) =>
        string.Join(", ", wells.Take(max).Select(Id)) + (wells.Count > max ? $" … et {wells.Count - max} autres" : "");
    public static string Volume(decimal value) => value.ToString("0.0", CultureInfo.InvariantCulture);
    private static readonly CultureInfo French = CultureInfo.GetCultureInfo("fr-FR");
    /// <summary>Display form used everywhere in the interface: "30,0".</summary>
    public static string Show(decimal value) => value.ToString("0.0", French);
    /// <summary>Parses a typed volume; accepts "," or "." and treats an empty field as zero.</summary>
    public static decimal ParseVolume(string text, string label)
    {
        string trimmed = text.Trim();
        if (trimmed.Length == 0) return 0;
        if (!decimal.TryParse(trimmed.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal value))
            throw new InvalidDataException($"{label} : « {trimmed} » n’est pas un volume valide. Saisir un nombre positif, par exemple 12,5.");
        if (value != decimal.Round(value, 1))
            throw new InvalidDataException($"{label} : le volume se saisit au dixième de µL (0,1 au plus fin).");
        return value;
    }
}
