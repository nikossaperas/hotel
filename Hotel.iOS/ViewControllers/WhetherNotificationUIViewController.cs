using CoreGraphics;
using CoreLocation;
using Framework.Common;
using Hotel.iOS.Helpers;
using MapKit;
using Microcharts;
//using Microcharts.iOS;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UIKit;

namespace Hotel.iOS
{
    public partial class WhetherNotificationUIViewController : AbstractViewController
    {
		public string NotificationMessage { get; set; }
		public string NotificationData { get; set; }
		public string NotificationId { get; set; }
		private List<Tuple<string, CLLocationCoordinate2D>> SuggestedBeaches;
		private MKMapView MapView;

		public WhetherNotificationUIViewController (IntPtr handle) : base (handle)
        {
        }

		public override void ViewDidLoad()
		{
			base.ViewDidLoad();
			Initialize();
		}

		private void Initialize()
		{
			//Make the Map Card View
			CardMapUIView.Layer.CornerRadius = 20.0f;
			CardMapUIView.Layer.ShadowColor = UIColor.Gray.CGColor;
			CardMapUIView.Layer.ShadowOffset = new CGSize(width: 0.0, height: 0.0);
			CardMapUIView.Layer.ShadowRadius = 12.0f;
			CardMapUIView.Layer.ShadowOpacity = 0.7f;

			CardMapContainerUIView.Layer.CornerRadius = 20.0f;
			CardMapContainerUIView.Layer.MasksToBounds = true;


			var existingMapView = this.CardMapContainerUIView.Subviews.FirstOrDefault(v => v is MKMapView) as MKMapView;

			if (existingMapView != null)
			{
				existingMapView.RemoveAnnotations();
				existingMapView.Delegate = null;
			}

			MapView = existingMapView ?? new MKMapView(new CGRect(0, 0, UIHelpers.GetStandardImageWidth(), (float)((3.0/4.0)* UIHelpers.GetStandardImageWidth())));
			MapView.LayoutMargins = new UIEdgeInsets(11,11,11,11);
			MapView.SetRegion(new MKCoordinateRegion(new CLLocationCoordinate2D { Latitude = Constants.MykonosCenterLatitude, Longitude = Constants.MykonosCenterLongitude }, new MKCoordinateSpan(0.1, 0.1)), animated: false);
			MapView.Delegate = new MapPinDelegate();

			//Add Hotel annotation
			MapView.AddAnnotations(new MKPointAnnotation()
			{
				Title = Framework.Common.Constants.HotelName,
				Coordinate = new CLLocationCoordinate2D(Constants.HotelLatitude, Constants.HotelLongitude),
			
			});

			MapView.MapType = MKMapType.Standard;
			MapView.ZoomEnabled = true;
			MapView.UserInteractionEnabled = true;
			MapView.ScrollEnabled = true;
			MapView.ShowsUserLocation = false;

			if (existingMapView != null)
			{
				MapView.SetNeedsDisplay();
			}
			else
			{
				//this.CardMapContainerUIView, NSLayoutAttribute.Height, NSLayoutRelation.Equal, 0, UIHelpers.GetStandardImageHeight()).Active = true;
				this.CardMapContainerUIView.AddSubview(MapView);				
			}

			//Chart!
			List<ChartEntry> chartEntries = GetWeekTemperaturesChart();

            if (chartEntries != null)
            {
				LineChart lineChart = new LineChart { Entries = chartEntries };

				//var chartView = new ChartView();
				//chartView.Chart = lineChart;

				//chartView.BackgroundColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(255f, 255f, 245f));

				////https://github.com/dotnet-ad/Microcharts/issues/2
				////Get platform dependent label chart size
				//chartView.Chart.LabelTextSize = GetNativeSize(15);
				//chartView.Chart.BackgroundColor = SKColor.Parse("#fffff5");


				//this.ChartView.InsertSubview(chartView, atIndex: 0);
				//chartView.TranslatesAutoresizingMaskIntoConstraints = false;
				//NSLayoutConstraint.Create(chartView, NSLayoutAttribute.Width, NSLayoutRelation.Equal, this.ChartView, NSLayoutAttribute.Width, 1f, 0).Active = true;
				//NSLayoutConstraint.Create(chartView, NSLayoutAttribute.Height, NSLayoutRelation.Equal, this.ChartView, NSLayoutAttribute.Height, 1f, 0).Active = true;
			}			

			GetSuggestedBeaches();

			string beach1 = this.SuggestedBeaches.ElementAt(0).Item1;
			string beach2 = this.SuggestedBeaches.ElementAt(1).Item1;
			string beach3 = this.SuggestedBeaches.ElementAt(2).Item1;

			string beachesMessage = $"{beach1}, {beach2} and {beach3} are the best choices for today.";

			this.NotificationMessageUILabel.Text = this.NotificationMessage + beachesMessage;

			SetMarkersOnMap();
		}

