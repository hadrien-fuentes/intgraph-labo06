using System.Globalization;

namespace PlateEditor;

public sealed record Reagent(int Position, string Name, string Description, System.Drawing.Color Color)
{
    public string FileColor => $"#{Color.ToArgb():X8}";
    public string Rgb => "#" + FileColor[3..];

    public static System.Drawing.Color ParseColor(string text)
    {
        if (!System.Text.RegularExpressions.Regex.IsMatch(text, "^#FF[0-9A-Fa-f]{6}$", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            throw new InvalidDataException($"Couleur « {text} » invalide. Indiquez une couleur opaque.");
        return System.Drawing.Color.FromArgb(int.Parse(text.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
    }

    /// <summary>"Name — Description", or the name alone when the optional description is empty.</summary>
    public string Label => string.IsNullOrWhiteSpace(Description) ? Name : $"{Name} — {Description}";
}

