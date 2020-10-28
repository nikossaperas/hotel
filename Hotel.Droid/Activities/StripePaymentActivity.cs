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

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class StripePaymentActivity : AbstractActivity
	{
		private DatabaseReference FirebaseStatusDatabaseReference;
		private IValueEventListener FirebaseStatusChangeEventListener;
		private IDisposable clickObservable;

		private string RequestKey { get; set; }
		private string RequestType { get; set; }
		private bool ClosePaymentAfterResponse { get; set; }

		private AppCompatEditText CreditCardEditText;
		private ITextWatcher CreditCardInputTextWatcher;

		private AppCompatEditText CreditCardExpirationEditText;
		private ITextWatcher CreditCardExpirationInputTextWatcher;

		private Button SubmitPaymentButton { get; set; }
		private TextView CompletedTextView { get; set; }
		private CardView PaymentCardView { get; set; }
		private TextView CreditCardMessageTextView { get; set; }
		private AppCompatEditText CreditCardCvvEditText { get; set; }
		private TextView TotalTextView { get; set; }
		private Snackbar MessageSnackBar { get; set; }

		private ProgressBar SubmitProgress { get; set; }
		
		private Query FirebaseGetItemQuery { get; set; }
		
		private IValueEventListener FirebaseGetItemEventListener { get; set; }

		private GetFromStorageTask _GetFromStorageTask { get; set; }

		private WebView SecureWebView { get; set; }
		

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_stripe_payment);

			var values = new Dictionary<string, string>();
			Constants.PaymentKeys.ForEach(key =>
			{
				values.Add(key, this.Intent.GetStringExtra(key));
			});

			values.Keys.ToList().ForEach(async key =>
			{
				await SecureStorage.SetAsync(key, values[key]);
			});

			if (this.SupportActionBar != null)
			{
				this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
				this.SupportActionBar.SetDisplayShowHomeEnabled(true);

				this.SupportActionBar.SetDisplayShowCustomEnabled(true);
				this.SupportActionBar.SetDisplayShowTitleEnabled(false);

				var titleBarView = LayoutInflater.From(this).Inflate(Resource.Layout.activity_title_bar, null);
				titleBarView.FindViewById<TextView>(Resource.Id.activity_title_bar_textview).Text = "Payment";
				this.SupportActionBar.CustomView = titleBarView;
			}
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

		private AtomicBoolean PaymentInProgress;

		private bool PaymentCompleted = false;

		private string Total;

		private void Init()
		{
			var completed = this.Intent.GetBooleanExtra("PaymentCompleted", false);
			if (completed)
			{
				Finish();
			}

			this.PaymentInProgress = new AtomicBoolean(false);

			this.SecureWebView = FindViewById<WebView>(Resource.Id.stripe_payment_webview);
			this.SecureWebView.Settings.JavaScriptEnabled = true;
			this.SecureWebView.Settings.DomStorageEnabled = true;
			this.SecureWebView.SetWebViewClient(new HotelWebViewClient(null));
			this.SecureWebView.Visibility = ViewStates.Gone;

			this.ParentView = FindViewById<RelativeLayout>(Resource.Id.stripe_payment_relative_content);
			this.ParentView.Visibility = ViewStates.Gone;

			this.PaymentCardView = FindViewById<CardView>(Resource.Id.stripe_payment_wrapper_cardview);
			this.PaymentCardView.Visibility = ViewStates.Visible;

			this.CompletedTextView = FindViewById<TextView>(Resource.Id.stripe_payment_completed_textview);
			this.CompletedTextView.Visibility = ViewStates.Gone;

			this.CreditCardMessageTextView = FindViewById<TextView>(Resource.Id.stripe_payment_message_textview);
			this.CreditCardMessageTextView.Text = string.Empty;

			this.CreditCardEditText = FindViewById<AppCompatEditText>(Resource.Id.stripe_payment_credit_card_edittext);
			this.CreditCardEditText.Text = string.Empty;

			this.TotalTextView = FindViewById<TextView>(Resource.Id.payment_total_textview);
			
			if (this.CreditCardInputTextWatcher != null)
			{
				this.CreditCardEditText.RemoveTextChangedListener(this.CreditCardInputTextWatcher);
			}

			this.CreditCardInputTextWatcher = new CreditCardNumberTextWatcher(this.CreditCardEditText);
			this.CreditCardEditText.AddTextChangedListener(this.CreditCardInputTextWatcher);


			this.CreditCardExpirationEditText = FindViewById<AppCompatEditText>(Resource.Id.stripe_payment_expiry_date_edittext);
			this.CreditCardExpirationEditText.Text = string.Empty;

			if (this.CreditCardExpirationInputTextWatcher != null)
			{
				this.CreditCardExpirationEditText.RemoveTextChangedListener(this.CreditCardExpirationInputTextWatcher);
			}

			this.CreditCardExpirationInputTextWatcher = new CreditCardExpirationTextWatcher(this.CreditCardExpirationEditText, this.CreditCardMessageTextView);
			this.CreditCardExpirationEditText.AddTextChangedListener(this.CreditCardExpirationInputTextWatcher);


			this.CreditCardCvvEditText = FindViewById<AppCompatEditText>(Resource.Id.stripe_payment_cvv_edittext);
			this.CreditCardCvvEditText.Text = string.Empty;

			this.SubmitProgress = FindViewById<ProgressBar>(Resource.Id.stripe_payment_submit_payment_progress);
			this.SubmitProgress.Visibility = ViewStates.Gone;

			this.SubmitPaymentButton = FindViewById<Button>(Resource.Id.stripe_payment_submit_payment_button);

			clickObservable?.Dispose();
			clickObservable = Observable.FromEventPattern(
					handler => this.SubmitPaymentButton.Click += handler,
					handler => this.SubmitPaymentButton.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.Select(x => Observable.FromAsync(async () => { await SubmitPayment(); }))
				.Concat()
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe();

			this._GetFromStorageTask = new GetFromStorageTask(this, Constants.PaymentKeys);
			this._GetFromStorageTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private async Task SubmitPayment()
		{
			if (this.PaymentInProgress.GetAndSet(true))
			{
				return;
			}

			this.CreditCardMessageTextView.Visibility = ViewStates.Gone;

			var validationMessage = ValidatePaymentForm();
			if (!string.IsNullOrEmpty(validationMessage))
			{
				this.CreditCardMessageTextView.Visibility = ViewStates.Visible;
				this.CreditCardMessageTextView.Text = validationMessage;
				return;
			}

			var cardNumber = this.CreditCardEditText.Text.Replace(" ", "").Trim();
			var cardExpiryMonth = this.CreditCardExpirationEditText.Text.Substring(0, 2);
			var cardExpiryYear = this.CreditCardExpirationEditText.Text.Substring(System.Math.Max(0, this.CreditCardExpirationEditText.Text.Length - 2));
			var cardCvv = this.CreditCardCvvEditText.Text.Trim();

			this.SubmitProgress.Visibility = ViewStates.Visible;
			this.CreditCardMessageTextView.Visibility = ViewStates.Gone;

			var stripePaymentId = await CreatePaymentOnStripe(cardNumber, cardExpiryMonth, cardExpiryYear, cardCvv);

			if (string.IsNullOrWhiteSpace(stripePaymentId))
			{
				this.SubmitProgress.Visibility = ViewStates.Gone;
				this.CreditCardMessageTextView.Visibility = ViewStates.Visible;
				this.CreditCardMessageTextView.Text = this.GetString(Resource.String.general_error);
				this.PaymentInProgress.Set(false);
			}
			else
			{
				var submitPaymentSuccess = await SubmitPayment(stripePaymentId);
				if (!submitPaymentSuccess)
				{
					this.SubmitProgress.Visibility = ViewStates.Gone;
					this.PaymentInProgress.Set(false);

					this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, this.GetString(Resource.String.general_error), Snackbar.LengthIndefinite);
					this.MessageSnackBar.SetAction("OK", new MessageDialogListener(this, paymentFailed: true));
					this.MessageSnackBar.SetActionTextColor(Color.White);
					this.MessageSnackBar.Show();
				}
			}
		}

		private async Task<string> CreatePaymentOnStripe(string cardNumber, string cardExpirationMonth, string cardExpirationYear, string cardCVV)
		{
			try
			{
				StripeConfiguration.ApiKey = await SecureStorage.GetAsync("StripePublicToken");

				var pms = new PaymentMethodService();
				var paymentMethodCreateOptions = new PaymentMethodCreateOptions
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
				var headers = new Dictionary<string, string>();
				headers.Add("ServerAPIToken", (await SecureStorage.GetAsync("ServerAPIToken")).ToString());
				var firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
				headers.Add("FirebaseUserToken", firebaseUserToken);

				var installationId = (await AppCenter.GetInstallIdAsync()).ToString();

				var jsonResult = await DroidUtils.GetJson(UIHelper.GetSubmitPaymentUrl(RequestKey, RequestType, installationId, paymentId), (new CancellationTokenSource()).Token, headers);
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
			var cardNumber = this.CreditCardEditText.Text.Replace(" ", "").Trim();
			if (string.IsNullOrEmpty(cardNumber))
			{
				return "Invalid Card Number";
			}

			var cardExpiration = this.CreditCardExpirationEditText.Text.Replace("/", "").Replace(" ", "").Trim();

			if (string.IsNullOrEmpty(cardExpiration) || cardExpiration.Length != 4)
			{
				return "Invalid Card Expiration date";
			}

			var validDateTime = DateTime.TryParseExact(this.CreditCardExpirationEditText.Text, "MM/yy", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
			if (!validDateTime)
			{
				return "Invalid Card Expiration date";
			}

			var cardCvv = this.CreditCardCvvEditText.Text;
			if (string.IsNullOrEmpty(cardCvv) || cardCvv.Length != 3)
			{
				return "Invalid CVV";
			}
			return null;
		}

		private void HandlePaymentKeys(Dictionary<string, string> values)
		{
			this.RequestKey = values["RequestKey"];
			this.RequestType = values["RequestType"];
			this.ClosePaymentAfterResponse = bool.Parse(values["ClosePaymentAfterResponse"]);

			GetRequestFromFirebase(RequestType);
		}

		private void GetRequestFromFirebase(string request)
		{
			if (FirebaseGetItemEventListener != null)
			{
				FirebaseGetItemQuery?.RemoveEventListener(FirebaseGetItemEventListener);
			}

			if (FirebaseGetItemQuery == null)
			{
				FirebaseGetItemQuery = ServicesProvider.FirebaseClient.Instance
					.GetReference(request)
					.Child(this.RequestKey);
			}

			switch (request)
			{
				case "TransferRequests":
					FirebaseGetItemEventListener = new FirebaseTransferRequestGetItemEventListener(this);
					break;
				case "MealRequests":
					FirebaseGetItemEventListener = new FirebaseMealRequestGetItemEventListener(this);
					break;
			}

			FirebaseGetItemQuery.AddListenerForSingleValueEvent(FirebaseGetItemEventListener);
		}

		public void HandleTransferRequestItemResponse(TransferRequest transferRequest)
		{
			this.Total = transferRequest.Total;

			this.TotalTextView.Text = $"Total: {this.Total} €" ;

			this.MessageSnackBar?.Dismiss();
			this.MessageSnackBar = null;

			//Determine what to do based on item Status
			var currentStatus = transferRequest.Status;

			if (currentStatus == Enums.TransferRequestStatus.Accepted)
			{
				this.ParentView.Visibility = ViewStates.Visible;

				//Subscribe to Firebase to listen for updates on the Transfer Request				
				if (FirebaseStatusChangeEventListener != null)
				{
					FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);
				}

				FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.
						GetReference("TransferRequests")
						.Child(RequestKey).Child("Status");

				FirebaseStatusChangeEventListener = new FirebaseTransferRequestOnPaymentStatusChangeListener(this, RequestKey);

				FirebaseStatusDatabaseReference.AddValueEventListener(FirebaseStatusChangeEventListener);
			}
			else if (currentStatus == Enums.TransferRequestStatus.PaymentActionRequired)
			{
				this.ParentView.Visibility = ViewStates.Visible;

				var redirectTo = transferRequest.Payment3DSecureRedirectUrl;
				if (!string.IsNullOrWhiteSpace(redirectTo))
				{
					this.SecureWebView.Visibility = ViewStates.Visible;
					this.PaymentCardView.Visibility = ViewStates.Gone;
					this.SubmitPaymentButton.Visibility = ViewStates.Gone;
					this.SubmitProgress.Visibility = ViewStates.Gone;
					this.SecureWebView.LoadUrl(redirectTo);

					//Show Informative snack bar
					this.MessageSnackBar = Snackbar.Make(this.ParentView, "3D Secure in progress..", Snackbar.LengthLong);
					this.MessageSnackBar.View.SetBackgroundColor(Color.DarkGreen);
					this.MessageSnackBar.Show();

					//Hide the keyboard!
					var imm = (Android.Views.InputMethods.InputMethodManager)(this).GetSystemService(Context.InputMethodService);
					imm.HideSoftInputFromWindow(this.ParentView.WindowToken, Android.Views.InputMethods.HideSoftInputFlags.None);
				}
				else
				{
					this.SubmitProgress.Visibility = ViewStates.Gone;

					this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, this.GetString(Resource.String.general_error), Snackbar.LengthIndefinite);
					this.MessageSnackBar.SetAction("OK", new MessageDialogListener(this, paymentFailed: true));
					this.MessageSnackBar.SetActionTextColor(Color.White);
					this.MessageSnackBar.Show();

					this.PaymentInProgress.Set(false);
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
			this.Total = mealRequest.Total;

			this.TotalTextView.Text = $"Total: {this.Total} €";

			this.MessageSnackBar?.Dismiss();
			this.MessageSnackBar = null;

			//Determine what to do based on item Status
			var currentStatus = mealRequest.Status;

			if (currentStatus == Enums.MealRequestStatus.Accepted)
			{
				this.ParentView.Visibility = ViewStates.Visible;

				//Subscribe to Firebase to listen for updates on the Meal Request				
				if (FirebaseStatusChangeEventListener != null)
				{
					FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);
				}

				FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.
					GetReference("MealRequests")
					.Child(RequestKey).Child("Status");

				FirebaseStatusChangeEventListener = new FirebaseMealRequestOnPaymentStatusChangeListener(this, RequestKey);

				FirebaseStatusDatabaseReference.AddValueEventListener(FirebaseStatusChangeEventListener);
			}
			else if (currentStatus == Enums.MealRequestStatus.PaymentActionRequired)
			{
				this.ParentView.Visibility = ViewStates.Visible;

				var redirectTo = mealRequest.Payment3DSecureRedirectUrl;
				if (!string.IsNullOrWhiteSpace(redirectTo))
				{
					this.SecureWebView.Visibility = ViewStates.Visible;
					this.PaymentCardView.Visibility = ViewStates.Gone;
					this.SubmitPaymentButton.Visibility = ViewStates.Gone;
					this.SubmitProgress.Visibility = ViewStates.Gone;
					this.SecureWebView.LoadUrl(redirectTo);

					this.MessageSnackBar = Snackbar.Make(this.ParentView, "3D Secure in progress..", Snackbar.LengthLong);
					this.MessageSnackBar.View.SetBackgroundColor(Color.DarkGreen);
					this.MessageSnackBar.Show();

					//Hide the keyboard!
					var imm = (Android.Views.InputMethods.InputMethodManager)(this).GetSystemService(Context.InputMethodService);
					imm.HideSoftInputFromWindow(this.ParentView.WindowToken, Android.Views.InputMethods.HideSoftInputFlags.None);
				}
				else
				{
					this.SubmitProgress.Visibility = ViewStates.Gone;
					this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, this.GetString(Resource.String.general_error), Snackbar.LengthIndefinite);
					this.MessageSnackBar.SetAction("OK", new MessageDialogListener(this, paymentFailed: true));
					this.MessageSnackBar.SetActionTextColor(Color.White);
					this.MessageSnackBar.Show();

					this.PaymentInProgress.Set(false);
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
			var transferInProgressActivityIntent = new Intent(this, typeof(TransferInProgressClientActivity));
			transferInProgressActivityIntent.PutExtra("RequestKey", RequestKey);
			transferInProgressActivityIntent.PutExtra("RequestType", RequestType);

			StartActivity(transferInProgressActivityIntent);
			Finish();
		}

		public void HandleTransferRequestStatusChangeOnPayment(string newStatus, string key)
		{
			var status = int.Parse(newStatus);

			if (status == (int)Enums.TransferRequestStatus.Paid)
			{
				if (FirebaseStatusChangeEventListener != null)
				{
					FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);
				}
				FirebaseStatusChangeEventListener = null;
				
				this.PaymentCardView.Visibility = ViewStates.Gone;
				this.SubmitPaymentButton.Visibility = ViewStates.Gone;
				this.SubmitProgress.Visibility = ViewStates.Gone;
				this.SecureWebView.Visibility = ViewStates.Visible;
				this.SecureWebView.LoadUrl("https://www.ilianthoshouses.com/Message/Thank%20you");

				string message = ClosePaymentAfterResponse ? "You will be notified for your upcoming transfer Request" : "Your driver will start driving shortly...";
				this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, message, Snackbar.LengthIndefinite);
				this.MessageSnackBar.SetAction("OK", new MessageDialogListener(this, paymentFailed: false));
				this.MessageSnackBar.SetActionTextColor(Color.White);
				this.MessageSnackBar.Show();

				this.PaymentInProgress.Set(false);

			}
			else if (status == (int)Enums.TransferRequestStatus.PaymentActionRequired)
			{
				GetRequestFromFirebase(this.RequestType);
			}
			else if (status == (int)Enums.TransferRequestStatus.PaymentFailed)
			{
				this.SecureWebView.Visibility = ViewStates.Gone;
				this.PaymentCardView.Visibility = ViewStates.Visible;
				this.SubmitPaymentButton.Visibility = ViewStates.Visible;
				this.SubmitProgress.Visibility = ViewStates.Gone;

				this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, "Payment Failed", Snackbar.LengthIndefinite);
				this.MessageSnackBar.SetAction("OK", new MessageDialogListener(this, paymentFailed: true));
				this.MessageSnackBar.SetActionTextColor(Color.White);
				this.MessageSnackBar.Show();

				this.PaymentInProgress.Set(false);
			}
		}

		public void HandleMessageDialogSelection(bool paymentFailed)
		{
			if (paymentFailed || ClosePaymentAfterResponse)
			{
				Finish();
			}
			else
			{
				if (RequestType == Enums.PaymentType.MealRequests.ToString())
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
			var status = int.Parse(newStatus);

			if (status == (int)Enums.MealRequestStatus.Paid)
			{
				if (FirebaseStatusChangeEventListener != null)
				{
					FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);
				}
				FirebaseStatusChangeEventListener = null;

				
				this.PaymentCardView.Visibility = ViewStates.Gone;
				this.SubmitPaymentButton.Visibility = ViewStates.Gone;
				this.SubmitProgress.Visibility = ViewStates.Gone;
				this.SecureWebView.Visibility = ViewStates.Visible;
				this.SecureWebView.LoadUrl("https://www.ilianthoshouses.com/Message/Thank%20you");

				string message = "The restaurant's stuff will prepare your order!";
				this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, message, Snackbar.LengthIndefinite);
				this.MessageSnackBar.SetAction("OK", new MessageDialogListener(this, paymentFailed: false));
				this.MessageSnackBar.SetActionTextColor(Color.White);
				this.MessageSnackBar.Show();

				this.PaymentInProgress.Set(false);

			}
			else if (status == (int)Enums.MealRequestStatus.PaymentActionRequired)
			{
				GetRequestFromFirebase(this.RequestType);
			}
			else if (status == (int)Enums.MealRequestStatus.PaymentFailed)
			{
				this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, "Payment Failed", Snackbar.LengthIndefinite);
				this.MessageSnackBar.SetAction("OK", new MessageDialogListener(this, paymentFailed: true));
				this.MessageSnackBar.SetActionTextColor(Color.White);
				this.MessageSnackBar.Show();

				this.PaymentInProgress.Set(false);
			}
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		private void DisposeSubscriptions()
		{
			if (FirebaseStatusChangeEventListener != null)
			{
				FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);
			}
			FirebaseStatusChangeEventListener = null;

			if (FirebaseGetItemEventListener != null)
			{
				FirebaseGetItemQuery?.RemoveEventListener(FirebaseGetItemEventListener);
			}
			FirebaseGetItemEventListener = null;

			this.MessageSnackBar?.Dismiss();
			this.MessageSnackBar = null;

			this._GetFromStorageTask?.Cancel(true);
			this._GetFromStorageTask = null;

			clickObservable?.Dispose();
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			var existingExtras = this.Intent.Extras ?? new Bundle();
			existingExtras.PutBoolean("PaymentCompleted", this.PaymentCompleted);
			this.Intent.PutExtras(existingExtras);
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

				var paymentNetwork = Utils.GetPaymentNetwork(this.creditCardEditText.Text);

				var lastPos = this.creditCardEditText.SelectionStart;
				var oldStr = this.creditCardEditText.Text.Replace(separator, "");
				var newFormattedStr = "";
				var previousLength = this.creditCardEditText.Text.Length;
				if (previousLength > 0)
				{
					mBlock = true;

					if (lastPos > 0 && this.creditCardEditText.Text.ToCharArray()[lastPos - 1].ToString() == separator)
					{
						lastPos--;
					}

					for (int i = 0; i < oldStr.ToCharArray().Length; i++)
					{
						var c = oldStr.ToCharArray()[i];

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
				var inputString = editable.ToString();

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
					this.creditCardMessageTextView.Text = "Invalid date format";
				}
			}
		}

		private class GetFromStorageTask : AsyncTask
		{
			private WeakReference<StripePaymentActivity> weakPaymentActivity;
			private List<string> keys;
			private Dictionary<string, string> result;
			public GetFromStorageTask(StripePaymentActivity activity, List<string> allkeys)
			{
				this.weakPaymentActivity = new WeakReference<StripePaymentActivity>(activity);
				this.keys = allkeys;
				this.result = new Dictionary<string, string>();
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				Func<Task> GetValues = async () =>
				{
					this.keys.ToList().ForEach(async key =>
					{
						var value = await SecureStorage.GetAsync(key);
						this.result.Add(key, value);
					});

					this.result.Add("ServerAPIToken", await SecureStorage.GetAsync("ServerAPIToken"));
				};

				GetValues().Wait();

				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weakPaymentActivity.TryGetTarget(out var paymentactivity);
				paymentactivity?.HandlePaymentKeys(this.result);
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
				this.paymentActivity.TryGetTarget(out var paymentactivity);
				paymentactivity?.HandleTransferRequestStatusChangeOnPayment(snapshot.Value.ToString(), this.key);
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
				this.paymentActivity.TryGetTarget(out var paymentactivity);
				paymentactivity?.HandleMealRequestStatusChangeOnPayment(snapshot.Value.ToString(), this.key);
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
				StripePaymentActivity paymentactivity;
				this.paymentActivity.TryGetTarget(out paymentactivity);
				if (paymentactivity != null)
				{
					TransferRequest transferRequest = null;
					if (snapshot != null && snapshot.Value != null)
					{
						var destinatinLat = snapshot.Child("DestinationLat").Value.ToString();
						var destinatinLng = snapshot.Child("DestinationLng").Value.ToString();
						var id = snapshot.Child("Id").Value.ToString();
						var installationId = snapshot.Child("InstallationId").Value.ToString();
						var pickUpLat = snapshot.Child("PickUpLat").Value.ToString();
						var pickUpLng = snapshot.Child("PickUpLng").Value.ToString();
						var requestTime = long.Parse(snapshot.Child("RequestTime").Value.ToString());
						var status = snapshot.Child("Status").Value.ToString();
						var scheduleTime = snapshot.Child("ScheduleTime").Value.ToString();
						var reservationCode = snapshot.Child("ReservationCode").Value.ToString();
						var driverInstallationId = snapshot.Child("DriverInstallationId").Value.ToString();
						var pickupAddress = snapshot.Child("PickUpAddress").Value.ToString();
						var destinationAddress = snapshot.Child("DestinationAddress").Value.ToString();
						var total = snapshot.Child("Total").Value.ToString();
						var payment3DSecureRedirectUrl = snapshot.Child("Payment3DSecureRedirectUrl").Value.ToString();
						var userIdentifier = snapshot.Child("UserIdentifier").Value.ToString();

						transferRequest = TransferRequestModelsFactory.FromFirebaseObject(id, installationId, pickUpLat, pickUpLng, destinatinLat, destinatinLng, requestTime, scheduleTime, reservationCode, status, pickupAddress, destinationAddress, total, driverInstallationId, userIdentifier,payment3DSecureRedirectUrl);
					}

					paymentactivity.HandleTransferRequestItemResponse(transferRequest);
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
				StripePaymentActivity paymentactivity;
				this.paymentActivity.TryGetTarget(out paymentactivity);
				if (paymentactivity != null)
				{
					MealRequest mealRequest = null;
					if (snapshot?.Value != null)
					{
						var status = snapshot.Child("Status").Value.ToString();
						var total = snapshot.Child("Total").Value.ToString();
						var payment3DSecureRedirectUrl = snapshot.Child("Payment3DSecureRedirectUrl").Value.ToString();

						mealRequest = MealRequestModelsFactory.FromFirebaseObject(status, snapshot.Key, total, payment3DSecureRedirectUrl);
					}

					paymentactivity.HandleMealRequestItemResponse(mealRequest);
				}
			}
		}

		private class MessageDialogListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<StripePaymentActivity> paymentActivity;
			private bool PaymentFailed = false;

			public MessageDialogListener(StripePaymentActivity activity, bool paymentFailed)
			{
				this.paymentActivity = new WeakReference<StripePaymentActivity>(activity);
				this.PaymentFailed = paymentFailed;
			}

			public void OnClick(View v)
			{
				this.paymentActivity.TryGetTarget(out var paymentactivity);
				paymentactivity?.HandleMessageDialogSelection(this.PaymentFailed);
			}
		}
	}
}