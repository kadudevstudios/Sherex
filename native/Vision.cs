using Windows.Media.Ocr;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;

namespace Sherex;

public static class Vision
{
    public static async Task<string> Read(Bitmap source)
    {
        var engine = OcrEngine.TryCreateFromUserProfileLanguages()
            ?? throw new InvalidOperationException("Instale o reconhecimento de texto do idioma no Windows / Install Windows OCR language support.");
        using var stream = new InMemoryRandomAccessStream();
        using (var writer = new DataWriter(stream))
        {
            writer.WriteBytes(Library.Png(source));
            await writer.StoreAsync();
            writer.DetachStream();
        }
        stream.Seek(0);
        var decoder = await BitmapDecoder.CreateAsync(stream);
        var scale = Math.Min(1d, (double)OcrEngine.MaxImageDimension / Math.Max(source.Width,source.Height));
        var transform = new BitmapTransform {
            ScaledWidth = (uint)Math.Max(1,source.Width * scale),
            ScaledHeight = (uint)Math.Max(1,source.Height * scale)
        };
        using var bitmap = await decoder.GetSoftwareBitmapAsync(BitmapPixelFormat.Bgra8,
            BitmapAlphaMode.Ignore, transform, ExifOrientationMode.IgnoreExifOrientation,
            ColorManagementMode.DoNotColorManage);
        var result = await engine.RecognizeAsync(bitmap);
        return string.Join(Environment.NewLine, result.Lines.Select(line => line.Text));
    }
}
