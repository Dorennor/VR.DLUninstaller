// New icon concepts (2026-12-17): flat Fluent-style shapes with soft gradients, no lettering.
//   A "Tiles": three app tiles, the fourth flies off (orange, minus) leaving fragments.
//   B "Stack": a list of app rows, one row slides out to be removed.
//   C "Plate": a squircle plate with an app list, one entry marked with a remove badge.
using System.Windows;
using System.Windows.Media;

internal static class Concepts
{
    public static void Paint(DrawingContext dc, int px, bool isSmall, char concept)
    {
        dc.PushTransform(new ScaleTransform(px / 256.0, px / 256.0));

        if (concept == 'A')
            Tiles(dc, px, isSmall);
        else if (concept == 'B')
            Stack(dc, px, isSmall);
        else if (concept == 'C')
            Plate(dc, px, isSmall);
        else if (concept == 'D')
            Falling(dc, px, isSmall);
        else if (concept == 'E')
            Magnifier(dc, px, isSmall);
        else if (concept == 'F')
            AppBin(dc, px, isSmall);
        else
            Framed(dc, px, isSmall, concept);

        dc.Pop();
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

    private static void Tiles(DrawingContext dc, int px, bool isSmall)
    {
        var blue = Vertical("#7AB4FF", "#2C5EE8");
        var orange = Vertical("#FFB54F", "#F0482A");
        var size = 92.0;
        var gap = 14.0;
        var x0 = 20.0;
        var y0 = 38.0;
        var radius = 24.0;
        var shadow = !isSmall;

        Tile(dc, blue, new Rect(x0, y0, size, size), radius, shadow);
        Tile(dc, blue, new Rect(x0, y0 + size + gap, size, size), radius, shadow);
        Tile(dc, blue, new Rect(x0 + size + gap, y0 + size + gap, size, size), radius, shadow);

        if (!isSmall)
        {
            dc.DrawRoundedRectangle(orange, null, new Rect(130, 108, 16, 16), 4, 4);
            dc.DrawRoundedRectangle(orange, null, new Rect(154, 116, 10, 10), 3, 3);
            dc.DrawRoundedRectangle(orange, null, new Rect(128, 86, 9, 9), 3, 3);
        }

        var flyer = new Rect(146, 12, 92, 92);
        dc.PushTransform(new RotateTransform(14, flyer.X + (flyer.Width / 2), flyer.Y + (flyer.Height / 2)));
        Tile(dc, orange, flyer, radius, shadow);

        if (px >= 24)
            Minus(dc, new Point(flyer.X + 46, flyer.Y + 46), 50, 14);

        dc.Pop();
    }

    private static void Stack(DrawingContext dc, int px, bool isSmall)
    {
        var blue = Vertical("#7AB4FF", "#2C5EE8");
        var orange = Vertical("#FFB54F", "#F0482A");
        var width = 170.0;
        var height = 58.0;
        var radius = 18.0;
        double[] rows = [30, 99, 168];

        for (var i = 0; i < 3; i++)
        {
            var x = 22.0;
            var fill = blue;

            if (i == 1)
            {
                x = 64;
                fill = orange;
            }

            var r = new Rect(x, rows[i], width, height);
            Tile(dc, fill, r, radius, !isSmall);

            if (px < 32)
                continue;

            if (i == 1)
            {
                Minus(dc, new Point(r.X + (width / 2), r.Y + (height / 2)), 54, 14);
            }
            else
            {
                dc.DrawRoundedRectangle(White(0xF0), null, new Rect(r.X + 15, r.Y + 14, 30, 30), 9, 9);
                dc.DrawRoundedRectangle(White(0xB0), null, new Rect(r.X + 58, r.Y + 23, 92, 12), 6, 6);
            }
        }
    }

    private static void Plate(DrawingContext dc, int px, bool isSmall)
    {
        var plate = new LinearGradientBrush(C("#8A7BFF"), C("#3B2CCF"), new Point(0, 0), new Point(1, 1));
        Tile(dc, plate, new Rect(12, 12, 232, 232), 58, !isSmall);

        double[] rows = [72, 128, 184];

        for (var i = 0; i < 3; i++)
        {
            var y = rows[i];
            var alpha = (byte)0xF5;

            if (i == 1)
                alpha = 0x55;

            if (isSmall)
            {
                dc.DrawRoundedRectangle(White(alpha), null, new Rect(48, y - 14, 160, 28), 14, 14);
                continue;
            }

            dc.DrawRoundedRectangle(White(alpha), null, new Rect(48, y - 18, 36, 36), 10, 10);
            dc.DrawRoundedRectangle(White(alpha), null, new Rect(98, y - 10, 110, 20), 10, 10);
        }

        var badge = Vertical("#FFB54F", "#F0482A");
        var center = new Point(186, 128);
        var badgeRadius = 40.0;

        if (isSmall)
            badgeRadius = 50;

        dc.DrawEllipse(new SolidColorBrush(Color.FromArgb(0x40, 0, 0, 0)), null, new Point(center.X, center.Y + 5), badgeRadius, badgeRadius);
        dc.DrawEllipse(badge, null, center, badgeRadius, badgeRadius);
        Minus(dc, center, badgeRadius * 1.1, badgeRadius * 0.34);
    }

    private static Geometry Trapezoid(double cx, double top, double bottom, double topWidth, double bottomWidth)
    {
        var geometry = new StreamGeometry();

        using (var context = geometry.Open())
        {
            context.BeginFigure(new Point(cx - (topWidth / 2), top), true, true);
            context.LineTo(new Point(cx + (topWidth / 2), top), true, true);
            context.LineTo(new Point(cx + (bottomWidth / 2), bottom), true, true);
            context.LineTo(new Point(cx - (bottomWidth / 2), bottom), true, true);
        }

        return geometry;
    }

    // A rounded, slightly tapered bin body with ribs; the pen rounds the corners (adds radius on every side).
    private static void BinBody(DrawingContext dc, int px, bool isSmall, double cx, double top, double bottom, double topWidth, double bottomWidth)
    {
        var blue = Vertical("#7AB4FF", "#2C5EE8");
        var shape = Trapezoid(cx, top, bottom, topWidth, bottomWidth);

        if (!isSmall)
        {
            dc.PushTransform(new TranslateTransform(0, 6));
            var shadow = new SolidColorBrush(Color.FromArgb(0x40, 0, 0, 0));
            dc.DrawGeometry(shadow, new Pen(shadow, 20) { LineJoin = PenLineJoin.Round }, shape);
            dc.Pop();
        }

        dc.DrawGeometry(blue, new Pen(blue, 20) { LineJoin = PenLineJoin.Round }, shape);

        if (px < 48)
            return;

        var rib = new Pen(White(0x60), 11) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        var spread = (topWidth / 2) - 26;

        for (var i = -1; i <= 1; i++)
            dc.DrawLine(rib, new Point(cx + (i * spread * 0.62), top + 24), new Point(cx + (i * spread * 0.5), bottom - 16));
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

    // D: apps tumble into an open bin (the orange one with a minus is being removed).
    private static void Falling(DrawingContext dc, int px, bool isSmall)
    {
        var orange = Vertical("#FFB54F", "#F0482A");
        var light = Vertical("#E4EEFF", "#A9C6FF");

        dc.DrawRoundedRectangle(new SolidColorBrush(C("#1B3A9E")), null, new Rect(46, 104, 164, 26), 13, 13);

        dc.PushTransform(new RotateTransform(16, 140, 96));
        Tile(dc, orange, new Rect(110, 66, 62, 62), 16, !isSmall);

        if (px >= 32)
            Minus(dc, new Point(141, 97), 34, 11);

        dc.Pop();

        if (!isSmall)
        {
            dc.PushTransform(new RotateTransform(-18, 200, 50));
            Tile(dc, light, new Rect(180, 30, 40, 40), 11, true);
            dc.Pop();
        }

        BinBody(dc, px, isSmall, 128, 126, 226, 150, 118);

        dc.PushTransform(new RotateTransform(-42, 40, 112));
        Lid(dc, new Rect(40, 100, 150, 24), isSmall);
        dc.Pop();
    }

    // E: a closed bin and a magnifier that finds leftovers (orange crumbs) - the leftover search.
    private static void Magnifier(DrawingContext dc, int px, bool isSmall)
    {
        BinBody(dc, px, isSmall, 104, 98, 214, 124, 100);
        Lid(dc, new Rect(30, 70, 148, 22), isSmall);

        var center = new Point(176, 170);
        var radius = 50.0;

        if (isSmall)
            radius = 56;

        var dark = new SolidColorBrush(C("#2A3140"));
        dc.DrawLine(new Pen(dark, 26) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, new Point(center.X + (radius * 0.7), center.Y + (radius * 0.7)), new Point(238, 238));

        if (!isSmall)
            dc.DrawEllipse(new SolidColorBrush(Color.FromArgb(0x40, 0, 0, 0)), null, new Point(center.X, center.Y + 6), radius + 8, radius + 8);

        dc.DrawEllipse(new SolidColorBrush(C("#F4F8FF")), new Pen(dark, 16), center, radius, radius);

        var orange = Vertical("#FFB54F", "#F0482A");
        var scale = 1.0;

        if (isSmall)
            scale = 1.7;

        dc.DrawEllipse(orange, null, new Point(center.X - 14, center.Y - 8), 10 * scale, 10 * scale);
        dc.DrawEllipse(orange, null, new Point(center.X + 16, center.Y + 14), 8 * scale, 8 * scale);

        if (!isSmall)
        {
            dc.DrawEllipse(orange, null, new Point(center.X + 14, center.Y - 18), 5, 5);
            dc.DrawEllipse(orange, null, new Point(center.X - 12, center.Y + 20), 5, 5);
        }
    }

    // F: a bin whose body is a pile of apps; the lid floats off, one app (orange) on its way out.
    private static void AppBin(DrawingContext dc, int px, bool isSmall)
    {
        var blue = Vertical("#7AB4FF", "#2C5EE8");
        var deep = Vertical("#5C8DFF", "#2347C9");
        var orange = Vertical("#FFB54F", "#F0482A");
        var shadow = !isSmall;

        dc.PushTransform(new RotateTransform(-8, 128, 60));
        Lid(dc, new Rect(36, 52, 184, 26), isSmall);
        dc.Pop();

        Tile(dc, deep, new Rect(46, 96, 78, 66), 18, shadow);
        Tile(dc, blue, new Rect(132, 96, 78, 66), 18, shadow);
        Tile(dc, blue, new Rect(54, 168, 70, 64), 18, shadow);
        Tile(dc, orange, new Rect(132, 168, 70, 64), 18, shadow);

        if (px >= 32)
            Minus(dc, new Point(167, 200), 36, 12);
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

    // G: D on a dark squircle plate with a blue rim. H: D on a light plate. I: G plus sparkles and leftover crumbs.
    private static void Framed(DrawingContext dc, int px, bool isSmall, char concept)
    {
        var plateRect = new Rect(8, 8, 240, 240);
        var radius = 60.0;
        var rim = new LinearGradientBrush(C("#9CC7FF"), C("#2C5EE8"), new Point(0, 0), new Point(1, 1));
        Brush plate = new LinearGradientBrush(C("#243766"), C("#0D1430"), new Point(0, 0), new Point(1, 1));

        if (concept == 'H')
            plate = new LinearGradientBrush(C("#F4F8FF"), C("#C8DAFF"), new Point(0, 0), new Point(1, 1));

        var rimWidth = 8.0;

        if (isSmall)
            rimWidth = 14;

        dc.DrawRoundedRectangle(plate, new Pen(rim, rimWidth), plateRect, radius, radius);

        if (concept == 'I' && !isSmall)
        {
            var glow = Vertical("#FFFFFF", "#BFD8FF");
            dc.DrawGeometry(glow, null, Sparkle(new Point(62, 64), 16));
            dc.DrawGeometry(glow, null, Sparkle(new Point(206, 176), 11));
            dc.DrawGeometry(glow, null, Sparkle(new Point(44, 112), 8));
        }

        var scale = 0.74;

        if (isSmall)
            scale = 0.84;

        dc.PushTransform(new ScaleTransform(scale, scale, 128, 134));
        Falling(dc, px, isSmall);
        dc.Pop();

        if (concept == 'I' && !isSmall)
        {
            var orange = Vertical("#FFB54F", "#F0482A");
            dc.DrawRoundedRectangle(orange, null, new Rect(196, 120, 11, 11), 3, 3);
            dc.DrawRoundedRectangle(orange, null, new Rect(212, 140, 8, 8), 2, 2);
            dc.DrawRoundedRectangle(orange, null, new Rect(50, 200, 9, 9), 2, 2);
        }
    }
}
