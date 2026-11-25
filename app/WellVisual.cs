using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace PlateEditor;

public sealed class WellVisual : FrameworkElement
{
    // Empty part of a well: the same white as the mixed-view background and the printed sheet (requirement 30.10.50).
    public PlatePlan? Plan { get; set; }
    public string? Label { get; set; }
    public int Index { get; set; }
    public bool Selected { get; set; }
    public bool VimCursor { get; set; }
    public bool Mixed { get; set; }

    protected override void OnMouseEnter(MouseEventArgs e) { base.OnMouseEnter(e); InvalidateVisual(); }
    protected override void OnMouseLeave(MouseEventArgs e) { base.OnMouseLeave(e); InvalidateVisual(); }

    protected override void OnRender(DrawingContext dc)
    {
        if (Plan is not { } plan) return;
        double size = Math.Min(ActualWidth, ActualHeight);
        double radius = (size - Math.Min(8, size * 0.24)) / 2;
        if (radius <= 2) return;
        var center = new Point(ActualWidth / 2, ActualHeight / 2);
        if (Label is null) dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, ActualWidth, ActualHeight));
        var surface = Dialogs.Brush("Surface");
        decimal total = plan.Total(Index);
        var outline = new Pen(Dialogs.Brush(total > 0 ? "MutedInk" : "WellOutline"), 1.5);
        var accent = Dialogs.Brush("Accent");
        var overflowBrush = Dialogs.Brush("Danger");
        dc.DrawEllipse(surface, outline, center, radius, radius);
        bool over = total > plan.Capacity;
        if (total > 0)
        {
            var deposits = plan.Deposits(Index).ToList();
            if (Mixed)
            {
                var (r, g, b) = plan.MixedColor(Index);
                dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(r, g, b)), null, center, radius - 1, radius - 1);
            }
            else
            {
                double start = -90;
                foreach (var (reagent, volume) in deposits)
                {
                    double sweep = (double)(volume / Math.Max(total, plan.Capacity)) * 360;
                    DrawSector(dc, center, radius - 1, start, sweep, new SolidColorBrush(Color.FromRgb(reagent.Color.R, reagent.Color.G, reagent.Color.B)));
                    start += sweep;
                }
            }
        }
        if (Label is { } label)
        {
            var ink = Dialogs.Brush("Ink");
            double fontSize = Math.Min(17, Math.Max(6, size * 0.4));
            var glyphs = new FormattedText(label, System.Globalization.CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
                new Typeface("Segoe UI"), fontSize, ink, VisualTreeHelper.GetDpi(this).PixelsPerDip)
                { MaxTextWidth = Math.Max(4, radius * 1.8), MaxLineCount = 1, Trimming = TextTrimming.CharacterEllipsis };
            dc.DrawRoundedRectangle(surface, null, new Rect(center.X - glyphs.Width / 2 - 0.5,
                center.Y - glyphs.Height / 2, glyphs.Width + 1, glyphs.Height), 2, 2);
            dc.DrawText(glyphs, new Point(center.X - glyphs.Width / 2, center.Y - glyphs.Height / 2));
        }
        if (over) dc.DrawEllipse(null, new Pen(overflowBrush, Math.Max(2, radius * 0.09)), center, radius, radius);
        if (Selected) dc.DrawEllipse(null, new Pen(accent, Math.Max(2, radius * 0.1)), center, radius + 3, radius + 3);
        else if (IsMouseOver)
        {
            dc.PushOpacity(0.43);
            dc.DrawEllipse(null, new Pen(accent, 2), center, radius + 2, radius + 2);
            dc.Pop();
        }
        if (VimCursor)
        {
            var pen = new Pen(Dialogs.Brush("Ink"), 1.5) { DashStyle = DashStyles.Dash };
            double side = 2 * radius + 4;
            dc.DrawRoundedRectangle(null, pen, new Rect(center.X - side / 2, center.Y - side / 2, side, side), 3, 3);
        }
        if (over)
        {
            double badge = Math.Max(5, radius * 0.3);
            var badgeCenter = new Point(center.X + radius * 0.62, center.Y + radius * 0.62);
            dc.DrawEllipse(overflowBrush, null, badgeCenter, badge, badge);
            var text = new FormattedText("!", System.Globalization.CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
                new Typeface(new FontFamily("Segoe UI Symbol, Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal), badge * 1.35,
                surface, VisualTreeHelper.GetDpi(this).PixelsPerDip);
            dc.DrawText(text, new Point(badgeCenter.X - text.Width / 2, badgeCenter.Y - text.Height / 2));
        }
    }

    private static void DrawSector(DrawingContext dc, Point center, double radius, double start, double sweep, Brush fill)
    {
        if (sweep <= 0) return;
        if (sweep >= 360) { dc.DrawEllipse(fill, null, center, radius, radius); return; }
        Point At(double degrees) => new(center.X + radius * Math.Cos(degrees * Math.PI / 180), center.Y + radius * Math.Sin(degrees * Math.PI / 180));
        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            ctx.BeginFigure(center, true, true); ctx.LineTo(At(start), true, false);
            ctx.ArcTo(At(start + sweep), new Size(radius, radius), 0, sweep > 180, SweepDirection.Clockwise, true, false);
        }
        geometry.Freeze(); dc.DrawGeometry(fill, null, geometry);
    }

    public static WellVisual Sample(PlatePlan current, decimal volume, double size, bool mixed = false)
    {
        var plan = new PlatePlan(current.Support, current.Machine);
        var palette = (string[])Application.Current.FindResource("ReagentPalette");
        plan.Slots[0] = new Reagent(1, "échantillon", "", Reagent.ParseColor("#FF" + palette[0][1..]));
        if (volume > 0) plan.Wells[0]["échantillon"] = volume;
        return new WellVisual { Plan = plan, Width = size, Height = size, Mixed = mixed, IsHitTestVisible = false };
    }
}
