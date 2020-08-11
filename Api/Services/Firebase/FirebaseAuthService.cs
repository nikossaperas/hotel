using Api.Configuration;
using Api.Helpers;
using Api.Interfaces;
using FirebaseAdmin;
using FirebaseAdmin.Auth;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Api.Services.Firebase
{
	public class FirebaseAuthService: IFirebaseAuthService
	{
		private ApiConfiguration ApiConfiguration { get; set; }
		private IWebHostEnvironment WebHostEnvironment { get; set; }

		private ILogger<FirebaseAuthService> Logger { get; set; }

		public FirebaseAuthService(IWebHostEnvironment webHostEnvironment,ILogger<FirebaseAuthService> logger)
		{
			using (var scope = AppDependencyResolver.Current.GetScope())
			{
				this.ApiConfiguration = (scope.ServiceProvider.GetService<IOptionsSnapshot<ApiConfiguration>>()).Value;			
			}

			this.WebHostEnvironment = webHostEnvironment;			
			this.Logger = logger;
		}

		public void Start()
		{
			string contentRootPath = this.WebHostEnvironment.ContentRootPath;
			string pathtojson = contentRootPath + "\\Config\\FirebaseServiceAccount.json";
			string jsonContent = string.Empty;
			using (var stream = new StreamReader(pathtojson))
			{
				jsonContent = stream.ReadToEnd();
			}

			GoogleCredential credential = GoogleCredential.FromJson(jsonContent).CreateScoped(new string[]
			{"https://www.googleapis.com/auth/firebase.database","https://www.googleapis.com/auth/userinfo.email" });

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
			catch(Exception ex)
			{
				this.Logger.LogError(ex,ex.Message);
				return false;
			}
		}
	}
}
