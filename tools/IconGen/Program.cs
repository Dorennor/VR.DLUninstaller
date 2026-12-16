// Renders the Dorennor's Leftovers Uninstaller icon (IconArt.cs) with WPF: a multi-size .ico (PNG frames) and a 64 px
// PNG for the in-window title bar (an .ico source there shows its smallest frame), drawn as the small variant.
// Usage: dotnet run -- <AppIcon.ico> <AppIcon.png> [sheet.png]   (the sheet shows every size on dark and light)
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

int[] sizes = [16, 20, 24, 32, 40, 48, 64, 128, 256];
var frames = sizes.Select(size => (Size: size, Png: Render(size, size <= 32))).ToList();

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

File.WriteAllBytes(args[1], Render(64, true));

if (args.Length > 2)
    File.WriteAllBytes(args[2], Sheet(sizes));

Console.WriteLine("ok");

static byte[] Render(int px, bool isSmall)
{
    var visual = new DrawingVisual();

    using (var dc = visual.RenderOpen())
        IconArt.Paint(dc, px, isSmall);

    return Encode(visual, px, px);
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
                var image = BitmapFrame.Create(new MemoryStream(Render(size, size <= 32)));
                dc.DrawImage(image, new Rect(x, (row * (height / 2)) + 16 + (256 - size), size, size));
                x += size + 16;
            }
        }
    }

    return Encode(visual, width, height);
}

static byte[] Encode(Visual visual, int width, int height)
{
    var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
    bitmap.Render(visual);
    var encoder = new PngBitmapEncoder();
    encoder.Frames.Add(BitmapFrame.Create(bitmap));
    using var stream = new MemoryStream();
    encoder.Save(stream);

    return stream.ToArray();
}
