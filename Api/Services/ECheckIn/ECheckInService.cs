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
using System.IO.Compression;
using System.Collections.Generic;
using ICSharpCode.SharpZipLib.Zip;

namespace Api.Services.ECheckIn
{
	public class ECheckInService : IECheckInService
	{
		private ILogger<ECheckInService> Logger { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }
		private IWebHostEnvironment WebHostEnvironment { get; set; }

		public ECheckInService(ILogger<ECheckInService> logger, IOptionsSnapshot<ApiConfiguration> apiConfiguration, IWebHostEnvironment webHostEnvironment)
		{
			this.Logger = logger;
			this.ApiConfiguration = apiConfiguration.Value;
			this.WebHostEnvironment = webHostEnvironment;
		}

		public void StoreECheckInData(ECheckInModel eCheckInModel)
		{
			string contentRootPath = this.WebHostEnvironment.ContentRootPath;

			try
			{
				//Terms Of Service
				string termsOfServiceImagePath = contentRootPath + $"\\Images\\ECheckIn\\TermsOfService\\{eCheckInModel.ReservationCode}.txt";
				if (File.Exists(termsOfServiceImagePath))
					File.Delete(termsOfServiceImagePath);

				AESOperations.EncyptedTextAndStoreToFile(this.ApiConfiguration.Settings.ApiSettings.ECheckInPassword, termsOfServiceImagePath, eCheckInModel.TermsOfServicePhotoEncodedString);

				//Identification Document
				string identificationDocumentImagePath = contentRootPath + $"\\Images\\ECheckIn\\IdentificationDocument\\{eCheckInModel.ReservationCode}.txt";
				if (File.Exists(identificationDocumentImagePath))
					File.Delete(identificationDocumentImagePath);

				AESOperations.EncyptedTextAndStoreToFile(this.ApiConfiguration.Settings.ApiSettings.ECheckInPassword, identificationDocumentImagePath, eCheckInModel.IdentificationDocumentPhotoEncodedString);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}
		}
		private async Task<byte[]> GetIdenticationDocumentFile(string reservationCode)
		{
			string contentRootPath = this.WebHostEnvironment.ContentRootPath;

			try
			{
				string identificationDocumentImagePath = contentRootPath + $"\\Images\\ECheckIn\\IdentificationDocument\\{reservationCode}.txt";
				if (!File.Exists(identificationDocumentImagePath))
					return null;

				var decodedString = await AESOperations.DecryptTextFromFile(this.ApiConfiguration.Settings.ApiSettings.ECheckInPassword, identificationDocumentImagePath);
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
				string identificationDocumentImagePath = contentRootPath + $"\\Images\\ECheckIn\\TermsOfService\\{reservationCode}.txt";
				if (!File.Exists(identificationDocumentImagePath))
					return null;

				var decodedString = await AESOperations.DecryptTextFromFile(this.ApiConfiguration.Settings.ApiSettings.ECheckInPassword, identificationDocumentImagePath);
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

			return await GetZipArchive(eCheckInFiles, this.ApiConfiguration.Settings.ApiSettings.AdministratorPassword);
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
	}

	public class ECheckInFile
	{
		public string FileName { get; set; }
		public string Mime { get; set; }
		public byte[] Content { get; set; }
	}
}
