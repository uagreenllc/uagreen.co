using SkiaSharp;

namespace UaGreen.Site.Api.Infrastructure.Storage;

/// Phone photos arrive at 12–24 MP and 3–5 MB; nothing on the site shows them wider than
/// a screen. Scale the long side down to <see cref="MaxSide"/>, keeping the format (and so the key).
public static class ImageShrink
{
    public const int MaxSide = 2000;
    private const int Quality = 85;

    public static bool Handles(string contentType) => contentType is "image/jpeg" or "image/png" or "image/webp";

    /// The smaller file, or null when the image already fits, is not an image, or would not get smaller.
    /// ponytail: small-but-heavy files (a 1900 px PNG photo) are left alone; recompress them if they show up.
    public static byte[]? Shrink(byte[] src)
    {
        using var codec = SKCodec.Create(new MemoryStream(src));
        if (codec is null || Math.Max(codec.Info.Width, codec.Info.Height) <= MaxSide) return null;
        var format = codec.EncodedFormat;
        if (format is not (SKEncodedImageFormat.Jpeg or SKEncodedImageFormat.Png or SKEncodedImageFormat.Webp)) return null;

        using var bmp = SKBitmap.Decode(codec);
        if (bmp is null) return null;

        // Re-encoding drops EXIF, so the rotation it asked for has to be baked into the pixels.
        // ponytail: the four mirrored orientations are treated as their unmirrored twins; cameras don't write them.
        var turned = codec.EncodedOrigin is SKEncodedOrigin.RightTop or SKEncodedOrigin.LeftBottom
            or SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightBottom;
        var scale = (float)MaxSide / Math.Max(bmp.Width, bmp.Height);
        int w = (int)Math.Round(bmp.Width * scale), h = (int)Math.Round(bmp.Height * scale);
        using var surface = SKSurface.Create(new SKImageInfo(turned ? h : w, turned ? w : h, SKColorType.Rgba8888, bmp.AlphaType));
        var canvas = surface.Canvas;
        switch (codec.EncodedOrigin)
        {
            case SKEncodedOrigin.BottomRight or SKEncodedOrigin.BottomLeft: canvas.RotateDegrees(180, w / 2f, h / 2f); break;
            case SKEncodedOrigin.RightTop or SKEncodedOrigin.LeftTop: canvas.Translate(h, 0); canvas.RotateDegrees(90); break;
            case SKEncodedOrigin.LeftBottom or SKEncodedOrigin.RightBottom: canvas.Translate(0, w); canvas.RotateDegrees(270); break;
        }
        using var image = SKImage.FromBitmap(bmp);
        canvas.DrawImage(image, new SKRect(0, 0, w, h), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));

        using var snap = surface.Snapshot();
        using var data = snap.Encode(format, Quality);
        return data is null || data.Size >= src.Length ? null : data.ToArray();
    }
}
