using System.Globalization;
using System.Xml.Linq;
using PlateEditor;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-CH");

Check("Coordonnées de la plaque", () =>
{
    var plan = NewPlan();
    for (int index = 0; index < plan.WellCount; index++)
        Equal(index, plan.Index(plan.Id(index)));
    foreach (string invalid in new[] { "", "A", "A01", "A0", "A13", "I1", "A1 " })
        Reject(() => plan.Index(invalid));
});

Check("Déplacement clavier sur les différents supports", () =>
{
    var catalog = ProfileCatalog.Bundled;
    var plate = catalog.FindSupport("384");
    int p24 = plate.Index("P24");
    Equal(plate.Index("O24"), PlateOperations.StepPosition(plate, p24, -1, 0));
    Equal(plate.Index("P23"), PlateOperations.StepPosition(plate, p24, 0, -1));
    Equal(p24, PlateOperations.StepPosition(plate, p24, 1, 0));
    Equal(p24, PlateOperations.StepPosition(plate, p24, 0, 1));
    Equal(0, PlateOperations.StepPosition(plate, 0, -1, 0));
    Equal(plate.Index("B1"), PlateOperations.StepPosition(plate, 0, 1, 0));
    Equal(plate.Index("A2"), PlateOperations.StepPosition(plate, 0, 0, 1));

    var honeycomb = catalog.FindSupport("H100");
    Equal(honeycomb.Index("11"), PlateOperations.StepPosition(honeycomb, honeycomb.Index("10"), 0, 1));
    var rotor = catalog.FindSupport("R72");
    Equal(rotor.Index("2"), PlateOperations.StepPosition(rotor, 0, 0, 1));
    Equal(0, PlateOperations.StepPosition(rotor, 0, 0, -1));
    Equal(rotor.Index("72"), PlateOperations.StepPosition(rotor, rotor.Index("72"), 1, 0));
});

Check("Saisie et capacité", () =>
{
    var plan = NewPlan();
    Equal(12.5m, PlatePlan.ParseVolume("12,5", "Rouge"));
    Equal(12.5m, PlatePlan.ParseVolume("12.5", "Rouge"));
    Reject(() => PlatePlan.ParseVolume("-1", "Rouge"));
    Reject(() => PlatePlan.ParseVolume("12,51", "Rouge"));
    plan.SetComposition([0, 1], new Dictionary<string, decimal> { ["Rouge"] = plan.Capacity });
    Reject(() => plan.SetComposition([0, 1], new Dictionary<string, decimal> { ["Rouge"] = plan.Capacity + 0.1m }));
    Equal(plan.Capacity, plan.Total(0));
    Equal(plan.Capacity, plan.Total(1));
});

Check("Couleur du mélange et opacité", () =>
{
    var plan = NewPlan();
    Equal(((byte)255, (byte)255, (byte)255), plan.MixedColor(0));
    plan.Wells[0]["Rouge"] = 100;
    Equal(((byte)255, (byte)128, (byte)128), plan.MixedColor(0));
    plan.Wells[0]["Bleu"] = 100;
    Equal(((byte)128, (byte)0, (byte)128), plan.MixedColor(0));
    plan.Wells[0]["Bleu"] = 200;
    Equal(((byte)85, (byte)0, (byte)170), plan.MixedColor(0));
});

Check("Dégradé sur un rectangle et ajustement", () =>
{
    var plan = NewPlan();
    var zone = new GradientZone(plan.Support, 1, 1, 3, 5);
    plan.Wells[zone.TopLeft]["Rouge"] = 10;
    plan.Wells[zone.TopRight]["Rouge"] = 30;
    plan.Wells[zone.BottomLeft]["Rouge"] = 50;
    plan.Wells[0]["Bleu"] = 160;
    var output = PlateOperations.Gradient(plan, zone);
    Equal(20m, output[plan.Index("B4")]["Rouge"]);
    Equal(30m, output[plan.Index("C2")]["Rouge"]);
    Equal(70m, output[plan.Index("D6")]["Rouge"]);
    Equal(160m, output[0]["Bleu"]);
    Equal(0m, plan.Total(zone.BottomRight));
    var well = new Dictionary<string, decimal> { ["Rouge"] = 150, ["Bleu"] = 100 };
    PlateOperations.Fit(well, plan.Slots, plan.Capacity);
    Equal(120m, well["Rouge"]);
    Equal(80m, well["Bleu"]);
});