		private List<Tuple<string, CLLocationCoordinate2D>> GetSuggestedBeaches()
		{
			if (this.SuggestedBeaches == null)
			{
				string windDirection = GetWindDirection();
				SuggestedBeaches = GetSuggestedBeachesBasedOnWind(windDirection);
			}

			return this.SuggestedBeaches;
		}

		private List<ChartEntry> GetWeekTemperaturesChart()
		{
			if (string.IsNullOrEmpty(this.NotificationData))
				return null;

			string[] dataItems = this.NotificationData.Split("$", StringSplitOptions.RemoveEmptyEntries);

			if (dataItems.Length != 3)
				return null;

			var weekTemperatures = (dataItems[0]).Split('-', StringSplitOptions.RemoveEmptyEntries).ToList();
			if (weekTemperatures.Count != 6)
				return null;

			var notificationDate = dataItems[2];

			if (string.IsNullOrEmpty(notificationDate))
				return null;

			List<ChartEntry> temperaturesEntries = new List<ChartEntry>();


			DateTime.TryParseExact(notificationDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime weekDayDateTime);

			var dayOfWeek = weekDayDateTime.DayOfWeek.ToString();

			int MaxTemperature = weekTemperatures.Select(int.Parse).Max();

			foreach (var dayTemperature in weekTemperatures)
			{
				var chartEntry = new ChartEntry(float.Parse(dayTemperature))
				{
					Label = dayOfWeek,
					ValueLabel = dayTemperature + "°C",
					Color = dayTemperature != MaxTemperature.ToString() ? SKColor.Parse("#1B3147") : SKColor.Parse("#990000")
				};
				temperaturesEntries.Add(chartEntry);

				weekDayDateTime = weekDayDateTime.AddDays(1);
				dayOfWeek = weekDayDateTime.DayOfWeek.ToString();
			}

			return temperaturesEntries;
		}

		public float GetNativeSize(float size)
		{
			return size * (float)UIScreen.MainScreen.Scale;
		}

		private void SetMarkersOnMap()
		{
			GetSuggestedBeaches();

			var annotations = new List<IMKAnnotation>();

			foreach (var suggestedBeach in this.SuggestedBeaches)
			{
				annotations.Add(new MKPointAnnotation()
				{
					Title = suggestedBeach.Item1,
					Coordinate = suggestedBeach.Item2
				});
			}

			MapView.AddAnnotations(annotations.ToArray());
		}

