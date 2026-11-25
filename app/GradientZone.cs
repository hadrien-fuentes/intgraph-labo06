namespace PlateEditor;

/// <summary>Rectangular zone with reference positions at its top-left, top-right and bottom-left.</summary>
public sealed record GradientZone(SupportProfile Support, int Row, int Column, int Rows, int Columns)
{
    public static GradientZone Entire(SupportProfile support) => support.IsRectangle
        ? new(support, 0, 0, support.Rows, support.Columns)
        : throw new InvalidDataException("Le dégradé est disponible sur les plaques rectangulaires.");

    public int TopLeft => Row * Support.Columns + Column;
    public int TopRight => TopLeft + Columns - 1;
    public int BottomLeft => (Row + Rows - 1) * Support.Columns + Column;
    public int BottomRight => BottomLeft + Columns - 1;
    public int[] References => new[] { TopLeft, TopRight, BottomLeft }.Distinct().ToArray();
    public bool IsPlate => Row == 0 && Column == 0 && Rows == Support.Rows && Columns == Support.Columns;
    public IEnumerable<int> Wells => Enumerable.Range(Row, Rows)
        .SelectMany(row => Enumerable.Range(Column, Columns).Select(col => row * Support.Columns + col));
    public string Label => IsPlate ? "toute la plaque" : $"{Support.Positions[TopLeft].Id} → {Support.Positions[BottomRight].Id}";
}
