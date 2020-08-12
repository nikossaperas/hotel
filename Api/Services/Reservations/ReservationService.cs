using Api.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using ZXing;
using ZXing.QrCode;

namespace Api.Services.Reservations
{
	public class ReservationService : IReservationService
	{
		private ILogger<ReservationService> Logger { get; set; }
		private IKeyGenerator KeyGenerator { get; set; }
		private IWebHostEnvironment WebHostEnvironment { get; set; }

		public ReservationService(IWebHostEnvironment webHostEnvironment, ILogger<ReservationService> logger, IKeyGenerator keyGenerator)
		{
			this.Logger = logger;
			this.KeyGenerator = keyGenerator;
			this.WebHostEnvironment = webHostEnvironment;
		}

		public async Task<string> GetReservationCode(GetReservationCodeRequest model)
		{
			try
			{
				string uniqueId = this.KeyGenerator.GetUniqueId();

				var options = new QrCodeEncodingOptions
				{
					DisableECI = true,
					CharacterSet = "UTF-8",
					Width = 250,
					Height = 250,
				};

				var qr = new BarcodeWriterPixelData();
				qr.Options = options;
				qr.Format = BarcodeFormat.QR_CODE;

				var qrCodeUrlText = "https://www.ilianthoshouses.com/PlatformSelector?uniqueId=" + uniqueId;

				var pixelData = qr.Write(qrCodeUrlText);

				using (var bitmap = new Bitmap(pixelData.Width, pixelData.Height, PixelFormat.Format32bppRgb))
				{
					using (var ms = new MemoryStream())
					{
						// lock the data area for fast access
						var bitmapData = bitmap.LockBits(new Rectangle(0, 0, pixelData.Width, pixelData.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);
						try
						{
							// we assume that the row stride of the bitmap is aligned to 4 byte multiplied by the width of the image
							System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
						}
						finally
						{
							bitmap.UnlockBits(bitmapData);
						}
						// save to stream as PNG
						bitmap.Save(ms, ImageFormat.Png);

						string contentRootPath = this.WebHostEnvironment.ContentRootPath;
						string pathToQRCodes = contentRootPath + "\\Images\\QRCodes";

						var QRCodesfilepath = pathToQRCodes + $"\\{uniqueId}.png";
						bitmap.Save(QRCodesfilepath, ImageFormat.Png);
					}
				}

				await Task.CompletedTask;

				return "";
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}
	}
}
