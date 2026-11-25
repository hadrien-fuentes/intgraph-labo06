using System.Windows;
using System.Windows.Media;

namespace PlateEditor;

public sealed class SupportPreview : FrameworkElement
{
    public static readonly DependencyProperty ProfileProperty = DependencyProperty.Register(
        nameof(Profile), typeof(SupportProfile), typeof(SupportPreview),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public SupportProfile? Profile
    {
        get => (SupportProfile?)GetValue(ProfileProperty);
        set => SetValue(ProfileProperty, value);
    }

    protected override void OnRender(DrawingContext drawing)
    {
        if (Profile is not { } profile || ActualWidth <= 0 || ActualHeight <= 0) return;
        double scale = Math.Min(ActualWidth / profile.LayoutWidth, ActualHeight / profile.LayoutHeight);
        double left = (ActualWidth - profile.LayoutWidth * scale) / 2;
        double top = (ActualHeight - profile.LayoutHeight * scale) / 2;
        double radius = Math.Clamp(scale * 0.28, 0.65, 4);
        var fill = Dialogs.Brush("Accent");
        foreach (var position in profile.Positions)
            drawing.DrawEllipse(fill, null, new Point(left + position.X * scale, top + position.Y * scale), radius, radius);
    }
}
