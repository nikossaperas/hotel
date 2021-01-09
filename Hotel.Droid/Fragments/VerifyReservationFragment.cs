using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Reactive.Concurrency;
using System.Threading.Tasks;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.Widget;
using System.Reactive.Linq;
using Xamarin.Essentials;
using System.Threading;
using Android.Views.InputMethods;
using AndroidX.AppCompat.Widget;
using AndroidX.CardView.Widget;
using AndroidX.Fragment.App;
using Framework.Models;
using Google.Android.Material.FloatingActionButton;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Helpers;
using Microsoft.AppCenter.Crashes;
using ZXing.Mobile;
using Framework.Common;
using Framework.Helpers;
using Hotel.Droid.Activities;
using Hotel.Droid.Services;
using ZXing;
using Exception = System.Exception;

namespace Hotel.Droid.Fragments
{
	public class VerifyReservationFragment : Fragment
	{
		private VerifyReservationTask verifyReservationTask;
		private VerifyPartnerTask verifyPartnerTask;
		private AppCompatEditText reservationCodeEditText;
		private ProgressBar submitProgress;
		private IDisposable submitClickObservable;
		private IDisposable logOutClickObservable;
		private IDisposable qrCodeClickObservable;
		private IDisposable administrationClickObservable;
		private Button submitButton;
		private Button administrationButton;
		private ImageButton qrCodeButton;
		private TextView explanatoryTextView;
		private CardView verifyReservationCardView;
		private CardView partnerCardView;
		private FloatingActionButton logOutButton;
		private ScrollView verifyReservationScrollView;

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_verify_reservation, container, false);
		}

		public void Init()
		{
			this.reservationCodeEditText = this.View.FindViewById<AppCompatEditText>(Resource.Id.edit_airbnb_reservation_code);
			this.submitProgress = this.View.FindViewById<ProgressBar>(Resource.Id.airbnb_submit_progress);
			this.submitButton = this.View.FindViewById<Button>(Resource.Id.btn_airbnb_submit);
			this.qrCodeButton = this.View.FindViewById<ImageButton>(Resource.Id.btn_airbnb_qr_code);
			this.explanatoryTextView = this.View.FindViewById<TextView>(Resource.Id.verify_reservation_textview);
			this.verifyReservationCardView = this.View.FindViewById<CardView>(Resource.Id.verify_reservation_cardview);
			this.partnerCardView = this.View.FindViewById<CardView>(Resource.Id.partner_cardview);
			this.logOutButton = this.View.FindViewById<FloatingActionButton>(Resource.Id.fragment_verify_reservation_log_out_fab);
			this.verifyReservationScrollView = this.View.FindViewById<ScrollView>(Resource.Id.scrollview_fragment_verify_reservation);
			this.administrationButton = this.View.FindViewById<Button>(Resource.Id.btn_partner_administration);

			if (this.reservationCodeEditText == null || this.submitProgress == null || this.submitButton == null ||
				this.qrCodeButton == null || this.explanatoryTextView == null || this.verifyReservationCardView == null ||
				this.logOutButton == null | this.verifyReservationScrollView == null || this.administrationButton == null)
				return;

			logOutButton.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(),
			new int[]
			{
						   UIHelper.GetDarkTransparentColor(),  UIHelper.GetDarkTransparentColor(),
						   UIHelper.GetDarkTransparentColor(),  UIHelper.GetDarkTransparentColor()
			});

			submitClickObservable?.Dispose();
			submitClickObservable = Observable.FromEventPattern(
					handler => submitButton.Click += handler,
					handler => submitButton.Click -= handler)
				.Window(() =>
					Observable.Interval(
						TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					if (IsFormValid())
					{
						//Verify the Reservation
						this.submitProgress.Visibility = ViewStates.Visible;

						bool checkForPartner = Utils.IsValidEmail(this.reservationCodeEditText.Text.Trim());

						if (checkForPartner)
						{
							this.verifyPartnerTask = new VerifyPartnerTask(this, this.reservationCodeEditText.Text.Trim(), HotelApplication.Instance.InstallationId);
							this.verifyPartnerTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
						}
						else
						{
							this.verifyReservationTask = new VerifyReservationTask(this, this.reservationCodeEditText.Text.Trim(), HotelApplication.Instance.InstallationId);
							this.verifyReservationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
						}
					}
				});

			logOutClickObservable?.Dispose();
			logOutClickObservable = Observable.FromEventPattern(
				handler => logOutButton.Click += handler,
				handler => logOutButton.Click -= handler)
			.Window(() =>
				Observable.Interval(
					TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
			.SelectMany(x => x.Take(1))
			.Select(x => Observable.FromAsync(async () =>
			{
				await ServicesProvider.Account.Logout();

				SetPage();

			}))
			.Concat()
			.SubscribeOn(TaskPoolScheduler.Default)
			.ObserveOn(SynchronizationContext.Current)
			.Subscribe();

			qrCodeClickObservable?.Dispose();
			qrCodeClickObservable = Observable.FromEventPattern(
						handler => qrCodeButton.Click += handler,
						handler => qrCodeButton.Click -= handler)
					.Window(() =>
						Observable.Interval(
							TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))

					.SelectMany(x => x.Take(1))
					.Select(x => Observable.FromAsync(async () =>
					{
						PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.Camera>();

						if (status != PermissionStatus.Granted)
						{
							status = await Permissions.RequestAsync<Permissions.Camera>();
						}

						if (status != PermissionStatus.Granted)
							return;

						MobileBarcodeScanner scanner = new MobileBarcodeScanner();
						//Tell our scanner to use the default overlay
						scanner.UseCustomOverlay = false;

						//We can customize the top and bottom text of the default overlay
						scanner.TopText = "Hold the camera up to the barcode\nAbout 6 inches away";
						scanner.BottomText = "Wait for the barcode to automatically scan!";

						Result result = await scanner.Scan();

						if (result != null)
						{
							string reservationCode = null;
							DroidUtils.GetQueryStringDictionaryFromURL(result.Text)?.TryGetValue("uniqueId", out reservationCode);
							if (!string.IsNullOrWhiteSpace(reservationCode))
							{
								reservationCodeEditText.Text = reservationCode;
								if (IsFormValid())
								{
									this.submitProgress.Visibility = ViewStates.Visible;

									//Verify the Reservation
									this.verifyReservationTask = new VerifyReservationTask(this, this.reservationCodeEditText.Text.Trim(), HotelApplication.Instance.InstallationId);
									this.verifyReservationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
								}
							}
							else
							{
								UIHelper.ShowSnackBar(this.Activity, "Please try again", Snackbar.LengthShort);
							}
						}
					}))
					.Concat()
					.SubscribeOn(TaskPoolScheduler.Default)
					.ObserveOn(SynchronizationContext.Current)
					.Subscribe();


			administrationClickObservable?.Dispose();
			administrationClickObservable = Observable.FromEventPattern(
					handler => administrationButton.Click += handler,
					handler => administrationButton.Click -= handler)
				.Window(() =>
					Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext:
					(obj) =>
					{
						Intent administrationActivityIntent = new Intent(this.Context, typeof(AdministrationActivity));
						this.StartActivity(administrationActivityIntent);
					});

			SetPage();
		}

		public void HandleVerifyReservationResult(bool validReservationCode, string message)
		{
			submitProgress.Visibility = ViewStates.Gone;

			if (!string.IsNullOrEmpty(message))
			{
				UIHelper.ShowSnackBar(this.Activity, message, Snackbar.LengthLong, this.verifyReservationScrollView);
			}
			else
			{
				if (!validReservationCode)
				{
					UIHelper.ShowSnackBar(this.Activity, "Invalid Reservation Code", Snackbar.LengthLong, this.verifyReservationScrollView);
				}
				else
				{
					//Hide the keyboard!
					InputMethodManager imm = (InputMethodManager)(this.Activity).GetSystemService(Context.InputMethodService);
					imm.HideSoftInputFromWindow(base.View.WindowToken, HideSoftInputFlags.None);

					reservationCodeEditText.Text = string.Empty;
					UIHelper.ShowAlert(this.Activity, this.Activity.GetString(Resource.String.general_thank_you_message));
				}

				SetPage();
			}
		}

		private void SetPage()
		{
			Task.Run(async () =>
			{
				string isPartner = await SecureStorage.GetAsync("isPartner");

				if (!string.IsNullOrEmpty(isPartner) && bool.Parse(isPartner))
				{
					MainThread.BeginInvokeOnMainThread(() =>
					{
						//Verify that the Fragment is not destroyed after getting the response  
						if (!this.IsAdded) return;

						logOutButton.Visibility = ViewStates.Visible;
						verifyReservationCardView.Visibility = ViewStates.Gone;
						partnerCardView.Visibility = ViewStates.Visible;
						explanatoryTextView.Text = this.Activity.GetString(Resource.String.verify_partners_explenatorytext);

					});
				}
				else
				{
					bool validReservation = await ServicesProvider.Account.ValidReservation();
					bool hasReservationExpired = await ServicesProvider.Account.HasReservationExpired();
					if (validReservation && !hasReservationExpired)
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							//Verify that the Fragment is not destroyed after getting the response  
							if (!this.IsAdded) return;

							logOutButton.Visibility = ViewStates.Visible;
							explanatoryTextView.Text = this.Activity.GetString(Resource.String.verify_reservation_already_verified);
							verifyReservationCardView.Visibility = ViewStates.Gone;
							partnerCardView.Visibility = ViewStates.Gone;

						});
					}
					else
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							//Verify that the Fragment is not destroyed after getting the response  
							if (!this.IsAdded) return;

							logOutButton.Visibility = ViewStates.Gone;
							explanatoryTextView.Text = this.Activity.GetString(Resource.String.verify_reservation_explenatorytext);
							verifyReservationCardView.Visibility = ViewStates.Visible;
							partnerCardView.Visibility = ViewStates.Gone;

						});
					}

					//(this.ParentFragment as AccountFragment)?.RefreshRequestedServices();
				}
			});
		}

		public void HandlePartnerSubmitResult(string message)
		{
			submitProgress.Visibility = ViewStates.Gone;

			if (!string.IsNullOrEmpty(message))
			{
				UIHelper.ShowSnackBar(this.Activity, message, Snackbar.LengthLong, this.verifyReservationScrollView);
			}
			else if (!HotelApplication.Instance.IsPartner)
			{
				UIHelper.ShowSnackBar(this.Activity, "Invalid Partner Code", Snackbar.LengthLong, this.verifyReservationScrollView);
			}
			else
			{
				reservationCodeEditText.Text = string.Empty;
				UIHelper.ShowAlert(this.Activity, this.Activity.GetString(Resource.String.general_thank_you_message));
				//Hide the keyboard!
				InputMethodManager imm = (InputMethodManager)(this.Activity).GetSystemService(Context.InputMethodService);
				imm?.HideSoftInputFromWindow(base.View.WindowToken, Android.Views.InputMethods.HideSoftInputFlags.None);
			}

			SetPage();
		}

		public override void OnStop()
		{
			DisposeSubscriptions();
			if (submitProgress != null)
				submitProgress.Visibility = ViewStates.Gone;

			base.OnStop();
		}

		public override void OnResume()
		{
			Init();
			base.OnResume();
		}

		private bool IsFormValid()
		{
			return !string.IsNullOrEmpty(reservationCodeEditText.Text);
		}

		public void DisposeSubscriptions()
		{
			submitClickObservable?.Dispose();
			qrCodeClickObservable?.Dispose();
			logOutClickObservable?.Dispose();
			administrationClickObservable?.Dispose();

			verifyReservationTask?.Cancel(true);
			verifyReservationTask = null;

			verifyPartnerTask?.Cancel(true);
			verifyPartnerTask = null;
		}

		private class VerifyReservationTask : AsyncTask
		{
			private WeakReference<VerifyReservationFragment> weakVerifyReservationFragment;
			private Authorization authorizationModel;
			private bool validReservationCodeResult = false;
			private string reservationCode = null;
			private string installationId = null;
			private string message = null;

			public VerifyReservationTask(VerifyReservationFragment verifyReservationActivity, string code, string installid)
			{
				this.weakVerifyReservationFragment = new WeakReference<VerifyReservationFragment>(verifyReservationActivity);
				this.reservationCode = code;
				this.installationId = installid;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				VerifyReservationFragment verifyReservationFragment;
				this.weakVerifyReservationFragment.TryGetTarget(out verifyReservationFragment);
				if (verifyReservationFragment != null)
				{
					HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
					Task<HttpResponseMessage> getValidReservationCode = httpClient.GetAsync(Urls.GetVerifyReservationUrl(this.reservationCode, this.installationId));

					Func<Task> ValidReservationCode = async () =>
					{
						HttpResponseMessage resultsresponse = await getValidReservationCode;
						string jsonResponse = resultsresponse.Content.ReadAsStringAsync().Result;
						if (!string.IsNullOrEmpty(jsonResponse))
						{
							this.authorizationModel = Newtonsoft.Json.JsonConvert.DeserializeObject<Authorization>(jsonResponse);
							SecureStorage.SetAsync("ServerAPIToken", this.authorizationModel.ServerAPIToken).Wait();
							SecureStorage.SetAsync("FirebaseUserEmail", this.authorizationModel.FirebaseUserEmail).Wait();
							SecureStorage.SetAsync("FirebaseUserPassword", this.authorizationModel.FirebaseUserPassword).Wait();
							SecureStorage.SetAsync("StripePublicToken", this.authorizationModel.StripePublicToken).Wait();
							SecureStorage.SetAsync("CheckinDate", this.authorizationModel.CheckinDate).Wait();
							SecureStorage.SetAsync("CheckoutDate", this.authorizationModel.CheckoutDate).Wait();
							SecureStorage.SetAsync("ReservationCode", this.reservationCode).Wait();
							SecureStorage.SetAsync("Email", this.authorizationModel.Email).Wait();
							SecureStorage.SetAsync("RoomNumber", this.authorizationModel.RoomNumber).Wait();

							Func<Task> authrizeFirebase = async () =>
							{
								await ServicesProvider.FirebaseClient.Authorize();
							};
							authrizeFirebase().Wait();

							//Starting the Service
							ServicesProvider.AndroidServicesClient.StartServices();
						}
						else
						{
							SecureStorage.SetAsync("ServerAPIToken", string.Empty).Wait();
							SecureStorage.SetAsync("FirebaseUserEmail", string.Empty).Wait();
							SecureStorage.SetAsync("FirebaseUserPassword", string.Empty).Wait();
							SecureStorage.SetAsync("StripePublicToken", string.Empty).Wait();
							SecureStorage.SetAsync("CheckinDate", string.Empty).Wait();
							SecureStorage.SetAsync("CheckoutDate", string.Empty).Wait();
							SecureStorage.SetAsync("ReservationCode", string.Empty).Wait();
							SecureStorage.SetAsync("Email", string.Empty).Wait();
							SecureStorage.SetAsync("RoomNumber", string.Empty).Wait();

							ServicesProvider.FirebaseClient.UnAuthorize();

							ServicesProvider.AndroidServicesClient.StopServices();
						}
					};

					try
					{
						ValidReservationCode().Wait();
					}
					catch (Exception ex)
					{
						Crashes.TrackError(ex);
						this.authorizationModel = null;
						this.message = verifyReservationFragment.Activity.GetString(Resource.String.general_error);
					}

					this.validReservationCodeResult = this.authorizationModel != null;

					HotelApplication.Instance.Role = null;
					HotelApplication.Instance.IsPartner = false;
				}

				return null;
			}
			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weakVerifyReservationFragment.TryGetTarget(out VerifyReservationFragment verifyReservationFragment);
				verifyReservationFragment?.HandleVerifyReservationResult(this.validReservationCodeResult, this.message);
			}
		}

		private class VerifyPartnerTask : AsyncTask
		{
			private WeakReference<VerifyReservationFragment> weakVerifyReservationFragment;
			private string partnerCode;
			private Authorization authorizationModel;
			private string installationId;
			private string message = null;

			public VerifyPartnerTask(VerifyReservationFragment partnersFragment, string code, string installId)
			{
				this.weakVerifyReservationFragment = new WeakReference<VerifyReservationFragment>(partnersFragment);
				this.partnerCode = code;
				this.installationId = installId;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				try
				{
					HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
					Task<HttpResponseMessage> getVerifyPartner = httpClient.GetAsync(Urls.GetVerifyPartnerUrl(this.partnerCode, this.installationId));

					Func<Task> verifyPartner = async () =>
					{
						HttpResponseMessage resultsResponse = await getVerifyPartner;
						string jsonResponse = resultsResponse.Content.ReadAsStringAsync().Result;
						if (!string.IsNullOrEmpty(jsonResponse))
						{
							this.authorizationModel = Newtonsoft.Json.JsonConvert.DeserializeObject<Authorization>(jsonResponse);
						}
					};

					this.weakVerifyReservationFragment.TryGetTarget(out VerifyReservationFragment verifyReservationFragment);
					if (verifyReservationFragment != null)
					{
						verifyPartner().Wait();
						if (this.authorizationModel == null)
						{
							SecureStorage.SetAsync("isPartner", false.ToString()).Wait();
							SecureStorage.SetAsync("Role", string.Empty).Wait();
							SecureStorage.SetAsync("PartnerToken", string.Empty).Wait();
							HotelApplication.Instance.IsPartner = false;
							HotelApplication.Instance.Role = null;
						}
						else
						{
							SecureStorage.SetAsync("isPartner", true.ToString()).Wait();
							SecureStorage.SetAsync("Role", this.authorizationModel.Role).Wait();
							SecureStorage.SetAsync("ServerAPIToken", this.authorizationModel.ServerAPIToken).Wait();
							SecureStorage.SetAsync("PartnerToken", this.authorizationModel.PartnerToken).Wait();
							SecureStorage.SetAsync("FirebaseUserEmail", this.authorizationModel.FirebaseUserEmail).Wait();
							SecureStorage.SetAsync("FirebaseUserPassword", this.authorizationModel.FirebaseUserPassword).Wait();

							HotelApplication.Instance.IsPartner = true;
							HotelApplication.Instance.Role = this.authorizationModel.Role;

							Func<Task> authorizeFirebase = async () =>
							{
								await ServicesProvider.FirebaseClient.Authorize();
							};

							authorizeFirebase().Wait();
						}
					}
				}
				catch (Exception ex)
				{
					Dictionary<string, string> messagesDictionary = new Dictionary<string, string>
					{
					   {"message", "Unable to verify partner:" + this.partnerCode}
					};
					Crashes.TrackError(ex, messagesDictionary);
					this.weakVerifyReservationFragment.TryGetTarget(out VerifyReservationFragment verifyReservationFragment);
					this.message = verifyReservationFragment?.Activity?.GetString(Resource.String.general_error);
				}

				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weakVerifyReservationFragment.TryGetTarget(out VerifyReservationFragment verifyReservationFragment);
				verifyReservationFragment?.HandlePartnerSubmitResult(this.message);
			}
		}
	}
}