namespace PlateEditor;

public static class PlateOperations
{
    internal static int StepPosition(SupportProfile support, int index, int rowDelta, int columnDelta)
    {
        if (!support.IsRectangle)
            return Math.Clamp(index + rowDelta + columnDelta, 0, support.Positions.Count - 1);

        int row = Math.Clamp(index / support.Columns + rowDelta, 0, support.Rows - 1);
        int column = Math.Clamp(index % support.Columns + columnDelta, 0, support.Columns - 1);
        return row * support.Columns + column;
    }

    public static Dictionary<string, decimal>[] Gradient(PlatePlan plan) => Gradient(plan, GradientZone.Entire(plan.Support));

    /// <summary>Gradient over a rectangular zone from its top-left, top-right and bottom-left wells (requirements 30.10.120 and 30.10.125). Wells outside the zone are unchanged.</summary>
    public static Dictionary<string, decimal>[] Gradient(PlatePlan plan, GradientZone zone)
    {
        if (!plan.Support.IsRectangle || zone.Support != plan.Support || zone.Row < 0 || zone.Column < 0 ||
            zone.Rows <= 0 || zone.Columns <= 0 || zone.Rows > plan.Support.Rows - zone.Row || zone.Columns > plan.Support.Columns - zone.Column)
            throw new InvalidDataException("Zone de dégradé invalide pour ce support.");
        var output = plan.Wells.Select(w => new Dictionary<string, decimal>(w, StringComparer.OrdinalIgnoreCase)).ToArray();
        foreach (var r in plan.Slots.Where(x => x is not null).Select(x => x!))
        {
            decimal a = plan.Wells[zone.TopLeft].GetValueOrDefault(r.Name), b = plan.Wells[zone.TopRight].GetValueOrDefault(r.Name), c = plan.Wells[zone.BottomLeft].GetValueOrDefault(r.Name);
            foreach (int i in zone.Wells)
            {
                decimal x = zone.Columns == 1 ? 0 : (i % zone.Support.Columns - zone.Column) / (decimal)(zone.Columns - 1);
                decimal y = zone.Rows == 1 ? 0 : (i / zone.Support.Columns - zone.Row) / (decimal)(zone.Rows - 1);
                decimal value = Math.Max(0, Math.Round(a + x * (b - a) + y * (c - a), 1, MidpointRounding.AwayFromZero));
                if (value == 0) output[i].Remove(r.Name); else output[i][r.Name] = value;
            }
        }
        return output;
    }
    /// <summary>Maps each destination to the corresponding offset in the copied block.</summary>
    public static Dictionary<int, int> PasteDestinations(SupportProfile support, int rows, int columns, IEnumerable<int> anchors)
    {
        bool single = rows == 1 && columns == 1;
        if (rows < 1 || columns < 1 || (!single && !support.IsRectangle))
            throw new InvalidDataException("Seule une position peut être collée sur ce support.");

        var destinations = new Dictionary<int, int>();
        foreach (int anchor in anchors)
        {
            if (anchor < 0 || anchor >= support.Positions.Count)
                throw new InvalidDataException("La destination ne se trouve pas sur le support.");
            if (single)
            {
                destinations[anchor] = 0;
                continue;
            }

            int row = anchor / support.Columns, column = anchor % support.Columns;
            if (rows > support.Rows - row || columns > support.Columns - column)
                throw new InvalidDataException($"Une zone de {rows} × {columns} puits collée à partir de {support.Positions[anchor].Id} sortirait de la plaque. Aucun puits n’a changé.");

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < columns; c++)
                    if (!destinations.TryAdd((row + r) * support.Columns + column + c, r * columns + c))
                        throw new InvalidDataException("Les zones collées se chevaucheraient. Aucun puits n’a changé.");
        }
        return destinations;
    }

    public static void Fit(Dictionary<string, decimal> well, Reagent?[] slots, decimal capacity)
    {
        decimal total = well.Values.Sum();
        if (total <= capacity) return;
        var ordered = slots.Where(x => x is not null && well.ContainsKey(x.Name)).Select(x => x!).ToList();
        var amounts = ordered.Select(r => (r, raw: well[r.Name] / total * capacity)).ToList();
        var units = amounts.ToDictionary(x => x.r.Name, x => decimal.Floor(x.raw * 10), StringComparer.OrdinalIgnoreCase);
        int remaining = decimal.ToInt32(capacity * 10 - units.Values.Sum());
        foreach (var item in amounts.OrderByDescending(x => x.raw * 10 - decimal.Floor(x.raw * 10)).ThenBy(x => x.r.Position).Take(remaining)) units[item.r.Name]++;
        well.Clear();
        foreach (var r in ordered) if (units[r.Name] > 0) well[r.Name] = units[r.Name] / 10m;
    }
}
