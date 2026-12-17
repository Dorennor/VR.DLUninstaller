// Draws a small SVG subset with WPF: what the icon sources in Svg\ use (svg viewBox, g with transform and inherited
// fill / stroke, rect with rx, path, line, circle, polygon, polyline; translate / scale transforms; #RRGGBB colors).
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Xml.Linq;

internal static class SvgArt
{
    public static void Paint(DrawingContext dc, XDocument svg, int px)
    {
        var root = svg.Root!;
        var box = Numbers(root.Attribute("viewBox")?.Value ?? "0 0 640 640");
        dc.PushTransform(new ScaleTransform(px / box[2], px / box[3]));
        dc.PushTransform(new TranslateTransform(-box[0], -box[1]));
        var style = new Style("#000000", null, 1, PenLineJoin.Miter, PenLineCap.Flat);

        foreach (var element in root.Elements())
            Draw(dc, element, style);

        dc.Pop();
        dc.Pop();
    }

    private static void Draw(DrawingContext dc, XElement element, Style inherited)
    {
        var style = inherited.With(element);
        var pushed = PushTransforms(dc, element.Attribute("transform")?.Value);
        var name = element.Name.LocalName;

        if (name == "g")
        {
            foreach (var child in element.Elements())
                Draw(dc, child, style);
        }
        else
        {
            var geometry = ToGeometry(element);

            if (geometry is not null)
                dc.DrawGeometry(style.FillBrush(), style.StrokePen(), geometry);
        }

        for (var i = 0; i < pushed; i++)
            dc.Pop();
    }

    private static Geometry? ToGeometry(XElement element)
    {
        switch (element.Name.LocalName)
        {
            case "rect":
                var rx = Number(element, "rx");
                return new RectangleGeometry(new Rect(Number(element, "x"), Number(element, "y"), Number(element, "width"), Number(element, "height")), rx, rx);
            case "path":
                return Geometry.Parse(element.Attribute("d")!.Value);
            case "line":
                return new LineGeometry(new Point(Number(element, "x1"), Number(element, "y1")), new Point(Number(element, "x2"), Number(element, "y2")));
            case "circle":
                var r = Number(element, "r");
                return new EllipseGeometry(new Point(Number(element, "cx"), Number(element, "cy")), r, r);
            case "polygon":
                return Poly(element, true);
            case "polyline":
                return Poly(element, false);
            default:
                return null;
        }
    }

    private static Geometry Poly(XElement element, bool isClosed)
    {
        var values = Numbers(element.Attribute("points")!.Value);
        var points = new List<Point>();

        for (var i = 0; i + 1 < values.Length; i += 2)
            points.Add(new Point(values[i], values[i + 1]));

        var figure = new PathFigure(points[0], [new PolyLineSegment(points.Skip(1), true)], isClosed);

        return new PathGeometry([figure]);
    }

    /// <summary>
    /// translate(...) / scale(...) in order (the first is the outermost); returns how many were pushed.
    /// </summary>
    private static int PushTransforms(DrawingContext dc, string? transform)
    {
        if (string.IsNullOrWhiteSpace(transform))
            return 0;

        var count = 0;
        var parts = transform.Split(')', StringSplitOptions.RemoveEmptyEntries);

        foreach (var part in parts)
        {
            var open = part.IndexOf('(');

            if (open < 0)
                continue;

            var kind = part[..open].Trim();
            var args = Numbers(part[(open + 1)..]);

            if (kind == "translate")
            {
                var y = 0.0;

                if (args.Length > 1)
                    y = args[1];

                dc.PushTransform(new TranslateTransform(args[0], y));
                count++;
            }
            else if (kind == "scale")
            {
                var y = args[0];

                if (args.Length > 1)
                    y = args[1];

                dc.PushTransform(new ScaleTransform(args[0], y));
                count++;
            }
        }

        return count;
    }

    private static double Number(XElement element, string name)
    {
        var value = element.Attribute(name)?.Value;

        if (value is null)
            return 0;

        return double.Parse(value, CultureInfo.InvariantCulture);
    }

    private static double[] Numbers(string text)
    {
        return text.Split([' ', ',', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries)
            .Select(value => double.Parse(value, CultureInfo.InvariantCulture))
            .ToArray();
    }

    private sealed record Style(string Fill, string? Stroke, double StrokeWidth, PenLineJoin Join, PenLineCap Cap)
    {
        public Style With(XElement element)
        {
            var result = this;

            if (element.Attribute("fill")?.Value is { } fill)
                result = result with { Fill = fill };

            if (element.Attribute("stroke")?.Value is { } stroke)
                result = result with { Stroke = stroke };

            if (element.Attribute("stroke-width")?.Value is { } width)
                result = result with { StrokeWidth = double.Parse(width, CultureInfo.InvariantCulture) };

            if (element.Attribute("stroke-linejoin")?.Value is { } join)
                result = result with { Join = ToJoin(join) };

            if (element.Attribute("stroke-linecap")?.Value is { } cap)
                result = result with { Cap = ToCap(cap) };

            return result;
        }

        public Brush? FillBrush()
        {
            return ToBrush(this.Fill);
        }

        public Pen? StrokePen()
        {
            var brush = ToBrush(this.Stroke);

            if (brush is null)
                return null;

            return new Pen(brush, this.StrokeWidth) { LineJoin = this.Join, StartLineCap = this.Cap, EndLineCap = this.Cap };
        }

        private static Brush? ToBrush(string? color)
        {
            if (color is null || color == "none")
                return null;

            return new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
        }

        private static PenLineJoin ToJoin(string value)
        {
            if (value == "round")
                return PenLineJoin.Round;

            if (value == "bevel")
                return PenLineJoin.Bevel;

            return PenLineJoin.Miter;
        }

        private static PenLineCap ToCap(string value)
        {
            if (value == "round")
                return PenLineCap.Round;

            if (value == "square")
                return PenLineCap.Square;

            return PenLineCap.Flat;
        }
    }
}
