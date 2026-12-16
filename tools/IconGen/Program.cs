// Renders the Bulk Uninstaller icon (BCU's octagon sign with a B, redone as a stop sign: dark edge, white band, blue face)
// with WPF and writes a multi-size .ico (PNG frames) plus a 256 px preview PNG.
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
    // Design space 256x256, layered like a stop sign: dark edge (BCU's black outline), white band, blue face, white B.
    // Small sizes drop the white band and use a bigger letter, so the shape survives 16 px.
    var small = px <= 24;
    var visual = new DrawingVisual();

    using (var dc = visual.RenderOpen())
    {
        dc.PushTransform(new ScaleTransform(px / 256.0, px / 256.0));

        var dark = new SolidColorBrush(Color.FromRgb(0x14, 0x1B, 0x2D));
        var face = new LinearGradientBrush(Color.FromRgb(0x4C, 0x9A, 0xFF), Color.FromRgb(0x1A, 0x48, 0xC8), 90);

        // Dark edge: a round-joined stroke rounds the corners slightly, BCU's octagon stays recognisable.
        dc.DrawGeometry(dark, new Pen(dark, 12) { LineJoin = PenLineJoin.Round }, Octagon(116));

        if (small)
        {
            dc.DrawGeometry(face, new Pen(face, 6) { LineJoin = PenLineJoin.Round }, Octagon(88));
        }
        else
        {
            dc.DrawGeometry(Brushes.White, new Pen(Brushes.White, 6) { LineJoin = PenLineJoin.Round }, Octagon(101));
            dc.DrawGeometry(face, new Pen(face, 6) { LineJoin = PenLineJoin.Round }, Octagon(87));
        }

        var typeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Black, FontStretches.Normal);
        var letter = new FormattedText("B", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, small ? 176 : 150, Brushes.White, 1.0);
        var glyph = letter.BuildGeometry(new Point(0, 0));
        var bounds = glyph.Bounds;
        dc.PushTransform(new TranslateTransform(128 - (bounds.Width / 2) - bounds.X, 128 - (bounds.Height / 2) - bounds.Y));

        // Dark rim around the letter keeps it crisp on the blue at every size.
        dc.DrawGeometry(Brushes.White, new Pen(dark, small ? 10 : 7) { LineJoin = PenLineJoin.Round }, glyph);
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
