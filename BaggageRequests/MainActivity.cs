using System;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Locations;
using Android.OS;
using Android.Runtime;
using Android.Support.Design.Widget;
using Android.Support.V7.App;
using Android.Views;
using Android.Widget;
using Framework.Models;
using Newtonsoft.Json;
using Xamarin.Essentials;
using Location = Xamarin.Essentials.Location;

namespace BaggageRequests
{
	[Activity(Label = "@string/app_name", Theme = "@style/AppTheme.NoActionBar", MainLauncher = true)]
	public class MainActivity : AppCompatActivity
	{
		private PendingIntent BackgroundBroadcastReceiverPendingIntent { get; set; }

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

		private void CancelClick(object sender,EventArgs eventArgs)
		{
			if (this.BackgroundBroadcastReceiverPendingIntent != null)
			{
				AlarmManager alarmManager = this.GetSystemService(Context.AlarmService).JavaCast<AlarmManager>();
				alarmManager.Cancel(this.BackgroundBroadcastReceiverPendingIntent);
			}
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
				CancelClick(null, null);

				Intent intentAlarm = new Intent(this, typeof(BackgroundBroadcastReceiver));
				AlarmManager alarmManager = this.GetSystemService(Context.AlarmService).JavaCast<AlarmManager>();

				this.BackgroundBroadcastReceiverPendingIntent = PendingIntent.GetBroadcast(this, 1, intentAlarm, PendingIntentFlags.UpdateCurrent);

				alarmManager.SetRepeating(AlarmType.ElapsedRealtime, // Works even application\phone screen goes off
					SystemClock.ElapsedRealtime() + 5 * 1000, // When to start (right now here)
					1000, //1 min Receiving interval. Set your value here in milliseconds.
					this.BackgroundBroadcastReceiverPendingIntent);

				this.FindViewById<TextView>(Resource.Id.content_main_message_text_view).Text += "OK!";
			}
			catch (Exception ex)
			{
				this.FindViewById<TextView>(Resource.Id.content_main_message_text_view).Text = ex.Message;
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
			Task.Run(async () =>
			{
				BaggageRequest baggageRequestUpdate = new BaggageRequest
				{
					Key = "OnReceive!!!!-->"+this.GetHashCode()
				};
				await PostAsync("http://saperasnikos-001-site1.atempurl.com/UpdateStatus/Error", JsonConvert.SerializeObject(baggageRequestUpdate));
				
				await GetLastKnownLocation();
			});
		}

		public async Task GetLastKnownLocation()
		{
			try
			{
				CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
				cancellationTokenSource.CancelAfter(TimeSpan.FromMinutes(5));

				Location location = await Geolocation.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Lowest), cancellationTokenSource.Token);
				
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
			}
			catch (FeatureNotEnabledException fneEx)
			{
				// Handle not enabled on device exception
			}
			catch (PermissionException pEx)
			{
				// Handle permission exception
			}
			catch (Exception ex)
			{
				// Unable to get location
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

				await (new HttpClient()).SendAsync(request);
			}
			catch (Exception ex)
			{
				
			}
		}
	}
}
