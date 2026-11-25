using System.ComponentModel;
using System.Windows.Media;

namespace PlateEditor;

public sealed class VolumeEntry(Reagent reagent, decimal capacity, string initial) : INotifyPropertyChanged
{
    public double Maximum => (double)capacity;
    private string text = initial;
    private readonly string original = initial;

    public string Name => reagent.Name;
    public string Tooltip => $"{reagent.Label} · emplacement {reagent.Position} · volume en µL";
    public Brush Swatch { get; } = Dialogs.Solid(reagent.FileColor);
    public bool Edited => Text != original;
    public event PropertyChangedEventHandler? PropertyChanged;

    public string Text
    {
        get => text;
        set
        {
            if (text == value) return;
            text = value;
            PropertyChanged?.Invoke(this, new(nameof(Text)));
            PropertyChanged?.Invoke(this, new(nameof(SliderVolume)));
            PropertyChanged?.Invoke(this, new(nameof(Border)));
        }
    }

    public double SliderVolume
    {
        get => TryVolume(out decimal value) ? (double)Math.Min(value, capacity) : 0;
        set
        {
            decimal rounded = decimal.Round((decimal)value, 1, MidpointRounding.AwayFromZero);
            if (TryVolume(out decimal current) && current == rounded) return;
            Text = PlatePlan.Show(rounded);
        }
    }

    public Brush Border => Dialogs.Brush(TryVolume(out _) ? "InputLine" : "Danger");
    public decimal Volume => PlatePlan.ParseVolume(Text, Name);

    public bool TryVolume(out decimal value)
    {
        try { value = Volume; return true; }
        catch (InvalidDataException) { value = 0; return false; }
    }
}
