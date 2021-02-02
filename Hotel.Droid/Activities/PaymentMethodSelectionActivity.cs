using Android.App;
using Android.OS;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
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
using Hotel.Droid.Factories;
using Hotel.Droid.Helpers;
using Hotel.Droid.Services;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class PaymentMethodSelectionActivity : AbstractActivity
	{
		private IDisposable ChargeTheRoomClickObservable { get; set; }
		private IDisposable CreditCardClickObservable { get; set; }
		private Button ChargeTheRoomButton { get; set; }
		private Button CreditCardButton { get; set; }
		private ProgressBar ChargeTheRoomProgressBar { get; set; }
		private string RequestKey { get; set; }
		private string RequestType { get; set; }
		private bool ClosePaymentAfterResponse { get; set; }
		private Query firebaseGetItemQuery;
		private IValueEventListener firebaseGetItemEventListener;
		private Snackbar messageSnackBar;
		protected override void OnCreate(Bundle savedInstanceState)
		{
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

			this.ChargeTheRoomClickObservable?.Dispose();
			this.ChargeTheRoomClickObservable = Observable.FromEventPattern(
					handler => this.ChargeTheRoomButton.Click += handler,
					handler => this.ChargeTheRoomButton.Click -= handler)
					.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
					.SelectMany(x => x.Take(1))
					.Select(x => Observable.FromAsync(async () =>
					{
						this.CreditCardButton.Enabled = false;
						this.ChargeTheRoomButton.Enabled = false;
						this.ChargeTheRoomProgressBar.Visibility = ViewStates.Visible;

						bool successfullyChargedTheRoom = await ChargeTheRoom(this.RequestType, this.RequestKey);

						if (successfullyChargedTheRoom)
						{
							this.CreditCardButton.Enabled = true;
							this.ChargeTheRoomButton.Enabled = true;
							this.ChargeTheRoomProgressBar.Visibility = ViewStates.Gone;

							string message = null;

							if (this.RequestType == Enums.PaymentType.TransferRequest)
							{
								message = this.ClosePaymentAfterResponse ? GetString(Resource.String.TransferRequestClientWillBeNotified) : GetString(Resource.String.TransferRequestDriverWillStart);
							}
							else if (this.RequestType == Enums.PaymentType.MealRequest)
							{
								message = GetString(Resource.String.MealRequestPayed);
							}

							if (!string.IsNullOrEmpty(message))
							{
								this.messageSnackBar = UIHelper.GetSnackBar(this.ParentView, message, Snackbar.LengthIndefinite);
								this.messageSnackBar.SetAction(GetString(Resource.String.OK), new MessageDialogListener(this, paymentFailed: false));
								this.messageSnackBar.SetActionTextColor(Color.White);
								this.messageSnackBar.Show();
							}
						}
						else
						{
							this.CreditCardButton.Enabled = true;
							this.ChargeTheRoomButton.Enabled = true;
							this.ChargeTheRoomProgressBar.Visibility = ViewStates.Gone;
							this.messageSnackBar = UIHelper.GetSnackBar(this.ParentView, GetString(Resource.String.general_error), Snackbar.LengthShort);
							this.messageSnackBar.Show();
						}
					}))
					.Concat()
					.SubscribeOn(TaskPoolScheduler.Default)
					.ObserveOn(SynchronizationContext.Current)
					.Subscribe();

			this.CreditCardClickObservable?.Dispose();
			this.CreditCardClickObservable = Observable.FromEventPattern(
					handler => this.CreditCardButton.Click += handler,
					handler => this.CreditCardButton.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					this.CreditCardButton.Enabled = false;
					this.ChargeTheRoomButton.Enabled = false;
					this.ChargeTheRoomProgressBar.Visibility = ViewStates.Gone;

					//GoToStripePaymentActivity
					Intent paymentActivityIntent = new Intent(Application.Context, typeof(StripePaymentActivity));
					paymentActivityIntent.PutExtra("RequestKey", this.RequestKey);
					paymentActivityIntent.PutExtra("RequestType", this.RequestType);
					paymentActivityIntent.PutExtra("ClosePaymentAfterResponse", this.ClosePaymentAfterResponse);

					StartActivity(paymentActivityIntent);

					Finish();
				});

			InitPaymentMethodSelectionFlow();
		}

		private void InitPaymentMethodSelectionFlow()
		{
			GetRequestFromFirebase();
		}

		public void HandleMessageDialogSelection(bool paymentFailed)
		{
			if (paymentFailed || this.ClosePaymentAfterResponse)
			{
				Finish();
			}
			else
			{
				if (this.RequestType == Enums.PaymentType.MealRequest)
				{
					ServicesProvider.MealRequestBasket.ClearBasket();
					Finish();
				}
				else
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
			if (transferRequest.Status == Enums.TransferRequestStatus.Paid)
			{
				this.CreditCardButton.Enabled = false;
				this.ChargeTheRoomButton.Enabled = false;
				this.ChargeTheRoomProgressBar.Visibility = ViewStates.Gone;

				this.messageSnackBar = UIHelper.GetSnackBar(this.ParentView, "Request Charged", Snackbar.LengthIndefinite);
				this.messageSnackBar.SetAction(GetString(Resource.String.OK), new MessageDialogListener(this, paymentFailed: false));
				this.messageSnackBar.SetActionTextColor(Color.White);
				this.messageSnackBar.Show();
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

				this.messageSnackBar = UIHelper.GetSnackBar(this.ParentView, "Request Charged", Snackbar.LengthLong);
				this.messageSnackBar.SetActionTextColor(Color.White);
				this.messageSnackBar.Show();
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

			if (this.RequestType == Enums.PaymentType.TransferRequest)
			{
				firebaseGetItemEventListener = new FirebaseTransferRequestGetItemEventListener(this);
			}
			else if (this.RequestType == Enums.PaymentType.MealRequest)
			{
				firebaseGetItemEventListener = new FirebaseMealRequestGetItemEventListener(this);
			}

			firebaseGetItemQuery.AddListenerForSingleValueEvent(firebaseGetItemEventListener);
		}

		private async Task<bool> ChargeTheRoom(string serviceType, string serviceKey)
		{
			try
			{
				string url = Urls.GetChargeTheRoomUrl(serviceType, serviceKey);

				HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

				string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
				httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

				string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
				httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);

				HttpResponseMessage response = await httpClient.GetAsync(url);
				return response.IsSuccessStatusCode;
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
			existingExtras.PutString("ClosePaymentAfterResponse", this.ClosePaymentAfterResponse.ToString());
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
			this.ChargeTheRoomClickObservable?.Dispose();
			this.CreditCardClickObservable?.Dispose();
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
			this.ClosePaymentAfterResponse = values.ContainsKey("ClosePaymentAfterResponse") && bool.Parse(values["ClosePaymentAfterResponse"]);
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
				this.paymentActivity.TryGetTarget(out PaymentMethodSelectionActivity stripePaymentActivity);
				if (stripePaymentActivity != null)
				{
					TransferRequest transferRequest = null;
					if (snapshot?.Value != null)
					{
						transferRequest = TransferRequestModelsFactory.FromSnapshot(snapshot);
					}

					stripePaymentActivity.HandleTransferRequestItemResponse(transferRequest);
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
				this.paymentActivity.TryGetTarget(out PaymentMethodSelectionActivity stripePaymentActivity);
				if (stripePaymentActivity != null)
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

					stripePaymentActivity.HandleMealRequestItemResponse(mealRequest);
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