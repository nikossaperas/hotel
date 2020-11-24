using Api.Configuration;
using Api.Interfaces;
using Dapper;
using Framework.Common;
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
using ZXing.Rendering;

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

		public async Task<CreateReservationResponse> GetReservationCode(CreateReservationRequest reservationRequest)
		{
			try
			{
				Reservation reservation = new Reservation
				{
					CheckInDate = reservationRequest.CheckInDate,
					CheckOutDate = reservationRequest.CheckOutDate,
					RoomNumber =  reservationRequest.RoomNumber,
					EMail = reservationRequest.EMail
				};

				string reservationCode = this.KeyGenerator.GetUniqueId();

				//Adding dash en every 6 chars								
				reservationCode = Regex.Replace(reservationCode, ".{6}(?!$)", "$0-");

				reservation.ReservationCode = reservationCode;
				
				GenerateQRCode(reservationCode);

				await AddReservationCode(reservation);

				if (!string.IsNullOrEmpty(reservationRequest.EMail))
				{
					string htmlQRCode = $"<html><head></head><body style='width: 100%; text-align: center'><p style='color: black'>Your Reservation Code for using our services is:{reservationCode}.<br/> Alternatively you can scan the QR code below.</p><br/><img src ='/Images/QRCodes/{reservationCode}.png' alt = '" + Constants.HotelName  + "' width = '35%' height = '35%'></body></html>";

					_ = Task.Run(async () =>
					{
						await this.MailerService.Send($"{Constants.HotelName} - Services Reservation Code",htmlQRCode,Constants.ApplicationMailerFrom,reservationRequest.EMail);
					});
				}

				return new CreateReservationResponse { Success = true, ErrorMessage = string.Empty, ReservationCode = reservationCode };
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		private async Task AddReservationCode(Reservation reservation)
		{
			using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.OpenAsync();

				string sqlStatement =
					@"INSERT INTO Reservations 
					(ReservationCode,Email,RoomNumber,CheckInDate,CheckOutDate,InstallationId)
					VALUES (@ReservationCode,@Email,@RoomNumber,@CheckInDate,@CheckOutDate,@InstallationId);";

				await connection.ExecuteAsync(sqlStatement, reservation);
			}
		}

		private async Task UpdateReservationWithInstallationId(string reservationCode, string installationId)
		{
			using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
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

		public async Task<Reservation> GetReservation(string reservationCode)
		{
			Reservation reservation = null;

			using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.OpenAsync();

				string sqlStatement =
					@"Select * from Reservations
					WHERE ReservationCode = @ReservationCode;";

				reservation = (await connection.QueryAsync<Reservation>(sqlStatement, param: new { @ReservationCode = reservationCode })).FirstOrDefault();

			}

			return reservation;
		}

		private void GenerateQRCode(string reservationId)
		{
			QrCodeEncodingOptions options = new QrCodeEncodingOptions
			{
				DisableECI = true,
				CharacterSet = "UTF-8",
				Width = 250,
				Height = 250,
			};

			BarcodeWriterPixelData qr = new BarcodeWriterPixelData {Options = options, Format = BarcodeFormat.QR_CODE};

			string qrCodeUrlText = Utils.GetPlatformSelectorPath(reservationId);

			PixelData pixelData = qr.Write(qrCodeUrlText);

			using (Bitmap bitmap = new Bitmap(pixelData.Width, pixelData.Height, PixelFormat.Format32bppRgb))
			{
				using (MemoryStream ms = new MemoryStream())
				{
					// lock the data area for fast access
					BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, pixelData.Width, pixelData.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);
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

					string QRCodesfilepath = pathToQRCodes + $"\\{reservationId}.png";
					bitmap.Save(QRCodesfilepath, ImageFormat.Png);
				}
			}
		}

		public async Task<Authorization> VerifyReservationCode(string reservationCode, string installationId)
		{
			Reservation reservation = await GetReservation(reservationCode);

			if (reservation == null)
				throw new UnauthorizedAccessException();

			await UpdateReservationWithInstallationId(reservationCode, installationId);

			Authorization authorizationModel = new Authorization
			{
				ServerAPIToken = this.ApiConfiguration.Settings.ApiSettings.ServerApiToken,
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
