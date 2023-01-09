using Api.Configuration;
using Api.Interfaces;
using Api.Services.PMS;
using Dapper;
using EllipticCurve.Utils;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PdfLibCore;
using PdfLibCore.Enums;
using PdfSharpCore;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Processing;
using System;
using System.Collections.Generic;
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
using Reservation = Framework.Models.Reservation;

namespace Api.Services.Reservations
{
    public class ReservationService : IReservationService
    {
        private ILogger<ReservationService> Logger { get; set; }
        private IKeyGenerator KeyGenerator { get; set; }
        private IWebHostEnvironment WebHostEnvironment { get; set; }
        private IMailerService MailerService { get; set; }
        private IPMSService PMSService { get; set; }
        private IViewRenderService ViewRenderService { get; set; }
        private ApiConfiguration ApiConfiguration { get; set; }

        public ReservationService(IOptionsSnapshot<ApiConfiguration> configuration, IMailerService mailerService, IPMSService pmsService, IWebHostEnvironment webHostEnvironment, ILogger<ReservationService> logger, IKeyGenerator keyGenerator, IViewRenderService viewRenderService)
        {
            this.Logger = logger;
            this.KeyGenerator = keyGenerator;
            this.MailerService = mailerService;
            this.WebHostEnvironment = webHostEnvironment;
            this.ApiConfiguration = configuration.Value;
            this.PMSService = pmsService;
            this.ViewRenderService = viewRenderService;
        }

