using Android.App;
using Android.OS;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Android.Content;
using Framework.Common;
using Android.Content.PM;
using Android.Graphics;
using AndroidX.ConstraintLayout.Widget;
using Firebase.Database;
using Framework.Helpers;
using Framework.Models;
using Google.Android.Material.Snackbar;
using Hotel.Integrated.Droid.Factories;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Services;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;
using Plugin.Fingerprint;
using Plugin.Fingerprint.Abstractions;
using System.Threading;
using Newtonsoft.Json;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class PaymentMethodSelectionActivity : AbstractActivity
	{
		private Button ChargeTheRoomButton { get; set; }
		private Button CreditCardButton { get; set; }
		private ProgressBar ChargeTheRoomProgressBar { get; set; }
		private CancellationTokenSource BiometricsCancellationToken { get; set; }
		private string RequestKey { get; set; }
		private string RequestType { get; set; }
		private Query firebaseGetItemQuery;
		private IValueEventListener firebaseGetItemEventListener;
		private bool scheduled;


		protected override void OnCreate(Bundle savedInstanceState)
		{
			CrossFingerprint.SetCurrentActivityResolver(() => this);

			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_payment_method_selection);

			SetPaymentKeys();

			if (string.IsNullOrEmpty(this.RequestKey) || string.IsNullOrEmpty(this.RequestType))
				Finish();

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

			titleBarTextView.Text = GetString(Resource.String.PaymentMethod);
			this.SupportActionBar.CustomView = titleBarView;
		}

		public void Init()
		{
			this.ChargeTheRoomButton = this.FindViewById<Button>(Resource.Id.paymentmethod_chargetheroom_button);
			this.CreditCardButton = this.FindViewById<Button>(Resource.Id.paymentmethod_creditcard_button);
			this.ChargeTheRoomProgressBar = this.FindViewById<ProgressBar>(Resource.Id.paymentmethod_chargetheroom_chargetheroom_progress);
			this.ParentView = this.FindViewById<ConstraintLayout>(Resource.Id.paymentmethod_chargetheroom_wrapper);

			if (this.ChargeTheRoomButton == null || this.CreditCardButton == null || this.ChargeTheRoomProgressBar == null || this.ParentView == null)
				return;

			if (string.IsNullOrEmpty(this.RequestKey) || string.IsNullOrEmpty(this.RequestType))
				SetPaymentKeys();

			this.CreditCardButton.Enabled = false;
			this.ChargeTheRoomButton.Enabled = false;
			this.ChargeTheRoomProgressBar.Visibility = ViewStates.Gone;

			BindSubscriptions();
			InitFlow();
		}

		private void BindSubscriptions()
		{
			this.ChargeTheRoomButton.Click += ChargeTheRoomButton_Click;
			this.CreditCardButton.Click += CreditCardButton_Click;
		}

		private async void ChargeTheRoomButton_Click(object sender, EventArgs e)
		{
			if (await ShouldUseBiometrics())
			{
				var biometricsAuthenticationSuccess = await CheckBiometrics();
				if (!biometricsAuthenticationSuccess)
				{
					Snackbar messageSnackBar = UIHelper.GetSnackBar(this.ParentView, "Biometrics Authentication Failed", Snackbar.LengthShort);
					messageSnackBar.Show();
					return;
				}
			}

			this.CreditCardButton.Enabled = false;
			this.ChargeTheRoomButton.Enabled = false;
			this.ChargeTheRoomProgressBar.Visibility = ViewStates.Visible;

			bool successfullyChargedTheRoom = await ChargeTheRoom(this.RequestType, this.RequestKey);

			if (successfullyChargedTheRoom)
			{
				this.CreditCardButton.Enabled = false;
				this.ChargeTheRoomButton.Enabled = false;
				this.ChargeTheRoomProgressBar.Visibility = ViewStates.Gone;

				string message = null;

				if (this.RequestType == Enums.PaymentType.TransferRequest)
				{
					message = this.scheduled ? GetString(Resource.String.TransferRequestClientWillBeNotified) : GetString(Resource.String.TransferRequestDriverWillStart);
				}
				else if (this.RequestType == Enums.PaymentType.MealRequest)
				{
					message = GetString(Resource.String.MealRequestPayed);
					ServicesProvider.MealRequestBasket.CompleteMealRequest();
				}
				else if (this.RequestType == Enums.PaymentType.WineRequest)
				{
					message = GetString(Resource.String.WineRequestPayed);
					ServicesProvider.WineRequestBasket.CompleteWineRequest();
				}

				if (!UIHelper.IsActivityVisible(this))
					return;

				if (!string.IsNullOrEmpty(message))
				{
					Snackbar messageSnackBar = UIHelper.GetSnackBar(this.ParentView, message, Snackbar.LengthIndefinite);
					messageSnackBar.SetAction(GetString(Resource.String.OK), new MessageDialogListener(this, paymentFailed: false));
					messageSnackBar.SetActionTextColor(Color.White);
					messageSnackBar.Show();
				}
			}
			else
			{
				if (!UIHelper.IsActivityVisible(this))
					return;

				this.CreditCardButton.Enabled = true;
				this.ChargeTheRoomButton.Enabled = true;
				this.ChargeTheRoomProgressBar.Visibility = ViewStates.Gone;
				Snackbar messageSnackBar = UIHelper.GetSnackBar(this.ParentView, GetString(Resource.String.general_error), Snackbar.LengthShort);
				messageSnackBar.Show();
			}
		}

		private async void CreditCardButton_Click(object sender, EventArgs e)
		{
			if (await ShouldUseBiometrics())
			{
				var biometricsAuthenticationSuccess = await CheckBiometrics();
				if (!biometricsAuthenticationSuccess)
				{
					Snackbar messageSnackBar = UIHelper.GetSnackBar(this.ParentView, "Biometrics Authentication Failed", Snackbar.LengthShort);
					messageSnackBar.Show();
					return;
				}
			}

			this.CreditCardButton.Enabled = false;
			this.ChargeTheRoomButton.Enabled = false;
			this.ChargeTheRoomProgressBar.Visibility = ViewStates.Gone;

			//GoToStripePaymentActivity
			Intent paymentActivityIntent = new Intent(Application.Context, typeof(StripePaymentActivity));
			paymentActivityIntent.PutExtra("RequestKey", this.RequestKey);
			paymentActivityIntent.PutExtra("RequestType", this.RequestType);

			StartActivity(paymentActivityIntent);

			Finish();
		}

		private async Task<bool> ShouldUseBiometrics()
		{
			bool areBiometricsAvailable = await CrossFingerprint.Current.IsAvailableAsync();

			if (!areBiometricsAvailable)
				return false;

			string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
			if (string.IsNullOrEmpty(hotelConfigurationJsonString))
				return true;//biometrics are avaialable and a configuration issue occured

			HotelConfiguration hotelConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString);

			bool shouldUseBiometricsFromConfiguration = hotelConfiguration?.PaymentConfiguration?.UseBiometrics ?? true;

			if (!shouldUseBiometricsFromConfiguration)
				return false;

			return true;
		}

		private async Task<bool> CheckBiometrics()
		{
			this.BiometricsCancellationToken = new CancellationTokenSource();

			var authenticationRequest = new AuthenticationRequestConfiguration("Please use biometrics to prove your identity", "This is required for any charge.");
			var authenticationResult = await CrossFingerprint.Current.AuthenticateAsync(authenticationRequest, this.BiometricsCancellationToken.Token);

			return authenticationResult.Authenticated;
		}

		private void InitFlow()
		{
			if (this.RequestType == Enums.PaymentType.MealRequest)
			{
				if (ServicesProvider.MealRequestBasket.IsMealRequestCompleted)
				{
					Finish();
					return;
				}
			}

			if (this.RequestType == Enums.PaymentType.WineRequest)
			{
				if (ServicesProvider.WineRequestBasket.IsWineRequestCompleted)
				{
					Finish();
					return;
				}
			}

			GetRequestFromFirebase();
		}

		public void HandleMessageDialogSelection(bool paymentFailed)
		{
			if (paymentFailed)
			{
				Finish();
			}
			else
			{
				if (this.RequestType == Enums.PaymentType.MealRequest)
				{
					ServicesProvider.MealRequestBasket.ClearBasket();
					ServicesProvider.MealRequestBasket.CompleteMealRequest();
					Finish();
				}
				else if (this.RequestType == Enums.PaymentType.WineRequest)
				{
					ServicesProvider.WineRequestBasket.ClearBasket();
					ServicesProvider.WineRequestBasket.CompleteWineRequest();
					Finish();
				}
				else if (this.RequestType == Enums.PaymentType.TransferRequest)
				{
					GoToTransferInProgressActivity();
				}
			}
		}

		private void GoToTransferInProgressActivity()
		{
			//Close the activity and navigate to the TransferRequestInProgress for the client
			Intent transferInProgressActivityIntent = new Intent(this, typeof(TransferInProgressClientActivity));
			transferInProgressActivityIntent.PutExtra("RequestKey", this.RequestKey);
			transferInProgressActivityIntent.PutExtra("RequestType", this.RequestType);

			StartActivity(transferInProgressActivityIntent);

			Finish();
		}

		public void HandleTransferRequestItemResponse(TransferRequest transferRequest)
		{
			this.scheduled = !string.IsNullOrEmpty(transferRequest.ScheduleTime);

			if (transferRequest.Status == Enums.TransferRequestStatus.Paid)
			{
				this.CreditCardButton.Enabled = false;
				this.ChargeTheRoomButton.Enabled = false;
				this.ChargeTheRoomProgressBar.Visibility = ViewStates.Gone;

				Snackbar messageSnackBar = UIHelper.GetSnackBar(this.ParentView, "Request Charged", Snackbar.LengthIndefinite);
				messageSnackBar.SetAction(GetString(Resource.String.OK), new MessageDialogListener(this, paymentFailed: false));
				messageSnackBar.SetActionTextColor(Color.White);
				messageSnackBar.Show();
			}
			else
			{
				this.CreditCardButton.Enabled = true;
				this.ChargeTheRoomButton.Enabled = true;
				this.ChargeTheRoomProgressBar.Visibility = ViewStates.Gone;
			}
		}

		public void HandleMealRequestItemResponse(MealRequest mealRequest)
		{
			if (mealRequest.Status == Enums.MealRequestStatus.Paid)
			{
				this.CreditCardButton.Enabled = false;
				this.ChargeTheRoomButton.Enabled = false;
				this.ChargeTheRoomProgressBar.Visibility = ViewStates.Gone;

				Snackbar messageSnackBar = UIHelper.GetSnackBar(this.ParentView, "Request Charged", Snackbar.LengthLong);
				messageSnackBar.SetActionTextColor(Color.White);
				messageSnackBar.Show();
			}
			else
			{
				this.CreditCardButton.Enabled = true;
				this.ChargeTheRoomButton.Enabled = true;
				this.ChargeTheRoomProgressBar.Visibility = ViewStates.Gone;
			}
		}

		public void HandleWineRequestItemResponse(WineRequest wineRequest)
		{
			if (wineRequest.Status == Enums.WineRequestStatus.Paid)
			{
				this.CreditCardButton.Enabled = false;
				this.ChargeTheRoomButton.Enabled = false;
				this.ChargeTheRoomProgressBar.Visibility = ViewStates.Gone;

				Snackbar messageSnackBar = UIHelper.GetSnackBar(this.ParentView, "Request Charged", Snackbar.LengthLong);
				messageSnackBar.SetActionTextColor(Color.White);
				messageSnackBar.Show();
			}
			else
			{
				this.CreditCardButton.Enabled = true;
				this.ChargeTheRoomButton.Enabled = true;
				this.ChargeTheRoomProgressBar.Visibility = ViewStates.Gone;
			}
		}

		private void GetRequestFromFirebase()
		{
			if (firebaseGetItemEventListener != null)
			{
				firebaseGetItemQuery?.RemoveEventListener(firebaseGetItemEventListener);
			}

			if (firebaseGetItemQuery == null)
			{
				firebaseGetItemQuery = ServicesProvider.FirebaseClient.Instance
					.GetReference(Utils.ToPlural(this.RequestType))
					.Child(this.RequestKey);
			}

			firebaseGetItemEventListener = null;
			if (this.RequestType == Enums.PaymentType.TransferRequest)
			{
				firebaseGetItemEventListener = new FirebaseTransferRequestGetItemEventListener(this);
			}
			else if (this.RequestType == Enums.PaymentType.MealRequest)
			{
				firebaseGetItemEventListener = new FirebaseMealRequestGetItemEventListener(this);
			}
			else if (this.RequestType == Enums.PaymentType.WineRequest)
			{
				firebaseGetItemEventListener = new FirebaseWineRequestGetItemEventListener(this);
			}

			if (firebaseGetItemEventListener != null)
				firebaseGetItemQuery.AddListenerForSingleValueEvent(firebaseGetItemEventListener);
		}

		private async Task<bool> ChargeTheRoom(string serviceType, string serviceKey)
		{
			try
			{
				bool result = default;

				await Task.Run(async () =>
				{
					using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
					{
						string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

						string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
						httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);

						string url = Urls.GetChargeTheRoomUrl(serviceType, serviceKey);

						HttpResponseMessage response = await httpClient.GetAsync(url);
						result = response.IsSuccessStatusCode;
					}
				});

				return result;
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
				return false;
			}
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutString("RequestKey", this.RequestKey);
			existingExtras.PutString("RequestType", this.RequestType);
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public void DisposeSubscriptions()
		{
			this.CreditCardButton.Click -= CreditCardButton_Click;
			this.ChargeTheRoomButton.Click -= ChargeTheRoomButton_Click;
			this.BiometricsCancellationToken?.Cancel();
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		public void SetPaymentKeys()
		{
			Dictionary<string, string> values = new Dictionary<string, string>();
			Constants.PaymentKeys.ForEach(key =>
			{
				string value = this.Intent?.GetStringExtra(key);

				if (!string.IsNullOrEmpty(value))
					values.Add(key, value);
			});

			this.RequestKey = values.ContainsKey("RequestKey") ? values["RequestKey"] : null;
			this.RequestType = values.ContainsKey("RequestType") ? values["RequestType"] : null;
		}

		private class FirebaseTransferRequestGetItemEventListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<PaymentMethodSelectionActivity> paymentActivity;

			public FirebaseTransferRequestGetItemEventListener(PaymentMethodSelectionActivity activity)
			{
				this.paymentActivity = new WeakReference<PaymentMethodSelectionActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.paymentActivity.TryGetTarget(out PaymentMethodSelectionActivity activity);
				if (activity != null)
				{
					TransferRequest transferRequest = null;
					if (snapshot?.Value != null)
					{
						transferRequest = TransferRequestModelsFactory.FromSnapshot(snapshot);
					}

					activity.HandleTransferRequestItemResponse(transferRequest);
				}
			}
		}

		private class FirebaseMealRequestGetItemEventListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<PaymentMethodSelectionActivity> paymentActivity;

			public FirebaseMealRequestGetItemEventListener(PaymentMethodSelectionActivity activity)
			{
				this.paymentActivity = new WeakReference<PaymentMethodSelectionActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.paymentActivity.TryGetTarget(out PaymentMethodSelectionActivity activity);
				if (activity != null)
				{
					MealRequest mealRequest = null;
					if (snapshot?.Value != null)
					{
						string status = snapshot.Child("Status").Value.ToString();
						string total = snapshot.Child("Total").Value.ToString();
						string payment3DSecureRedirectUrl = string.Empty;

						mealRequest = MealRequestModelsFactory.FromFirebaseObject(status, snapshot.Key);
						mealRequest.Total = total;
						mealRequest.Payment3DSecureRedirectUrl = payment3DSecureRedirectUrl;
					}

					activity.HandleMealRequestItemResponse(mealRequest);
				}
			}
		}

		private class FirebaseWineRequestGetItemEventListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<PaymentMethodSelectionActivity> paymentActivity;

			public FirebaseWineRequestGetItemEventListener(PaymentMethodSelectionActivity activity)
			{
				this.paymentActivity = new WeakReference<PaymentMethodSelectionActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.paymentActivity.TryGetTarget(out PaymentMethodSelectionActivity activity);
				if (activity != null)
				{
					WineRequest wineRequest = null;
					if (snapshot?.Value != null)
					{
						string status = snapshot.Child("Status").Value.ToString();
						string total = snapshot.Child("Total").Value.ToString();
						string payment3DSecureRedirectUrl = string.Empty;

						wineRequest = WineRequestModelsFactory.FromFirebaseObject(status, snapshot.Key);
						wineRequest.Total = total;
						wineRequest.Payment3DSecureRedirectUrl = payment3DSecureRedirectUrl;
					}

					activity.HandleWineRequestItemResponse(wineRequest);
				}
			}
		}

		private class MessageDialogListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<PaymentMethodSelectionActivity> paymentActivity;
			private bool paymentFailed = false;

			public MessageDialogListener(PaymentMethodSelectionActivity activity, bool paymentFailed)
			{
				this.paymentActivity = new WeakReference<PaymentMethodSelectionActivity>(activity);
				this.paymentFailed = paymentFailed;
			}

			public void OnClick(View v)
			{
				this.paymentActivity.TryGetTarget(out PaymentMethodSelectionActivity stripePaymentActivity);
				stripePaymentActivity?.HandleMessageDialogSelection(this.paymentFailed);
			}
		}
	}
}