using System.Windows;
using System.Windows.Controls;

namespace PlateEditor;

/// <summary>Positions the non-rectangular support in logical cell units, with the same scale on both axes.</summary>
public sealed class SupportPanel : Panel
{
    public static readonly DependencyProperty ProfileProperty = DependencyProperty.Register(
        nameof(Profile), typeof(SupportProfile), typeof(SupportPanel),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure));

    public SupportProfile? Profile
    {
        get => (SupportProfile?)GetValue(ProfileProperty);
        set => SetValue(ProfileProperty, value);
    }

    protected override Size MeasureOverride(Size available)
    {
        if (Profile is not { } profile) return new Size();
        var bounds = new Size(double.IsInfinity(available.Width) ? profile.LayoutWidth * 40 : available.Width,
            double.IsInfinity(available.Height) ? profile.LayoutHeight * 40 : available.Height);
        double size = Scale(profile, bounds);
        foreach (UIElement child in InternalChildren) child.Measure(new Size(size, size));
        return bounds;
    }

    protected override Size ArrangeOverride(Size bounds)
    {
        if (Profile is not { } profile) return bounds;
        double size = Scale(profile, bounds);
        double left = (bounds.Width - profile.LayoutWidth * size) / 2;
        double top = (bounds.Height - profile.LayoutHeight * size) / 2;
        for (int i = 0; i < InternalChildren.Count && i < profile.Positions.Count; i++)
        {
            var position = profile.Positions[i];
            InternalChildren[i].Arrange(new Rect(left + (position.X - 0.5) * size,
                top + (position.Y - 0.5) * size, size, size));
        }
        return bounds;
    }

    private static double Scale(SupportProfile profile, Size size) =>
        Math.Min(size.Width / profile.LayoutWidth, size.Height / profile.LayoutHeight);
}
