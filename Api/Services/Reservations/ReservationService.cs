using Api.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading.Tasks;
using ZXing;
using ZXing.Presentation;
using ZXing.QrCode;

namespace Api.Services.Reservations
{
	public class ReservationService : IReservationService
	{
		private ILogger<ReservationService> Logger { get; set; }
		private IKeyGenerator KeyGenerator { get; set; }
		private IWebHostEnvironment WebHostEnvironment { get; set; }

		public ReservationService(IWebHostEnvironment webHostEnvironment,ILogger<ReservationService> logger, IKeyGenerator keyGenerator)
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
				var writer = new BarcodeWriter();
				writer.Format = BarcodeFormat.QR_CODE;
				writer.Options = options;

				var qr = new BarcodeWriter();
				qr.Options = options;
				qr.Format = BarcodeFormat.QR_CODE;

				var qrCodeUrlText = "https://www.ilianthoshouses.com/PlatformSelector?uniqueId=" + uniqueId;

				var bitmap = new Bitmap("");//new Bitmap(qr.Write(qrCodeUrlText));

				string contentRootPath = this.WebHostEnvironment.ContentRootPath;
				string pathToQRCodes = contentRootPath + "\\Images\\QRCodes";

				var QRCodesfilepath = pathToQRCodes + $"\\{uniqueId}.png";
				bitmap.Save(QRCodesfilepath, ImageFormat.Png);

				await Task.CompletedTask;

				return "";
			}
			catch(Exception ex)
			{
				this.Logger.LogError(ex,ex.Message);
				throw;
			}
		}
	}
}
