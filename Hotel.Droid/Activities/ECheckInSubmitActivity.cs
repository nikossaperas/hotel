using System;
using Android.OS;
using Android.Views;
using Android.App;
using Android.Content.PM;
using Android.Widget;
using Hotel.Droid.Services;
using Microsoft.AppCenter.Crashes;
using System.Threading.Tasks;
using Hotel.Droid.Helpers;
using Xamarin.Essentials;
using Framework.Helpers;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using Framework.Models;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class ECheckInSubmitActivity : AbstractActivity
	{
		private Button SubmitButton;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_echeckin_submit);

			if (this.SupportActionBar == null)
				return;

			this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
			this.SupportActionBar.SetDisplayShowHomeEnabled(true);

			this.SupportActionBar.SetDisplayShowCustomEnabled(true);
			this.SupportActionBar.SetDisplayShowTitleEnabled(false);

			View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
			TextView titleBarTextView = titleBarView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);

			if (titleBarView == null || titleBarTextView == null)
				return;

			this.SupportActionBar.CustomView = titleBarView;
		}

		public void Init()
		{
			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
				titleBarTextView.Text = "E-CheckIn";

			this.SubmitButton = this.FindViewById<Button>(Resource.Id.activity_echeckIn_submit_send_button);

			if (this.SubmitButton == null)
				return;

			BindSubscriptions();
		}

		private void BindSubscriptions()
		{
			this.SubmitButton.Click += SubmitButton_Click;
		}

		private void SubmitButton_Click(object sender, EventArgs e)
		{
			try
			{
				//TODO:Show Loader

				_ = Task.Run(async () =>
				{
					using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
					{
						string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

						string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
						httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);

						string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
						
						byte[] termsOfServicePhotoByteArray =  ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInSignature") as byte[];
						string termsOfServicePhotoEncodedString = Convert.ToBase64String(termsOfServicePhotoByteArray);

						byte[] identificationDocumentByteArray =  ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInIdentificationDocument") as byte[];
						string identificationDocumentPhotoEncodedString = Convert.ToBase64String(identificationDocumentByteArray);

						ECheckInModel eCheckinModel = new ECheckInModel { ReservationCode = reservationCode, IdentificationDocumentPhotoEncodedString = identificationDocumentPhotoEncodedString, TermsOfServicePhotoEncodedString =termsOfServicePhotoEncodedString };

						string jsonContent = JsonConvert.SerializeObject(eCheckinModel);
						StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

						HttpResponseMessage eCheckInPostRequestResultsResponse = await httpClient.PostAsync(Urls.GetPostECheckInDataUrl(), content);

						if (UIHelper.IsActivityVisible(this))
						{
							MainThread.BeginInvokeOnMainThread(() =>
							{
								//Stop the loader
								if (eCheckInPostRequestResultsResponse.IsSuccessStatusCode)
								{
									//Disable the submit button - show succes alert
								}
								else
								{
									//Show general error message
								}
							});
						}
					}
				});
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public void DisposeSubscriptions()
		{
			this.SubmitButton.Click -= SubmitButton_Click;
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		public override bool OnOptionsItemSelected(IMenuItem item)
		{
			if (item.ItemId == Android.Resource.Id.Home)
			{
				OnBackPressed();
				return true;
			}
			else
			{
				return base.OnOptionsItemSelected(item);
			}
		}
	}
}