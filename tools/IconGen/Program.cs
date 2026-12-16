// Renders the Bulk Uninstaller icon (BCU's octagon "stop" sign with a B, redone as a filled, rounded tile in the app's
// accent blue) with WPF and writes a multi-size .ico (PNG frames) plus a 256 px preview PNG.
// Usage: dotnet run -- <out.ico> <preview.png>
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

int[] sizes = [16, 20, 24, 32, 40, 48, 64, 128, 256];
var frames = sizes.Select(size => (Size: size, Png: Render(size))).ToList();

using (var ico = new BinaryWriter(File.Create(args[0])))
{
    ico.Write((short)0);
    ico.Write((short)1);
    ico.Write((short)frames.Count);
    var offset = 6 + (16 * frames.Count);

    foreach (var (size, png) in frames)
    {
        var side = (byte)(size % 256);
        ico.Write(side);
        ico.Write(side);
        ico.Write((byte)0);
        ico.Write((byte)0);
        ico.Write((short)1);
        ico.Write((short)32);
        ico.Write(png.Length);
        ico.Write(offset);
        offset += png.Length;
    }

    foreach (var (_, png) in frames)
        ico.Write(png);
}

File.WriteAllBytes(args[1], frames[^1].Png);
Console.WriteLine("ok");

static Geometry Octagon(double radius)
{
    var geometry = new StreamGeometry();

    using (var context = geometry.Open())
    {
        for (var i = 0; i < 8; i++)
        {
            var angle = (Math.PI / 8) + (i * Math.PI / 4);
            var point = new Point(128 + (radius * Math.Cos(angle)), 128 + (radius * Math.Sin(angle)));

            if (i == 0)
                context.BeginFigure(point, true, true);
            else
                context.LineTo(point, true, true);
        }
    }

    return geometry;
}

static byte[] Render(int px)
{
    // Design space 256x256. Small sizes get a bolder letter and no inner ring, so the shape survives 16 px.
    var small = px <= 24;
    var visual = new DrawingVisual();

    using (var dc = visual.RenderOpen())
    {
        dc.PushTransform(new ScaleTransform(px / 256.0, px / 256.0));

        // Filled octagon; a thick round-joined stroke of the same brush rounds its corners.
        var fill = new LinearGradientBrush(Color.FromRgb(0x4F, 0x9B, 0xFF), Color.FromRgb(0x1D, 0x4E, 0xD8), 90);
        var outline = new Pen(fill, small ? 26 : 30) { LineJoin = PenLineJoin.Round };
        var radius = small ? 112 : 108;
        dc.DrawGeometry(fill, outline, Octagon(radius));

        // Thin light ring inside: the outline of BCU's original sign.
        if (!small)
        {
            var ring = new Pen(new SolidColorBrush(Color.FromArgb(0x70, 0xFF, 0xFF, 0xFF)), 7) { LineJoin = PenLineJoin.Round };
            dc.DrawGeometry(null, ring, Octagon(radius - 22));
        }

        var typeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Black, FontStretches.Normal);
        var letter = new FormattedText("B", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, small ? 196 : 164, Brushes.White, 1.0);
        var glyph = letter.BuildGeometry(new Point(0, 0));
        var bounds = glyph.Bounds;
        dc.PushTransform(new TranslateTransform(128 - (bounds.Width / 2) - bounds.X, 128 - (bounds.Height / 2) - bounds.Y));

        // Soft shadow under the letter for depth at large sizes.
        if (!small)
        {
            dc.PushTransform(new TranslateTransform(0, 6));
            dc.DrawGeometry(new SolidColorBrush(Color.FromArgb(0x40, 0x0B, 0x1E, 0x5B)), null, glyph);
            dc.Pop();
        }

        dc.DrawGeometry(Brushes.White, null, glyph);
        dc.Pop();
    }

    var bitmap = new RenderTargetBitmap(px, px, 96, 96, PixelFormats.Pbgra32);
    bitmap.Render(visual);
    var encoder = new PngBitmapEncoder();
    encoder.Frames.Add(BitmapFrame.Create(bitmap));
    using var stream = new MemoryStream();
    encoder.Save(stream);

    return stream.ToArray();
}
