// Renders the Dorennor's Leftovers Uninstaller icon: BCU's octagon (a nod to the original) as dark forged steel with an ember rim and a
// glowing B; sparks at large sizes. WPF, written as a multi-size .ico (PNG frames) plus a 256 px preview PNG.
// Usage: dotnet run -- <out.ico> <preview.png> [title.png] [sheet.png]
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

int[] sizes = [16, 20, 24, 32, 40, 48, 64, 128, 256];

// "concepts <sheet.png>": every new concept at a few sizes, dark and light background, one row each (A, B, C).
if (args[0] == "concepts")
{
    File.WriteAllBytes(args[1], ConceptSheet(args[2]));
    Console.WriteLine("ok");

    return;
}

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

// Optional fourth path: a review sheet, every size on a dark and a light background.
if (args.Length > 3)
    File.WriteAllBytes(args[3], Sheet(sizes));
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
    return Encode(Draw(px, small ?? px <= 32), px);
}

static DrawingVisual Draw(int px, bool isSmall)
{
    var visual = new DrawingVisual();

    using (var dc = visual.RenderOpen())
        Paint(dc, px, isSmall);

    return visual;
}

static void Paint(DrawingContext dc, int px, bool isSmall)
{
    dc.PushTransform(new ScaleTransform(px / 256.0, px / 256.0));

    var ember = new LinearGradientBrush(Color.FromRgb(0xFF, 0xB3, 0x47), Color.FromRgb(0xE8, 0x48, 0x1C), 90);
    var steel = new LinearGradientBrush(Color.FromRgb(0x46, 0x4C, 0x56), Color.FromRgb(0x1C, 0x1F, 0x25), 90);

    // Ember rim: the whole octagon in ember, the steel face inset (a thicker rim at small sizes so it still reads).
    var outer = 118 / Math.Cos(Math.PI / 8);
    dc.DrawGeometry(ember, new Pen(ember, 8) { LineJoin = PenLineJoin.Round }, Octagon(outer));

    var rim = 12.0;

    if (isSmall)
        rim = 20;

    dc.DrawGeometry(steel, null, Octagon((118 - rim) / Math.Cos(Math.PI / 8)));

    // Sparks flying off the top right (from 64 px: smaller they blur into the B).
    if (!isSmall && px >= 64)
    {
        var spark = new Pen(ember, 7) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        dc.DrawLine(spark, new Point(176, 64), new Point(196, 44));
        dc.DrawLine(spark, new Point(188, 82), new Point(214, 72));
        dc.DrawLine(spark, new Point(160, 52), new Point(166, 30));
    }

    var letterSize = 176.0;

    if (isSmall)
        letterSize = 214;

    var typeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Black, FontStretches.Normal);
    var letter = new FormattedText("B", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, letterSize, Brushes.White, 1.0);
    var glyph = letter.BuildGeometry(new Point(0, 0));
    var bounds = glyph.Bounds;
    var glow = new LinearGradientBrush(Color.FromRgb(0xFF, 0xE0, 0x8A), Color.FromRgb(0xFF, 0x7A, 0x1F), 90);
    dc.PushTransform(new TranslateTransform(128 - (bounds.Width / 2) - bounds.X, 128 - (bounds.Height / 2) - bounds.Y));
    dc.DrawGeometry(glow, null, glyph);
    dc.Pop();
    dc.Pop();
}

static byte[] Sheet(int[] sizes)
{
    var width = sizes.Sum() + (16 * (sizes.Length + 1));
    var height = (256 + 32) * 2;
    var visual = new DrawingVisual();

    using (var dc = visual.RenderOpen())
    {
        var backgrounds = new[] { Color.FromRgb(0x20, 0x20, 0x20), Color.FromRgb(0xF3, 0xF3, 0xF3) };

        for (var row = 0; row < 2; row++)
        {
            dc.DrawRectangle(new SolidColorBrush(backgrounds[row]), null, new Rect(0, row * (height / 2), width, height / 2));
            var x = 16.0;

            foreach (var size in sizes)
            {
                var image = BitmapFrame.Create(new MemoryStream(Render(size)));
                dc.DrawImage(image, new Rect(x, (row * (height / 2)) + 16, size, size));
                x += size + 16;
            }
        }
    }

    return Encode(visual, width, height);
}

static byte[] Encode(Visual visual, int px, int? height = null)
{
    var bitmap = new RenderTargetBitmap(px, height ?? px, 96, 96, PixelFormats.Pbgra32);
    bitmap.Render(visual);
    var encoder = new PngBitmapEncoder();
    encoder.Frames.Add(BitmapFrame.Create(bitmap));
    using var stream = new MemoryStream();
    encoder.Save(stream);

    return stream.ToArray();
}

static byte[] RenderConcept(int px, char concept)
{
    var visual = new DrawingVisual();

    using (var dc = visual.RenderOpen())
        Concepts.Paint(dc, px, px <= 32, concept);

    return Encode(visual, px);
}

static byte[] ConceptSheet(string concepts)
{
    int[] shown = [256, 64, 48, 32, 24, 16];
    var half = shown.Sum() + (16 * (shown.Length + 1));
    var rowHeight = 256 + 32;
    var visual = new DrawingVisual();

    using (var dc = visual.RenderOpen())
    {
        for (var row = 0; row < concepts.Length; row++)
        {
            for (var side = 0; side < 2; side++)
            {
                var background = Color.FromRgb(0x20, 0x20, 0x20);

                if (side == 1)
                    background = Color.FromRgb(0xF3, 0xF3, 0xF3);

                var left = side * half;
                dc.DrawRectangle(new SolidColorBrush(background), null, new Rect(left, row * rowHeight, half, rowHeight));
                var x = left + 16.0;

                foreach (var size in shown)
                {
                    var image = BitmapFrame.Create(new MemoryStream(RenderConcept(size, concepts[row])));
                    dc.DrawImage(image, new Rect(x, (row * rowHeight) + 16 + ((256 - size) / 2), size, size));
                    x += size + 16;
                }
            }
        }
    }

    return Encode(visual, half * 2, rowHeight * concepts.Length);
}
