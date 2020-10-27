using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reactive.Concurrency;
using System.Text;
using System.Threading.Tasks;
using Android;
using Android.Content;
using Android.Content.PM;
using Android.Gms.Common;
using Android.Locations;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Java.Util.Concurrent.Atomic;
using System.Reactive.Linq;
using Android.Support.V7.Widget;
using Xamarin.Essentials;
using System.Threading;
using AndroidX.CardView.Widget;
using Framework.Models;
using Google.Android.Material.FloatingActionButton;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Activities;
using Hotel.Droid.Helpers;
using Hotel.Droid.Interfaces;
using Microsoft.AppCenter.Crashes;
using ZXing.Mobile;
using Framework.Common;

namespace Hotel.Droid.Fragments
{
	public class VerifyReservationFragment : Android.Support.V4.App.Fragment, ICurrentLocationListener
	{
		private GetFusedLocationTask getFusedLocationTask;
		private VerifyReservationTask verifyReservationTask;
		private LocationManager locationManager;
		private AppCompatEditText textInputEditTextairbnbCode;
		private ProgressBar progressBarAirbnbSubmitProgress;
		private ILocationListener networkLocationListener;
		private ILocationListener gpsLocationListener;
		private AtomicBoolean locationFound;
		private IDisposable submitClickObservable;
		private IDisposable logOutClickObservable;
		private IDisposable qrCodeClickObservable;
		private Button submitButton;
		private ImageButton qrCodeButton;
		private TextView EplanatoryTextView;
		private CardView VerifyReservationCardView;
		private FloatingActionButton LogOutButton;
		private Android.Locations.Location Location;

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_verify_reservation, container, false);
		}

		public void Init(bool reset = false)
		{
			if (this.Activity is MainActivity mainActivity)
			{
				if (mainActivity.GetCurrentPage() == DroidPages.VerifyReservation)
				{
					textInputEditTextairbnbCode = this.View.FindViewById<AppCompatEditText>(Resource.Id.edit_airbnb_reservation_code);

					progressBarAirbnbSubmitProgress = this.View.FindViewById<ProgressBar>(Resource.Id.airbnb_submit_progress);

					if (reset)
					{
						textInputEditTextairbnbCode.Text = string.Empty;
						progressBarAirbnbSubmitProgress.Visibility = ViewStates.Gone;
					}

					submitButton = this.View.FindViewById<Button>(Resource.Id.btn_airbnb_submit);

					qrCodeButton = this.View.FindViewById<ImageButton>(Resource.Id.btn_airbnb_qr_code);

					EplanatoryTextView = this.View.FindViewById<TextView>(Resource.Id.verify_reservation_textview);

					VerifyReservationCardView = this.View.FindViewById<CardView>(Resource.Id.verify_reservation_cardview);

					LogOutButton = this.View.FindViewById<FloatingActionButton>(Resource.Id.fragment_verify_reservation_log_out_fab);

					LogOutButton.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(),
					new int[]
					{
						   UIHelper.GetDarkTransparentColor(),  UIHelper.GetDarkTransparentColor(),
						   UIHelper.GetDarkTransparentColor(),  UIHelper.GetDarkTransparentColor()
					});

					Task.Run(async () =>
					{

						var alreadyVerifiedReservation = await Account.ValidReservation();

						MainThread.BeginInvokeOnMainThread(() =>
						{
							if (alreadyVerifiedReservation)
							{
								LogOutButton.Visibility = ViewStates.Visible;
								EplanatoryTextView.Text = GetString(Resource.String.verify_reservation_already_verified);
								VerifyReservationCardView.Visibility = ViewStates.Gone;
							}
							else
							{
								LogOutButton.Visibility = ViewStates.Gone;
								EplanatoryTextView.Text = GetString(Resource.String.verify_reservation_explenatorytext);
								VerifyReservationCardView.Visibility = ViewStates.Visible;
							}
						});
					});

					locationFound = new AtomicBoolean(false);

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
							if (IsFormValid() && InitializeLocationManager() && CheckGPSPermission())
							{
								RequestLocationUpdates();
							}
						});

					logOutClickObservable?.Dispose();

					logOutClickObservable = Observable.FromEventPattern(
						handler => LogOutButton.Click += handler,
						handler => LogOutButton.Click -= handler)
					.Window(() =>
						Observable.Interval(
							TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
					.SelectMany(x => x.Take(1))
					.Select(x => Observable.FromAsync(async () =>
					{
						await Account.Logout();

						MainThread.BeginInvokeOnMainThread(() =>
						{
							LogOutButton.Visibility = ViewStates.Gone;
							EplanatoryTextView.Text = GetString(Resource.String.verify_reservation_explenatorytext);
							VerifyReservationCardView.Visibility = ViewStates.Visible;
						});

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
								var status = await Permissions.CheckStatusAsync<Permissions.Camera>();

								if(status != PermissionStatus.Granted)
								{
									status = await Permissions.RequestAsync<Permissions.Camera>();
								}

								if (status != PermissionStatus.Granted)
									return;

								MobileBarcodeScanner.Initialize(this.Activity.Application);

								var scanner = new MobileBarcodeScanner();
								//Tell our scanner to use the default overlay
								scanner.UseCustomOverlay = false;

								//We can customize the top and bottom text of the default overlay
								scanner.TopText = "Hold the camera up to the barcode\nAbout 6 inches away";
								scanner.BottomText = "Wait for the barcode to automatically scan!";

								var result = await scanner.Scan();
								
								if (result != null)
								{
									string reservationCode = null;
									DroidUtils.GetQueryStringDictionaryFromURL(result.Text)?.TryGetValue("uniqueId", out reservationCode);
									if (!string.IsNullOrWhiteSpace(reservationCode))
									{
										textInputEditTextairbnbCode.Text = reservationCode;
										if (IsFormValid() && InitializeLocationManager() && CheckGPSPermission())
										{
											RequestLocationUpdates();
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
				}
			}
		}

		public void LocationUpdate(Android.Locations.Location location)
		{
			if (locationFound != null && !locationFound.GetAndSet(true))
			{
				//Do not retrieve any location updates if location is found
				ClearNetworkLocationListener();
				ClearGPSLocationListener();
				ClearFusedLocationListener();

				this.Location = location;

				//Verify the Reservation
				this.verifyReservationTask = new VerifyReservationTask(this, this.textInputEditTextairbnbCode.Text.Trim(), (this.Activity.Application as HotelApplication)?.InstallationId);
				this.verifyReservationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
		}

		public void HandleVerifyReservationResult(bool validReservationCode, string message)
		{
			locationFound.Set(false);

			progressBarAirbnbSubmitProgress.Visibility = ViewStates.Gone;

			if (!string.IsNullOrEmpty(message))
			{
				UIHelper.ShowSnackBar(this.Activity, message, Snackbar.LengthLong);
			}
			else
			{
				if (!validReservationCode)
				{
					UIHelper.ShowSnackBar(this.Activity, "Invalid Reservation Code", Snackbar.LengthLong);
				}
				else
				{
					textInputEditTextairbnbCode.Text = string.Empty;
					UIHelper.ShowAlert(this.Activity, this.GetString(Resource.String.general_thank_you_message));
					//Hide the keyboard!
					var imm = (Android.Views.InputMethods.InputMethodManager)(this.Activity).GetSystemService(Context.InputMethodService);
					imm.HideSoftInputFromWindow(base.View.WindowToken, Android.Views.InputMethods.HideSoftInputFlags.None);

					//Set the UI
					LogOutButton.Visibility = ViewStates.Visible;
					EplanatoryTextView.Text = GetString(Resource.String.verify_reservation_already_verified);
					VerifyReservationCardView.Visibility = ViewStates.Gone;

					//Find address and send the mail
					var getAddressAndEmailTask = new GetAddressAndSendEmailTask(this, this.Location, this.textInputEditTextairbnbCode.Text.Trim(), (this.Activity.Application as HotelApplication).InstallationId);
					getAddressAndEmailTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
				}

				(this.Activity as MainActivity)?.UpdateMenuForPartner();
			}
		}

		public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Permission[] grantResults)
		{
			base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
			if (requestCode == Resources.GetInteger(Resource.Integer.MY_PERMISSIONS_REQUEST_ACCESS_LOCATION))
			{
				if (grantResults.Any() && grantResults[0] == Permission.Granted)
				{
					RequestLocationUpdates();
				}
				else
				{
					UIHelper.ShowSnackBar(this.Activity, GetString(Resource.String.no_gps_permission_message), Snackbar.LengthLong);
				}
			}
		}

		public override void OnStop()
		{
			DisposeSubscriptions();
			if (progressBarAirbnbSubmitProgress != null)
				progressBarAirbnbSubmitProgress.Visibility = ViewStates.Gone;

			base.OnStop();
		}

		public override void OnResume()
		{
			Init();
			base.OnResume();
		}

		private bool InitializeLocationManager()
		{
			if (locationManager == null)
			{
				locationManager = this.Activity.GetSystemService(Context.LocationService) as LocationManager;
			}

			if (locationManager != null)
			{
				if (!locationManager.IsProviderEnabled(LocationManager.GpsProvider))
				{
					UIHelper.ShowSnackBar(this.Activity, GetString(Resource.String.no_gps_message), Snackbar.LengthLong);
					return false;
				}
			}
			else
			{
				return false;
			}

			return true;
		}

		private void RequestLocationUpdates()
		{
			progressBarAirbnbSubmitProgress.Visibility = ViewStates.Visible;

			ClearNetworkLocationListener();
			ClearGPSLocationListener();
			ClearFusedLocationListener();

			//NetworkLocation Listener
			networkLocationListener = new NetworkLocationListener(this);
			locationManager?.RequestLocationUpdates(LocationManager.NetworkProvider, 0, 0f, networkLocationListener);

			//GPS Location Listener
			gpsLocationListener = new GPSLocationListener(this);
			locationManager?.RequestLocationUpdates(LocationManager.GpsProvider, 0, 0f, gpsLocationListener);

			////Google API-Fused Location API
			var apiAvailability = GoogleApiAvailability.Instance;
			var resultCode = apiAvailability.IsGooglePlayServicesAvailable(this.Activity);
			if (resultCode == ConnectionResult.Success)
			{
				this.getFusedLocationTask = new GetFusedLocationTask(this);
				this.getFusedLocationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
		}

		private bool CheckGPSPermission()
		{
			if (this.Activity.CheckSelfPermission(Manifest.Permission.AccessFineLocation) != Permission.Granted)
			{
				this.RequestPermissions(new[] { Manifest.Permission.AccessFineLocation }, Resources.GetInteger(Resource.Integer.MY_PERMISSIONS_REQUEST_ACCESS_LOCATION));
				return false;
			}
			return true;
		}

		private void ClearNetworkLocationListener()
		{
			if (networkLocationListener != null)
			{
				locationManager?.RemoveUpdates(networkLocationListener);
			}
		}

		private void ClearGPSLocationListener()
		{
			if (gpsLocationListener != null)
			{
				locationManager?.RemoveUpdates(gpsLocationListener);
			}
		}

		private void ClearFusedLocationListener()
		{
			this.getFusedLocationTask?.Cancel(true);
			this.getFusedLocationTask = null;
		}

		private bool IsFormValid()
		{
			return !string.IsNullOrEmpty(textInputEditTextairbnbCode.Text);
		}

		public void DisposeSubscriptions()
		{
			ClearNetworkLocationListener();
			ClearGPSLocationListener();
			ClearFusedLocationListener();

			locationManager = null;

			locationFound?.Dispose();
			locationFound = null;

			submitClickObservable?.Dispose();
			qrCodeClickObservable?.Dispose();
			logOutClickObservable?.Dispose();

			verifyReservationTask?.Cancel(true);
			verifyReservationTask = null;

			this.Location = null;
		}

		private class VerifyReservationTask : AsyncTask
		{
			private WeakReference<VerifyReservationFragment> weekVerifyReservationFragment;
			private AuthorizationModel authorizationModel;
			private bool validReservationCodeResult = false;
			private string reservationCode = null;
			private string installationId = null;
			private string message = null;

			public VerifyReservationTask(VerifyReservationFragment verifyReservationActivity, string code, string installid)
			{
				this.weekVerifyReservationFragment = new WeakReference<VerifyReservationFragment>(verifyReservationActivity);
				this.reservationCode = code;
				this.installationId = installid;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				VerifyReservationFragment verifyReservationFragment;
				this.weekVerifyReservationFragment.TryGetTarget(out verifyReservationFragment);
				if (verifyReservationFragment != null)
				{
					var httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
					Task<HttpResponseMessage> getValidReservationCode = httpClient.GetAsync($"https://ilianthoshouses.com/VerifyReservation/{this.reservationCode}/{this.installationId}");

					Func<Task> ValidReservationCode = async () =>
					{
						var resultsresponse = await getValidReservationCode;
						var jsonResponse = resultsresponse.Content.ReadAsStringAsync().Result;
						if (!string.IsNullOrEmpty(jsonResponse))
						{
							this.authorizationModel = Newtonsoft.Json.JsonConvert.DeserializeObject<AuthorizationModel>(jsonResponse);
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
				this.weekVerifyReservationFragment.TryGetTarget(out var verifyReservationFragment);
				verifyReservationFragment?.HandleVerifyReservationResult(this.validReservationCodeResult, this.message);
			}
		}

		private class GetAddressAndSendEmailTask : AsyncTask
		{
			private WeakReference<VerifyReservationFragment> weekVerifyReservationFragment;
			private Android.Locations.Location currentLocation;
			private AuthorizationModel authorizationModel;
			private bool mailresult = false;
			private bool validReservationCodeResult = false;
			private string reservationCode = null;
			private string installationId = null;

			public GetAddressAndSendEmailTask(VerifyReservationFragment verifyReservationActivity, Android.Locations.Location currentLocation, string code, string installid)
			{
				this.weekVerifyReservationFragment = new WeakReference<VerifyReservationFragment>(verifyReservationActivity);
				this.currentLocation = currentLocation;
				this.reservationCode = code;
				this.installationId = installid;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				VerifyReservationFragment verifyReservationFragment;
				this.weekVerifyReservationFragment.TryGetTarget(out verifyReservationFragment);
				if (verifyReservationFragment != null)
				{
					var httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					//Evaluate the address
					var evaluatedAddress = "";

					Func<Task> getAddress = async () =>
					{
						try
						{
							var addresses = await Xamarin.Essentials.Geocoding.GetPlacemarksAsync(this.currentLocation.Latitude, this.currentLocation.Longitude);
							var mostProbableAddress = addresses?.FirstOrDefault();
							if (mostProbableAddress != null)
							{
								var firstPart = mostProbableAddress.Thoroughfare == mostProbableAddress.FeatureName ?
									mostProbableAddress.Thoroughfare
									: $"{mostProbableAddress.Thoroughfare} {mostProbableAddress.FeatureName}";

								evaluatedAddress = $"{firstPart} - {mostProbableAddress.Locality}";
							}
						}
						catch (Java.Lang.Exception)
						{

						}
					};

					getAddress().Wait();

					var appCenterInstallId = (verifyReservationFragment.Activity.Application as HotelApplication).InstallationId;

					//Send the email
					var appCenterIntallIdString = String.Format(" App Center Install Id: {0} ", appCenterInstallId);
					var reservationCodeString = string.Format(" ReservationCode:{0}-", this.reservationCode);
					var coordinatesString = string.Format(" (Coordinates:{0},{1})-", this.currentLocation.Latitude, this.currentLocation.Longitude);
					var addressString = string.Format(" Address:{0}", evaluatedAddress);
					var jsonContent = verifyReservationFragment.Activity.GetString(Resource.String.email_template, appCenterIntallIdString + reservationCodeString + coordinatesString + addressString);
					var sendgridAPIKEY = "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";
					var requestContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");


					httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sendgridAPIKEY);
					Task<HttpResponseMessage> sendMailTask = httpClient.PostAsync("https://api.sendgrid.com/v3/mail/send", requestContent);

					Func<Task> sendEmail = async () =>
					{
						try
						{
							var resultsresponse = await sendMailTask;
							if (resultsresponse.StatusCode == System.Net.HttpStatusCode.Accepted)
							{
								this.mailresult = true;
							}
							else
							{
								this.mailresult = false;
							}
						}
						catch (System.Exception)
						{
							this.mailresult = false;
						}
					};

					sendEmail().Wait();
				}

				return null;
			}
		}
	}
}