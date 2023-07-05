using Api.Configuration;
using Api.Helpers.Security;
using Api.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
using ICSharpCode.SharpZipLib.Zip;
using Framework.Helpers;
using SixLabors.ImageSharp;
using Autofac.Features.Indexed;
using Framework.Common;
using Framework.Interfaces;

namespace Api.Services.ECheckIn
{
    public class ECheckInService : MultitenantServiceBase, IECheckInService
    {
        private ILogger<ECheckInService> Logger { get; set; }
        private IWebHostEnvironment WebHostEnvironment { get; set; }
        private IReservationService ReservationService { get; set; }
        private IAzureNotificationsService AzureNotificationsService { get; set; }

        public ECheckInService(ILogger<ECheckInService> logger, IAzureNotificationsService azureNotificationsService, IReservationService reservationService, IWebHostEnvironment webHostEnvironment, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
            this.Logger = logger;
            this.WebHostEnvironment = webHostEnvironment;
            this.ReservationService = reservationService;
            this.AzureNotificationsService = azureNotificationsService;
        }

        public void StoreECheckInData(ECheckInModel eCheckInModel)
        {
            string contentRootPath = this.WebHostEnvironment.ContentRootPath;

            try
            {
                //Identification Document
                //TODO:Use Path.Combine as in the method below
                string identificationDocumentImagePath = contentRootPath + $"\\Images\\{TenantName}\\ECheckIn\\IdentificationDocument\\{eCheckInModel.ReservationCode}.txt";
                if (File.Exists(identificationDocumentImagePath))
                    File.Delete(identificationDocumentImagePath);

                byte[] identificationDocumentKey = AESOperations.EncyptedTextAndStoreToFile(identificationDocumentImagePath, eCheckInModel.IdentificationDocumentPhotoEncodedString);

                //Terms Of Service
                //TODO:Use Path.Combine
                string termsOfServiceImagePath = contentRootPath + $"\\Images\\{TenantName}\\ECheckIn\\TermsOfService\\{eCheckInModel.ReservationCode}.txt";
                if (File.Exists(termsOfServiceImagePath))
                    File.Delete(termsOfServiceImagePath);

                byte[] termsOdServiceDocumentKey = AESOperations.EncyptedTextAndStoreToFile(termsOfServiceImagePath, eCheckInModel.TermsOfServicePhotoEncodedString);

                this.ReservationService.StoreECheckInKeyForReservation(eCheckInModel.ReservationCode, identificationDocumentKey, termsOdServiceDocumentKey);

                //Send notification to the customer
                this.Logger.LogInformation($"Sending ECheckIn notification on {Utils.GetCurrentLocalDateTime():dd/MM/yyyy HH:mm} to tag: {eCheckInModel.InstallationId}");

                Task.Run(async () =>
                {
                    await this.AzureNotificationsService.SendECheckInNotification($"Your E-Checkin documents have been submited!", eCheckInModel.InstallationId);
                });
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        private async Task<byte[]> GetIdenticationDocumentFile(string reservationCode)
        {
            string contentRootPath = this.WebHostEnvironment.ContentRootPath;

            try
            {
                string identificationDocumentImagePath = Path.Combine(contentRootPath, "Images", TenantName, "ECheckIn", "IdentificationDocument") + $"/{reservationCode}.txt";
                if (!File.Exists(identificationDocumentImagePath))
                    return null;

                byte[] encryptionKey = await this.ReservationService.GetIdentificationDocumentEncryptionKey(reservationCode);

                var decodedString = await AESOperations.DecryptTextFromFile(encryptionKey, identificationDocumentImagePath);
                byte[] imageBytes = Convert.FromBase64String(decodedString);
                return imageBytes;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                return null;
            }
        }

        private async Task<byte[]> GetTermsOfServiceFile(string reservationCode)
        {
            string contentRootPath = this.WebHostEnvironment.ContentRootPath;

            try
            {
                string termsOfServiceDocumentImagePath = contentRootPath + $"\\Images\\{TenantName}\\ECheckIn\\TermsOfService\\{reservationCode}.txt";
                if (!File.Exists(termsOfServiceDocumentImagePath))
                    return null;

                byte[] encryptionKey = await this.ReservationService.GetTermsOfServiceEncryptionKey(reservationCode);

                var decodedString = await AESOperations.DecryptTextFromFile(encryptionKey, termsOfServiceDocumentImagePath);
                byte[] imageBytes = Convert.FromBase64String(decodedString);
                return imageBytes;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                return null;
            }
        }

        public async Task<byte[]> GetECheckInFiles(string reservationCode)
        {
            List<ECheckInFile> eCheckInFiles = new List<ECheckInFile>();

            byte[] identificationDocumentFile = await GetIdenticationDocumentFile(reservationCode);
            eCheckInFiles.Add(new ECheckInFile { Content = identificationDocumentFile, FileName = "IdentificationDocument", Mime = "jpg" });

            byte[] termsOfServiceFile = await GetTermsOfServiceFile(reservationCode);
            eCheckInFiles.Add(new ECheckInFile { Content = termsOfServiceFile, FileName = "TermsOfService", Mime = "jpg" });

            return await GetZipArchive(eCheckInFiles, this.GetApiConfiguration().Settings.ApiSettings.AdministratorPassword);
        }

        public async Task<bool> CheckInFilesExist(string reservationCode)
        {
            byte[] identificationDocumentFile = await GetIdenticationDocumentFile(reservationCode);
            byte[] termsOfServiceFile = await GetTermsOfServiceFile(reservationCode);

            return identificationDocumentFile != null && termsOfServiceFile != null;
        }

        private async Task<byte[]> GetZipArchive(List<ECheckInFile> inMemoryFiles, string password)
        {
            using (var output = new MemoryStream())
            {
                using (var zipStream = new ZipOutputStream(output))
                {
                    zipStream.SetLevel(9);

                    if (!string.IsNullOrEmpty(password))
                        zipStream.Password = password;

                    foreach (var inMemoryFile in inMemoryFiles)
                    {
                        var newEntry = new ZipEntry($"{inMemoryFile.FileName}.{inMemoryFile.Mime}") { DateTime = DateTime.Now };
                        zipStream.PutNextEntry(newEntry);

                        await (new MemoryStream(inMemoryFile.Content)).CopyToAsync(zipStream);
                        zipStream.CloseEntry();
                    }
                }
                return output.ToArray();
            }
        }

        public async Task DeleteECheckInData(string reservationCode)
        {
            string contentRootPath = this.WebHostEnvironment.ContentRootPath;

            //Identification Document
            string identificationDocumentImagePath = contentRootPath + $"\\Images\\{TenantName}\\ECheckIn\\IdentificationDocument\\{reservationCode}.txt";
            if (File.Exists(identificationDocumentImagePath))
                File.Delete(identificationDocumentImagePath);

            //Terms of Service
            string termsOfServiceDocumentImagePath = contentRootPath + $"\\Images\\{TenantName}\\ECheckIn\\TermsOfService\\{reservationCode}.txt";
            if (File.Exists(termsOfServiceDocumentImagePath))
                File.Delete(termsOfServiceDocumentImagePath);

            await this.ReservationService.DeleteClientECheckInKeys(reservationCode);
        }
    }

    public class ECheckInFile
    {
        public string FileName { get; set; }
        public string Mime { get; set; }
        public byte[] Content { get; set; }
    }
}