        public async Task<CreateReservationResponse> GetReservationCode(CreateReservationRequest reservationRequest)
        {
            try
            {
                Reservation reservation = new Reservation
                {
                    CheckInDate = reservationRequest.CheckInDate,
                    CheckOutDate = reservationRequest.CheckOutDate,
                    RoomNumber = reservationRequest.RoomNumber,
                    EMail = reservationRequest.EMail
                };

                string reservationCode = this.KeyGenerator.GetUniqueId();

                //Adding dash en every 6 chars
                reservationCode = Regex.Replace(reservationCode, ".{6}(?!$)", "$0-");

                reservation.ReservationCode = reservationCode;

                GenerateQRCode(reservationCode);

                await AddReservation(reservation);

                if (!string.IsNullOrEmpty(reservationRequest.EMail))
                {
                    string reservationMail = (await this.ViewRenderService.RenderToStringAsync("Emails/ReservationMail", new ReservationMail { ReservationCode = reservationCode })).Replace("\r\n", string.Empty);

                    _ = Task.Run(async () =>
                    {
                        await this.MailerService.Send($"{Constants.HotelName} - Services Reservation Code", reservationMail, Constants.ApplicationMailerFrom, reservationRequest.EMail);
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

        public async Task<Dictionary<string, bool>> CreateReservations(List<Reservation> reservations, bool sendEmail = false)
        {
            Dictionary<string, bool> createReservationResults = new Dictionary<string, bool>();
            try
            {
                foreach (var reservation in reservations)
                {
                    try
                    {
                        bool isResercationDuplicate = await IsReservationDuplicate(reservation);

                        if (isResercationDuplicate)
                            continue;

                        GenerateQRCode(reservation.ReservationCode);
                        await AddReservation(reservation);

                        if (!string.IsNullOrEmpty(reservation.EMail) && sendEmail)
                        {
                            string reservationMail = (await this.ViewRenderService.RenderToStringAsync("Emails/ReservationMail", new ReservationMail { ReservationCode = reservation.ReservationCode })).Replace("\r\n", string.Empty);

                            await this.MailerService.Send($"{Constants.HotelName} - Services Reservation Code", reservationMail, Constants.ApplicationMailerFrom, reservation.EMail);
                        }

                        createReservationResults.Add(reservation.ReservationCode, true);
                    }
                    catch (Exception ex)
                    {
                        this.Logger.LogError(ex, ex.Message);
                        createReservationResults.Add(reservation.ReservationCode, false);
                    }
                }

                this.Logger.LogInformation($"Created Reservations:{string.Join(',', createReservationResults.Where(kvp => kvp.Value == true).Select(kvp => kvp.Key).ToArray())}");

                return createReservationResults;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        public async Task CreatePMSReservations()
        {
            try
            {
                string lastProcessedPMSReservationId = await GetLastProcessedPMSReservationId();
                List<Reservation> pmsReservations = await this.PMSService.GetLatestReservations(lastProcessedPMSReservationId);

                if (pmsReservations.Any())
                {
                    await CreateReservations(pmsReservations, sendEmail: false);
                    string newlastProcessedPMSReservationId = pmsReservations.Select(r => int.Parse(r.PMSReservationId)).Max().ToString();
                    await UpdateLastProcessedPMSReservationId(newlastProcessedPMSReservationId);
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        public async Task CompletePMSRoomNumberForCheckedInReservations()
        {
            IEnumerable<Reservation> uncompletedReservations = await GetUncompletedPMSReservations();

            List<Reservation> checkedInReservations = await this.PMSService.GetCheckedInReservations(uncompletedReservations.Select(r => r.PMSReservationId).ToList());

            foreach (Reservation checkInReservation in checkedInReservations)
            {
                checkInReservation.ReservationCode = uncompletedReservations.First(r => r.PMSReservationId == checkInReservation.PMSReservationId).ReservationCode;

                await AssignRoomNumberToReservation(checkInReservation);
            }
        }

        public async Task SendMailToPMSReservations()
        {
            IEnumerable<Reservation> comletedReservationsWithUnsentMail = await GetPMSCompletedReservationsWithUnSentMail();

            int daysoffset = this.ApiConfiguration.Settings.PmsSettings.SendEmailBeforeCheckInDays;

            foreach (Reservation reservation in comletedReservationsWithUnsentMail)
            {
                string recepientMail = reservation.EMail;
                if (!this.ApiConfiguration.Settings.PmsSettings.SendEmailsEnabled)
                    continue;

                //check if the reservation is Cancelled on PMS before sending the email
                Reservation cancelledReservation = (await this.PMSService.GetCancelledReservations(new List<string> { reservation.PMSReservationId })).FirstOrDefault();

                if (cancelledReservation != null)
                    continue;

                if ((reservation.CheckInDate.Date >= Utils.GetCurrentLocalDateTime().Date) &&
                     ((reservation.CheckInDate.Date - Utils.GetCurrentLocalDateTime().Date).TotalDays <= daysoffset))
                {
                    string reservationMail = (await this.ViewRenderService.RenderToStringAsync("Emails/ReservationMail", new ReservationMail { ReservationCode = reservation.ReservationCode })).Replace("\r\n", string.Empty);

                    bool emailSent = await this.MailerService.Send($"{Constants.HotelName} - Services Reservation Code", reservationMail, Constants.ApplicationMailerFrom, recepientMail);
                    if (emailSent)
                    {
                        await UpdateEmailSent(reservation.ReservationCode);
                    }
                }
            }
        }

        private async Task<bool> IsReservationDuplicate(Reservation reservation)
        {
            if (string.IsNullOrEmpty(reservation.PMSReservationId))
                return await Task.FromResult(false);
            else
            {
                using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
                {
                    await connection.OpenAsync();

                    string sqlStatement = @"Select Count(*) From Reservations Where PMSReservationId = @PMSReservationId";

                    int foundRecords = await connection.ExecuteScalarAsync<int>(sqlStatement, new
                    {
                        @PMSReservationId = reservation.PMSReservationId
                    });

                    return foundRecords > 0;
                }
            }
        }

        private async Task UpdateLastProcessedPMSReservationId(string newlastProcessedPMSReservationId)
        {
            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement = @"Update PMSReservationsState SET LastProcessedRecordId = @LastProcessedRecordId, UpdatedAt = @UpdatedAt";

                await connection.ExecuteAsync(sqlStatement, new
                {
                    @LastProcessedRecordId = newlastProcessedPMSReservationId,
                    @UpdatedAt = Utils.GetCurrentLocalDateTime(),
                });
            }
        }

        private async Task<string> GetLastProcessedPMSReservationId()
        {
            try
            {
                string lastProcessedPMSReservationId;

                using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
                {
                    await connection.OpenAsync();
                    string sqlStatement = @"Select LastProcessedRecordId from PMSReservationsState";
                    lastProcessedPMSReservationId = await connection.ExecuteScalarAsync<string>(sqlStatement);
                }

                return lastProcessedPMSReservationId.ToString();
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        private async Task AssignRoomNumberToReservation(Reservation reservation)
        {
            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement = @"Update Reservations SET RoomNumber = @RoomNumber Where ReservationCode = @ReservationCode";

                await connection.ExecuteAsync(sqlStatement, new { @RoomNumber = reservation.RoomNumber, @ReservationCode = reservation.ReservationCode });
            }
        }

        private async Task AddReservation(Reservation reservation)
        {
            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement =
                    @"INSERT INTO Reservations 
					(ReservationCode,Email,RoomNumber,CheckInDate,CheckOutDate,PMSReservationId,EMailSent)
					VALUES (@ReservationCode,@Email,@RoomNumber,@CheckInDate,@CheckOutDate,@PMSReservationId,@EMailSent);";

                await connection.ExecuteAsync(sqlStatement, reservation);
            }
        }

        private async Task StoreInstallationIdForReservation(string reservationCode, string installationId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
                {
                    ClientInstallation clientInstallation = await connection.QueryFirstOrDefaultAsync<ClientInstallation>("select top 1 * from ClientsInstallationIds where ReservationCode=@ReservationCode AND InstallationId=@InstallationId", new { @ReservationCode = reservationCode, @InstallationId = installationId });
                    if (clientInstallation == null)
                    {
                        await connection.ExecuteAsync("Insert Into ClientsInstallationIds (ReservationCode, InstallationId) values (@ReservationCode,@InstallationId)",
                        new
                        {
                            @ReservationCode = reservationCode,
                            @InstallationId = installationId
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        public async Task StoreECheckInKeyForReservation(string reservationCode, byte[] eCheckInIdentificationDocumentKey, byte[] eCheckInTermsOfServiceDocumentKey)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
                {
                    await connection.ExecuteAsync("Delete ClientsECheckInKeys Where ReservationCode = @ReservationCode",
                    new
                    {
                        @ReservationCode = reservationCode
                    });
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
                {
                    await connection.ExecuteAsync("Insert Into ClientsECheckInKeys (ReservationCode, ECheckInIdentificationDocumentKey, ECheckInTermsOfServiceDocumentKey) values (@ReservationCode,@ECheckInIdentificationDocumentKey,@ECheckInTermsOfServiceDocumentKey)",
                    new
                    {
                        @ReservationCode = reservationCode,
                        @ECheckInIdentificationDocumentKey = eCheckInIdentificationDocumentKey,
                        @ECheckInTermsOfServiceDocumentKey = eCheckInTermsOfServiceDocumentKey
                    });
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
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

        public async Task<Authorization> VerifyReservationCode(string reservationCode, string installationId)
        {
            Reservation reservation = await GetReservation(reservationCode);

            if (reservation == null)
            {
                this.Logger.LogInformation($"Verifying Reservation Code: {reservationCode} failed");
                throw new UnauthorizedAccessException();
            }

            await StoreInstallationIdForReservation(reservationCode, installationId);

            Authorization authorizationModel = new Authorization
            {
                ServerAPIToken = this.ApiConfiguration.Settings.ApiSettings.ServerApiToken,
                FirebaseUserEmail = this.ApiConfiguration.Settings.FirebaseSettings.AuthEmail,
                FirebaseUserPassword = this.ApiConfiguration.Settings.FirebaseSettings.AuthPassword,
                StripePublicToken = this.ApiConfiguration.Settings.StripeSettings.StripePublicToken,
                CheckinDate = reservation.CheckInDate.ToString(Utils.DateFormatString),
                CheckoutDate = reservation.CheckOutDate.ToString(Utils.DateFormatString),
                RoomNumber = reservation.RoomNumber
            };

            this.Logger.LogInformation($"Verified Reservation for reservation Code:{reservationCode}");

            return authorizationModel;
        }

        public async Task<string> GetRoomNumberForReservation(string reservationCode)
        {
            Reservation reservation = await GetReservation(reservationCode);

            if (reservation?.RoomNumber == null)
                return Constants.NonCheckedInRoomNumber;

            return reservation.RoomNumber;
        }

        public async Task<IEnumerable<Reservation>> GetReservationsForCheckInDate(DateTime checkInDate)
        {
            IEnumerable<Reservation> reservations = new List<Reservation>();

            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement =
                    @"Select * from Reservations
					WHERE CheckInDate = @CheckInDate;";

                reservations = await connection.QueryAsync<Reservation>(sqlStatement, param: new { @CheckInDate = checkInDate });
            }

            return reservations;
        }

        public async Task<IEnumerable<Reservation>> GetRunningReservations()
        {
            IEnumerable<Reservation> reservations = new List<Reservation>();

            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement =
                    @"Select * from Reservations
					WHERE CheckInDate >= @TodaysDate AND CheckOutDate <= @TodaysDate;";

                reservations = await connection.QueryAsync<Reservation>(sqlStatement, param: new { @TodaysDate = Utils.GetCurrentLocalDateTime().Date });
            }

            return reservations;
        }

        public async Task<IEnumerable<Reservation>> GetUncompletedPMSReservations()
        {
            IEnumerable<Reservation> reservations = new List<Reservation>();

            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement = @"Select * from Reservations WHERE RoomNumber = 0;";

                reservations = await connection.QueryAsync<Reservation>(sqlStatement);
            }

            return reservations;
        }

        public async Task<IEnumerable<Reservation>> GetPMSCompletedReservationsWithUnSentMail()
        {
            IEnumerable<Reservation> reservations = new List<Reservation>();

            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement = @"Select * from Reservations WHERE RoomNumber != 0 AND EmailSent = 0 AND PMSReservationId IS NOT NULL;";

                reservations = await connection.QueryAsync<Reservation>(sqlStatement);
            }

            return reservations;
        }

        private async Task<bool> UpdateEmailSent(string reservationCode)
        {
            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement = @"Update Reservations SET EmailSent = 1 Where ReservationCode = @ReservationCode";

                int result = await connection.ExecuteAsync(sqlStatement, new
                {
                    @ReservationCode = reservationCode,
                });

                return result > 0;
            }
        }

        public async Task<IEnumerable<Reservation>> GetReservationsForCheckOutDate(DateTime checkOutDate)
        {
            IEnumerable<Reservation> reservations = new List<Reservation>();

            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement =
                    @"Select * from Reservations
					WHERE CheckOutDate = @CheckOutDate;";

                reservations = await connection.QueryAsync<Reservation>(sqlStatement, param: new { @CheckOutDate = checkOutDate });
            }

            return reservations;
        }

        public async Task<IEnumerable<Reservation>> GetReservationsForEmail(string email)
        {
            IEnumerable<Reservation> reservations = new List<Reservation>();

            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement =
                    @"Select * from Reservations
					WHERE Email = @Email;";

                reservations = await connection.QueryAsync<Reservation>(sqlStatement, param: new { @Email = email });
            }

            return reservations;
        }

        public async Task<IEnumerable<ClientInstallation>> GetInstallationsForReservationCode(string reservationCode)
        {
            IEnumerable<ClientInstallation> clientInstallations = new List<ClientInstallation>();

            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement =
                    @"Select * from ClientsInstallationIds
					WHERE ReservationCode = @ReservationCode;";

                clientInstallations = await connection.QueryAsync<ClientInstallation>(sqlStatement, param: new { @ReservationCode = reservationCode });
            }

            return clientInstallations;
        }

        public async Task<byte[]> GetIdentificationDocumentEncryptionKey(string reservationCode)
        {
            byte[] identificationDocumentEncryptionKey;

            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement =
                    @"Select ECheckInIdentificationDocumentKey from ClientsECheckInKeys
					WHERE ReservationCode = @ReservationCode;";

                identificationDocumentEncryptionKey = await connection.QueryFirstOrDefaultAsync<byte[]>(sqlStatement, param: new { @ReservationCode = reservationCode });
            }

            return identificationDocumentEncryptionKey;
        }

        public async Task<byte[]> GetTermsOfServiceEncryptionKey(string reservationCode)
        {
            byte[] termsOfServiceEncryptionKey;

            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement =
                    @"Select ECheckInTermsOfServiceDocumentKey from ClientsECheckInKeys
					WHERE ReservationCode = @ReservationCode;";

                termsOfServiceEncryptionKey = await connection.QueryFirstOrDefaultAsync<byte[]>(sqlStatement, param: new { @ReservationCode = reservationCode });
            }

            return termsOfServiceEncryptionKey;
        }

        public async Task DeleteClientECheckInKeys(string reservationCode)
        {
            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement = @"Delete from ClientsECheckInKeys WHERE ReservationCode = @ReservationCode;";

                await connection.ExecuteAsync(sqlStatement, param: new { @ReservationCode = reservationCode });
            }
        }

        public async Task SendDailyQRCodeReservationMailToReception()
        {
            DateTime todaysDate = Utils.GetCurrentLocalDateTime();

            IEnumerable<Reservation> todaysReservations = await GetReservationsForCheckInDate(todaysDate.Date);

            if (todaysReservations.Count() == 0)
                return;

            List<Tuple<string, byte[]>> files = new List<Tuple<string, byte[]>>();

            foreach (Reservation reservation in todaysReservations)
            {
                string contentRootPath = this.WebHostEnvironment.ContentRootPath;
                string pathToQRCodes = contentRootPath + "\\Images\\QRCodes";
                string QRCodesfilepath = pathToQRCodes + $"\\{reservation.ReservationCode}.png";

                if (!System.IO.File.Exists(QRCodesfilepath))
                {
                    GenerateQRCode(reservation.ReservationCode);
                }

                byte[] pdfFile = GetPdfByteArray(reservation.ReservationCode);

                files.Add(new Tuple<string, byte[]>($"Room Number {reservation.RoomNumber}", pdfFile));
            }

            await this.MailerService.SendWithAttachements(
                $"{Utils.GetCurrentLocalDateTime():dd/MM/yyyy} Reservation QR Codes",
                "Attached you can find today's checkin reservation QR Codes",
                Constants.ApplicationMailerFrom,
                Constants.MailTo,
                files.ToArray());
        }


        public async Task<IEnumerable<Reservation>> GetCurrentReservationsForRoomNumber(string roomNumber)
        {
            try
            {
                IEnumerable<Reservation> reservations = new List<Reservation>();

                DateTime currentDate = (Utils.GetCurrentLocalDateTime()).Date;

                using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
                {
                    await connection.OpenAsync();

                    string sqlStatement =
                        @"Select * from Reservations
					WHERE CheckInDate <= @CurrentDate AND @CurrentDate <= CheckOutDate AND RoomNumber = @RoomNumber";

                    reservations = await connection.QueryAsync<Reservation>(sqlStatement, param: new { @CurrentDate = currentDate, RoomNumber = roomNumber });
                }

                return reservations;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        public async Task<IEnumerable<Reservation>> GetAllReservationsForRoomNumber(string roomNumber)
        {
            try
            {
                IEnumerable<Reservation> reservations = new List<Reservation>();

                using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
                {
                    await connection.OpenAsync();

                    string sqlStatement = @"Select * from Reservations WHERE RoomNumber = @RoomNumber";

                    reservations = await connection.QueryAsync<Reservation>(sqlStatement, param: new { RoomNumber = roomNumber });
                }

                return reservations.OrderBy(r => r.CheckInDate);
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        private byte[] GetPdfByteArray(string reservationCode)
        {
            try
            {
                string contentRootPath = this.WebHostEnvironment.ContentRootPath;
                string pathToQRCodes = contentRootPath + "\\Images\\QRCodes";
                string QRCodesfilepath = pathToQRCodes + $"\\{reservationCode}.png";

                var pdf = new PdfSharpCore.Pdf.PdfDocument();
                var page = pdf.AddPage();



                page.Size = PageSize.A4;
                var gfx = XGraphics.FromPdfPage(page);

                gfx.DrawString($"Thank you for your reservation on {Constants.HotelName}!", new XFont("Arial", 16, XFontStyle.Regular), XBrushes.Black, new XRect(0, 20, page.Width, 20), XStringFormats.Center);
                gfx.DrawString($"You can download our application using the QR Code below and use our services.", new XFont("Arial", 16, XFontStyle.Regular), XBrushes.Black, new XRect(0, 40, page.Width, 20), XStringFormats.Center);
                gfx.DrawString($"Your Reservation Code is: {reservationCode} ", new XFont("Arial", 16, XFontStyle.Bold), XBrushes.Black, new XRect(0, 60, page.Width, 20), XStringFormats.Center);
                gfx.DrawImage(XImage.FromFile(path: QRCodesfilepath), new XRect(page.Width * 0.33, 80, page.Width * 0.33, page.Width * 0.33));

                byte[] pdfbytes;
                using (MemoryStream stream = new MemoryStream())
                {
                    pdf.Save(stream, false);
                    pdfbytes = stream.ToArray();
                }

                return pdfbytes;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        private byte[] GetPdfByteArrayForTablet(string reservationCode)
        {
            try
            {
                string contentRootPath = this.WebHostEnvironment.ContentRootPath;
                string pathToQRCodes = contentRootPath + "\\Images\\QRCodes";
                string QRCodesfilepath = pathToQRCodes + $"\\{reservationCode}.png";

                string pathToTabletImages = contentRootPath + "\\Images\\Tablet";
                string backgroundfilepath = pathToTabletImages + $"\\Tablet_Background.png";

                var pdf = new PdfSharpCore.Pdf.PdfDocument();
                var page = pdf.AddPage();



                page.Size = PageSize.A4;
                var gfx = XGraphics.FromPdfPage(page);

                gfx.DrawImage(XImage.FromFile(path: backgroundfilepath), new XRect(0, 0, page.Width, page.Width / 1.5));

                gfx.DrawString(string.Empty, new XFont("Arial", 16, XFontStyle.Bold), XBrushes.White, new XRect(0, 60, page.Width, 20), XStringFormats.Center);
                gfx.DrawString($"It's our pleasure to welcome you to {Constants.HotelName}!", new XFont("Arial", 16, XFontStyle.Regular), XBrushes.White, new XRect(0, 80, page.Width, 20), XStringFormats.Center);
                gfx.DrawString($"Use our services via our application.", new XFont("Arial", 16, XFontStyle.Regular), XBrushes.White, new XRect(0, 100, page.Width, 20), XStringFormats.Center);
                gfx.DrawString($"Your Reservation Code is: {reservationCode} ", new XFont("Arial", 16, XFontStyle.Bold), XBrushes.White, new XRect(0, 120, page.Width, 20), XStringFormats.Center);
                gfx.DrawString(string.Empty, new XFont("Arial", 16, XFontStyle.Bold), XBrushes.White, new XRect(0, 140, page.Width, 20), XStringFormats.Center);

                gfx.DrawImage(XImage.FromFile(path: QRCodesfilepath), new XRect(page.Width * 0.33, 160, page.Width * 0.33, page.Width * 0.33));

                byte[] pdfbytes;
                using (MemoryStream stream = new MemoryStream())
                {
                    pdf.Save(stream, false);
                    pdfbytes = stream.ToArray();
                }

                return pdfbytes;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        public byte[] GetQRCodeForReservationInfoAsImage(string reservationCode)
        {
            try
            {
                string contentRootPath = this.WebHostEnvironment.ContentRootPath;
                string pathToQRCodes = contentRootPath + "\\Images\\QRCodes";
                string QRCodesfilepath = pathToQRCodes + $"\\{reservationCode}.png";

                if (!System.IO.File.Exists(QRCodesfilepath))
                {
                    GenerateQRCode(reservationCode);
                }

                var bytes = GetPdfByteArrayForTablet(reservationCode);

                //https://github.com/jbaarssen/PdfLibCore
                var dpiX = 300D;
                var dpiY = 300D;

                var pdfFile = new PdfLibCore.PdfDocument(bytes);
                var pdfPage = pdfFile.Pages.FirstOrDefault();

                var pageWidth = (int)(dpiX * pdfPage.Size.Width / 72);
                var pageHeight = (int)(dpiY * pdfPage.Size.Height / 72);

                using var bitmap = new PdfiumBitmap(pageWidth, pageHeight, true);
                pdfPage.Render(bitmap, PageOrientations.Normal, RenderingFlags.LcdText);
                using (var stream = bitmap.AsBmpStream(dpiX, dpiY))
                {
                    SixLabors.ImageSharp.Image image = SixLabors.ImageSharp.Image.Load(stream);

                    image.Mutate(x => x.BackgroundColor(SixLabors.ImageSharp.Color.White). // Set the background to white, otherwise it's black. https://github.com/SixLabors/ImageSharp/issues/355#issuecomment-333133991
                    Crop(new SixLabors.ImageSharp.Rectangle(0, 0, pageWidth, (int)Math.Floor(pageHeight / 2.1925))));//Croping the A4 page height

                    using (var ms = new MemoryStream())
                    {
                        image.Save(ms, new PngEncoder());
                        return ms.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        private byte[] GetPdfByteArrayForTabletAsMini(string reservationCode, int imageIndex)
        {
            try
            {
                string contentRootPath = this.WebHostEnvironment.ContentRootPath;
                string pathToQRCodes = contentRootPath + "\\Images\\QRCodes";
                string QRCodesfilepath = pathToQRCodes + $"\\{reservationCode}.png";

                string pathToTabletImages = contentRootPath + "\\Images\\Tablet";
                string backgroundfilepath = pathToTabletImages + $"\\{imageIndex}.png";

                var pdf = new PdfSharpCore.Pdf.PdfDocument();
                var page = pdf.AddPage();

                page.Size = PageSize.A4;
                var gfx = XGraphics.FromPdfPage(page);

                gfx.DrawImage(XImage.FromFile(path: backgroundfilepath), new XRect(0, 0, page.Width, page.Width / 1.5));
                gfx.DrawRectangle(XBrushes.Black, new XRect(0, 348, page.Width, 18));
                gfx.DrawString($"Reservation Code: {reservationCode}", new XFont("Arial", 12, XFontStyle.Bold), XBrushes.White, new XRect(0, 348, page.Width, 18), XStringFormats.Center);

                gfx.DrawImage(XImage.FromFile(path: QRCodesfilepath), new XRect((page.Width - (page.Width * 0.2)) / 2.0, 230, page.Width * 0.2, page.Width * 0.2));

                byte[] pdfbytes;
                using (MemoryStream stream = new MemoryStream())
                {
                    pdf.Save(stream, false);
                    pdfbytes = stream.ToArray();
                }

                return pdfbytes;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        public byte[] GetQRCodeForReservationInfoAsImageMini(string reservationCode, int imageIndex)
        {
            try
            {
                string contentRootPath = this.WebHostEnvironment.ContentRootPath;
                string pathToQRCodes = contentRootPath + "\\Images\\QRCodes";
                string QRCodesfilepath = pathToQRCodes + $"\\{reservationCode}.png";

                if (!System.IO.File.Exists(QRCodesfilepath))
                {
                    GenerateQRCode(reservationCode);
                }

                var bytes = GetPdfByteArrayForTabletAsMini(reservationCode, imageIndex);

                //https://github.com/jbaarssen/PdfLibCore
                var dpiX = 300D;
                var dpiY = 300D;

                var pdfFile = new PdfLibCore.PdfDocument(bytes);
                var pdfPage = pdfFile.Pages.FirstOrDefault();

                var pageWidth = (int)(dpiX * pdfPage.Size.Width / 72);
                var pageHeight = (int)(dpiY * pdfPage.Size.Height / 72);

                using var bitmap = new PdfiumBitmap(pageWidth, pageHeight, true);
                pdfPage.Render(bitmap, PageOrientations.Normal, RenderingFlags.LcdText);
                using (var stream = bitmap.AsBmpStream(dpiX, dpiY))
                {
                    SixLabors.ImageSharp.Image image = SixLabors.ImageSharp.Image.Load(stream);

                    image.Mutate(x => x.BackgroundColor(SixLabors.ImageSharp.Color.White). // Set the background to white, otherwise it's black. https://github.com/SixLabors/ImageSharp/issues/355#issuecomment-333133991
                    Crop(new SixLabors.ImageSharp.Rectangle(0, 0, pageWidth, (int)Math.Floor(pageHeight / 2.1925))));//Croping the A4 page height

                    using (var ms = new MemoryStream())
                    {
                        image.Save(ms, new PngEncoder());
                        return ms.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        private void GenerateQRCode(string reservationCode)
        {
            string contentRootPath = this.WebHostEnvironment.ContentRootPath;
            string pathToQRCodes = contentRootPath + "\\Images\\QRCodes";
            string QRCodesfilepath = pathToQRCodes + $"\\{reservationCode}.png";

            if (System.IO.File.Exists(QRCodesfilepath))
                return;

            QrCodeEncodingOptions options = new QrCodeEncodingOptions
            {
                DisableECI = true,
                CharacterSet = "UTF-8",
                Width = 250,
                Height = 250,
            };

            BarcodeWriterPixelData qr = new BarcodeWriterPixelData { Options = options, Format = BarcodeFormat.QR_CODE };

            string qrCodeUrlText = Utils.GetPlatformSelectorPath(reservationCode);

            PixelData pixelData = qr.Write(qrCodeUrlText);

#warning this does not work on Mac or Linux, it's a windows only solution - Use ImageSharp instead
            //https://stackoverflow.com/questions/63593258/can-not-use-system-drawing-bitmap-on-mac-system-platformnotsupportedexception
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

                    bitmap.Save(QRCodesfilepath, ImageFormat.Png);
                }
            }
        }
    }
}
