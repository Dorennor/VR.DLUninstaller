// The Dorennor's Leftovers Uninstaller icon (picked 2026-12-17 from concepts A-I, see git history of tools/IconGen):
// a dark rounded plate with a blue rim; apps tumble into an open bin (the orange one with a minus is being removed);
// sparkles and orange crumbs (the leftovers) around it. All drawing is on a 256 x 256 canvas, scaled to the frame size.
using System.Windows;
using System.Windows.Media;

internal static class IconArt
{
    /// <summary>
    /// Paints one frame. Small frames (16-32 px, and the title-bar PNG) drop the details that would only blur:
    /// sparkles, crumbs, ribs, the second tile and shadows; the rim gets thicker and the bin bigger.
    /// </summary>
    public static void Paint(DrawingContext dc, int px, bool isSmall)
    {
        dc.PushTransform(new ScaleTransform(px / 256.0, px / 256.0));

        var rim = new LinearGradientBrush(C("#9CC7FF"), C("#2C5EE8"), new Point(0, 0), new Point(1, 1));
        var plate = new LinearGradientBrush(C("#243766"), C("#0D1430"), new Point(0, 0), new Point(1, 1));
        var rimWidth = 8.0;
        var inset = 8.0;
        var scale = 0.74;

        if (isSmall)
        {
            rimWidth = 16;
            inset = 8;
            scale = 0.92;
        }

        dc.DrawRoundedRectangle(plate, new Pen(rim, rimWidth), new Rect(inset, inset, 256 - (2 * inset), 256 - (2 * inset)), 60, 60);

        if (!isSmall)
        {
            var glow = Vertical("#FFFFFF", "#BFD8FF");
            dc.DrawGeometry(glow, null, Sparkle(new Point(62, 64), 16));
            dc.DrawGeometry(glow, null, Sparkle(new Point(206, 176), 11));
            dc.DrawGeometry(glow, null, Sparkle(new Point(44, 112), 8));
        }

        dc.PushTransform(new ScaleTransform(scale, scale, 128, 134));
        Bin(dc, px, isSmall);
        dc.Pop();

        if (!isSmall)
        {
            var orange = Vertical("#FFB54F", "#F0482A");
            dc.DrawRoundedRectangle(orange, null, new Rect(196, 120, 11, 11), 3, 3);
            dc.DrawRoundedRectangle(orange, null, new Rect(212, 140, 8, 8), 2, 2);
            dc.DrawRoundedRectangle(orange, null, new Rect(50, 200, 9, 9), 2, 2);
        }

        dc.Pop();
    }

    private static void Bin(DrawingContext dc, int px, bool isSmall)
    {
        var orange = Vertical("#FFB54F", "#F0482A");
        var light = Vertical("#E4EEFF", "#A9C6FF");

        dc.DrawRoundedRectangle(new SolidColorBrush(C("#1B3A9E")), null, new Rect(46, 104, 164, 26), 13, 13);

        dc.PushTransform(new RotateTransform(16, 140, 96));
        Tile(dc, orange, new Rect(110, 66, 62, 62), 16, !isSmall);

        if (px >= 32 && !isSmall)
            Minus(dc, new Point(141, 97), 34, 11);

        dc.Pop();

        if (!isSmall)
        {
            dc.PushTransform(new RotateTransform(-18, 200, 50));
            Tile(dc, light, new Rect(180, 30, 40, 40), 11, true);
            dc.Pop();
        }

        Body(dc, px, isSmall);

        dc.PushTransform(new RotateTransform(-42, 40, 112));
        Lid(dc, new Rect(40, 100, 150, 24), isSmall);
        dc.Pop();
    }

