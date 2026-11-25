using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace PlateEditor;

public static class Storage
{
    private static readonly XName Machine = "MachineConfig";
    private static readonly XName ContextConfig = "ContextualDataConfig";
    private static readonly XName Format = "format";
    private static readonly XName Model = "model";
    private static readonly XName LocalMachineId = "machine";
    private static string LocalDirectory => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PlateEditor");
    public static string ConfigPath => Path.Combine(LocalDirectory, "machine.config");

    public sealed record LocalConfig(Dictionary<string, Reagent?[]> Machines, List<string> ContextKeys);

    public static LocalConfig LoadConfig(string path, List<string>? changes = null)
    {
        var root = XDocument.Load(path, LoadOptions.PreserveWhitespace).Root;
        if (root is null || root.Name != Machine && root.Name != "MachineConfigs")
            throw new InvalidDataException("Racine MachineConfig ou MachineConfigs absente.");
        var configurations = new Dictionary<string, Reagent?[]>(StringComparer.Ordinal);
        var report = new OpenReport(new PlatePlan());
        if (root.Name == Machine)
        {
            var historical = ProfileCatalog.HistoricalMachine;
            configurations.Add(historical.Id, ReadConfig(root, historical.SlotCount, report));
        }
        else
        {
            foreach (var configuration in root.Elements(Machine))
            {
                string id = (string?)configuration.Attribute(LocalMachineId) ?? "";
                var machine = ProfileCatalog.Bundled.FindMachine(id);
                if (!configurations.TryAdd(id, ReadConfig(configuration, machine.SlotCount, report)))
                    throw new InvalidDataException($"Configuration dupliquée pour {machine.Name}.");
            }
        }
        var keys = (root.Element(ContextConfig)?.Elements("Key") ?? []).Select(k => k.Value.Trim()).ToList();
        PlatePlan.ValidateContextKeys(keys);
        changes?.AddRange(report.Changes);
        return new(configurations, keys);
    }

    private static Reagent?[] ReadConfig(XElement config, int slotCount, OpenReport report)
    {
        var slots = new Reagent?[slotCount];
        foreach (var element in config.Elements("Reagent"))
        {
            if (!int.TryParse((string?)element.Attribute("position"), out int pos) || pos < 1 || pos > slotCount || slots[pos - 1] is not null)
                throw new InvalidDataException("Position de réactif absente, invalide ou dupliquée.");
            // Spaces and line breaks around a name only come from formatting: they are ignored (requirement 20.10.45).
            string name = ((string?)element.Element("Name") ?? throw new InvalidDataException("Nom de réactif absent.")).Trim();
            // The description is optional (requirement 20.10.30).
            string desc = ((string?)element.Element("Description") ?? "").Trim();
            string color = ((string?)element.Element("Color") ?? throw new InvalidDataException("Couleur absente.")).Trim();
            // Transparency is ignored on reading: the colour becomes opaque and is written back as such (requirement 40.10.84).
            if (System.Text.RegularExpressions.Regex.IsMatch(color, "^#[0-9A-Fa-f]{8}$") && !color.StartsWith("#FF", StringComparison.OrdinalIgnoreCase))
            {
                string opaque = "#FF" + color[3..].ToUpperInvariant();
                report.Changes.Add($"Couleur de {name} : {color} → {opaque} (transparence ignorée)");
                report.OpaqueReagents.Add(name);
                color = opaque;
            }
            slots[pos - 1] = new Reagent(pos, name, desc, Reagent.ParseColor(color));
        }
        PlatePlan.ValidateSlots(slots, slotCount);
        return slots;
    }
    private static XElement WriteConfig(Reagent?[] slots) => new(Machine,
        slots.Where(x => x is not null).Select(x => new XElement("Reagent", new XAttribute("position", x!.Position),
            new XElement("Name", x.Name), new XElement("Description", x.Description), new XElement("Color", x.FileColor))));

    /// <summary>Result of opening a .hts: the plan and the corrections made while reading it (requirement 40.10.84).</summary>
    public sealed class OpenReport(PlatePlan plan)
    {
        public PlatePlan Plan { get; } = plan;
        public List<string> Changes { get; } = [];
        /// <summary>Indices of the wells whose volumes were rounded, from the file order.</summary>
        public List<int> RoundedWells { get; } = [];
        /// <summary>Deposits that the rounding brought to 0,0 µL and that were therefore removed, as "A1 / TbCl3 (0.04)".</summary>
        public List<string> RemovedDeposits { get; } = [];
        public List<string> OpaqueReagents { get; } = [];
        /// <summary>Root-level elements and attributes outside the .hts contract: not written back, so they are reported (requirement 40.10.84).</summary>
        public List<string> IgnoredItems { get; } = [];
    }

    public const string MissingConfigMessage =
        "Le fichier ne contient pas de configuration des réactifs (section MachineConfig). Seuls les plans .hts qui contiennent leur configuration peuvent être ouverts.";

