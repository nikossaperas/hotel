using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using Android;
using Android.Content;
using Android.Content.PM;
using Android.Gms.Common;
using Android.Locations;
using Android.OS;
using Android.Runtime;
using Android.Support.V7.Widget;
using Android.Views;
using Android.Widget;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Activities;
using Hotel.Droid.Helpers;
using Hotel.Droid.Interfaces;
using Java.Util.Concurrent.Atomic;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;
using Framework.Common;
using Framework.Models;

namespace Hotel.Droid.Fragments
{
	public class VerifyPartnerFragment : Android.Support.V4.App.Fragment, ICurrentLocationListener
	{
		private AppCompatEditText textInputEditTextCode;
		private ProgressBar progressBarSubmitProgress;
		private Button buttonPartnerSubmit;
		private PostPartnerInfoTask postPartnerTask;
		private IDisposable clickObservable;

		private ILocationListener networkLocationListener;
		private ILocationListener gpsLocationListener;
		private GetFusedLocationTask getFusedLocationTask;
		private LocationManager locationManager;
		private AtomicBoolean locationFound;

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_partners, container, false);
		}

		public void Init(bool reset = false)
		{
			if (this.Activity is MainActivity mainActivity)
			{
				if (mainActivity.GetCurrentPage() == DroidPages.VerifyPartner)
                {
					textInputEditTextCode = this.View.FindViewById<AppCompatEditText>(Resource.Id.edit_partners_email);

					progressBarSubmitProgress = this.View.FindViewById<ProgressBar>(Resource.Id.partners_progress);
					
					if (reset)
					{
						textInputEditTextCode.Text = string.Empty;
						progressBarSubmitProgress.Visibility = ViewStates.Gone;
					}

					buttonPartnerSubmit = this.View.FindViewById<Button>(Resource.Id.btn_partners_submit);

					locationFound = new AtomicBoolean(false);

					clickObservable?.Dispose();

					clickObservable = Observable.FromEventPattern(
							handler => buttonPartnerSubmit.Click += handler,
							handler => buttonPartnerSubmit.Click -= handler)
                        .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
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
				}
			}
		}

		public void HandlePartnerSubmit()
		{
            locationFound.Set(false);

            progressBarSubmitProgress.Visibility = ViewStates.Gone;
			
			if (!HotelApplication.Instance.IsPartner)
            {
                UIHelper.ShowSnackBar(this.Activity, "Invalid Partner Code",Snackbar.LengthLong);
			}
			else
			{
				textInputEditTextCode.Text = string.Empty;
				UIHelper.ShowAlert(this.Activity, this.GetString(Resource.String.general_thank_you_message));
				//Hide the keyboard!
				var imm = (Android.Views.InputMethods.InputMethodManager)(this.Activity).GetSystemService(Context.InputMethodService);
				imm.HideSoftInputFromWindow(base.View.WindowToken, Android.Views.InputMethods.HideSoftInputFlags.None);
			}

			(this.Activity as MainActivity)?.UpdateMenuForPartner();
		}

		public override void OnStop()
		{
			DisposeSubscriptions();
			
			if (this.progressBarSubmitProgress != null)
				this.progressBarSubmitProgress.Visibility = ViewStates.Gone;
			
			base.OnStop();
		}

		public override void OnResume()
		{
			Init();
			base.OnResume();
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
					UIHelper.ShowSnackBar(this.Activity, GetString(Resource.String.no_gps_permission_message),Snackbar.LengthLong);
				}
			}
		}

		public void DisposeSubscriptions()
		{
			ClearNetworkLocationListener();
			ClearGPSLocationListener();
			ClearFusedLocationListener();

			locationManager = null;

			locationFound?.Dispose();
			locationFound = null;

			clickObservable?.Dispose();

			postPartnerTask?.Cancel(true);
			postPartnerTask = null;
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
					UIHelper.ShowSnackBar(this.Activity, GetString(Resource.String.no_gps_message),Snackbar.LengthLong);
					return false;
				}
			}
			else
			{
				return false;
			}

			return true;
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

		public void RequestLocationUpdates()
		{
			progressBarSubmitProgress.Visibility = ViewStates.Visible;

			ClearNetworkLocationListener();
			ClearGPSLocationListener();
			ClearFusedLocationListener();

			//NetworkLocation Listener
			networkLocationListener = new Helpers.NetworkLocationListener(this);
			locationManager?.RequestLocationUpdates(LocationManager.NetworkProvider, 0, 0f, networkLocationListener);

			//GPS Location Listener
			gpsLocationListener = new Helpers.GPSLocationListener(this);
			locationManager?.RequestLocationUpdates(LocationManager.GpsProvider, 0, 0f, gpsLocationListener);


			//Google API-Fused Location API
			var apiAvailability = GoogleApiAvailability.Instance;
			var resultCode = apiAvailability.IsGooglePlayServicesAvailable(this.Activity);
			if (resultCode == ConnectionResult.Success)
			{
				this.getFusedLocationTask = new Helpers.GetFusedLocationTask(this);
				this.getFusedLocationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
		}

		public void LocationUpdate(Android.Locations.Location location)
		{
			if (locationFound !=null && !locationFound.GetAndSet(true))
			{
				//Do not retrieve any location updates if location is found
				ClearNetworkLocationListener();
				ClearGPSLocationListener();
				ClearFusedLocationListener();

				//Submit Partner Info
				SubmitPartnerInfo();
			}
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
			return !string.IsNullOrEmpty(textInputEditTextCode.Text);
		}

		private void SubmitPartnerInfo()
		{
			progressBarSubmitProgress.Visibility = ViewStates.Visible;

			this.postPartnerTask = new PostPartnerInfoTask(this, textInputEditTextCode.Text.Trim(), HotelApplication.Instance.InstallationId);
			this.postPartnerTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private class PostPartnerInfoTask : AsyncTask
		{
			private WeakReference<VerifyPartnerFragment> weekPartnersFragment;
			private string partnerCode;
			private AuthorizationModel authorizationModel;
			private string installationId;

			public PostPartnerInfoTask(VerifyPartnerFragment partnersFragment, string code, string installId)
			{
				this.weekPartnersFragment = new WeakReference<VerifyPartnerFragment>(partnersFragment);
				this.partnerCode = code;
				this.installationId = installId;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				try
				{
					var httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
					Task<HttpResponseMessage> getVerifyPartner = httpClient.GetAsync(UIHelper.GetVerifyPartnerUrl(this.partnerCode, this.installationId));

					Func<Task> verifyPartner = async () =>
					{
						var resultsResponse = await getVerifyPartner;
						var jsonResponse = resultsResponse.Content.ReadAsStringAsync().Result;
						if (!string.IsNullOrEmpty(jsonResponse))
						{
							this.authorizationModel = Newtonsoft.Json.JsonConvert.DeserializeObject<AuthorizationModel>(jsonResponse);
						}
					};

					this.weekPartnersFragment.TryGetTarget(out var partnersFragment);
					if (partnersFragment != null)
					{
						verifyPartner().Wait();
						if (this.authorizationModel == null)
						{
							SecureStorage.SetAsync("isPartner", false.ToString()).Wait();
							SecureStorage.SetAsync("Role", string.Empty).Wait();
							HotelApplication.Instance.IsPartner = false;
							HotelApplication.Instance.Role = null;
						}
						else
						{
							SecureStorage.SetAsync("isPartner", true.ToString()).Wait();
							SecureStorage.SetAsync("Role", this.authorizationModel.Role).Wait();
							SecureStorage.SetAsync("ServerAPIToken", this.authorizationModel.ServerAPIToken).Wait();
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
					var messagesDictionary = new Dictionary<string, string>
				    {
					   {"message", "Unable to verify partner:" + this.partnerCode}
				    };
					Crashes.TrackError(ex, messagesDictionary);
				}

				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weekPartnersFragment.TryGetTarget(out var partnersFragment);
				partnersFragment?.HandlePartnerSubmit();
			}
		}
	}
}