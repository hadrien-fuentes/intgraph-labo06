using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PlateEditor;

public enum Tone { Question, Info, Warning, Error }

public static class Dialogs
{
    public static Brush Brush(string key) => (Brush)Application.Current.FindResource(key);
    public static Brush Solid(string argb) => new SolidColorBrush((Color)ColorConverter.ConvertFromString(argb));

    public static Window ActiveWindow() => Owner() ?? Application.Current.MainWindow;
    private static Window? Owner()
    {
        var active = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive && w.IsVisible);
        var main = Application.Current.MainWindow;
        return active ?? (main is { IsVisible: true } ? main : null);
    }

    /// <summary>Returns the chosen button index, or -1 if the window was closed.</summary>
    public static int Ask(string title, string message, Tone tone, params string[] buttons) =>
        MessageWindow.Ask(Owner(), title, message, tone, buttons);

    public static bool Confirm(string title, string message, string accept, string cancel = "Annuler", Tone tone = Tone.Question) =>
        Ask(title, message, tone, accept, cancel) == 0;
    public static void Info(string title, string message) => Ask(title, message, Tone.Info, "OK");
    public static void Warning(string title, string message) => Ask(title, message, Tone.Warning, "OK");
    public static void Error(string message) => Ask("Erreur", message, Tone.Error, "OK");
    public static void Error(Exception error) => Error(error.Message);

    public static Button Button(string label, Action click)
    {
        var button = new Button { Content = label, Margin = new Thickness(8, 0, 0, 0), Style = (Style)Application.Current.FindResource("ActionButton") };
        button.Click += (_, _) => click();
        return button;
    }
}
