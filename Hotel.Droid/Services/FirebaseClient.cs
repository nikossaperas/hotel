using System;
using System.Threading.Tasks;
using Android.Content;
using Android.Gms.Extensions;
using Android.OS;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using Hotel.Droid.Interfaces;
using Microsoft.AppCenter.Crashes;
using Object = Java.Lang.Object;
using Xamarin.Essentials;

namespace Hotel.Droid.Services
{
	public class FirebaseClient : IFirebaseClient
	{
		public FirebaseUser User { get; set; }

		public FirebaseDatabase Instance { get; set; }

		public FirebaseAuth AuthInstance { get; set; }

		public FirebaseClient(Context context)
		{
			try
			{
				FirebaseApp app = FirebaseApp.InitializeApp(context);

				this.Instance = FirebaseDatabase.GetInstance(app);
				this.AuthInstance = FirebaseAuth.GetInstance(app);

				FirebaseAuthorizationTask firebaseAuthTask = new FirebaseAuthorizationTask(this);
				firebaseAuthTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		public async Task Authorize()
		{
			try
			{
				string useremail = await SecureStorage.GetAsync("FirebaseUserEmail");
				string userpassword = await SecureStorage.GetAsync("FirebaseUserPassword");
				if (!string.IsNullOrEmpty(useremail) && !string.IsNullOrEmpty(userpassword))
				{
					IAuthResult authResult = await this.AuthInstance.SignInWithEmailAndPasswordAsync(useremail, userpassword);
					User = authResult?.User;
				}
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		public void UnAuthorize()
		{
			this.User = null;
		}

		public async Task<string> GetIdToken()
		{
			try
			{
				if (this.User == null)
				{
					await Authorize();
				}

				GetTokenResult tokenResult = await this.User.GetIdToken(true).AsAsync<GetTokenResult>();
				return tokenResult.Token;
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}

			return null;
		}
	}

	public class FirebaseAuthorizationTask : AsyncTask
	{
		private FirebaseClient FirebaseClient;

		public FirebaseAuthorizationTask(FirebaseClient firebaseClient)
		{
			this.FirebaseClient = firebaseClient;
		}

		protected override Object DoInBackground(params Java.Lang.Object[] @params)
		{
			try
			{
				Func<Task> authorizeFirebase = async () =>
				{
					string useremail = await SecureStorage.GetAsync("FirebaseUserEmail");
					string userpassword = await SecureStorage.GetAsync("FirebaseUserPassword");
					if (!string.IsNullOrEmpty(useremail) && !string.IsNullOrEmpty(userpassword))
					{
						IAuthResult authResult = await this.FirebaseClient.AuthInstance.SignInWithEmailAndPasswordAsync(useremail, userpassword);
						this.FirebaseClient.User = authResult?.User;
					}
				};

				authorizeFirebase().Wait();
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}

			return null;
		}

		protected override void OnPostExecute(Object result)
		{
			if (this.FirebaseClient.User != null)
			{
				ServicesProvider.AndroidServicesClient.StartServices();
			}
			base.OnPostExecute(result);
		}
	}
}