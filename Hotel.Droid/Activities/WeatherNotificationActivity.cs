using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Android.App;
using Android.Content.PM;
using Android.Gms.Maps;
using Android.Gms.Maps.Model;
using Android.Graphics;
using Android.OS;
using Android.Util;
using Android.Views;
using Android.Widget;
using AndroidX.ConstraintLayout.Widget;
using Hotel.Droid.CustomViews;
using Hotel.Droid.Helpers;
using Microcharts;
using Microcharts.Droid;
using SkiaSharp;
using Framework.Common;
using Microsoft.AppCenter.Crashes;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class WeatherNotificationActivity : AbstractActivity, IOnMapReadyCallback
	{
		private CustomMapFragment mapFragment;
		private GoogleMap mMap;
		private string notificationId;
		private string notificationMessage;
		private string notificationData;
		private List<Tuple<string, LatLng>> suggestedBeaches;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_weather_notification);
			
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

			titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, "Weather Notification");
			this.SupportActionBar.CustomView = titleBarView;

		}

		private void Init()
		{
			if (!string.IsNullOrEmpty(this.Intent?.GetStringExtra("NotificationId")))
			{
				this.notificationId = this.Intent.GetStringExtra("NotificationId");
				this.notificationMessage = this.Intent.GetStringExtra("NotificationMessage");
				this.notificationData = this.Intent.GetStringExtra("NotificationData");
			}
			else
			{
				Finish();
			}

			mapFragment = SupportFragmentManager.FindFragmentById(Resource.Id.activity_weather_notification_map_container) as CustomMapFragment;
			mapFragment?.mTouchView?.SetTouchListener(new MapTouchListener(this));

			if (mMap == null)
			{
				mapFragment?.GetMapAsync(this);
			}

			GetSuggestedBeaches();

			string beach1 = this.suggestedBeaches.ElementAt(0).Item1;
			string beach2 = this.suggestedBeaches.ElementAt(1).Item1;
			string beach3 = this.suggestedBeaches.ElementAt(2).Item1;

			string beachesMessage = $"{beach1}, {beach2} and {beach3} are the best choices for today.";

			TextView messageTextView = this.FindViewById<TextView>(Resource.Id.textview_activity_weather_notification_message);
			if (messageTextView != null)
				messageTextView.Text = this.notificationMessage + beachesMessage;

			SetWeekTemperaturesChart();
		}

		private List<Tuple<string, LatLng>> GetSuggestedBeaches()
		{
			if (this.suggestedBeaches == null)
			{
				string windDirection = GetWindDirection();
				suggestedBeaches = GetSuggestedBeachesBasedOnWind(windDirection);
			}

			return this.suggestedBeaches;
		}

		private void SetWeekTemperaturesChart()
		{
			if (string.IsNullOrEmpty(this.notificationData))
				return;

			string[] dataItems = this.notificationData.Split("$", StringSplitOptions.RemoveEmptyEntries);

			if (dataItems.Length != 3)
				return;

			List<string> weekTemperatures = (dataItems[0]).Split('-', StringSplitOptions.RemoveEmptyEntries).ToList();
			if (weekTemperatures.Count != 6)
				return;

			string notificationDate = dataItems[2];

			if (string.IsNullOrEmpty(notificationDate))
				return;

			List<ChartEntry> temperaturesEntries = new List<ChartEntry>();


			DateTime.TryParseExact(notificationDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime weekDayDateTime);

			string dayOfWeek = weekDayDateTime.DayOfWeek.ToString();

			int MaxTemperature = weekTemperatures.Select(int.Parse).Max();

			foreach (string dayTemperature in weekTemperatures)
			{
				ChartEntry chartEntry = new ChartEntry(float.Parse(dayTemperature))
				{
					Label = dayOfWeek,
					ValueLabel = dayTemperature + "°C",
					Color = dayTemperature != MaxTemperature.ToString() ? SKColor.Parse("#1B3147") : SKColor.Parse("#990000")
				};
				temperaturesEntries.Add(chartEntry);

				weekDayDateTime = weekDayDateTime.AddDays(1);
				dayOfWeek = weekDayDateTime.DayOfWeek.ToString();
			}

			ChartView chartView = new ChartView(this)
			{
				Chart = new LineChart() { Entries = temperaturesEntries },
				Id = View.GenerateViewId(),

			};

			if (Resources != null)
			{
				try
				{
				  Color backgroundColorHex = Color.ParseColor("#"+(GetColor(Resource.Color.colorBackground)).ToString("X"));
				  chartView.SetBackgroundColor(backgroundColorHex);
				}
				catch(Exception ex)
				{
					Crashes.TrackError(ex);
				}				
			}

			//https://github.com/dotnet-ad/Microcharts/issues/2
			//Get platform dependent label chart size
			DisplayMetrics displayMetrics = Application.Context.Resources?.DisplayMetrics;
			if (displayMetrics != null)
			{
				float size = TypedValue.ApplyDimension(ComplexUnitType.Sp, 14, displayMetrics);
				chartView.Chart.LabelTextSize = size;
			}
				
			chartView.Chart.BackgroundColor = SKColor.Parse("#fffff5");

			ConstraintLayout chartViewWrapper = this.FindViewById<ConstraintLayout>(Resource.Id.constraintlayout_activity_weather_week_temperature);
			chartViewWrapper?.AddView(chartView);
			ConstraintSet set = new ConstraintSet();
			set.Clone(chartViewWrapper);
			set.Connect(chartView.Id, ConstraintSet.Left, ConstraintSet.ParentId, ConstraintSet.Left);
			set.Connect(chartView.Id, ConstraintSet.Right, ConstraintSet.ParentId, ConstraintSet.Right);
			set.Connect(chartView.Id, ConstraintSet.Top, ConstraintSet.ParentId, ConstraintSet.Top);
			set.Connect(chartView.Id, ConstraintSet.Bottom, ConstraintSet.ParentId, ConstraintSet.Bottom);
			set.ApplyTo(chartViewWrapper);
		}

		public void OnMapReady(GoogleMap googleMap)
		{
			googleMap.MapType = GoogleMap.MapTypeNormal;
			mMap = googleMap;


			LatLng location = new LatLng(Constants.HotelLatitude, Constants.HotelLongitude);

			MarkerOptions markerOpt1 = new MarkerOptions();
			markerOpt1.SetPosition(location);
			markerOpt1.SetTitle(Constants.HotelName);
			mMap.AddMarker(markerOpt1);

			CameraPosition.Builder builder = CameraPosition.InvokeBuilder();
			builder.Target(location);
			builder.Zoom(11);
			builder.Tilt(65);

			CameraPosition cameraPosition = builder.Build();
			CameraUpdate cameraUpdate = CameraUpdateFactory.NewCameraPosition(cameraPosition);
			mMap.MoveCamera(cameraUpdate);

			SetMarkersOnMap();
		}

		private void SetMarkersOnMap()
		{
			GetSuggestedBeaches();

			foreach (Tuple<string, LatLng> suggestedBeach in this.suggestedBeaches)
			{
				MarkerOptions suggestedBeachMarker = new MarkerOptions();
				suggestedBeachMarker.SetPosition(suggestedBeach.Item2);
				suggestedBeachMarker.SetTitle(suggestedBeach.Item1);
				suggestedBeachMarker.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
				mMap.AddMarker(suggestedBeachMarker);
			}
		}

		private string GetWindDirection()
		{
			if (string.IsNullOrEmpty(this.notificationData))
				return null;

			string[] dataItems = this.notificationData.Split("$", StringSplitOptions.RemoveEmptyEntries);

			if (dataItems.Length != 3)
				return null;

			string windDirection = dataItems[1];

			return windDirection;
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutString("NotificationId", this.notificationId);
			existingExtras.PutString("NotificationMessage", this.notificationMessage);
			existingExtras.PutString("NotificationData", this.notificationData);
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		private void DisposeSubscriptions()
		{

		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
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

		private List<Tuple<string, LatLng>> GetSuggestedBeachesBasedOnWind(string windDirection)
		{

			Tuple<string, LatLng> Ornos = new Tuple<string, LatLng>("Ornos", new LatLng(37.422635, 25.323263));
			Tuple<string, LatLng> Kapari = new Tuple<string, LatLng>("Kapari", new LatLng(37.425532, 25.304773));
			Tuple<string, LatLng> AGiannisDiakoftis = new Tuple<string, LatLng>("A. Giannis Diakoftis", new LatLng(37.422818, 25.308957));
			Tuple<string, LatLng> Psarou = new Tuple<string, LatLng>("Psarou", new LatLng(37.415690, 25.337898));
			Tuple<string, LatLng> MegaliAmos = new Tuple<string, LatLng>("Megali Amos", new LatLng(37.438852, 25.326494));
			Tuple<string, LatLng> AgiosStefanos = new Tuple<string, LatLng>("Agios Stefanos", new LatLng(37.469227, 25.318576));
			Tuple<string, LatLng> AgiosSostis = new Tuple<string, LatLng>("Agios Sostis", new LatLng(37.484061, 25.359556));
			Tuple<string, LatLng> Panormos = new Tuple<string, LatLng>("Panormos", new LatLng(37.474185, 25.362120));
			Tuple<string, LatLng> Ftelia = new Tuple<string, LatLng>("Ftelia", new LatLng(37.461225, 25.376454));
			Tuple<string, LatLng> Fokos = new Tuple<string, LatLng>("Fokos", new LatLng(37.480452, 25.410679));
			Tuple<string, LatLng> Frangias = new Tuple<string, LatLng>("Frangias", new LatLng(37.446115, 25.450634));
			Tuple<string, LatLng> Lia = new Tuple<string, LatLng>("Lia", new LatLng(37.444906, 25.436386));
			Tuple<string, LatLng> Kalafatis = new Tuple<string, LatLng>("Kalafatis", new LatLng(37.441770, 25.421774));
			Tuple<string, LatLng> KaloLivadi = new Tuple<string, LatLng>("Kalo Livadi", new LatLng(37.433505, 25.405350));
			Tuple<string, LatLng> Elia = new Tuple<string, LatLng>("Elia", new LatLng(37.422585, 25.390263));
			Tuple<string, LatLng> Agrari = new Tuple<string, LatLng>("Agrari", new LatLng(37.420993, 25.382809));
			Tuple<string, LatLng> SuperParadise = new Tuple<string, LatLng>("Super Paradise", new LatLng(37.414779, 25.368547));
			Tuple<string, LatLng> Paradise = new Tuple<string, LatLng>("Paradise", new LatLng(37.410201, 25.356387));
			Tuple<string, LatLng> Paraga = new Tuple<string, LatLng>("Paraga", new LatLng(37.407674, 25.349070));
			Tuple<string, LatLng> AgiaAnna = new Tuple<string, LatLng>("Agia Anna", new LatLng(37.408860, 25.348148));
			Tuple<string, LatLng> PlatisGialos = new Tuple<string, LatLng>("Platis Gialos", new LatLng(37.413860, 25.344924));
			Tuple<string, LatLng> Merhia = new Tuple<string, LatLng>("Merhia", new LatLng(37.471210, 25.428724));
			Tuple<string, LatLng> Tigani = new Tuple<string, LatLng>("Tigani", new LatLng(37.460954, 25.460574));
			Tuple<string, LatLng> Korfos = new Tuple<string, LatLng>("Korfos", new LatLng(37.426554, 25.322083));
			Tuple<string, LatLng> Houlakia = new Tuple<string, LatLng>("Houlakia", new LatLng(37.474092, 25.313221));

			List<Tuple<string, LatLng>> NorthBeaches = new List<Tuple<string, LatLng>>();
			NorthBeaches.Add(Ornos);
			NorthBeaches.Add(Psarou);
			NorthBeaches.Add(PlatisGialos);
			NorthBeaches.Add(Paraga);
			NorthBeaches.Add(Paradise);
			NorthBeaches.Add(SuperParadise);
			NorthBeaches.Add(Agrari);
			NorthBeaches.Add(Elia);
			NorthBeaches.Add(Kalafatis);
			NorthBeaches.Add(AgiaAnna);
			NorthBeaches.Add(KaloLivadi);

			List<Tuple<string, LatLng>> NorthNorthWestBeaches = new List<Tuple<string, LatLng>>();
			NorthNorthWestBeaches.Add(Panormos);
			NorthNorthWestBeaches.Add(AgiosSostis);
			NorthNorthWestBeaches.Add(Ornos);
			NorthNorthWestBeaches.Add(AGiannisDiakoftis);
			NorthNorthWestBeaches.Add(PlatisGialos);
			NorthNorthWestBeaches.Add(KaloLivadi);
			NorthNorthWestBeaches.Add(Kalafatis);
			NorthNorthWestBeaches.Add(Elia);
			NorthNorthWestBeaches.Add(Lia);
			NorthNorthWestBeaches.Add(Fokos);
			NorthNorthWestBeaches.Add(Merhia);
			NorthNorthWestBeaches.Add(Paradise);
			NorthNorthWestBeaches.Add(SuperParadise);
			NorthNorthWestBeaches.Add(Agrari);

			List<Tuple<string, LatLng>> WestBeaches = new List<Tuple<string, LatLng>>();
			WestBeaches.Add(Ftelia);
			WestBeaches.Add(Panormos);
			WestBeaches.Add(AgiosSostis);
			WestBeaches.Add(Merhia);
			WestBeaches.Add(Fokos);
			WestBeaches.Add(Tigani);
			WestBeaches.Add(Ornos);
			WestBeaches.Add(Korfos);
			WestBeaches.Add(Kalafatis);
			WestBeaches.Add(Elia);
			WestBeaches.Add(Lia);
			WestBeaches.Add(KaloLivadi);
			WestBeaches.Add(Agrari);
			WestBeaches.Add(PlatisGialos);
			WestBeaches.Add(Paradise);
			WestBeaches.Add(SuperParadise);

			List<Tuple<string, LatLng>> SouthSouthWestBeaches = new List<Tuple<string, LatLng>>();
			SouthSouthWestBeaches.Add(Korfos);
			SouthSouthWestBeaches.Add(MegaliAmos);
			SouthSouthWestBeaches.Add(Ftelia);
			SouthSouthWestBeaches.Add(Panormos);
			SouthSouthWestBeaches.Add(AgiosSostis);
			SouthSouthWestBeaches.Add(Tigani);
			SouthSouthWestBeaches.Add(Lia);

			List<Tuple<string, LatLng>> SouthBeaches = new List<Tuple<string, LatLng>>();
			SouthBeaches.Add(Korfos);
			SouthBeaches.Add(Kapari);
			SouthBeaches.Add(Ftelia);
			SouthBeaches.Add(Panormos);
			SouthBeaches.Add(AgiosSostis);
			SouthBeaches.Add(Fokos);
			SouthBeaches.Add(Merhia);
			SouthBeaches.Add(AGiannisDiakoftis);

			List<Tuple<string, LatLng>> SouthSouthEastBeaches = new List<Tuple<string, LatLng>>();
			SouthSouthEastBeaches.Add(AGiannisDiakoftis);
			SouthSouthEastBeaches.Add(Korfos);
			SouthSouthEastBeaches.Add(Houlakia);
			SouthSouthEastBeaches.Add(Ftelia);
			SouthSouthEastBeaches.Add(Panormos);
			SouthSouthEastBeaches.Add(AgiosSostis);
			SouthSouthEastBeaches.Add(MegaliAmos);

			List<Tuple<string, LatLng>> EastBeaches = new List<Tuple<string, LatLng>>();
			EastBeaches.Add(Kalafatis);
			EastBeaches.Add(Elia);
			EastBeaches.Add(KaloLivadi);
			EastBeaches.Add(PlatisGialos);
			EastBeaches.Add(Psarou);
			EastBeaches.Add(Paraga);
			EastBeaches.Add(Paradise);
			EastBeaches.Add(SuperParadise);
			EastBeaches.Add(Ornos);
			EastBeaches.Add(Kapari);
			EastBeaches.Add(AgiosStefanos);
			EastBeaches.Add(Houlakia);
			EastBeaches.Add(Ftelia);
			EastBeaches.Add(Panormos);
			EastBeaches.Add(AgiosSostis);
			EastBeaches.Add(MegaliAmos);

			List<Tuple<string, LatLng>> NorthNorthEastBeaches = new List<Tuple<string, LatLng>>();
			NorthNorthEastBeaches.Add(AGiannisDiakoftis);
			NorthNorthEastBeaches.Add(Kapari);
			NorthNorthEastBeaches.Add(Ornos);
			NorthNorthEastBeaches.Add(PlatisGialos);
			NorthNorthEastBeaches.Add(Psarou);
			NorthNorthEastBeaches.Add(Paraga);
			NorthNorthEastBeaches.Add(Paradise);
			NorthNorthEastBeaches.Add(SuperParadise);
			NorthNorthEastBeaches.Add(Agrari);
			NorthNorthEastBeaches.Add(Elia);
			NorthNorthEastBeaches.Add(KaloLivadi);
			NorthNorthEastBeaches.Add(Kalafatis);
			NorthNorthEastBeaches.Add(AgiaAnna);
			NorthNorthEastBeaches.Add(Lia);

			Random random = new Random(DateTime.Now.Millisecond);

			List<Tuple<string, LatLng>> result = new List<Tuple<string, LatLng>>();
			switch (windDirection)
			{
				case "n":
					{
						result.AddRange(NorthBeaches.OrderBy(x => random.Next()).Take(3));
						break;
					}
				case "nnw":
					{
						result.AddRange(NorthNorthWestBeaches.OrderBy(x => random.Next()).Take(3));
						break;
					}
				case "nw":
					{
						result.AddRange(NorthNorthWestBeaches.OrderBy(x => random.Next()).Take(3));
						break;
					}
				case "w":
					{
						result.AddRange(WestBeaches.OrderBy(x => random.Next()).Take(3));
						break;
					}
				case "ssw":

					{
						result.AddRange(SouthSouthWestBeaches.OrderBy(x => random.Next()).Take(3));
						break;
					}
				case "sw":

					{
						result.AddRange(SouthSouthWestBeaches.OrderBy(x => random.Next()).Take(3));
						break;
					}
				case "s":

					{
						result.AddRange(SouthBeaches.OrderBy(x => random.Next()).Take(3));
						break;
					}
				case "sse":
					{
						result.AddRange(SouthSouthEastBeaches.OrderBy(x => random.Next()).Take(3));
						break;
					}
				case "se":
					{
						result.AddRange(SouthSouthEastBeaches.OrderBy(x => random.Next()).Take(3));
						break;
					}
				case "e":
					{
						result.AddRange(EastBeaches.OrderBy(x => random.Next()).Take(3));
						break;
					}
				case "nne":
					{
						result.AddRange(NorthNorthEastBeaches.OrderBy(x => random.Next()).Take(3));
						break;
					}
				case "ne":
					{
						result.AddRange(NorthNorthEastBeaches.OrderBy(x => random.Next()).Take(3));
						break;
					}
				default:
					{
						result.AddRange(NorthBeaches.OrderBy(x => random.Next()).Take(1));
						result.AddRange(SouthBeaches.OrderBy(x => random.Next()).Take(1));
						result.AddRange(EastBeaches.OrderBy(x => random.Next()).Take(1));
						break;
					}
			}

			return result;
		}

		public void ScrollViewHandleScrolling(bool start)
		{
			this.mapFragment?.View?.Parent?.RequestDisallowInterceptTouchEvent(start);
		}

		private class MapTouchListener : Java.Lang.Object, View.IOnTouchListener
		{
			private WeakReference<WeatherNotificationActivity> weakWeatherNotificationActivity;

			public MapTouchListener(WeatherNotificationActivity weatherNotificationActivity)
			{
				this.weakWeatherNotificationActivity = new WeakReference<WeatherNotificationActivity>(weatherNotificationActivity);
			}

			public bool OnTouch(View v, MotionEvent e)
			{
				WeatherNotificationActivity activity;
				this.weakWeatherNotificationActivity.TryGetTarget(out activity);
				if (activity != null)
				{
					switch (e.Action)
					{
						case MotionEventActions.Down:
							{
								activity.ScrollViewHandleScrolling(true);
								break;
							}
						case MotionEventActions.Move:
							{
								activity.ScrollViewHandleScrolling(true);
								break;
							}
						case MotionEventActions.Up:
							{
								activity.ScrollViewHandleScrolling(false);
								break;
							}
					}
				}
				return false;
			}
		}
	}
}