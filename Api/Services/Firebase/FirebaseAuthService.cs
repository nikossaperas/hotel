using Api.Configuration;
using Api.Interfaces;
using FirebaseAdmin;
using FirebaseAdmin.Auth;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Api.Services.Firebase
{
	public class FirebaseAuthService : IFirebaseAuthService
	{
		private ApiConfiguration ApiConfiguration { get; set; }
		private IWebHostEnvironment WebHostEnvironment { get; set; }

		private ILogger<FirebaseAuthService> Logger { get; set; }

		public FirebaseAuthService(IWebHostEnvironment webHostEnvironment, ILogger<FirebaseAuthService> logger, IOptionsSnapshot<ApiConfiguration> apiConfiguration)
		{
			this.ApiConfiguration = apiConfiguration.Value;
			this.WebHostEnvironment = webHostEnvironment;
			this.Logger = logger;
		}

		public void Start()
		{
			string contentRootPath = this.WebHostEnvironment.ContentRootPath;
			string pathToJson = contentRootPath + "\\Config\\FirebaseServiceAccount.json";
			string jsonContent;
			using (StreamReader stream = new StreamReader(pathToJson))
			{
				jsonContent = stream.ReadToEnd();
			}

			GoogleCredential credential = GoogleCredential.FromJson(jsonContent).CreateScoped(new string[]
			{"https://www.googleapis.com/auth/cloud-platform","https://www.googleapis.com/auth/userinfo.email" });

			FirebaseApp.Create(new AppOptions()
			{
				Credential = credential
			});
		}

		public async Task<bool> VerifyFirebaseAuthToken(string receivedToken)
		{
			try
			{
				UserRecord firebaseUser = await FirebaseAuth.DefaultInstance.GetUserByEmailAsync(this.ApiConfiguration.Settings.FirebaseSettings.AuthEmail);
				FirebaseToken firebaseReceivedToken = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(receivedToken);

				return firebaseUser.Uid == firebaseReceivedToken.Uid;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				return false;
			}
		}

		public async Task<string> GetCustomToken()
		{
			try
			{
				UserRecord firebaseAuthUser = await FirebaseAuth.DefaultInstance.GetUserByEmailAsync(this.ApiConfiguration.Settings.FirebaseSettings.AuthEmail);

				string customToken = await FirebaseAuth.DefaultInstance.CreateCustomTokenAsync(firebaseAuthUser.Uid);

				return customToken;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex,ex.Message);
				return null;
			}
		}
	}
}