    public static OpenReport LoadPlan(string path)
    {
        XDocument doc;
        try { doc = XDocument.Load(path, LoadOptions.PreserveWhitespace); }
        catch (XmlException ex) { throw new InvalidDataException($"Le fichier n’est pas un XML valide (ligne {ex.LineNumber}).", ex); }
        if (doc.Root?.Name != "PlateExperiment" || doc.Root.Attributes().Any(a => a.IsNamespaceDeclaration))
            throw new InvalidDataException("Racine PlateExperiment sans espace de noms requise.");
        // Plans without their configuration are refused (requirement 40.10.86).
        var config = doc.Root.Element(Machine) ?? throw new InvalidDataException(MissingConfigMessage);
        string? formatCode = (string?)doc.Root.Attribute(Format);
        string? modelCode = (string?)config.Attribute(Model);
        if (formatCode is null && modelCode is null &&
            (doc.Root.Attribute("support") is not null || doc.Root.Attribute("machine") is not null))
            throw new InvalidDataException("Ce fichier a été créé avec le format de démonstration. Ouvrez un plan au format PIPETOR ou un ancien plan du laboratoire.");
        if ((formatCode is null) != (modelCode is null))
            throw new InvalidDataException("Le fichier doit indiquer le format du support dans PlateExperiment et le modèle de machine dans MachineConfig.");
        var catalog = ProfileCatalog.Bundled;
        var (support, machine) = formatCode is null
            ? (ProfileCatalog.HistoricalSupport, ProfileCatalog.HistoricalMachine)
            : (catalog.FindSupport(formatCode), catalog.FindMachineByModel(modelCode!));
        var report = new OpenReport(new PlatePlan(support, machine) { Path = path });
        var plan = report.Plan;
        var changes = report.Changes;
        plan.Slots = ReadConfig(config, machine.SlotCount, report);
        var names = plan.Slots.Where(x => x is not null).Select(x => x!.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        // Every section is kept intact (requirement 40.10.65). A single section made of Entry key/value lines is editable.
        var contexts = doc.Root.Elements("ContextualData").ToList();
        plan.ContextOriginals = contexts.Select(c => new XElement(c)).ToList();
        plan.ContextEditable = contexts.Count == 0 || contexts.Count == 1 && IsEditableContext(contexts[0]);
        if (contexts.Count == 1 && plan.ContextEditable)
            foreach (var entry in contexts[0].Elements("Entry")) plan.Context.Add(new((string)entry.Attribute("key")!, entry.Value));
        plan.ContextLoaded = plan.Context.ToList();
        // Anything else outside the contract is not written back: it is reported instead of being lost silently.
        foreach (var attribute in doc.Root.Attributes().Where(a => a.Name != Format)) report.IgnoredItems.Add($"attribut {attribute.Name.LocalName}");
        foreach (var element in doc.Root.Elements().Where(e => e.Name != Machine && e.Name != "ContextualData" && e.Name != "Well"))
            report.IgnoredItems.Add($"élément <{element.Name.LocalName}>");
        if (doc.Root.Elements(Machine).Count() > 1) report.IgnoredItems.Add("deuxième section <MachineConfig>");
        if (report.IgnoredItems.Count > 0) changes.Add("Non réenregistrés : " + string.Join(", ", report.IgnoredItems));
        var seen = new HashSet<int>();
        var unknown = new List<string>();
        foreach (var well in doc.Root.Elements("Well"))
        {
            int index = plan.Index(((string?)well.Element("Id") ?? "").Trim());
            if (!seen.Add(index)) throw new InvalidDataException($"Puits {plan.Id(index)} dupliqué.");
            var seenReagents = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var volume in well.Elements("Volume"))
            {
                string name = ((string?)volume.Attribute("reagent") ?? "").Trim();
                if (!names.Contains(name)) { unknown.Add($"{plan.Id(index)} : {name}"); continue; }
                if (!decimal.TryParse((string?)volume.Attribute("value"), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal raw) || raw < 0)
                    throw new InvalidDataException($"Volume invalide dans {plan.Id(index)} pour {name}.");
                if (!seenReagents.Add(name)) throw new InvalidDataException($"Dépôt {name} dupliqué dans {plan.Id(index)}.");
                decimal rounded = Math.Round(raw, 1, MidpointRounding.AwayFromZero);
                if (rounded != raw)
                {
                    changes.Add($"{plan.Id(index)} / {name} : {raw.ToString(CultureInfo.InvariantCulture)} → {PlatePlan.Volume(rounded)} µL");
                    if (!report.RoundedWells.Contains(index)) report.RoundedWells.Add(index);
                    if (rounded == 0) report.RemovedDeposits.Add($"{plan.Id(index)} / {name} ({raw.ToString(CultureInfo.InvariantCulture)})");
                }
                if (rounded > 0) plan.Wells[index][name] = rounded;
            }
        }
        // Unknown reagents are refused rather than silently dropped (requirement 40.10.88).
        if (unknown.Count > 0) throw new InvalidDataException("Réactifs absents de la configuration du plan : " + string.Join(", ", unknown) + ".");
        plan.Dirty = changes.Count > 0;
        return report;
    }
    /// <summary>True when the section only holds Entry elements with a single, non-empty and unique key attribute and text content.</summary>
    private static bool IsEditableContext(XElement context)
    {
        if (context.HasAttributes || context.Nodes().Any(n => n is XText t && !string.IsNullOrWhiteSpace(t.Value) || n is XComment or XProcessingInstruction)) return false;
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var element in context.Elements())
        {
            if (element.Name != "Entry" || element.HasElements || element.Attributes().Count() != 1) return false;
            string? key = (string?)element.Attribute("key");
            if (string.IsNullOrWhiteSpace(key) || !keys.Add(key)) return false;
        }
        return true;
    }
    private static IEnumerable<XElement> WriteContext(PlatePlan plan)
    {
        // Unchanged or not editable: the sections read from the file are written back as they were.
        if (plan.ContextOriginals.Count > 0 && (!plan.ContextEditable || plan.Context.SequenceEqual(plan.ContextLoaded)))
            return plan.ContextOriginals.Select(x => new XElement(x)).ToList();
        if (plan.Context.Count == 0) return [];
        return [new XElement("ContextualData", plan.Context.Select(e => new XElement("Entry", new XAttribute("key", e.Key), e.Value)))];
    }
    public static void SavePlan(PlatePlan plan, string path)
    {
        var catalog = ProfileCatalog.Bundled;
        if (plan.Support != catalog.FindSupport(plan.Support.FormatCode) || plan.Machine != catalog.FindMachineByModel(plan.Machine.ModelCode))
            throw new InvalidDataException("Le plan doit utiliser un support et une machine du catalogue PIPETOR.");

        PlatePlan.ValidateSlots(plan.Slots, plan.SlotCount);
        if (plan.Wells.Length != plan.WellCount)
            throw new InvalidDataException($"Nombre de positions incohérent pour {plan.Support.Name}.");
        var names = plan.Slots.Where(x => x is not null).Select(x => x!.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < plan.WellCount; i++)
            if (plan.Wells[i].Any(v => !names.Contains(v.Key) || v.Value < 0 || v.Value != decimal.Round(v.Value, 1)))
                throw new InvalidDataException($"Dépôt invalide dans {plan.Id(i)}. Enregistrement annulé.");
        var config = WriteConfig(plan.Slots);
        config.SetAttributeValue(Model, plan.Machine.ModelCode);
        var root = new XElement("PlateExperiment", new XAttribute(Format, plan.Support.FormatCode), config);
        root.Add(WriteContext(plan));
        for (int i = 0; i < plan.WellCount; i++)
        {
            if (!plan.Wells[i].Values.Any(volume => volume > 0)) continue;
            var well = new XElement("Well", new XElement("Id", plan.Id(i)));
            foreach (var reagent in plan.Slots.Where(x => x is not null && plan.Wells[i].GetValueOrDefault(x.Name) > 0).Select(x => x!))
                well.Add(new XElement("Volume", new XAttribute("reagent", reagent.Name), new XAttribute("value", PlatePlan.Volume(plan.Wells[i][reagent.Name]))));
            root.Add(well);
        }
        WriteAtomic(new XDocument(new XDeclaration("1.0", "utf-8", null), root), path);
    }
    public static void SaveConfig(LocalConfig config, string path)
    {
        var root = new XElement("MachineConfigs");
        foreach (var (id, slots) in config.Machines.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            PlatePlan.ValidateSlots(slots, ProfileCatalog.Bundled.FindMachine(id).SlotCount);
            var machine = WriteConfig(slots);
            machine.SetAttributeValue(LocalMachineId, id);
            root.Add(machine);
        }
        PlatePlan.ValidateContextKeys(config.ContextKeys);
        if (config.ContextKeys.Count > 0)
            root.Add(new XElement(ContextConfig, config.ContextKeys.Select(k => new XElement("Key", k))));
        WriteAtomic(new XDocument(new XDeclaration("1.0", "utf-8", null), root), path);
    }
    private static void WriteAtomic(XDocument doc, string path)
    {
        string full = System.IO.Path.GetFullPath(path), dir = System.IO.Path.GetDirectoryName(full)!;
        Directory.CreateDirectory(dir);
        string temp = System.IO.Path.Combine(dir, "." + Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            using (var writer = XmlWriter.Create(stream, new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true })) doc.Save(writer);
            if (File.Exists(full)) File.Replace(temp, full, null); else File.Move(temp, full);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
}
