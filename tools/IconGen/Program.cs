// Renders the Bulk Crap Uninstaller icon (BCU's octagon sign with a B, redone as a filled blue octagon with a white B)
// with WPF and writes a multi-size .ico (PNG frames) plus a 256 px preview PNG.
// Usage: dotnet run -- <out.ico> <preview.png> [title.png]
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

// Optional third path: a 64 px PNG for the in-window title bar (an .ico source there shows its smallest frame).
if (args.Length > 2)
    File.WriteAllBytes(args[2], Render(64, small: true));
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

static byte[] Render(int px, bool? small = null)
{
    // Design space 256x256, sized like BCU's logo: the octagon's flat sides almost touch the edges of the square.
    // A plain blue face with a big white B: no outlines, they only blur at title-bar size.
    var isSmall = small ?? px <= 32;
    var visual = new DrawingVisual();

    using (var dc = visual.RenderOpen())
    {
        dc.PushTransform(new ScaleTransform(px / 256.0, px / 256.0));

        // Apothem 122 (flat sides 6 px from the edge); the round-joined stroke softens the corners a little.
        var face = new LinearGradientBrush(Color.FromRgb(0x4C, 0x9A, 0xFF), Color.FromRgb(0x1A, 0x4F, 0xD6), 90);
        var radius = 118 / Math.Cos(Math.PI / 8);
        dc.DrawGeometry(face, new Pen(face, 8) { LineJoin = PenLineJoin.Round }, Octagon(radius));

        var letterSize = 200.0;

        if (isSmall)
            letterSize = 230;

        var typeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Black, FontStretches.Normal);
        var letter = new FormattedText("B", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, letterSize, Brushes.White, 1.0);
        var glyph = letter.BuildGeometry(new Point(0, 0));
        var bounds = glyph.Bounds;
        dc.PushTransform(new TranslateTransform(128 - (bounds.Width / 2) - bounds.X, 128 - (bounds.Height / 2) - bounds.Y));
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
