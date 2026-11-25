using System.Globalization;
using System.Xml.Linq;

namespace PlateEditor;

public enum SupportGeometry { Rectangle, Honeycomb, Rotor }

public sealed record SupportPosition(string Id, double X, double Y);

public sealed class SupportProfile
{
    private readonly Dictionary<string, int> indices;

    public string FormatCode { get; }
    public string Name { get; }
    public SupportGeometry Geometry { get; }
    public bool IsRectangle => Geometry == SupportGeometry.Rectangle;
    public decimal Capacity { get; }
    public IReadOnlyList<SupportPosition> Positions { get; }
    public IReadOnlyList<string> RowLabels { get; }
    public IReadOnlyList<string> ColumnLabels { get; }
    public int Rows => RowLabels.Count;
    public int Columns => ColumnLabels.Count;
    public double LayoutWidth { get; }
    public double LayoutHeight { get; }

    private SupportProfile(string formatCode, string name, SupportGeometry geometry, decimal capacity,
        SupportPosition[] positions, double width, double height, string[]? rows = null, string[]? columns = null)
    {
        if (capacity <= 0 || capacity != decimal.Round(capacity, 1))
            throw new InvalidDataException($"Capacité invalide pour {name}. Utilisez une valeur positive au dixième de µL.");
        FormatCode = formatCode;
        Name = name;
        Geometry = geometry;
        Capacity = capacity;
        Positions = Array.AsReadOnly(positions);
        LayoutWidth = width;
        LayoutHeight = height;
        RowLabels = Array.AsReadOnly(rows ?? []);
        ColumnLabels = Array.AsReadOnly(columns ?? []);
        indices = new(StringComparer.Ordinal);
        for (int i = 0; i < positions.Length; i++)
            if (string.IsNullOrWhiteSpace(positions[i].Id) || !indices.TryAdd(positions[i].Id, i))
                throw new InvalidDataException($"Identifiant de position vide ou dupliqué pour {name}.");
    }

    public int Index(string id) => indices.TryGetValue(id, out int index)
        ? index : throw new InvalidDataException($"Position « {id} » invalide pour {Name}.");

    public override string ToString() => Name;

    public static SupportProfile Rectangle(string formatCode, string name, decimal capacity, string[] rows, string[] columns)
    {
        if (rows.Length == 0 || columns.Length == 0)
            throw new InvalidDataException($"Repères de grille manquants pour {name}.");
        var positions = rows.SelectMany((row, y) => columns.Select((column, x) =>
            new SupportPosition(row + column, x + 0.5, y + 0.5))).ToArray();
        return new(formatCode, name, SupportGeometry.Rectangle, capacity, positions, columns.Length, rows.Length,
            (string[])rows.Clone(), (string[])columns.Clone());
    }

    public static SupportProfile Honeycomb(string formatCode, string name, decimal capacity,
        IEnumerable<(double Offset, string[] Ids)> rows)
    {
        var rowList = rows.ToArray();
        if (rowList.Length == 0 || rowList.Any(row => row.Ids.Length == 0 || !double.IsFinite(row.Offset) || Math.Abs(row.Offset) > 100))
            throw new InvalidDataException($"Rangées invalides pour {name}.");
        double left = rowList.Min(row => row.Offset);
        double pitch = Math.Sqrt(3) / 2;
        var positions = rowList.SelectMany((row, y) => row.Ids.Select((position, x) =>
            new SupportPosition(position, x + row.Offset - left + 0.5, y * pitch + 0.5))).ToArray();
        return new(formatCode, name, SupportGeometry.Honeycomb, capacity, positions,
            rowList.Max(row => row.Offset + row.Ids.Length) - left, (rowList.Length - 1) * pitch + 1);
    }

    public static SupportProfile Rotor(string formatCode, string name, decimal capacity, string[] positions, double startAngle,
        bool clockwise)
    {
        if (positions.Length < 2 || !double.IsFinite(startAngle))
            throw new InvalidDataException($"Numérotation ou angle de départ invalide pour {name}.");
        var radius = 0.5 / Math.Sin(Math.PI / positions.Length);
        var center = radius + 0.5;
        var layout = positions.Select((position, i) =>
        {
            double angle = (startAngle - 90) * Math.PI / 180 + (clockwise ? 1 : -1) * i * 2 * Math.PI / positions.Length;
            return new SupportPosition(position, center + radius * Math.Cos(angle), center + radius * Math.Sin(angle));
        }).ToArray();
        return new(formatCode, name, SupportGeometry.Rotor, capacity, layout, center * 2, center * 2);
    }
}

public sealed class MachineProfile
{
    public string Id { get; }
    public string Name { get; }
    public int SlotCount { get; }
    public string ModelCode => SlotCount.ToString(CultureInfo.InvariantCulture);
    public int LayoutColumns { get; }
    public IReadOnlyList<int> Layout { get; }

