using Application.Common.Interfaces;
using SkiaSharp;
using SkiaSharp.Extended.Svg;
using ZXing;
using ZXing.Common;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services;
public class QrCodeService : IQrCodeService
{
    private readonly string _logoPath;

    public QrCodeService(IConfiguration configuration)
    {
        _logoPath = configuration["QrCode:LogoPath"] ?? "Assets/One-Invoice.svg";
    }

    public string GenerateQrCodeBase64(string content)
    {
        const int size = 600;

        // Step 1: Generate QR Code using ZXing
        var writer = new BarcodeWriterPixelData
        {
            Format = BarcodeFormat.QR_CODE,
            Options = new EncodingOptions
            {
                Height = size,
                Width = size,
                Margin = 1
            }
        };

        var pixelData = writer.Write(content);

        // Step 2: Convert to SKBitmap
        //using var qrBitmap = new SKBitmap(pixelData.Width, pixelData.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
        //qrBitmap.Pixels = pixelData.Pixels.Select(p => (SKColor)p).ToArray();

        using var qrBitmap = new SKBitmap(new SKImageInfo(pixelData.Width, pixelData.Height, SKColorType.Bgra8888, SKAlphaType.Premul));
        System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, qrBitmap.GetPixels(), pixelData.Pixels.Length);

        // Step 3: Load SVG logo
        using var logo = LoadSvgAsSKBitmap(_logoPath);

        // Step 4: Combine QR and Logo
        using var finalImage = new SKBitmap(size, size);
        using (var canvas = new SKCanvas(finalImage))
        {
            canvas.Clear(SKColors.White);
            canvas.DrawBitmap(qrBitmap, 0, 0);

            // Center logo
            float logoSize = size * 0.2f;
            float x = (size - logoSize) / 2;
            float y = (size - logoSize) / 2;
            var logoRect = new SKRect(x, y, x + logoSize, y + logoSize);

            canvas.DrawBitmap(logo, logoRect);
        }

        // Step 5: Encode to base64
        using var image = SKImage.FromBitmap(finalImage);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return "data:image/png;base64," + Convert.ToBase64String(data.ToArray());
    }

    private SKBitmap LoadSvgAsSKBitmap(string path)
    {
        //string fullPath = Path.Combine(Directory.GetCurrentDirectory(), path);
        string fullPath =Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "WebApi", path));
        if (!File.Exists(fullPath))
            throw new FileNotFoundException("SVG logo not found", fullPath);

        var svg = new SkiaSharp.Extended.Svg.SKSvg();
        svg.Load(fullPath);

        int width = (int)svg.Picture.CullRect.Width;
        int height = (int)svg.Picture.CullRect.Height;

        var bitmap = new SKBitmap(width, height);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.Transparent);
        canvas.DrawPicture(svg.Picture);
        canvas.Flush();

        return bitmap;
    }
}