    // A rounded, slightly tapered body with ribs; the pen rounds the corners.
    private static void Body(DrawingContext dc, int px, bool isSmall)
    {
        const double Cx = 128;
        const double Top = 126;
        const double Bottom = 226;
        const double TopWidth = 150;
        const double BottomWidth = 118;

        var blue = Vertical("#7AB4FF", "#2C5EE8");
        var shape = new StreamGeometry();

        using (var context = shape.Open())
        {
            context.BeginFigure(new Point(Cx - (TopWidth / 2), Top), true, true);
            context.LineTo(new Point(Cx + (TopWidth / 2), Top), true, true);
            context.LineTo(new Point(Cx + (BottomWidth / 2), Bottom), true, true);
            context.LineTo(new Point(Cx - (BottomWidth / 2), Bottom), true, true);
        }

        if (!isSmall)
        {
            dc.PushTransform(new TranslateTransform(0, 6));
            var shadow = new SolidColorBrush(Color.FromArgb(0x40, 0, 0, 0));
            dc.DrawGeometry(shadow, new Pen(shadow, 20) { LineJoin = PenLineJoin.Round }, shape);
            dc.Pop();
        }

        dc.DrawGeometry(blue, new Pen(blue, 20) { LineJoin = PenLineJoin.Round }, shape);

        if (px < 48 || isSmall)
            return;

        var rib = new Pen(White(0x60), 11) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        var spread = (TopWidth / 2) - 26;

        for (var i = -1; i <= 1; i++)
            dc.DrawLine(rib, new Point(Cx + (i * spread * 0.62), Top + 24), new Point(Cx + (i * spread * 0.5), Bottom - 16));
    }

    private static void Lid(DrawingContext dc, Rect bar, bool isSmall)
    {
        var lid = Vertical("#9CC7FF", "#3D6FF0");
        var handle = new Rect(bar.X + (bar.Width / 2) - 22, bar.Y - 14, 44, 20);

        if (!isSmall)
            dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(0x40, 0, 0, 0)), null, new Rect(bar.X, bar.Y + 5, bar.Width, bar.Height), bar.Height / 2, bar.Height / 2);

        dc.DrawRoundedRectangle(lid, null, handle, 8, 8);
        dc.DrawRoundedRectangle(lid, null, bar, bar.Height / 2, bar.Height / 2);
    }

    private static void Tile(DrawingContext dc, Brush fill, Rect r, double radius, bool shadow)
    {
        if (shadow)
            dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(0x40, 0, 0, 0)), null, new Rect(r.X, r.Y + 6, r.Width, r.Height), radius, radius);

        dc.DrawRoundedRectangle(fill, null, r, radius, radius);
        var sheen = new LinearGradientBrush(Color.FromArgb(0x48, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), 90);
        dc.DrawRoundedRectangle(sheen, null, new Rect(r.X, r.Y, r.Width, r.Height / 2), radius, radius);
    }

    private static void Minus(DrawingContext dc, Point center, double width, double thickness)
    {
        dc.DrawRoundedRectangle(Brushes.White, null, new Rect(center.X - (width / 2), center.Y - (thickness / 2), width, thickness), thickness / 2, thickness / 2);
    }

    private static Geometry Sparkle(Point c, double r)
    {
        var geometry = new StreamGeometry();
        var inner = r * 0.28;

        using (var context = geometry.Open())
        {
            context.BeginFigure(new Point(c.X, c.Y - r), true, true);
            context.QuadraticBezierTo(new Point(c.X + inner, c.Y - inner), new Point(c.X + r, c.Y), true, true);
            context.QuadraticBezierTo(new Point(c.X + inner, c.Y + inner), new Point(c.X, c.Y + r), true, true);
            context.QuadraticBezierTo(new Point(c.X - inner, c.Y + inner), new Point(c.X - r, c.Y), true, true);
            context.QuadraticBezierTo(new Point(c.X - inner, c.Y - inner), new Point(c.X, c.Y - r), true, true);
        }

        return geometry;
    }

    private static Color C(string hex)
    {
        return (Color)ColorConverter.ConvertFromString(hex);
    }

    private static Brush Vertical(string top, string bottom)
    {
        return new LinearGradientBrush(C(top), C(bottom), 90);
    }

    private static Brush White(byte alpha)
    {
        return new SolidColorBrush(Color.FromArgb(alpha, 255, 255, 255));
    }
}
