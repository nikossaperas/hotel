using System;
using System.Collections.Generic;
using System.Linq;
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
using Framework.Common;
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
		private PendingIntent CancelPendingIntent { get; set; }
		private NumberPicker NumberPicker { get; set; }
		private ProgressBar StartProgressBar { get; set; }
		private Button StartButton { get; set; }
		private RelativeLayout ParentRelativeLayout { get; set; }
		private TextView InProgressTextView { get; set; }

		private static int AutoCancelAfterMinutes = 1440;//24 hours (1440 minutes)

		public static string InProgressKey = "InProgressKey";
		public static string BaggageRequestKey = "BaggageRequestKey";
		public static string RoomNumber = "RoomNumber";

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			Platform.Init(this, savedInstanceState);
			SetContentView(Resource.Layout.activity_main);

			Android.Support.V7.Widget.Toolbar toolbar = FindViewById<Android.Support.V7.Widget.Toolbar>(Resource.Id.toolbar);
			SetSupportActionBar(toolbar);

			InProgressTextView = FindViewById<TextView>(Resource.Id.content_inprogress_text_view);

			ParentRelativeLayout = FindViewById<RelativeLayout>(Resource.Id.content_main_relative_layout);

			StartButton = FindViewById<Button>(Resource.Id.content_main_start_button);
			StartButton.Click += async (sender, args) =>
			{
				await StartButtonOnClick(sender, args);
			};

			StartProgressBar = FindViewById<ProgressBar>(Resource.Id.content_main_start_progress);

			NumberPicker = FindViewById<NumberPicker>(Resource.Id.content_room_number_number_picker);
			NumberPicker.MaxValue = Constants.HotelRoomNumbers;
			NumberPicker.MinValue = 0;

			List<string> displayedValues = new List<string> { "Please Select" };
			displayedValues.AddRange(Enumerable.Range(1, Constants.HotelRoomNumbers).Select(i => i.ToString()));

			NumberPicker.SetDisplayedValues(displayedValues.ToArray());

			MainThread.BeginInvokeOnMainThread(async () => { await Geolocation.GetLastKnownLocationAsync(); });
		}

		protected override void OnResume()
		{
			base.OnResume();
			Init();
		}

		private void Init()
		{
			StartProgressBar.Visibility = ViewStates.Gone;

			Task.Run(async () =>
			{
				bool inProgress = this.Intent?.GetBooleanExtra("InProgress", false) ?? false;
				string roomNumber = await SecureStorage.GetAsync(RoomNumber);
				
				await MainThread.InvokeOnMainThreadAsync(() =>
				{
					StartButton.Text = inProgress ? "Cancel" : "Start";

					if (inProgress)
					{
						if (!string.IsNullOrEmpty(roomNumber))
						{
							MainThread.BeginInvokeOnMainThread(() =>
							{
								NumberPicker.Value = int.Parse(roomNumber);
							});
						}

						MainThread.BeginInvokeOnMainThread(() =>
						{
							InProgressTextView.Visibility = ViewStates.Visible;
						});
					}
					else
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							InProgressTextView.Visibility = ViewStates.Gone;
						});
					}
				});
			});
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

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();

			string inprogressKey = SecureStorage.GetAsync(InProgressKey).Result;

			bool inProgress = !string.IsNullOrEmpty(inprogressKey);

			existingExtras.PutBoolean("InProgress", inProgress);

			this.Intent.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		private async Task Cancel()
		{
			AlarmManager alarmManager = this.GetSystemService(Context.AlarmService).JavaCast<AlarmManager>();

			if (this.BackgroundBroadcastReceiverPendingIntent != null)
				alarmManager.Cancel(BackgroundBroadcastReceiverPendingIntent);
			
			if (this.CancelPendingIntent != null)
				alarmManager.Cancel(CancelPendingIntent);

			await SecureStorage.SetAsync(InProgressKey, string.Empty);
			await SecureStorage.SetAsync(BaggageRequestKey, string.Empty);
		}

		private async Task StartButtonOnClick(object sender, EventArgs eventArgs)
		{
			View view = (View)sender;

			if (!IsLocationEnabled())
			{
				Snackbar.Make(view, "Please Enable Location", Snackbar.LengthLong).Show();
				return;
			}

			bool isRunning = !string.IsNullOrEmpty(await SecureStorage.GetAsync(InProgressKey));
			if (isRunning)
			{
				await Cancel();
				StartButton.Text = "Start";
				InProgressTextView.Visibility = ViewStates.Gone;
				NumberPicker.Value = 0;
			}
			else
			{
				try
				{
					int roomNumber = NumberPicker.Value;

					if (roomNumber == 0)
						return;

					this.StartProgressBar.Visibility = ViewStates.Visible;

					//Check if there is baggage Request made today
					BaggageRequest baggageRequest = await PostAsync<BaggageRequest>(
						$"http://{Constants.ApplicationDomain}/GetLatestAcceptedBaggageRequestsForRoomNumber",
						JsonConvert.SerializeObject(new BaggageRequest { RoomNumber = roomNumber }));

					if (baggageRequest == null)
					{
						Snackbar.Make(ParentRelativeLayout, "No Baggage Request found for today for that room number", Snackbar.LengthLong).Show();
						this.StartProgressBar.Visibility = ViewStates.Gone;
					}
					else
					{
						//Create the in progress Request
						string inprogressKey = await PostAsync<string>(
							$"http://{Constants.ApplicationDomain}/CreateInProgressBaggageRequest",
							JsonConvert.SerializeObject(new InProgressBaggageRequest { BaggageLat = string.Empty, BaggageLng = string.Empty, BaggageRequestKey = baggageRequest.Key }), deserialze: false);

						if (string.IsNullOrEmpty(inprogressKey))
						{
							Snackbar.Make(ParentRelativeLayout, "An error occured", Snackbar.LengthLong);
							StartProgressBar.Visibility = ViewStates.Gone;
							return;
						}

						await Cancel();

						await SecureStorage.SetAsync(InProgressKey, inprogressKey);
						await SecureStorage.SetAsync(BaggageRequestKey, baggageRequest.Key);
						await SecureStorage.SetAsync(RoomNumber, roomNumber.ToString());

						Intent intentAlarm = new Intent(this, typeof(BackgroundBroadcastReceiver));
						AlarmManager alarmManager = this.GetSystemService(Context.AlarmService).JavaCast<AlarmManager>();

						this.BackgroundBroadcastReceiverPendingIntent = PendingIntent.GetBroadcast(this, 1, intentAlarm, PendingIntentFlags.UpdateCurrent);

						alarmManager.SetRepeating(AlarmType.ElapsedRealtime, // Works even application\phone screen goes off
							SystemClock.ElapsedRealtime() + 5 * 1000, // When to start (right now here)
							1000, //1 min Receiving interval. Set your value here in milliseconds.
							this.BackgroundBroadcastReceiverPendingIntent);

						//Set the auto Cancel Alarm
						Intent cancellationIntent = new Intent(this, typeof(CancelAlarmBroadcastReceiver));
						cancellationIntent.PutExtra("key", this.BackgroundBroadcastReceiverPendingIntent);
						CancelPendingIntent = PendingIntent.GetBroadcast(this, 0, cancellationIntent, PendingIntentFlags.UpdateCurrent);

						//DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
						//TimeSpan time = DateTime.UtcNow.AddMinutes(AutoCancelAfterMinutes).Subtract(epoch);

						int secs = (AutoCancelAfterMinutes * 60);//minutes to secs
						long time = SystemClock.ElapsedRealtime() + (secs * 1000);

						alarmManager.Set(AlarmType.ElapsedRealtimeWakeup, time, CancelPendingIntent);

						StartProgressBar.Visibility = ViewStates.Gone;
						InProgressTextView.Visibility = ViewStates.Visible;
						StartButton.Text = "Cancel";
					}
				}
				catch (Exception)
				{
					Snackbar.Make(ParentRelativeLayout, "An error occured", Snackbar.LengthLong);
					StartProgressBar.Visibility = ViewStates.Gone;
				}
			}
		}

		public async Task<T> PostAsync<T>(string url, string jsonValue, bool deserialze = true)
		{
			try
			{
				HttpRequestMessage request = new HttpRequestMessage(new HttpMethod("POST"), url)
				{
					Content = new StringContent(jsonValue, Encoding.UTF8, "application/json")
				};

				HttpResponseMessage response = await (new HttpClient()).SendAsync(request);
				string responseObject = await response.Content.ReadAsStringAsync();

				return deserialze ? JsonConvert.DeserializeObject<T>(responseObject) : (T)(object)responseObject;
			}
			catch (Exception)
			{
				//POST ERROR! 
				return default(T);
			}
		}

		public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
		{
			Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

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
			//will be executed periodically
			Task.Run(async () =>
			{
				await GetLastKnownLocationAndPost();
			});
		}

		public async Task GetLastKnownLocationAndPost()
		{
			string locationRetrievingErrorMessage = null;
			try
			{
				CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
				cancellationTokenSource.CancelAfter(TimeSpan.FromMinutes(5));

				Task<Location> location1Task =  Geolocation.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Lowest), cancellationTokenSource.Token);
				Task<Location> location2Task =  Geolocation.GetLastKnownLocationAsync();
				
				await Task.WhenAny(location1Task, location2Task);

				Location location = null;
				if (location1Task.IsCompleted || location1Task.IsCanceled)
					location = await location1Task;
				if (location2Task.IsCompleted || location2Task.IsCanceled)
				    location = await location2Task;
				
				if (location != null)
				{
					InProgressBaggageRequest baggageRequestUpdate = new InProgressBaggageRequest
					{
						Key = await SecureStorage.GetAsync(MainActivity.InProgressKey),
						BaggageRequestKey = await SecureStorage.GetAsync(MainActivity.BaggageRequestKey),
						BaggageLat = location.Latitude.ToString(),
						BaggageLng = location.Longitude.ToString()
					};

					string jsonValue = JsonConvert.SerializeObject(baggageRequestUpdate);

					await PostAsync($"http://{Constants.ApplicationDomain}/UpdateInProgressBaggageRequest", jsonValue);
				}
			}
			catch (FeatureNotSupportedException fnsEx)
			{
				// Handle not supported on device exception
				locationRetrievingErrorMessage = fnsEx.Message;
			}
			catch (FeatureNotEnabledException fneEx)
			{
				// Handle not enabled on device exception
				locationRetrievingErrorMessage = fneEx.Message;
			}
			catch (PermissionException pEx)
			{
				// Handle permission exception
				locationRetrievingErrorMessage = pEx.Message;
			}
			catch (Exception ex)
			{
				// Unable to get location
				locationRetrievingErrorMessage = ex.Message;
			}

			if (!string.IsNullOrEmpty(locationRetrievingErrorMessage))
			{
				await PostAsync($"http://{Constants.ApplicationDomain}/HotelServices/Error",
					JsonConvert.SerializeObject(new ApiError { Message = locationRetrievingErrorMessage }));
			}
		}

		public async Task<string> PostAsync(string url, string jsonValue)
		{
			try
			{
				HttpRequestMessage request = new HttpRequestMessage(new HttpMethod("POST"), url)
				{
					Content = new StringContent(jsonValue, Encoding.UTF8, "application/json")
				};

				HttpResponseMessage response = await (new HttpClient()).SendAsync(request);
				return await response.Content.ReadAsStringAsync();
			}
			catch (Exception)
			{
				//POST ERROR! 
				return null;
			}
		}
	}

	[BroadcastReceiver]
	public class CancelAlarmBroadcastReceiver : BroadcastReceiver
	{
		public override void OnReceive(Context context, Intent intent)
		{
			if (intent.GetParcelableExtra("key") is PendingIntent pendingIntent)
			{
				AlarmManager am = (AlarmManager)context.GetSystemService(Context.AlarmService);
				am.Cancel(pendingIntent);

				Task.Run(async () =>
				{
					await SecureStorage.SetAsync(MainActivity.InProgressKey, string.Empty);
					await SecureStorage.SetAsync(MainActivity.BaggageRequestKey, string.Empty);
					await SecureStorage.SetAsync(MainActivity.RoomNumber, string.Empty);
				});
			}
		}
	}
}