    public MachineProfile(string id, string name, int[][] rows)
    {
        if (rows.Length == 0 || rows[0].Length == 0 || rows.Any(row => row.Length != rows[0].Length))
            throw new InvalidDataException($"Disposition irrégulière pour {name}.");
        var layout = rows.SelectMany(row => row).ToArray();
        var slots = layout.Where(position => position != 0).Order().ToArray();
        if (slots.Length is not (3 or 6 or 9) || !slots.SequenceEqual(Enumerable.Range(1, slots.Length)))
            throw new InvalidDataException($"{name} doit définir 3, 6 ou 9 emplacements distincts et consécutifs.");
        Id = id;
        Name = name;
        SlotCount = slots.Length;
        LayoutColumns = rows[0].Length;
        Layout = Array.AsReadOnly(layout);
    }

    public override string ToString() => Name;
}

public sealed class ProfileCatalog
{
    private static readonly Lazy<ProfileCatalog> Defaults = new(ReadBundled);
    public static ProfileCatalog Bundled => Defaults.Value;
    public static SupportProfile HistoricalSupport => Bundled.FindSupport("96");
    public static MachineProfile HistoricalMachine => Bundled.FindMachineByModel("6");

    private readonly Dictionary<string, SupportProfile> supports;
    private readonly Dictionary<string, MachineProfile> machines;
    private readonly Dictionary<string, MachineProfile> models;

    public IEnumerable<SupportProfile> Supports => supports.Values;
    public IEnumerable<MachineProfile> Machines => machines.Values;

    private ProfileCatalog(IEnumerable<SupportProfile> supports, IEnumerable<MachineProfile> machines)
    {
        this.supports = supports.ToDictionary(support => support.FormatCode, StringComparer.Ordinal);
        this.machines = machines.ToDictionary(machine => machine.Id, StringComparer.Ordinal);
        models = this.machines.Values.ToDictionary(machine => machine.ModelCode, StringComparer.Ordinal);
    }

    public SupportProfile FindSupport(string formatCode) => supports.TryGetValue(formatCode, out var support)
        ? support : throw new InvalidDataException($"Format de support inconnu : « {formatCode} ».");

    public MachineProfile FindMachine(string id) => machines.TryGetValue(id, out var machine)
        ? machine : throw new InvalidDataException($"Machine inconnue : « {id} ».");

    public MachineProfile FindMachineByModel(string modelCode) => models.TryGetValue(modelCode, out var machine)
        ? machine : throw new InvalidDataException($"Modèle de machine inconnu : « {modelCode} ».");

    private static ProfileCatalog ReadBundled()
    {
        using var stream = typeof(ProfileCatalog).Assembly.GetManifestResourceStream("PlateEditor.PipetorDefaults.xml")
            ?? throw new InvalidOperationException("Catalogue PIPETOR intégré introuvable.");
        var root = XDocument.Load(stream).Root;
        if (root?.Name != "Pipetor") throw new InvalidDataException("Racine Pipetor absente du catalogue.");
        var supports = root.Elements("Support").Select(ReadSupport);
        var machines = root.Elements("Machine").Select(element => new MachineProfile(
            Required(element, "id"), Required(element, "name"), element.Elements("Row")
                .Select(row => Tokens(row.Value).Select(token => ParseInt(token, "emplacement")).ToArray()).ToArray()));
        return new(supports, machines);
    }

    private static SupportProfile ReadSupport(XElement e)
    {
        string formatCode = Required(e, "format"), name = Required(e, "name");
        if (!decimal.TryParse(Required(e, "capacity"), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var capacity))
            throw new InvalidDataException($"Capacité invalide pour {name}.");
        var support = Required(e, "geometry") switch
        {
            "rectangle" => SupportProfile.Rectangle(formatCode, name, capacity,
                Tokens(Required(e, "rows")), Tokens(Required(e, "columns"))),
            "honeycomb" => SupportProfile.Honeycomb(formatCode, name, capacity, e.Elements("Row")
                .Select(row => (ParseDouble(Required(row, "offset"), "décalage"), Tokens(row.Value)))),
            "rotor" => SupportProfile.Rotor(formatCode, name, capacity, Tokens(e.Element("Positions")?.Value ?? ""),
                ParseDouble(Required(e, "startAngle"), "angle de départ"), Required(e, "direction") switch
                {
                    "clockwise" => true,
                    "counterclockwise" => false,
                    _ => throw new InvalidDataException($"Sens de numérotation invalide pour {name}.")
                }),
            _ => throw new InvalidDataException($"Géométrie inconnue pour {name}.")
        };
        int count = support.Positions.Count;
        if (support.Geometry switch
            {
                SupportGeometry.Rectangle => count is not (24 or 48 or 96 or 384),
                SupportGeometry.Honeycomb => count != 100,
                _ => count != 72
            })
            throw new InvalidDataException($"Nombre de positions invalide pour {name} : {count}.");
        return support;
    }

    private static string Required(XElement e, string name) => (string?)e.Attribute(name) is { } value && value.Trim().Length > 0
        ? value.Trim() : throw new InvalidDataException($"Attribut {name} manquant dans {e.Name}.");

    private static string[] Tokens(string text) => text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    private static int ParseInt(string text, string label) => int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int value)
        ? value : throw new InvalidDataException($"Valeur de {label} invalide : {text}.");
    private static double ParseDouble(string text, string label) => double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
        ? value : throw new InvalidDataException($"Valeur de {label} invalide : {text}.");
}
