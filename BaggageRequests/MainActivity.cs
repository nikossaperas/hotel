using System;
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
using AndroidX.Work;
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
            View view = (View) sender;
			
			if (!IsLocationEnabled())
			{
				Snackbar.Make(view, "Please Enable Location", Snackbar.LengthLong).Show();
				return;
			}

			WorkManager.Instance.CancelAllWorkByTag("LocationUpdaterWorker");
            
            PeriodicWorkRequest locationWorkRequest = PeriodicWorkRequest.Builder.From<LocationUpdaterWorker>(TimeSpan.FromMinutes(3)).AddTag("LocationUpdaterWorker").Build();
            WorkManager.Instance.Enqueue(locationWorkRequest);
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


    public class LocationUpdaterWorker : Worker
    {
	    public LocationUpdaterWorker(Context context, WorkerParameters workerParameters) : base(context, workerParameters)
	    {

	    }
	    public override Result DoWork()
	    {
		    try
		    {
			    Task.Run(async () =>{await GetLastKnownLocation();});
            }
		    catch (Exception ex)
		    {

		    }
		    
		    return Result.InvokeSuccess();
	    }

	    public async Task GetLastKnownLocation()
	    {
			try
			{
				Location location = await Geolocation.GetLastKnownLocationAsync();

				if (location != null)
				{
					Console.WriteLine($"Latitude: {location.Latitude}, Longitude: {location.Longitude}, Altitude: {location.Altitude}");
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
    }
}
