using Api.Configuration;
using Api.Interfaces;
using Dapper;
using Framework.Helpers;
using Framework.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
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
		private IMailerService MailerService { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }

		public ReservationService(IOptionsSnapshot<ApiConfiguration> configuration,IMailerService mailerService, IWebHostEnvironment webHostEnvironment, ILogger<ReservationService> logger, IKeyGenerator keyGenerator)
		{
			this.Logger = logger;
			this.KeyGenerator = keyGenerator;
			this.MailerService = mailerService;
			this.WebHostEnvironment = webHostEnvironment;
			this.ApiConfiguration = configuration.Value;
		}

		public async Task<string> GetReservationCode(ReservationRequest reservationRequest)
		{
			try
			{
				string reservationCode = this.KeyGenerator.GetUniqueId();

				//Adding dash en every 6 chars								
				reservationCode = Regex.Replace(reservationCode, ".{6}(?!$)", "$0-");

				reservationRequest.ReservationCode = reservationCode;

				GenerateQRCode(reservationCode);

				await AddReservationCode(reservationRequest);

				if (!string.IsNullOrEmpty(reservationRequest.EMail))
				{
					string htmlQRCode = string.Format("<html><head></head><body style='width: 100%; text-align: center'><p style='color: black'>{0}</p><br/><img src ='{1}' alt = 'Ilianthos Houses - Mykonos' width = '35%' height = '35%'></body></html>", 
						string.Format("Your Reservation Code for using our services is:{0}.<br/> Alternatively you can scan the QR code below.", reservationCode),
						string.Format("http://{0}/Images/QRImages/{1}.png",Utils.ApplicationDomain,reservationCode));

					_ = Task.Run(async () =>
					{
						await this.MailerService.Send($"{Helpers.Constants.HotelName} - Services Reservation Code",htmlQRCode,Utils.ApplicationMailerFrom,reservationRequest.EMail);
					});
				}

				return reservationCode;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		private async Task AddReservationCode(ReservationRequest reservationRequest)
		{
			using (var connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.OpenAsync();

				string sqlStatement =
					@"INSERT INTO Reservations 
					(ReservationCode,Email,RoomNumber,CheckInDate,CheckOutDate,InstallationId)
					VALUES (@ReservationCode,@Email,@RoomNumber,@CheckInDate,@CheckOutDate,@InstallationId);";

				await connection.ExecuteAsync(sqlStatement, reservationRequest);
			}
		}

		private async Task UpdateReservationWithInstallationId(string reservationCode, string installationId)
		{
			using (var connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.ExecuteAsync("Update Reservations " +
						"SET InstallationId = @InstallationId " +
						"WHERE ReservationCode = @ReservationCode",
						new
						{
							@InstallationId = installationId,
							@ReservationCode = reservationCode
						});
			}
		}

		private async Task<ReservationRequest> GetReservation(string reservationCode)
		{
			ReservationRequest reservation = null;

			using (var connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.OpenAsync();

				string sqlStatement =
					@"Select * from Reservations
					WHERE ReservationCode = @ReservationCode;";

				reservation = (await connection.QueryAsync<ReservationRequest>(sqlStatement, param: new { @ReservationCode = reservationCode })).FirstOrDefault();

			}

			return reservation;
		}

		private void GenerateQRCode(string reservationId)
		{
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

			var qrCodeUrlText = Utils.GetPlatformSelectorPath(reservationId);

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

					var QRCodesfilepath = pathToQRCodes + $"\\{reservationId}.png";
					bitmap.Save(QRCodesfilepath, ImageFormat.Png);
				}
			}
		}

		public async Task<AuthorizationModel> VerifyReservationCode(string reservationCode, string installationId)
		{
			ReservationRequest reservation = await GetReservation(reservationCode);

			if (reservation == null)
				throw new UnauthorizedAccessException();

			await UpdateReservationWithInstallationId(reservationCode, installationId);

			AuthorizationModel authorizationModel = new AuthorizationModel
			{
				ServerAPIToken = this.ApiConfiguration.Settings.ApiSettings.ServerAPIToken,
				FirebaseUserEmail = this.ApiConfiguration.Settings.FirebaseSettings.AuthEmail,
				FirebaseUserPassword = this.ApiConfiguration.Settings.FirebaseSettings.AuthPassword,
				StripePublicToken = this.ApiConfiguration.Settings.StripeSettings.StripePublicToken,
				CheckinDate = reservation.CheckInDate.ToString(Utils.DateFormatString),
				CheckoutDate = reservation.CheckOutDate.ToString(Utils.DateFormatString),
				Email = reservation.EMail,
				RoomNumber = reservation.RoomNumber.ToString()
			};

			return authorizationModel;
		}
	}
}
