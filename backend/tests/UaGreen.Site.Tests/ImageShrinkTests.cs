using SkiaSharp;
using UaGreen.Site.Api.Infrastructure.Storage;

namespace UaGreen.Site.Tests;

public class ImageShrinkTests
{
    /// Left third red, the rest blue.
    private static byte[] Photo(int w, int h, SKEncodedImageFormat format = SKEncodedImageFormat.Jpeg)
    {
        using var bmp = new SKBitmap(w, h);
        using (var c = new SKCanvas(bmp))
        {
            c.Clear(SKColors.Blue);
            c.DrawRect(0, 0, w / 3f, h, new SKPaint { Color = SKColors.Red });
        }
        using var data = bmp.Encode(format, 95);
        return data.ToArray();
    }

    /// Splice an EXIF block carrying only the orientation tag in right after the JPEG start marker.
    private static byte[] WithOrientation(byte[] jpeg, byte orientation)
    {
        byte[] exif =
        [
            0xFF, 0xE1, 0x00, 0x22, (byte)'E', (byte)'x', (byte)'i', (byte)'f', 0, 0,
            0x4D, 0x4D, 0x00, 0x2A, 0, 0, 0, 8, // big-endian TIFF, first IFD at 8
            0, 1, 0x01, 0x12, 0, 3, 0, 0, 0, 1, 0, orientation, 0, 0, // one entry: Orientation (SHORT)
            0, 0, 0, 0,
        ];
        return [.. jpeg[..2], .. exif, .. jpeg[2..]];
    }

    [Fact]
    public void Big_photo_is_scaled_to_the_long_side_and_keeps_its_format()
    {
        foreach (var format in new[] { SKEncodedImageFormat.Jpeg, SKEncodedImageFormat.Png, SKEncodedImageFormat.Webp })
        {
            var small = ImageShrink.Shrink(Photo(3000, 1500, format));
            Assert.NotNull(small);
            using var codec = SKCodec.Create(new MemoryStream(small));
            Assert.Equal(format, codec.EncodedFormat);
            Assert.Equal((2000, 1000), (codec.Info.Width, codec.Info.Height));
        }
    }

    [Fact]
    public void Photo_that_fits_and_non_images_are_left_alone()
    {
        Assert.Null(ImageShrink.Shrink(Photo(2000, 1200)));
        Assert.Null(ImageShrink.Shrink("%PDF-1.7 not an image"u8.ToArray()));
    }

    [Fact]
    public void Exif_rotation_is_baked_into_the_pixels()
    {
        // Orientation 6: the camera was held upright, the stored rows run sideways (show rotated 90° clockwise).
        var small = ImageShrink.Shrink(WithOrientation(Photo(3000, 1500), 6));
        Assert.NotNull(small);
        using var bmp = SKBitmap.Decode(small);
        Assert.Equal((1000, 2000), (bmp.Width, bmp.Height));
        Assert.True(bmp.GetPixel(500, 100).Red > 200);   // the stored left edge is now the top
        Assert.True(bmp.GetPixel(500, 1900).Blue > 200);
    }
}