Check("Renommage et historique", () =>
{
    var plan = NewPlan();
    plan.SetComposition([0], new Dictionary<string, decimal> { ["Rouge"] = 45 });
    var history = new History();
    history.Record(plan.Clone());
    var slots = (Reagent?[])plan.Slots.Clone();
    slots[0] = slots[0]! with { Name = "Rose" };
    plan.ApplyConfiguration(slots, plan.MatchReagents(slots, new Dictionary<string, string> { ["Rouge"] = "Rose" }));
    Equal(45m, plan.Wells[0]["Rose"]);
    var before = history.Undo(plan);
    Equal(45m, before.Wells[0]["Rouge"]);
    Equal(45m, history.Redo(before).Wells[0]["Rose"]);
});

var folder = Directory.CreateTempSubdirectory("plate-verification-");
try
{
    var catalog = ProfileCatalog.Bundled;

    Check("Référentiel PIPETOR officiel", () =>
    {
        var rectangles = new (string Format, int Rows, int Columns, decimal Capacity)[]
        {
            ("24", 4, 6, 2000), ("48", 6, 8, 1000), ("96", 8, 12, 200), ("384", 16, 24, 50)
        };
        Equal(6, catalog.Supports.Count());
        foreach (var (code, rows, columns, capacity) in rectangles)
        {
            var support = catalog.FindSupport(code);
            Equal(rows, support.Rows);
            Equal(columns, support.Columns);
            Equal(capacity, support.Capacity);
            Equal(rows * columns, support.Positions.Count);
            for (int i = 0; i < support.Positions.Count; i++)
                Equal($"{(char)('A' + i / columns)}{i % columns + 1}", support.Positions[i].Id);
        }

        var honeycomb = catalog.FindSupport("H100");
        Equal(400m, honeycomb.Capacity);
        Equal(100, honeycomb.Positions.Count);
        Equal(0.5, honeycomb.Positions[10].X - honeycomb.Positions[0].X);
        Equal(honeycomb.Positions[0].X, honeycomb.Positions[20].X);
        Equal(true, honeycomb.Positions[10].Y > honeycomb.Positions[0].Y);

        var rotor = catalog.FindSupport("R72");
        Equal(100m, rotor.Capacity);
        Equal(72, rotor.Positions.Count);
        Equal(true, Math.Abs(rotor.Positions[0].X - rotor.LayoutWidth / 2) < 0.000001);
        Equal(true, rotor.Positions[0].Y < rotor.LayoutHeight / 2);
        Equal(true, rotor.Positions[1].X > rotor.Positions[0].X);

        foreach (var support in new[] { honeycomb, rotor })
            for (int i = 0; i < support.Positions.Count; i++)
                Equal((i + 1).ToString(CultureInfo.InvariantCulture), support.Positions[i].Id);

        Equal("3,6,9", string.Join(",", catalog.Machines.Select(m => m.SlotCount).Order()));
        foreach (var machine in catalog.Machines)
        {
            Equal($"PIPETOR {machine.ModelCode}", machine.Name);
            int columns = machine.SlotCount / 3;
            Equal(columns, machine.LayoutColumns);
            Equal(true, machine.Layout.SequenceEqual(
                Enumerable.Range(0, 3).SelectMany(row => Enumerable.Range(0, columns).Select(col => col * 3 + row + 1))));
        }
    });

    Check("Aller-retour HTS officiel sur les 18 combinaisons", () =>
    {
        int combinations = 0;
        foreach (var support in catalog.Supports)
            foreach (var machine in catalog.Machines)
            {
                combinations++;
                var plan = new PlatePlan(support, machine);
                int last = plan.WellCount - 1;
                int slot = machine.SlotCount - 1;
                var reagent = new Reagent(slot + 1, "Réactif test", "", Reagent.ParseColor("#FF205EE4"));
                plan.Slots[slot] = reagent;
                plan.SetComposition([0, last], new Dictionary<string, decimal> { [reagent.Name] = plan.Capacity });
                Reject(() => plan.SetComposition([0, last], new Dictionary<string, decimal> { [reagent.Name] = plan.Capacity + 0.1m }));
                Equal(plan.Capacity, plan.Total(0));
                plan.Wells[last][reagent.Name] += 0.1m;
                plan.Context.Add(new("Support", support.Name));

                string path = Path.Combine(folder.FullName, $"{support.FormatCode}-{machine.ModelCode}.hts");
                Storage.SavePlan(plan, path);
                var root = XDocument.Load(path).Root!;
                Equal("PlateExperiment", root.Name.LocalName);
                var format = root.Attributes().Single();
                Equal("format", format.Name.LocalName);
                Equal(support.FormatCode, format.Value);
                var model = root.Element("MachineConfig")!.Attributes().Single();
                Equal("model", model.Name.LocalName);
                Equal(machine.ModelCode, model.Value);
                Equal(true, root.Elements("Well").Select(well => (string?)well.Element("Id")).SequenceEqual([plan.Id(0), plan.Id(last)]));

                var loaded = Storage.LoadPlan(path).Plan;
                Equal(false, loaded.Dirty);
                Equal(support, loaded.Support);
                Equal(machine, loaded.Machine);
                Equal(reagent, loaded.Slots[slot]);
                Equal(plan.Capacity, loaded.Total(0));
                Equal(plan.Capacity + 0.1m, loaded.Total(last));
                Equal(last, loaded.OverflowWells().Single());
                Equal(support.Name, loaded.Context.Single().Value);
                Equal(machine, loaded.Clone().Machine);
            }
        Equal(18, combinations);
    });

    Check("Collage, bords et dégradé sur les nouveaux supports", () =>
    {
        var support = catalog.FindSupport("384");
        var machine = catalog.FindMachineByModel("9");
        var plan = new PlatePlan(support, machine);
        plan.Slots[8] = new Reagent(9, "Bleu", "", Reagent.ParseColor("#FF205EE4"));
        var zone = new GradientZone(support, 3, 10, 3, 4);
        plan.Wells[zone.TopLeft]["Bleu"] = 5;
        plan.Wells[zone.TopRight]["Bleu"] = 14;
        plan.Wells[zone.BottomLeft]["Bleu"] = 11;
        plan.Wells[1]["Bleu"] = 1;
        var output = PlateOperations.Gradient(plan, zone);
        Equal(20m, output[zone.BottomRight]["Bleu"]);
        Equal(1m, output[1]["Bleu"]);
        var destinations = PlateOperations.PasteDestinations(support, 2, 2, [zone.TopLeft]);
        Equal(3, destinations[zone.TopLeft + support.Columns + 1]);
        Reject(() => PlateOperations.PasteDestinations(support, 2, 2, [plan.WellCount - 1]));
        Reject(() => PlateOperations.PasteDestinations(support, 2, 2, [0, 1]));
        foreach (var special in catalog.Supports.Where(s => !s.IsRectangle))
        {
            var spot = special.Positions.Count - 1;
            Equal(2, PlateOperations.PasteDestinations(special, 1, 1, [0, spot]).Count);
            Reject(() => PlateOperations.PasteDestinations(special, 2, 2, [0]));
            Reject(() => PlateOperations.Gradient(new PlatePlan(special, machine)));
        }
    });

    Check("Validation des codes, des repères et des fichiers de démonstration", () =>
    {
        string path = Path.Combine(folder.FullName, "invalid-profile.hts");
        foreach (string input in new[]
        {
            "<PlateExperiment format='384'><MachineConfig/></PlateExperiment>",
            "<PlateExperiment><MachineConfig model='9'/></PlateExperiment>",
            "<PlateExperiment format='inconnu'><MachineConfig model='9'/></PlateExperiment>",
            "<PlateExperiment format='384'><MachineConfig model='09'/></PlateExperiment>",
            "<PlateExperiment format='H100'><MachineConfig model='9'/><Well><Id>101</Id></Well></PlateExperiment>",
            "<PlateExperiment format='R72'><MachineConfig model='6'/><Well><Id>73</Id></Well></PlateExperiment>",
            "<PlateExperiment format='H100'><MachineConfig model='9'/><Well><Id>A1</Id></Well></PlateExperiment>",
            "<PlateExperiment format='24'><MachineConfig model='3'><Reagent position='4'><Name>R</Name><Color>#FF205EE4</Color></Reagent></MachineConfig></PlateExperiment>"
        })
        {
            File.WriteAllText(path, input);
            Reject(() => Storage.LoadPlan(path));
        }

        File.WriteAllText(path, "<PlateExperiment support='plate-96' machine='legacy-6'><MachineConfig/></PlateExperiment>");
        Reject(() => Storage.LoadPlan(path), "format de démonstration");

        File.WriteAllText(path, "<PlateExperiment format='H100' capacity='1000'><MachineConfig model='9'/><Well><Id>57</Id></Well></PlateExperiment>");
        var report = Storage.LoadPlan(path);
        Equal(400m, report.Plan.Capacity);
        Equal(56, report.Plan.Index("57"));
        Equal("attribut capacity", report.IgnoredItems.Single());
    });

    Check("Migration des réglages historiques et défauts par modèle", () =>
    {
        string path = Path.Combine(folder.FullName, "old-machine.config");
        File.WriteAllText(path, """
            <MachineConfig>
              <Reagent position="6"><Name>Historique</Name><Color>#FF205EE4</Color></Reagent>
              <ContextualDataConfig><Key>Lot</Key></ContextualDataConfig>
            </MachineConfig>
            """);
        var config = Storage.LoadConfig(path);
        foreach (string model in new[] { "3", "9" })
        {
            var machine = catalog.FindMachineByModel(model);
            var slots = new Reagent?[machine.SlotCount];
            slots[^1] = new Reagent(machine.SlotCount, machine.Name, "", Reagent.ParseColor("#FFCC2200"));
            config.Machines[machine.Id] = slots;
        }
        Storage.SaveConfig(config, path);
        config = Storage.LoadConfig(path);
        Equal("PIPETOR 3", config.Machines["pipetor-3"][2]!.Name);
        Equal("Historique", config.Machines["legacy-6"][5]!.Name);
        Equal("PIPETOR 9", config.Machines["pipetor-9"][8]!.Name);
        Equal("Lot", config.ContextKeys.Single());
    });

    Check("Lecture et réécriture HTS", () =>
    {
        string source = Path.Combine(folder.FullName, "source.hts");
        string output = Path.Combine(folder.FullName, "output.hts");
        File.WriteAllText(source, """
            <PlateExperiment>
              <MachineConfig>
                <Reagent position="1"><Name>Rouge</Name><Color>#D8FF0000</Color></Reagent>
                <Reagent position="2"><Name>Bleu</Name><Color>#FF0000FF</Color></Reagent>
              </MachineConfig>
              <ContextualData><Autre format="conservé">Lot</Autre></ContextualData>
              <ContextualData><Entry key="Opérateur">NexLab</Entry></ContextualData>
              <Well><Id>A1</Id><Volume reagent="Rouge" value="200.05"/><Volume reagent="Bleu" value="0.04"/></Well>
              <Well><Id>A2</Id><Volume reagent="Bleu" value="1.25"/></Well>
            </PlateExperiment>
            """);
        var report = Storage.LoadPlan(source);
        Equal(true, report.Plan.Dirty);
        Equal(ProfileCatalog.HistoricalSupport, report.Plan.Support);
        Equal(ProfileCatalog.HistoricalMachine, report.Plan.Machine);
        Equal(200.1m, report.Plan.Total(0));
        Equal(1.3m, report.Plan.Total(1));
        Equal(0, report.Plan.OverflowWells().Single());
        Equal(1, report.RemovedDeposits.Count);
        Equal("Rouge", report.OpaqueReagents.Single());
        Equal("#FFFF0000", report.Plan.Slots[0]!.FileColor);
        Equal(false, report.Plan.ContextEditable);

        Storage.SavePlan(report.Plan, output);
        Storage.SavePlan(report.Plan, output);
        var roundTrip = Storage.LoadPlan(output);
        Equal(false, roundTrip.Plan.Dirty);
        Equal(200.1m, roundTrip.Plan.Total(0));
        Equal(1.3m, roundTrip.Plan.Total(1));
        var xml = XDocument.Load(output);
        var sourceContexts = XDocument.Load(source).Root!.Elements("ContextualData").ToList();
        var outputContexts = xml.Root!.Elements("ContextualData").ToList();
        Equal(sourceContexts.Count, outputContexts.Count);
        Equal(true, sourceContexts.Zip(outputContexts, XNode.DeepEquals).All(equal => equal));
        Equal("96", (string?)xml.Root!.Attribute("format"));
        Equal("6", (string?)xml.Root!.Element("MachineConfig")!.Attribute("model"));
        Equal("200.1", (string?)xml.Root?.Element("Well")?.Element("Volume")?.Attribute("value"));
        Equal(2, xml.Root!.Elements("ContextualData").Count());
        Equal(0, folder.GetFiles("*.tmp").Length);
    });

    Check("Refus des fichiers incompatibles", () =>
    {
        string path = Path.Combine(folder.FullName, "invalid.hts");
        File.WriteAllText(path, "<PlateExperiment/>");
        Reject(() => Storage.LoadPlan(path));
        File.WriteAllText(path, """
            <PlateExperiment><MachineConfig/>
              <Well><Id>A1</Id><Volume reagent="Inconnu" value="1.0"/></Well>
            </PlateExperiment>
            """);
        Reject(() => Storage.LoadPlan(path));
    });

    Check("Configuration locale et traçabilité", () =>
    {
        string path = Path.Combine(folder.FullName, "machine.config");
        var plan = NewPlan();
        Storage.SaveConfig(new(new() { [plan.Machine.Id] = plan.Slots }, ["Opérateur", "Lot"]), path);
        var config = Storage.LoadConfig(path);
        Equal(true, plan.Slots.SequenceEqual(config.Machines[plan.Machine.Id]));
        Equal("Opérateur,Lot", string.Join(",", config.ContextKeys));
    });
}
finally { folder.Delete(recursive: true); }

static PlatePlan NewPlan()
{
    var plan = new PlatePlan();
    plan.Slots[0] = new Reagent(1, "Rouge", "", Reagent.ParseColor("#FFFF0000"));
    plan.Slots[1] = new Reagent(2, "Bleu", "", Reagent.ParseColor("#FF0000FF"));
    return plan;
}

static void Check(string name, Action test)
{
    test();
    Console.WriteLine($"OK  {name}");
}

static void Equal<T>(T expected, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
        throw new InvalidOperationException($"Attendu {expected}, obtenu {actual}.");
}

static void Reject(Action action, string? expectedMessage = null)
{
    try { action(); }
    catch (InvalidDataException ex) when (expectedMessage is null || ex.Message.Contains(expectedMessage, StringComparison.Ordinal)) { return; }
    throw new InvalidOperationException("Un refus était attendu.");
}
