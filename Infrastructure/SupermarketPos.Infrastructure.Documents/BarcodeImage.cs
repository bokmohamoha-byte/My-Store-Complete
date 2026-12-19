using System.Linq;
using System.Runtime.InteropServices;
using SkiaSharp;
using ZXing;
using ZXing.Common;
using ZXing.Rendering;

namespace SupermarketPos.Infrastructure.Documents;

public static class BarcodeImage
{
	public static byte[]? TryRenderEan13(string rawBarcode, int width = 300, int height = 110)
	{
		string text = new string(rawBarcode.Where(char.IsDigit).ToArray());
		if (text.Length < 12)
		{
			return null;
		}
		string contents = text.Substring(0, 12);
		BarcodeWriterPixelData barcodeWriterPixelData = new BarcodeWriterPixelData
		{
			Format = BarcodeFormat.EAN_13,
			Options = new EncodingOptions
			{
				Width = width,
				Height = height,
				Margin = 4,
				PureBarcode = false
			}
		};
		try
		{
			PixelData pixelData = barcodeWriterPixelData.Write(contents);
			using SKBitmap sKBitmap = new SKBitmap(pixelData.Width, pixelData.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
			Marshal.Copy(pixelData.Pixels, 0, sKBitmap.GetPixels(), pixelData.Pixels.Length);
			using SKImage sKImage = SKImage.FromBitmap(sKBitmap);
			using SKData sKData = sKImage.Encode(SKEncodedImageFormat.Png, 100);
			return sKData.ToArray();
		}
		catch
		{
			return null;
		}
	}
}
