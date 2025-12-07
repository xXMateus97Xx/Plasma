// See https://aka.ms/new-console-template for more information

using Plasma;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

const int w = 16 * 60;
const int h = 9 * 60;
const int frameCount = 240;

Configuration.Default.PreferContiguousImageBuffers = true;
using Image<Rgba32> gif = new(w, h, Color.Black);

var gifMetaData = gif.Metadata.GetGifMetadata();
gifMetaData.RepeatCount = 0;

var tasks = new Task[Environment.ProcessorCount];
var frames = new ImageFrame<Rgba32>[Environment.ProcessorCount];

var i = 0;

while (i + Environment.ProcessorCount <= frameCount)
{
    for (var j = 0; j < Environment.ProcessorCount; j++)
        frames[j] = gif.Frames.CreateFrame();

    for (var j = 0; j < Environment.ProcessorCount; j++)
    {
        var frame = frames[j];
        var counter = i++;
        tasks[j] = Task.Run(() => ProcessFrame(counter, frame));
    }

    await Task.WhenAll(tasks);
}

for (; i < frameCount; i++)
{
    var frame = gif.Frames.CreateFrame();

    ProcessFrame(i, frame);
}

await gif.SaveAsGifAsync("plasma.gif");

static void ProcessFrame(int i, ImageFrame<Rgba32> frame)
{
    frame.ProcessPixelRows(a =>
    {
        var t = new Vector2((float)i / 240 * 2 * float.Pi);

        var dot7 = new Vector2(.7f);
        var q = new Vector4(-1, 1, 2, 0);
        var r = new Vector2(w, h);

        for (int y = 0; y < h; ++y)
        {
            var row = a.GetRowSpan(y);
            ref var rowPtr = ref MemoryMarshal.GetReference(row);

            for (int x = 0; x < w; ++x)
            {
                var o = new Vector4();
                var fc = new Vector2(x, y);

                Vector2 p = (fc * 2 - r) / r.Y,
                    l = new(),
                    v = p * (l += new Vector2(4 - 4 * MathF.Abs(.7f - Vector2.Dot(p, p))));
                for (Vector2 i2 = new(); i2.Y++ < 8; o += (Vector4.Sin(v.Xyyx()) + Vector4.One) * MathF.Abs(v.X - v.Y))
                    v += Vector2.Cos(v.Yx() * i2.Y + i2 + t) / i2.Y + dot7;
                o = Vector4.Tanh(5f * Vector4.Exp(new Vector4(l.X - 4f) - p.Y * q) / o);
                o *= 255;

                var pixel = Vector128.ConvertToInt32(o.AsVector128()).AsByte();

                if (Vector128.GreaterThanAny(pixel, Vector128<byte>.Zero))
                    Unsafe.Add(ref rowPtr, x) = new Rgba32(pixel[0], pixel[4], pixel[8]);
            }
        }
    });
}