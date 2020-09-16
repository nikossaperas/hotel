using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Locations;
using Android.OS;
using Android.Runtime;
using Android.Support.Design.Widget;
using Android.Support.V7.App;
using Android.Views;
using Framework.Models;
using Newtonsoft.Json;
using Xamarin.Essentials;
using Location = Xamarin.Essentials.Location;

namespace BaggageRequests
{
	[Activity(Label = "@string/app_name", Theme = "@style/AppTheme.NoActionBar", MainLauncher = true)]
	public class MainActivity : AppCompatActivity
	{
		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			Xamarin.Essentials.Platform.Init(this, savedInstanceState);
			SetContentView(Resource.Layout.activity_main);

			Android.Support.V7.Widget.Toolbar toolbar = FindViewById<Android.Support.V7.Widget.Toolbar>(Resource.Id.toolbar);
			SetSupportActionBar(toolbar);

			FloatingActionButton fab = FindViewById<FloatingActionButton>(Resource.Id.fab);
			fab.Click += FabOnClick;

			MainThread.BeginInvokeOnMainThread(async () => { await Geolocation.GetLastKnownLocationAsync(); });
		}

		public override bool OnCreateOptionsMenu(IMenu menu)
		{
			MenuInflater.Inflate(Resource.Menu.menu_main, menu);
			return true;
		}

		public override bool OnOptionsItemSelected(IMenuItem item)
		{
			int id = item.ItemId;
			if (id == Resource.Id.action_settings)
			{
				return true;
			}

			return base.OnOptionsItemSelected(item);
		}

		private void FabOnClick(object sender, EventArgs eventArgs)
		{
			View view = (View)sender;

			if (!IsLocationEnabled())
			{
				Snackbar.Make(view, "Please Enable Location", Snackbar.LengthLong).Show();
				return;
			}

			try
			{
				var intentAlarm = new Intent(this, typeof(BackgroundBroadcastReceiver));
				var alarmManager = this.GetSystemService(Context.AlarmService).JavaCast<AlarmManager>();

				alarmManager.SetRepeating(AlarmType.ElapsedRealtime, // Works even application\phone screen goes off
					SystemClock.ElapsedRealtime() + 2 * 1000, // When to start (right now here)
					1000, //2 secs Receiving interval. Set your value here in milliseconds.
					PendingIntent.GetBroadcast(this, 1, intentAlarm, PendingIntentFlags.UpdateCurrent));
			}
			catch (Exception ex)
			{
				var sss = ex;
			}
		}

		public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
		{
			Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

			base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
		}
		private bool IsLocationEnabled()
		{
			if (this.GetSystemService(Context.LocationService) is LocationManager locationManager)
			{
				if (!locationManager.IsProviderEnabled(LocationManager.GpsProvider))
				{
					return false;
				}
			}
			else
			{
				return false;
			}

			return true;
		}
	}

	[BroadcastReceiver]
	public class BackgroundBroadcastReceiver : BroadcastReceiver
	{
		public override void OnReceive(Context context, Intent intent)
		{
			// Your code here that will be executed periodically
			Task.Run(async () => { await GetLastKnownLocation(); });
		}

		public async Task GetLastKnownLocation()
		{
			try
			{
				Location location = await Geolocation.GetLastKnownLocationAsync();

				if (location != null)
				{
					BaggageRequest baggageRequestUpdate = new BaggageRequest
					{
						BaggageLat = location.Latitude.ToString(),
						BaggageLng = location.Longitude.ToString()
					};
					await PostAsync("http://saperasnikos-001-site1.atempurl.com/UpdateStatus/BaggageRequest", JsonConvert.SerializeObject(baggageRequestUpdate));
				}
			}
			catch (FeatureNotSupportedException fnsEx)
			{
				// Handle not supported on device exception
				throw;
			}
			catch (FeatureNotEnabledException fneEx)
			{
				// Handle not enabled on device exception
				throw;
			}
			catch (PermissionException pEx)
			{
				// Handle permission exception
				throw;
			}
			catch (Exception ex)
			{
				// Unable to get location
				throw;
			}
		}

		public async Task PostAsync(string url, string jsonValue)
		{
			try
			{
				var request = new HttpRequestMessage(new HttpMethod("POST"), url)
				{
					Content = new StringContent(jsonValue, Encoding.UTF8, "application/json")
				};

				var resultsResponse = await (new HttpClient()).SendAsync(request);

				if (!(resultsResponse.StatusCode == System.Net.HttpStatusCode.Accepted || resultsResponse.StatusCode == System.Net.HttpStatusCode.OK))
				{
					var ssaas = "exx";
				}
				else
				{
					var ss = "exx";
				}
			}
			catch (Exception ex)
			{
				var ss = ex;
			}
		}
	}
}