		private List<Tuple<string, CLLocationCoordinate2D>> GetSuggestedBeachesBasedOnWind(string windDirection)
		{

			var Ornos = new Tuple<string, CLLocationCoordinate2D>("Ornos", new CLLocationCoordinate2D(37.422635, 25.323263));
			var Kapari = new Tuple<string, CLLocationCoordinate2D>("Kapari", new CLLocationCoordinate2D(37.425532, 25.304773));
			var AGiannisDiakoftis = new Tuple<string, CLLocationCoordinate2D>("A. Giannis Diakoftis", new CLLocationCoordinate2D(37.422818, 25.308957));
			var Psarou = new Tuple<string, CLLocationCoordinate2D>("Psarou", new CLLocationCoordinate2D(37.415690, 25.337898));
			var MegaliAmos = new Tuple<string, CLLocationCoordinate2D>("Megali Amos", new CLLocationCoordinate2D(37.438852, 25.326494));
			var AgiosStefanos = new Tuple<string, CLLocationCoordinate2D>("Agios Stefanos", new CLLocationCoordinate2D(37.469227, 25.318576));
			var AgiosSostis = new Tuple<string, CLLocationCoordinate2D>("Agios Sostis", new CLLocationCoordinate2D(37.484061, 25.359556));
			var Panormos = new Tuple<string, CLLocationCoordinate2D>("Panormos", new CLLocationCoordinate2D(37.474185, 25.362120));
			var Ftelia = new Tuple<string, CLLocationCoordinate2D>("Ftelia", new CLLocationCoordinate2D(37.461225, 25.376454));
			var Fokos = new Tuple<string, CLLocationCoordinate2D>("Fokos", new CLLocationCoordinate2D(37.480452, 25.410679));
			var Frangias = new Tuple<string, CLLocationCoordinate2D>("Frangias", new CLLocationCoordinate2D(37.446115, 25.450634));
			var Lia = new Tuple<string, CLLocationCoordinate2D>("Lia", new CLLocationCoordinate2D(37.444906, 25.436386));
			var Kalafatis = new Tuple<string, CLLocationCoordinate2D>("Kalafatis", new CLLocationCoordinate2D(37.441770, 25.421774));
			var KaloLivadi = new Tuple<string, CLLocationCoordinate2D>("Kalo Livadi", new CLLocationCoordinate2D(37.433505, 25.405350));
			var Elia = new Tuple<string, CLLocationCoordinate2D>("Elia", new CLLocationCoordinate2D(37.422585, 25.390263));
			var Agrari = new Tuple<string, CLLocationCoordinate2D>("Agrari", new CLLocationCoordinate2D(37.420993, 25.382809));
			var SuperParadise = new Tuple<string, CLLocationCoordinate2D>("Super Paradise", new CLLocationCoordinate2D(37.414779, 25.368547));
			var Paradise = new Tuple<string, CLLocationCoordinate2D>("Paradise", new CLLocationCoordinate2D(37.410201, 25.356387));
			var Paraga = new Tuple<string, CLLocationCoordinate2D>("Paraga", new CLLocationCoordinate2D(37.407674, 25.349070));
			var AgiaAnna = new Tuple<string, CLLocationCoordinate2D>("Agia Anna", new CLLocationCoordinate2D(37.408860, 25.348148));
			var PlatisGialos = new Tuple<string, CLLocationCoordinate2D>("Platis Gialos", new CLLocationCoordinate2D(37.413860, 25.344924));
			var Merhia = new Tuple<string, CLLocationCoordinate2D>("Merhia", new CLLocationCoordinate2D(37.471210, 25.428724));
			var Tigani = new Tuple<string, CLLocationCoordinate2D>("Tigani", new CLLocationCoordinate2D(37.460954, 25.460574));
			var Korfos = new Tuple<string, CLLocationCoordinate2D>("korfos", new CLLocationCoordinate2D(37.426554, 25.322083));
			var Houlakia = new Tuple<string, CLLocationCoordinate2D>("Houlakia", new CLLocationCoordinate2D(37.474092, 25.313221));

			var NorthBeaches = new List<Tuple<string, CLLocationCoordinate2D>>();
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

			var NorthNorthWestBeaches = new List<Tuple<string, CLLocationCoordinate2D>>();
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

			var WestBeaches = new List<Tuple<string, CLLocationCoordinate2D>>();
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

			var SouthSouthWestBeaches = new List<Tuple<string, CLLocationCoordinate2D>>();
			SouthSouthWestBeaches.Add(Korfos);
			SouthSouthWestBeaches.Add(MegaliAmos);
			SouthSouthWestBeaches.Add(Ftelia);
			SouthSouthWestBeaches.Add(Panormos);
			SouthSouthWestBeaches.Add(AgiosSostis);
			SouthSouthWestBeaches.Add(Tigani);
			SouthSouthWestBeaches.Add(Lia);

			var SouthBeaches = new List<Tuple<string, CLLocationCoordinate2D>>();
			SouthBeaches.Add(Korfos);
			SouthBeaches.Add(Kapari);
			SouthBeaches.Add(Ftelia);
			SouthBeaches.Add(Panormos);
			SouthBeaches.Add(AgiosSostis);
			SouthBeaches.Add(Fokos);
			SouthBeaches.Add(Merhia);
			SouthBeaches.Add(AGiannisDiakoftis);

			var SouthSouthEastBeaches = new List<Tuple<string, CLLocationCoordinate2D>>();
			SouthSouthEastBeaches.Add(AGiannisDiakoftis);
			SouthSouthEastBeaches.Add(Korfos);
			SouthSouthEastBeaches.Add(Houlakia);
			SouthSouthEastBeaches.Add(Ftelia);
			SouthSouthEastBeaches.Add(Panormos);
			SouthSouthEastBeaches.Add(AgiosSostis);
			SouthSouthEastBeaches.Add(MegaliAmos);

			var EastBeaches = new List<Tuple<string, CLLocationCoordinate2D>>();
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

			var NorthNorthEastBeaches = new List<Tuple<string, CLLocationCoordinate2D>>();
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

			List<Tuple<string, CLLocationCoordinate2D>> result = new List<Tuple<string, CLLocationCoordinate2D>>();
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

		private string GetWindDirection()
		{
			if (string.IsNullOrEmpty(this.NotificationData))
				return null;

			string[] dataItems = this.NotificationData.Split("$", StringSplitOptions.RemoveEmptyEntries);

			if (dataItems.Length != 3)
				return null;

			string windDirection = dataItems[1];

			return windDirection;
		}

		private IEnumerable<ChartEntry> GetEntries()
        {
			var entries = new List<ChartEntry>()
			{
				 new ChartEntry(212)
				 {
					 Label = "UWP",
					 ValueLabel = "212",
					 Color = SKColor.Parse("#2c3e50")
				 },
				 new ChartEntry(248)
				 {
					 Label = "Android",
					 ValueLabel = "248",
					 Color = SKColor.Parse("#77d065")
				 },
				 new ChartEntry(128)
				 {
					 Label = "iOS",
					 ValueLabel = "128",
					 Color = SKColor.Parse("#b455b6")
				 },
				 new ChartEntry(514)
				 {
					 Label = "Shared",
					 ValueLabel = "514",
					 Color = SKColor.Parse("#3498db")
				 }
			};
			return entries;
		}

		public override void ViewWillAppear(bool animated)
		{
			base.ViewWillAppear(animated);

			this.Title = "Wheather Notification";
			this.NavigationController.NavigationBar.Hidden = false;
			if (this.NavigationController.NavigationBar.TopItem != null)
			{
				this.NavigationController.NavigationBar.TopItem.Title = "Back";
			}

			BindSubscriptions();
		}

		public override void Activated()
		{
			BindSubscriptions();
			base.Activated();
		}

		public override void DeActivated()
		{
			DisposeSubscriptions();
			base.DeActivated();
		}

		public override void ViewDidDisappear(bool animated)
		{
			base.ViewDidDisappear(animated);
			DisposeSubscriptions();
		}

		public override void BindSubscriptions()
		{
			base.BindSubscriptions();
		}

		public override void DisposeSubscriptions()
		{
			base.DisposeSubscriptions();
		}
	}
}