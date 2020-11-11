using System;
using System.Threading.Tasks;
using Android.Content;
using Android.Gms.Extensions;
using Android.OS;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using Hotel.Droid.Helpers;
using Hotel.Droid.Interfaces;
using Microsoft.AppCenter.Crashes;
using Object = Java.Lang.Object;

namespace Hotel.Droid.Firebase
{
	public class FirebaseClient : IFirebaseClient
	{
		public FirebaseUser User { get; set; }

		public FirebaseDatabase Instance { get; set; }

		public FirebaseAuth AuthInstance { get; set; }

		public FirebaseClient(Context context)
		{
			FirebaseApp app = FirebaseApp.InitializeApp(context);
			this.Instance = FirebaseDatabase.GetInstance(app);
			this.AuthInstance = FirebaseAuth.GetInstance(app);

			FirebaseAuthorizationTask firebaseAuthTask = new FirebaseAuthorizationTask(this);
			firebaseAuthTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		public async Task Authorize()
		{
			string useremail = await Xamarin.Essentials.SecureStorage.GetAsync("FirebaseUserEmail");
			string userpassword = await Xamarin.Essentials.SecureStorage.GetAsync("FirebaseUserPassword");
			if (!string.IsNullOrEmpty(useremail) && !string.IsNullOrEmpty(userpassword))
			{
				IAuthResult authResult = await AuthInstance.SignInWithEmailAndPasswordAsync(useremail, userpassword);
				User = authResult?.User;
			}
		}

		public void UnAuthorize()
		{
			this.User = null;
		}

		public async Task<string> GetIdToken()
		{
			if (this.User == null)
			{
				await Authorize();
			}

			Object tokenResult = await this.User.GetIdToken(true); //.GetIdTokenAsync(true);
			return tokenResult.ToString();
			//return tokenResult.Token;
		}
	}

	public class FirebaseAuthorizationTask : AsyncTask
	{
		private FirebaseClient FirebaseClient;

		public FirebaseAuthorizationTask(FirebaseClient firebaseClient)
		{
			this.FirebaseClient = firebaseClient;
		}

		protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
		{
			try
			{
				Func<Task> authorizeFirebase = async () =>
				{
					string useremail = await Xamarin.Essentials.SecureStorage.GetAsync("FirebaseUserEmail");
					string userpassword = await Xamarin.Essentials.SecureStorage.GetAsync("FirebaseUserPassword");
					if (!string.IsNullOrEmpty(useremail) && !string.IsNullOrEmpty(userpassword))
					{
						IAuthResult authResult = await this.FirebaseClient.AuthInstance.SignInWithEmailAndPasswordAsync(useremail, userpassword);
						this.FirebaseClient.User = authResult?.User;
					}
				};

				authorizeFirebase().Wait();
			}
			catch (System.Exception ex)
			{
				Crashes.TrackError(ex);
			}

			return null;
		}

		protected override void OnPostExecute(Java.Lang.Object result)
		{
			if (this.FirebaseClient.User != null)
			{
				ServicesProvider.AndroidServicesClient.StartServices();
			}
			base.OnPostExecute(result);
		}
	}
}