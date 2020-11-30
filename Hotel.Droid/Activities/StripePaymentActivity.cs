using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Firebase.Database;
using Xamarin.Essentials;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Android.Graphics;
using Android.Support.V7.Widget;
using Android.Text;
using Android.Views.InputMethods;
using Android.Webkit;
using Microsoft.AppCenter.Crashes;
using Stripe;
using Java.Lang;
using Java.Util.Concurrent.Atomic;
using Microsoft.AppCenter;
using Exception = System.Exception;
using Observable = System.Reactive.Linq.Observable;
using AndroidX.CardView.Widget;
using Framework.Common;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Helpers;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.Factories;
using Hotel.Droid.Services;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class StripePaymentActivity : AbstractActivity
	{
		private DatabaseReference firebaseStatusDatabaseReference;
		private IValueEventListener firebaseStatusChangeEventListener;
		private IDisposable clickObservable;
		private string requestKey;
		private string requestType;
		private bool closePaymentAfterResponse;
		private AppCompatEditText creditCardEditText;
		private ITextWatcher creditCardInputTextWatcher;
		private AppCompatEditText creditCardExpirationEditText;
		private ITextWatcher creditCardExpirationInputTextWatcher;
		private Button submitPaymentButton;
		private TextView completedTextView;
		private CardView paymentCardView;
		private TextView creditCardMessageTextView;
		private AppCompatEditText creditCardCvvEditText;
		private TextView totalTextView;
		private Snackbar messageSnackBar;
		private ProgressBar submitProgress;
		private Query firebaseGetItemQuery;
		private IValueEventListener firebaseGetItemEventListener;
		private GetFromStorageTask getFromStorageTask;
		private WebView secureWebView;
		private AtomicBoolean paymentInProgress;
		private bool paymentCompleted = false;
		private string total;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_stripe_payment);

			Dictionary<string, string> values = new Dictionary<string, string>();
			Constants.PaymentKeys.ForEach(key =>
			{
				string value = this.Intent?.GetStringExtra(key);

				if (string.IsNullOrEmpty(value))
					values.Add(key, value);
			});

			if (!values.Keys.Any())
				Finish();

			values.Keys.ToList().ForEach(async key =>
			{
				await SecureStorage.SetAsync(key, values[key]);
			});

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

			titleBarTextView.Text = GetString(Resource.String.Payment);
			this.SupportActionBar.CustomView = titleBarView;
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

		private void Init()
		{
			bool completed = this.Intent?.GetBooleanExtra("PaymentCompleted", false) ?? default(bool);
			if (completed)
			{
				Finish();
			}

			this.secureWebView = FindViewById<WebView>(Resource.Id.stripe_payment_webview);
			this.ParentView = FindViewById<RelativeLayout>(Resource.Id.stripe_payment_relative_content);
			this.paymentCardView = FindViewById<CardView>(Resource.Id.stripe_payment_wrapper_cardview);
			this.completedTextView = FindViewById<TextView>(Resource.Id.stripe_payment_completed_textview);
			this.creditCardMessageTextView = FindViewById<TextView>(Resource.Id.stripe_payment_message_textview);
			this.creditCardEditText = FindViewById<AppCompatEditText>(Resource.Id.stripe_payment_credit_card_edittext);
			this.totalTextView = FindViewById<TextView>(Resource.Id.payment_total_textview);
			this.creditCardExpirationEditText = FindViewById<AppCompatEditText>(Resource.Id.stripe_payment_expiry_date_edittext);
			this.creditCardCvvEditText = FindViewById<AppCompatEditText>(Resource.Id.stripe_payment_cvv_edittext);
			this.submitProgress = FindViewById<ProgressBar>(Resource.Id.stripe_payment_submit_payment_progress);

			if (this.secureWebView == null || this.ParentView == null || this.paymentCardView == null ||
				this.completedTextView == null || this.creditCardMessageTextView == null ||
				this.creditCardEditText == null ||
				this.totalTextView == null || this.creditCardExpirationEditText == null || this.submitProgress == null)
				return;


			this.paymentInProgress = new AtomicBoolean(false);

			if (this.secureWebView.Settings == null)
			{
				Crashes.TrackError(new InvalidOperationException(nameof(StripePaymentActivity) + "SecureWebViewSettings null"));
				Finish();
			}
			else
			{
				this.secureWebView.Settings.JavaScriptEnabled = true;
				this.secureWebView.Settings.DomStorageEnabled = true;
			}

			this.secureWebView.SetWebViewClient(new HotelWebViewClient(null));
			this.secureWebView.Visibility = ViewStates.Gone;

			this.ParentView.Visibility = ViewStates.Gone;
			this.paymentCardView.Visibility = ViewStates.Visible;
			this.completedTextView.Visibility = ViewStates.Gone;
			this.creditCardMessageTextView.Text = string.Empty;
			this.creditCardCvvEditText.Text = string.Empty;
			this.creditCardEditText.Text = string.Empty;

			if (this.creditCardInputTextWatcher != null)
			{
				this.creditCardEditText.RemoveTextChangedListener(this.creditCardInputTextWatcher);
			}

			this.creditCardInputTextWatcher = new CreditCardNumberTextWatcher(this.creditCardEditText);
			this.creditCardEditText.AddTextChangedListener(this.creditCardInputTextWatcher);

			this.creditCardExpirationEditText.Text = string.Empty;

			if (this.creditCardExpirationInputTextWatcher != null)
				this.creditCardExpirationEditText.RemoveTextChangedListener(this.creditCardExpirationInputTextWatcher);

			this.creditCardExpirationInputTextWatcher = new CreditCardExpirationTextWatcher(this.creditCardExpirationEditText, this.creditCardMessageTextView);
			this.creditCardExpirationEditText.AddTextChangedListener(this.creditCardExpirationInputTextWatcher);

			this.submitProgress.Visibility = ViewStates.Gone;

			this.submitPaymentButton = FindViewById<Button>(Resource.Id.stripe_payment_submit_payment_button);

			clickObservable?.Dispose();
			clickObservable = Observable.FromEventPattern(
					handler => this.submitPaymentButton.Click += handler,
					handler => this.submitPaymentButton.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.Select(x => Observable.FromAsync(async () => { await SubmitPayment(); }))
				.Concat()
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe();

			this.getFromStorageTask = new GetFromStorageTask(this, Constants.PaymentKeys);
			this.getFromStorageTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private async Task SubmitPayment()
		{
			if (this.paymentInProgress.GetAndSet(true))
			{
				return;
			}

			this.creditCardMessageTextView.Visibility = ViewStates.Gone;

			string validationMessage = ValidatePaymentForm();
			if (!string.IsNullOrEmpty(validationMessage))
			{
				this.creditCardMessageTextView.Visibility = ViewStates.Visible;
				this.creditCardMessageTextView.Text = validationMessage;
				return;
			}

			if (string.IsNullOrEmpty(this.creditCardEditText?.Text) || string.IsNullOrEmpty(this.creditCardExpirationEditText?.Text) || string.IsNullOrEmpty(this.creditCardCvvEditText?.Text))
				return;

			string cardNumber = this.creditCardEditText.Text.Replace(" ", "").Trim();
			string cardExpiryMonth = this.creditCardExpirationEditText.Text.Substring(0, 2);
			string cardExpiryYear = this.creditCardExpirationEditText.Text.Substring(System.Math.Max(0, this.creditCardExpirationEditText.Text.Length - 2));
			string cardCvv = this.creditCardCvvEditText.Text.Trim();

			this.submitProgress.Visibility = ViewStates.Visible;
			this.creditCardMessageTextView.Visibility = ViewStates.Gone;

			string stripePaymentId = await CreatePaymentOnStripe(cardNumber, cardExpiryMonth, cardExpiryYear, cardCvv);

			if (string.IsNullOrWhiteSpace(stripePaymentId))
			{
				this.submitProgress.Visibility = ViewStates.Gone;
				this.creditCardMessageTextView.Visibility = ViewStates.Visible;
				this.creditCardMessageTextView.Text = this.GetString(Resource.String.general_error);
				this.paymentInProgress.Set(false);
			}
			else
			{
				bool submitPaymentSuccess = await SubmitPayment(stripePaymentId);
				if (!submitPaymentSuccess)
				{
					this.submitProgress.Visibility = ViewStates.Gone;
					this.paymentInProgress.Set(false);

					this.messageSnackBar = UIHelper.GetSnackBar(this.ParentView, this.GetString(Resource.String.general_error), Snackbar.LengthIndefinite);
					this.messageSnackBar.SetAction(GetString(Resource.String.OK), new MessageDialogListener(this, paymentFailed: true));
					this.messageSnackBar.SetActionTextColor(Color.White);
					this.messageSnackBar.Show();
				}
			}
		}

		private async Task<string> CreatePaymentOnStripe(string cardNumber, string cardExpirationMonth, string cardExpirationYear, string cardCVV)
		{
			try
			{
				StripeConfiguration.ApiKey = await SecureStorage.GetAsync("StripePublicToken");

				PaymentMethodService pms = new PaymentMethodService();
				PaymentMethodCreateOptions paymentMethodCreateOptions = new PaymentMethodCreateOptions
				{
					Card = new PaymentMethodCardOptions
					{
						Number = cardNumber.Replace(" ", "").Trim(),
						Cvc = cardCVV.Trim(),
						ExpMonth = long.Parse(cardExpirationMonth),
						ExpYear = long.Parse(cardExpirationYear)
					},
					Type = "card"
				};

				PaymentMethod pm = await pms.CreateAsync(paymentMethodCreateOptions);

				return pm.Id;
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
			return null;
		}

		private async Task<bool> SubmitPayment(string paymentId)
		{
			try
			{
				Dictionary<string, string> headers = new Dictionary<string, string>
				{
					{"ServerAPIToken", await SecureStorage.GetAsync("ServerAPIToken")}
				};
				string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
				headers.Add("FirebaseUserToken", firebaseUserToken);

				string installationId = (await AppCenter.GetInstallIdAsync()).ToString();

				string jsonResult = await DroidUtils.GetJson(Urls.GetSubmitPaymentUrl(requestKey, requestType, installationId, paymentId), CancellationToken.None, headers);
				if (string.IsNullOrWhiteSpace(jsonResult))
					return false;

				if (bool.TryParse(jsonResult, out bool result))
				{
					return result;
				}
				return false;
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
				return false;
			}
		}

		private string ValidatePaymentForm()
		{
			string cardNumber = this.creditCardEditText?.Text?.Replace(" ", "").Trim();
			if (string.IsNullOrEmpty(cardNumber))
			{
				return GetString(Resource.String.InvalidCardNumber);
			}

			string cardExpiration = this.creditCardExpirationEditText?.Text?.Replace("/", "").Replace(" ", "").Trim();
			if (string.IsNullOrEmpty(cardExpiration) || cardExpiration.Length != 4)
			{
				return GetString(Resource.String.InvalidCardExpirationDate);
			}

			bool validDateTime = DateTime.TryParseExact(this.creditCardExpirationEditText?.Text, "MM/yy", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
			if (!validDateTime)
			{
				return GetString(Resource.String.InvalidCardExpirationDate);
			}

			string cardCvv = this.creditCardCvvEditText?.Text;
			if (string.IsNullOrEmpty(cardCvv) || cardCvv.Length != 3)
			{
				return GetString(Resource.String.InvalidCardCVV);
			}
			return null;
		}

		private void HandlePaymentKeys(Dictionary<string, string> values)
		{
			this.requestKey = values["RequestKey"];
			this.requestType = values["RequestType"];
			this.closePaymentAfterResponse = bool.Parse(values["ClosePaymentAfterResponse"]);

			GetRequestFromFirebase(requestType);
		}

		private void GetRequestFromFirebase(string request)
		{
			if (firebaseGetItemEventListener != null)
			{
				firebaseGetItemQuery?.RemoveEventListener(firebaseGetItemEventListener);
			}

			if (firebaseGetItemQuery == null)
			{
				firebaseGetItemQuery = ServicesProvider.FirebaseClient.Instance
					.GetReference(request)
					.Child(this.requestKey);
			}

			if (request == Utils.GetCollectionName(Enums.HotelServices.Transfer))
			{
				firebaseGetItemEventListener = new FirebaseTransferRequestGetItemEventListener(this);
			}
			else if (request == Utils.GetCollectionName(Enums.RoomServices.Meal))
			{
				firebaseGetItemEventListener = new FirebaseMealRequestGetItemEventListener(this);
			}

			firebaseGetItemQuery.AddListenerForSingleValueEvent(firebaseGetItemEventListener);
		}

		public void HandleTransferRequestItemResponse(TransferRequest transferRequest)
		{
			this.total = transferRequest.Total;

			this.totalTextView.Text = $"Total: {this.total} €";

			this.messageSnackBar?.Dismiss();
			this.messageSnackBar = null;

			//Determine what to do based on item Status
			Enums.TransferRequestStatus currentStatus = transferRequest.Status;

			if (currentStatus == Enums.TransferRequestStatus.Accepted)
			{
				this.ParentView.Visibility = ViewStates.Visible;

				//Subscribe to Firebase to listen for updates on the Transfer Request				
				if (firebaseStatusChangeEventListener != null)
					firebaseStatusDatabaseReference?.RemoveEventListener(firebaseStatusChangeEventListener);

				firebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.
						GetReference(Utils.GetCollectionName(Enums.HotelServices.Transfer))
						.Child(requestKey).Child("Status");

				firebaseStatusChangeEventListener = new FirebaseTransferRequestOnPaymentStatusChangeListener(this, requestKey);

				firebaseStatusDatabaseReference.AddValueEventListener(firebaseStatusChangeEventListener);
			}
			else if (currentStatus == Enums.TransferRequestStatus.PaymentActionRequired)
			{
				this.ParentView.Visibility = ViewStates.Visible;

				string redirectTo = transferRequest.Payment3DSecureRedirectUrl;
				if (!string.IsNullOrWhiteSpace(redirectTo))
				{
					this.secureWebView.Visibility = ViewStates.Visible;
					this.paymentCardView.Visibility = ViewStates.Gone;
					this.submitPaymentButton.Visibility = ViewStates.Gone;
					this.submitProgress.Visibility = ViewStates.Gone;
					this.secureWebView.LoadUrl(redirectTo);

					//Show Informative snack bar
					this.messageSnackBar = Snackbar.Make(this.ParentView, GetString(Resource.String.ThreeDSecure), Snackbar.LengthLong);
					this.messageSnackBar.View.SetBackgroundColor(Color.DarkGreen);
					this.messageSnackBar.Show();

					//Hide the keyboard!
					InputMethodManager imm = (InputMethodManager)(this).GetSystemService(Context.InputMethodService);
					imm?.HideSoftInputFromWindow(this.ParentView.WindowToken, HideSoftInputFlags.None);
				}
				else
				{
					this.submitProgress.Visibility = ViewStates.Gone;

					this.messageSnackBar = UIHelper.GetSnackBar(this.ParentView, this.GetString(Resource.String.general_error), Snackbar.LengthIndefinite);
					this.messageSnackBar.SetAction(GetString(Resource.String.OK), new MessageDialogListener(this, paymentFailed: true));
					this.messageSnackBar.SetActionTextColor(Color.White);
					this.messageSnackBar.Show();

					this.paymentInProgress.Set(false);
				}
			}
			else if (currentStatus == Enums.TransferRequestStatus.Paid)
			{
				GoToTransferInProgressActivity();
			}
			else
			{
				Finish();
			}
		}

		public void HandleMealRequestItemResponse(MealRequest mealRequest)
		{
			this.total = mealRequest.Total;

			this.totalTextView.Text = $"Total: {this.total} €";

			this.messageSnackBar?.Dismiss();
			this.messageSnackBar = null;

			//Determine what to do based on item Status
			Enums.MealRequestStatus currentStatus = mealRequest.Status;

			if (currentStatus == Enums.MealRequestStatus.Accepted)
			{
				this.ParentView.Visibility = ViewStates.Visible;

				//Subscribe to Firebase to listen for updates on the Meal Request				
				if (firebaseStatusChangeEventListener != null)
				{
					firebaseStatusDatabaseReference?.RemoveEventListener(firebaseStatusChangeEventListener);
				}

				firebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.
					GetReference(Utils.GetCollectionName(Enums.RoomServices.Meal))
					.Child(requestKey).Child("Status");

				firebaseStatusChangeEventListener = new FirebaseMealRequestOnPaymentStatusChangeListener(this, requestKey);

				firebaseStatusDatabaseReference.AddValueEventListener(firebaseStatusChangeEventListener);
			}
			else if (currentStatus == Enums.MealRequestStatus.PaymentActionRequired)
			{
				this.ParentView.Visibility = ViewStates.Visible;

				string redirectTo = mealRequest.Payment3DSecureRedirectUrl;
				if (!string.IsNullOrWhiteSpace(redirectTo))
				{
					this.secureWebView.Visibility = ViewStates.Visible;
					this.paymentCardView.Visibility = ViewStates.Gone;
					this.submitPaymentButton.Visibility = ViewStates.Gone;
					this.submitProgress.Visibility = ViewStates.Gone;
					this.secureWebView.LoadUrl(redirectTo);

					this.messageSnackBar = Snackbar.Make(this.ParentView, GetString(Resource.String.ThreeDSecure), Snackbar.LengthLong);
					this.messageSnackBar.View.SetBackgroundColor(Color.DarkGreen);
					this.messageSnackBar.Show();

					//Hide the keyboard!
					InputMethodManager imm = (InputMethodManager)(this).GetSystemService(Context.InputMethodService);
					imm?.HideSoftInputFromWindow(this.ParentView.WindowToken, Android.Views.InputMethods.HideSoftInputFlags.None);
				}
				else
				{
					this.submitProgress.Visibility = ViewStates.Gone;
					this.messageSnackBar = UIHelper.GetSnackBar(this.ParentView, this.GetString(Resource.String.general_error), Snackbar.LengthIndefinite);
					this.messageSnackBar.SetAction(GetString(Resource.String.OK), new MessageDialogListener(this, paymentFailed: true));
					this.messageSnackBar.SetActionTextColor(Color.White);
					this.messageSnackBar.Show();

					this.paymentInProgress.Set(false);
				}
			}
			else
			{
				Finish();
			}
		}

		private void GoToTransferInProgressActivity()
		{
			//Close the activity and navigate to the TransferRequestInProgress for the client
			Intent transferInProgressActivityIntent = new Intent(this, typeof(TransferInProgressClientActivity));
			transferInProgressActivityIntent.PutExtra("RequestKey", requestKey);
			transferInProgressActivityIntent.PutExtra("RequestType", requestType);

			StartActivity(transferInProgressActivityIntent);
			Finish();
		}

		public void HandleTransferRequestStatusChangeOnPayment(string newStatus, string key)
		{
			int status = int.Parse(newStatus);

			if (status == (int)Enums.TransferRequestStatus.Paid)
			{
				if (firebaseStatusChangeEventListener != null)
				{
					firebaseStatusDatabaseReference?.RemoveEventListener(firebaseStatusChangeEventListener);
				}
				firebaseStatusChangeEventListener = null;

				this.paymentCardView.Visibility = ViewStates.Gone;
				this.submitPaymentButton.Visibility = ViewStates.Gone;
				this.submitProgress.Visibility = ViewStates.Gone;
				this.secureWebView.Visibility = ViewStates.Visible;
				this.secureWebView.LoadUrl(Urls.GetThankYouUrl());

				string message = closePaymentAfterResponse ? GetString(Resource.String.TransferRequestClientWillBeNotified) : GetString(Resource.String.TransferRequestDriverWillStart);
				this.messageSnackBar = UIHelper.GetSnackBar(this.ParentView, message, Snackbar.LengthIndefinite);
				this.messageSnackBar.SetAction(GetString(Resource.String.OK), new MessageDialogListener(this, paymentFailed: false));
				this.messageSnackBar.SetActionTextColor(Color.White);
				this.messageSnackBar.Show();

				this.paymentInProgress.Set(false);

			}
			else if (status == (int)Enums.TransferRequestStatus.PaymentActionRequired)
			{
				GetRequestFromFirebase(this.requestType);
			}
			else if (status == (int)Enums.TransferRequestStatus.PaymentFailed)
			{
				this.secureWebView.Visibility = ViewStates.Gone;
				this.paymentCardView.Visibility = ViewStates.Visible;
				this.submitPaymentButton.Visibility = ViewStates.Visible;
				this.submitProgress.Visibility = ViewStates.Gone;

				this.messageSnackBar = UIHelper.GetSnackBar(this.ParentView, GetString(Resource.String.PaymentFailed), Snackbar.LengthIndefinite);
				this.messageSnackBar.SetAction(GetString(Resource.String.OK), new MessageDialogListener(this, paymentFailed: true));
				this.messageSnackBar.SetActionTextColor(Color.White);
				this.messageSnackBar.Show();

				this.paymentInProgress.Set(false);
			}
		}

		public void HandleMessageDialogSelection(bool paymentFailed)
		{
			if (paymentFailed || closePaymentAfterResponse)
			{
				Finish();
			}
			else
			{
				if (requestType == Enums.PaymentType.MealRequests.ToString())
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

		public void HandleMealRequestStatusChangeOnPayment(string newStatus, string key)
		{
			int status = int.Parse(newStatus);

			if (status == (int)Enums.MealRequestStatus.Paid)
			{
				if (firebaseStatusChangeEventListener != null)
				{
					firebaseStatusDatabaseReference?.RemoveEventListener(firebaseStatusChangeEventListener);
				}
				firebaseStatusChangeEventListener = null;


				this.paymentCardView.Visibility = ViewStates.Gone;
				this.submitPaymentButton.Visibility = ViewStates.Gone;
				this.submitProgress.Visibility = ViewStates.Gone;
				this.secureWebView.Visibility = ViewStates.Visible;
				this.secureWebView.LoadUrl(Urls.GetThankYouUrl());

				string message = GetString(Resource.String.MealRequestPayed);
				this.messageSnackBar = UIHelper.GetSnackBar(this.ParentView, message, Snackbar.LengthIndefinite);
				this.messageSnackBar.SetAction(GetString(Resource.String.OK), new MessageDialogListener(this, paymentFailed: false));
				this.messageSnackBar.SetActionTextColor(Color.White);
				this.messageSnackBar.Show();

				this.paymentInProgress.Set(false);

			}
			else if (status == (int)Enums.MealRequestStatus.PaymentActionRequired)
			{
				GetRequestFromFirebase(this.requestType);
			}
			else if (status == (int)Enums.MealRequestStatus.PaymentFailed)
			{
				this.messageSnackBar = UIHelper.GetSnackBar(this.ParentView, GetString(Resource.String.PaymentFailed), Snackbar.LengthIndefinite);
				this.messageSnackBar.SetAction(GetString(Resource.String.OK), new MessageDialogListener(this, paymentFailed: true));
				this.messageSnackBar.SetActionTextColor(Color.White);
				this.messageSnackBar.Show();

				this.paymentInProgress.Set(false);
			}
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		private void DisposeSubscriptions()
		{
			if (firebaseStatusChangeEventListener != null)
				firebaseStatusDatabaseReference?.RemoveEventListener(firebaseStatusChangeEventListener);

			firebaseStatusChangeEventListener = null;

			if (firebaseGetItemEventListener != null)
				firebaseGetItemQuery?.RemoveEventListener(firebaseGetItemEventListener);

			firebaseGetItemEventListener = null;

			this.messageSnackBar?.Dismiss();
			this.messageSnackBar = null;

			this.getFromStorageTask?.Cancel(true);
			this.getFromStorageTask = null;

			clickObservable?.Dispose();
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutBoolean("PaymentCompleted", this.paymentCompleted);
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		private class CreditCardNumberTextWatcher : Java.Lang.Object, ITextWatcher
		{
			private bool mBlock = false;
			private AppCompatEditText creditCardEditText;
			private string separator = " ";

			public CreditCardNumberTextWatcher(AppCompatEditText editText)
			{
				this.creditCardEditText = editText;
			}

			public void AfterTextChanged(IEditable s)
			{

			}

			public void BeforeTextChanged(ICharSequence s, int start, int count, int after)
			{

			}

			public void OnTextChanged(ICharSequence s, int start, int before, int count)
			{
				if (mBlock)
				{
					return;
				}

				Enums.PaymentNetwork? paymentNetwork = Utils.GetPaymentNetwork(this.creditCardEditText.Text);

				int lastPos = this.creditCardEditText.SelectionStart;
				string oldStr = this.creditCardEditText?.Text?.Replace(separator, "") ?? string.Empty;

				if (string.IsNullOrEmpty(oldStr))
					return;

				string newFormattedStr = "";
				int previousLength = this.creditCardEditText?.Text?.Length ?? 0;
				if (previousLength > 0)
				{
					string cardText = this.creditCardEditText?.Text;
					if (string.IsNullOrEmpty(cardText))
						return;

					mBlock = true;

					if (lastPos > 0 && cardText.ToCharArray()[lastPos - 1].ToString() == separator)
					{
						lastPos--;
					}

					for (int i = 0; i < oldStr.ToCharArray().Length; i++)
					{
						char c = oldStr.ToCharArray()[i];

						if (paymentNetwork == null || paymentNetwork == Enums.PaymentNetwork.Visa || paymentNetwork == Enums.PaymentNetwork.Mastercard)
						{
							if (i > 0 && i % 4 == 0)
							{
								newFormattedStr += separator;
							}
						}
						else if (paymentNetwork == Enums.PaymentNetwork.Amex)
						{
							if (i == 4 || i == 10 || i == 15)
							{
								newFormattedStr += separator;

							}
						}

						newFormattedStr += c;
					}

					this.creditCardEditText.Text = newFormattedStr;


					if (this.creditCardEditText.Text.ToCharArray()[lastPos - 1].ToString() == separator)
					{
						lastPos++;
					}

					this.creditCardEditText.SetSelection(lastPos);
					mBlock = false;
				}
			}
		}

		private class CreditCardExpirationTextWatcher : Java.Lang.Object, ITextWatcher
		{
			private AppCompatEditText creditCardExpirationEditText;
			private TextView creditCardMessageTextView;

			public CreditCardExpirationTextWatcher(AppCompatEditText editText, TextView messageTextView)
			{
				this.creditCardExpirationEditText = editText;
				this.creditCardMessageTextView = messageTextView;
			}

			public void AfterTextChanged(IEditable s)
			{
				ValidateCardExpiringDate(s);
			}

			public void BeforeTextChanged(ICharSequence s, int start, int count, int after)
			{

			}

			public void OnTextChanged(ICharSequence s, int start, int before, int count)
			{
				if (start == 1 && before == 0 && count == 1)
				{
					creditCardExpirationEditText.Text = creditCardExpirationEditText.Text + "/";
					creditCardExpirationEditText.SetSelection(creditCardExpirationEditText.Text.Length);
				}
			}

			private void ValidateCardExpiringDate(IEditable editable)
			{
				string inputString = editable.ToString();

				bool errorInExpiringDate = false;
				if (inputString.Length >= 1 && !Character.IsDigit(inputString.ElementAt(0)))
				{
					editable.Clear();
					errorInExpiringDate = true;
				}

				if (inputString.Length >= 2 && !Character.IsDigit(inputString.ElementAt(1)))
				{
					editable.Clear();
					errorInExpiringDate = true;
				}

				if (inputString.Length >= 3 && inputString.ElementAt(2) != '/')
				{
					editable.Clear();
					errorInExpiringDate = true;
				}

				if (inputString.Length >= 4 && !Character.IsDigit(inputString.ElementAt(3)))
				{
					editable.Clear();
					errorInExpiringDate = true;
				}

				if (inputString.Length >= 5 && !Character.IsDigit(inputString.ElementAt(4)))
				{
					editable.Clear();
					errorInExpiringDate = true;
				}

				if (errorInExpiringDate)
				{
					this.creditCardMessageTextView.Text = creditCardExpirationEditText.Context?.GetString(Resource.String.InvalidCardDateFormat) ?? "Invalid date format";
				}
			}
		}

		private class GetFromStorageTask : AsyncTask
		{
			private WeakReference<StripePaymentActivity> weakPaymentActivity;
			private List<string> keys;
			private Dictionary<string, string> resultDictionary;
			public GetFromStorageTask(StripePaymentActivity activity, List<string> allKeys)
			{
				this.weakPaymentActivity = new WeakReference<StripePaymentActivity>(activity);
				this.keys = allKeys;
				this.resultDictionary = new Dictionary<string, string>();
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				Func<Task> GetValues = async () =>
				{
					this.keys.ToList().ForEach(async key =>
					{
						string value = await SecureStorage.GetAsync(key);
						this.resultDictionary.Add(key, value);
					});

					this.resultDictionary.Add("ServerAPIToken", await SecureStorage.GetAsync("ServerAPIToken"));
				};

				GetValues().Wait();

				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weakPaymentActivity.TryGetTarget(out StripePaymentActivity paymentActivity);
				paymentActivity?.HandlePaymentKeys(this.resultDictionary);
			}
		}

		private class FirebaseTransferRequestOnPaymentStatusChangeListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<StripePaymentActivity> paymentActivity;
			private string key;

			public FirebaseTransferRequestOnPaymentStatusChangeListener(StripePaymentActivity activity, string key)
			{
				this.paymentActivity = new WeakReference<StripePaymentActivity>(activity);
				this.key = key;
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.paymentActivity.TryGetTarget(out StripePaymentActivity stripePaymentActivity);
				stripePaymentActivity?.HandleTransferRequestStatusChangeOnPayment(snapshot.Value.ToString(), this.key);
			}
		}

		private class FirebaseMealRequestOnPaymentStatusChangeListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<StripePaymentActivity> paymentActivity;
			private string key;

			public FirebaseMealRequestOnPaymentStatusChangeListener(StripePaymentActivity activity, string key)
			{
				this.paymentActivity = new WeakReference<StripePaymentActivity>(activity);
				this.key = key;
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.paymentActivity.TryGetTarget(out StripePaymentActivity stripePaymentActivity);
				stripePaymentActivity?.HandleMealRequestStatusChangeOnPayment(snapshot.Value.ToString(), this.key);
			}
		}

		private class FirebaseTransferRequestGetItemEventListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<StripePaymentActivity> paymentActivity;

			public FirebaseTransferRequestGetItemEventListener(StripePaymentActivity activity)
			{
				this.paymentActivity = new WeakReference<StripePaymentActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.paymentActivity.TryGetTarget(out StripePaymentActivity stripePaymentActivity);
				if (stripePaymentActivity != null)
				{
					TransferRequest transferRequest = null;
					if (snapshot?.Value != null)
					{
						string destinatinLat = snapshot.Child("DestinationLat").Value.ToString();
						string destinatinLng = snapshot.Child("DestinationLng").Value.ToString();
						string id = snapshot.Child("Id").Value.ToString();
						string installationId = snapshot.Child("InstallationId").Value.ToString();
						string pickUpLat = snapshot.Child("PickUpLat").Value.ToString();
						string pickUpLng = snapshot.Child("PickUpLng").Value.ToString();
						long requestTime = long.Parse(snapshot.Child("RequestTime").Value.ToString());
						string status = snapshot.Child("Status").Value.ToString();
						string scheduleTime = snapshot.Child("ScheduleTime").Value.ToString();
						string reservationCode = snapshot.Child("ReservationCode").Value.ToString();
						string driverInstallationId = snapshot.Child("DriverInstallationId").Value.ToString();
						string pickupAddress = snapshot.Child("PickUpAddress").Value.ToString();
						string destinationAddress = snapshot.Child("DestinationAddress").Value.ToString();
						string total = snapshot.Child("Total").Value.ToString();
						string payment3DSecureRedirectUrl = snapshot.Child("Payment3DSecureRedirectUrl").Value.ToString();
						string userIdentifier = snapshot.Child("UserIdentifier").Value.ToString();

						transferRequest = TransferRequestModelsFactory.FromFirebaseObject(id, installationId, pickUpLat, pickUpLng, destinatinLat, destinatinLng, requestTime, scheduleTime, reservationCode, status, pickupAddress, destinationAddress, total, driverInstallationId, userIdentifier, payment3DSecureRedirectUrl);
					}

					stripePaymentActivity.HandleTransferRequestItemResponse(transferRequest);
				}
			}
		}

		private class FirebaseMealRequestGetItemEventListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<StripePaymentActivity> paymentActivity;

			public FirebaseMealRequestGetItemEventListener(StripePaymentActivity activity)
			{
				this.paymentActivity = new WeakReference<StripePaymentActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.paymentActivity.TryGetTarget(out StripePaymentActivity stripePaymentActivity);
				if (stripePaymentActivity != null)
				{
					MealRequest mealRequest = null;
					if (snapshot?.Value != null)
					{
						string status = snapshot.Child("Status").Value.ToString();
						string total = snapshot.Child("Total").Value.ToString();
						string payment3DSecureRedirectUrl = snapshot.Child("Payment3DSecureRedirectUrl").Value.ToString();

						mealRequest = MealRequestModelsFactory.FromFirebaseObject(status, snapshot.Key, total, payment3DSecureRedirectUrl);
					}

					stripePaymentActivity.HandleMealRequestItemResponse(mealRequest);
				}
			}
		}

		private class MessageDialogListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<StripePaymentActivity> paymentActivity;
			private bool paymentFailed = false;

			public MessageDialogListener(StripePaymentActivity activity, bool paymentFailed)
			{
				this.paymentActivity = new WeakReference<StripePaymentActivity>(activity);
				this.paymentFailed = paymentFailed;
			}

			public void OnClick(View v)
			{
				this.paymentActivity.TryGetTarget(out StripePaymentActivity stripePaymentActivity);
				stripePaymentActivity?.HandleMessageDialogSelection(this.paymentFailed);
			}
		}
	}
}