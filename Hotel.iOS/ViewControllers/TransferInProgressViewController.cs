using System;
using System.Globalization;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading;
using System.Threading.Tasks;
using CoreGraphics;
using CoreLocation;
using Firebase.Database;
using Foundation;
using Hotel.iOS.Helpers;
using Hotel.iOS.Models;
using MapKit;
using Microsoft.AppCenter.Crashes;
using Plugin.Geolocator;
using Plugin.Geolocator.Abstractions;
using TTGSnackBar;
using UIKit;
using Hotel.iOS.Interfaces;
using Framework.Common;
using Framework.Models;
using Hotel.iOS.Factories;
using System.Collections.Generic;
using Framework.Helpers;
using Hotel.iOS.Services;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;

namespace Hotel.iOS
{
	public partial class TransferInProgressViewController : AbstractViewController
	{
		public string CurrentTransferRequestKey { get; set; }

		private string CurrentTransferInProgressKey { get; set; }
		private DatabaseQuery FirebaseGetRequestsQuery { get; set; }
		private CancellationTokenSource GetCurrentLocationCts { get; set; }
		private MKMapView MapView { get; set; }

		private Subject<Location> currentLocationSubject;
		private IObservable<Location> currentLocationObservable;
		private IDisposable currentLocationSubscription;
		private Location ClientLatestLocation;
		private MKPointAnnotation clientPointAnnotation;
		private MKPointAnnotation driverPointAnnotation;

		private DatabaseReference FirebaseTransferInProgressDriverLocationDatabaseReference;
		private nuint? FirebaseTransferInProgressDriverLocationDatabaseReferenceObserver;

		private Subject<string> TransferRequestInProgressDriverLocationSubject;
		private IObservable<string> TransferRequestInProgressDriverLocationObservable;
		private IDisposable TransferRequestInProgressDriverLocationSubscription;

		private TransferRequestInProgressLocationModel DriverLatestLocation;
		private int TransferRequestNoDriverResponseEllapsedTime = default(int);

		private CustomAlertViewController TransferRequestInProgressDialog { get; set; }
		private TTGSnackbar MessageSnackBar { get; set; }

		public TransferInProgressViewController(IntPtr handle) : base(handle)
		{

		}

		private DatabaseReference FirebaseStatusDatabaseReference { get; set; }

		private Subject<TransferRequestInProgressLocationModel> HeartBeatSubject;
		private IObservable<TransferRequestInProgressLocationModel> HeartBeatObservable;
		private IDisposable HeartBeatSubscription;

		public override void ViewDidLoad()
		{
			base.ViewDidLoad();
			Initialize();
		}

		public override void ViewWillAppear(bool animated)
		{
			base.ViewWillAppear(animated);

			this.NavigationController.NavigationBar.Hidden = false;
			if (this.NavigationController.NavigationBar.TopItem != null)
			{
				this.NavigationController.NavigationBar.TopItem.Title = "Back";
			}

			BindSubscriptions();
			CheckForInProgressTransferRequests();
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
			this.FirebaseGetRequestsQuery?.RemoveAllObservers();
			this.FirebaseGetRequestsQuery = null;

			Task.Run(async () => { await StopListeningCurrentLocationUpdates(); });

			DisposeLocationSubscriptions();

			DisposeTransferRequestInProgressSubscriptions();

			DisposeHeartBeatSubscriptions();

			this.FirebaseTransferInProgressDriverLocationDatabaseReference?.RemoveAllObservers();

			TransferRequestNoDriverResponseEllapsedTime = default(int);

			//this.MessageSnackBar?.Dismiss();

			this.FirebaseStatusDatabaseReference?.RemoveAllObservers();
			this.FirebaseStatusDatabaseReference = null;

			base.DisposeSubscriptions();
		}

		private void DisposeTransferRequestInProgressSubscriptions()
		{
			this.TransferRequestInProgressDriverLocationSubject?.Dispose();
			this.TransferRequestInProgressDriverLocationSubject = null;

			this.TransferRequestInProgressDriverLocationObservable = null;

			this.TransferRequestInProgressDriverLocationSubscription?.Dispose();
			this.TransferRequestInProgressDriverLocationSubscription = null;
		}

		public override void Activated()
		{
			BindSubscriptions();
			CheckForInProgressTransferRequests();
			base.Activated();
		}

		public override void DeActivated()
		{
			DisposeSubscriptions();
			base.DeActivated();
		}

		private void Initialize()
		{

		}

		private void InitTransferInProgressFlow()
		{
			Task.Run(async () =>
			{
				Location currentLocation = await GetCurrentLocation();
				if (currentLocation != null)
				{
					MainThread.BeginInvokeOnMainThread(() =>
					{
						InitializeMap(currentLocation);
					});

					await RequestLocationUpdates();
					RequestDriversLocationUpdates();
					RequestTransferRequestStatusUpdates();
					CreateHeartBeat();
				}
				else
				{
					ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.UnableToGetCurrentLocation);
				}
			});
		}

		private void DisposeLocationSubscriptions()
		{
			this.currentLocationSubscription?.Dispose();
			this.currentLocationObservable = null;
			this.currentLocationSubject?.Dispose();
		}

		private void DisposeHeartBeatSubscriptions()
		{
			this.HeartBeatSubject?.Dispose();
			this.HeartBeatSubject = null;
			this.HeartBeatObservable = null;
			this.HeartBeatSubscription?.Dispose();
			this.HeartBeatSubscription = null;
		}

		private void InitializeMap(Location currentLocation)
		{
			if (!(View is MKMapView))
			{
				MapView = new MKMapView(UIScreen.MainScreen.Bounds)
				{
					MapType = MKMapType.Standard,
					ZoomEnabled = true,
					ScrollEnabled = true,
					ShowsUserLocation = false
				};
				MapView.MapType = MKMapType.Standard;
				MapView.ZoomEnabled = true;
				MapView.ScrollEnabled = true;
				MapView.ShowsUserLocation = false;

				View = MapView;
			}

			MapView.RemoveAnnotations();
			MapView.SetRegion(new MKCoordinateRegion(new CLLocationCoordinate2D { Latitude = currentLocation.Latitude, Longitude = currentLocation.Longitude }, new MKCoordinateSpan(0.1, 0.1)), animated: false);

			if (!(MapView.Delegate is TransferInProgressMapViewDelegate))
			{
				MapView.Delegate = new TransferInProgressMapViewDelegate();
			}
		}

		private async Task RequestLocationUpdates()
		{
			DisposeLocationSubscriptions();

			this.currentLocationSubject = new Subject<Location>();
			this.currentLocationObservable = this.currentLocationSubject.AsObservable();

			this.currentLocationSubscription = this.currentLocationObservable
				.Throttle(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsCurrentLocationDuration))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) => { HandleCurrentLocation(obj); });

			await StartListeningCurrentLocationUpdates();
		}

		private void HandleCurrentLocation(Location location)
		{
			this.ClientLatestLocation = location;

			AddMarkerOnMap(Enums.TransferInProgressMode.Client, this.ClientLatestLocation);

			//Update firebase
			Task.Run(() =>
			{
				try
				{
					var clientLatestLocationString = $"{this.ClientLatestLocation.Latitude.ToString(CultureInfo.InvariantCulture)}-{this.ClientLatestLocation.Longitude.ToString(CultureInfo.InvariantCulture)}";

					var firebaseTransferInProgressReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Framework.Helpers.Utils.GetServiceRequestUrl<TransferInProgressRequest>()).GetChild(this.CurrentTransferInProgressKey);
					var updateData = new NSDictionary();
					updateData["ClientLocation"] = new NSString(clientLatestLocationString);
					firebaseTransferInProgressReference.UpdateChildValues(updateData);
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}
			});
		}

		private void AddMarkerOnMap(Enums.TransferInProgressMode mode, Location location)
		{
			//TODO:Verify Coordinates Change updates the annotation on the map 
			//https://forums.xamarin.com/discussion/64/updating-mapview-annotations
			if (mode == Enums.TransferInProgressMode.Client)
			{
				if (this.clientPointAnnotation == null)
				{
					var annotation = new MKPointAnnotation()
					{
						Title = Enums.TransferInProgressMode.Client.ToString(),
						Coordinate = new CLLocationCoordinate2D(location.Latitude, location.Longitude)
					};

					this.clientPointAnnotation = annotation;

					MapView.AddAnnotations(this.clientPointAnnotation);
				}
				else
				{
					this.clientPointAnnotation.Coordinate = new CLLocationCoordinate2D { Latitude = location.Latitude, Longitude = location.Longitude };
				}
			}
			else
			{
				if (this.driverPointAnnotation == null)
				{
					var annotation = new MKPointAnnotation()
					{
						Title = Enums.TransferInProgressMode.Client.ToString(),
						Coordinate = new CLLocationCoordinate2D(location.Latitude, location.Longitude)
					};

					this.driverPointAnnotation = annotation;

					MapView.AddAnnotations(this.driverPointAnnotation);
				}
				else
				{
					this.driverPointAnnotation.Coordinate = new CLLocationCoordinate2D { Latitude = location.Latitude, Longitude = location.Longitude };
				}
			}

			MapView.SetNeedsDisplay();
		}

		private void RequestDriversLocationUpdates()
		{
			CreateTransferRequestInProgressSubscription(this.CurrentTransferInProgressKey);

			if (this.FirebaseTransferInProgressDriverLocationDatabaseReferenceObserver != null)
			{
				this.FirebaseTransferInProgressDriverLocationDatabaseReference?.RemoveObserver((nuint)FirebaseTransferInProgressDriverLocationDatabaseReferenceObserver);
			}

			this.FirebaseTransferInProgressDriverLocationDatabaseReference = ServicesProvider.FirebaseClient.Instance
				.GetReferenceFromUrl(Framework.Helpers.Utils.GetServiceRequestUrl<TransferInProgressRequest>()).GetChild(this.CurrentTransferInProgressKey).GetChild("DriverLocation");

			this.FirebaseTransferInProgressDriverLocationDatabaseReferenceObserver = this.FirebaseTransferInProgressDriverLocationDatabaseReference.ObserveEvent(DataEventType.Value, snapshot =>
			{
				var driverLocationString = snapshot.GetValue().ToString();

				//Add the new driver location to the subject
				if (!string.IsNullOrEmpty(driverLocationString))
				{
					this.TransferRequestInProgressDriverLocationSubject?.OnNext(driverLocationString);
				}
			});

		}

		private void CreateTransferRequestInProgressSubscription(string key)
		{
			DisposeTransferRequestInProgressSubscriptions();

			this.TransferRequestInProgressDriverLocationSubject = new Subject<string>();

			Func<Exception, IObservable<string>> myExceptionHandler = (ex) =>
			{
				if (ex is TimeoutException)
				{
					//if the driver's location has not updated or is null after one minutes show message - options "keep waiting the driver.." - cancel!
					if (this.DriverLatestLocation == null || ((iOSUtils.GetCurrentLocalDateTime() - this.DriverLatestLocation.LatestUpdate).TotalMinutes >= 1))
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							TransferRequestNoDriverResponseEllapsedTime += 1;

							var message = $"{TransferRequestNoDriverResponseEllapsedTime} minute(s) passed and the driver's location has not been updated. Do you want to cancel your request? - You will be eligible for a refund";
							if (this.TransferRequestInProgressDialog == null)
							{
								this.TransferRequestInProgressDialog = CustomAlertViewController.Create();
								this.TransferRequestInProgressDialog.Show(message, "Yes","No","transfer_request_loading", new TransferInProgressClientAlertDialogListener(this, Enums.TransferRequestStatus.UserCanceled));
							}
							else
							{
								this.TransferRequestInProgressDialog.SetMessageAndAnimation(message);
								if (!UIHelpers.IsViewControllerVisible(this.TransferRequestInProgressDialog))
								{
									this.TransferRequestInProgressDialog.Show(message, "Yes", "No","transfer_request_loading", new TransferInProgressClientAlertDialogListener(this, Enums.TransferRequestStatus.UserCanceled));
								}
							}
						});
					}
					return this.TransferRequestInProgressDriverLocationObservable;
				}
				else
				{
					DisposeTransferRequestInProgressSubscriptions();
					return Observable.Empty<string>();
				}
			};

			this.TransferRequestInProgressDriverLocationObservable = this.TransferRequestInProgressDriverLocationSubject.AsObservable()
				.Timeout(TimeSpan.FromMinutes(1))
				.Catch(myExceptionHandler);

			this.TransferRequestInProgressDriverLocationSubscription = this.TransferRequestInProgressDriverLocationObservable.
				ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (response) =>
				{
					//Hide any timeout pop ups 
					this.TransferRequestInProgressDialog?.DismissViewController(false, null);

					//Reset the timer
					TransferRequestNoDriverResponseEllapsedTime = default(int);

					var lat = response.Split("-")[0];
					var lng = response.Split("-")[1];
					var driversLatestLocation = new Location(latitude: double.Parse(lat.Replace(',', '.'), CultureInfo.InvariantCulture), longitude: double.Parse(lng.Replace(',', '.'), CultureInfo.InvariantCulture));

					this.DriverLatestLocation = new TransferRequestInProgressLocationModel { LatestUpdate = iOSUtils.GetCurrentLocalDateTime(), LatestLocation = driversLatestLocation };

					var distance = EvaluateDriverAndClientDistance();
					if (distance != null)
					{
						if ((int)distance <= 5)
						{
							//this.MessageSnackBar?.Dismiss();
						}
						else if (distance <= 3000)
						{
							string message = null;
							if (distance >= 1000 && distance <= 3000)
							{
								var distanceInKm = ((decimal)(distance / 1000.0)).ToString("N1", CultureInfo.InvariantCulture);

								message = $"Driver is less than {distanceInKm} Km away";
							}
							else if (distance < 1000)
							{
								var distanceInMeters = (int)(Math.Floor((decimal)distance));

								message = $"Driver is {distanceInMeters} meters away";
							}

							//Show snackbar
							if (this.MessageSnackBar == null)
							{
								//this.MessageSnackBar = new TTGSnackbar(message)
								//{
								//	Duration = TimeSpan.FromDays(360),//Timeout.InfiniteTimeSpan not working
								//	BottomMargin = UIHelpers.GetSnackBarBottomMargin()
								//};
								//this.MessageSnackBar.Show();
							}
							else
							{
								if (this.MessageSnackBar.Message != message)
								{
									this.MessageSnackBar.Message = message;
								}
							}
						}
					}

					AddMarkerOnMap(Enums.TransferInProgressMode.Driver, this.DriverLatestLocation.LatestLocation);
				});
		}

		public void HandleTransferRequestInProgressDialogSelection(Enums.TransferRequestStatus? action)
		{
			if (action == null || action == Enums.TransferRequestStatus.DriverCanceled)
			{
				DisposeSubscriptions();
				var currentNavigationController = UIHelpers.GetCurrentNavigationController();
				if (currentNavigationController.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString())
				{
					(currentNavigationController as UINavigationController)?.PopToRootViewController(animated: false);
				}
			}
			else if (action == Enums.TransferRequestStatus.UserCanceled)
			{				
				UpdateTransferRequestStatus(Enums.TransferRequestStatus.UserCanceled);
			}
			else if (action == Enums.TransferRequestStatus.Completed)
			{
				MapView.RemoveAnnotation(this.driverPointAnnotation);
				DisposeTransferRequestInProgressSubscriptions();
			}
		}

		private void UpdateTransferRequestStatus(Enums.TransferRequestStatus newStatus)
		{
			ServicesProvider.FirebaseClient.User.GetIdToken(new Firebase.Auth.AuthTokenHandler((token, error) => {

				Task.Run(async () =>
				{
					var firebaseUserToken = token;
					var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

					var headers = new Dictionary<string, string>();
					headers.Add("ServerAPIToken", serverAPIToken);
					headers.Add("FirebaseUserToken", firebaseUserToken);

					string updateTransferRequestStatusURL = Urls.GetTransferRequestStatusUpdateUrl(this.CurrentTransferRequestKey, ((int)newStatus).ToString(), "NaN");

					await iOSUtils.GetJson(updateTransferRequestStatusURL, CancellationToken.None, headers);
				});

			}));
		}

		private float? EvaluateDriverAndClientDistance()
		{
			if (this.DriverLatestLocation != null && this.ClientLatestLocation != null)
			{
				var distanceInKilometers = this.DriverLatestLocation.LatestLocation.CalculateDistance(this.ClientLatestLocation, DistanceUnits.Kilometers);
				return (float)distanceInKilometers * 1000;
			}
			return null;
		}

		private void RequestTransferRequestStatusUpdates()
		{
			this.FirebaseStatusDatabaseReference?.RemoveAllObservers();

			this.FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Framework.Helpers.Utils.GetServiceRequestUrl<TransferRequest>()).GetChild(this.CurrentTransferRequestKey).GetChild("Status");

			this.FirebaseStatusDatabaseReference.ObserveEvent(DataEventType.Value, snapshot =>
			{
				var transferRequestModel = TransferRequestModelsFactory.FromStatusAndKey((snapshot.GetValue()).ToString(), this.CurrentTransferRequestKey);
				
				string message = null;
				if (transferRequestModel.Status == Enums.TransferRequestStatus.InProgress)
				{

				}
				else if (transferRequestModel.Status == Enums.TransferRequestStatus.DriverCanceled)
				{
					message = "The driver canceled your request!";
				}
				else if (transferRequestModel.Status == Enums.TransferRequestStatus.Completed)
				{
					message = "Enjoy your ride!";
				}
				 
				if (!string.IsNullOrEmpty(message))
				{
					if (this.TransferRequestInProgressDialog == null)
					{
						this.TransferRequestInProgressDialog = CustomAlertViewController.Create();
						this.TransferRequestInProgressDialog.Show(message, "OK",string.Empty, "transfer_request_loading", new TransferInProgressClientAlertDialogListener(this, transferRequestModel.Status),cancelAnimation:true);
					}
					else
					{
						this.TransferRequestInProgressDialog.SetMessagePositiveButtonTextAnimationAndListener(message,"OK",cancelAnimation:true, new TransferInProgressClientAlertDialogListener(this, transferRequestModel.Status));
						if (!UIHelpers.IsViewControllerVisible(this.TransferRequestInProgressDialog))
						{
							this.TransferRequestInProgressDialog.Show(message, "OK",string.Empty, "transfer_request_loading", new TransferInProgressClientAlertDialogListener(this, transferRequestModel.Status),cancelAnimation:true);
						}
					}
				}
			});
		}

		private void CreateHeartBeat()
		{
			this.HeartBeatSubject = new Subject<TransferRequestInProgressLocationModel>();
			Func<Exception, IObservable<TransferRequestInProgressLocationModel>> heartBeatExceptionHandler = (heartbeatException) =>
			{
				if (heartbeatException is TimeoutException)
				{
					if (this.ClientLatestLocation != null)
					{   
						//Update firebase
						Task.Run(() =>
						{
							try
							{
								var clientLatestLocationString = $"{this.ClientLatestLocation.Latitude.ToString(CultureInfo.InvariantCulture)}-{this.ClientLatestLocation.Longitude.ToString(CultureInfo.InvariantCulture)}";

								var firebaseTransferInProgressReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Framework.Helpers.Utils.GetServiceRequestUrl<TransferInProgressRequest>()).GetChild(this.CurrentTransferInProgressKey);
								var updateData = new NSDictionary();
								updateData["ClientLocation"] = new NSString(clientLatestLocationString);
								firebaseTransferInProgressReference.UpdateChildValues(updateData);
							}
							catch (Exception ex)
							{
								Crashes.TrackError(ex);
							}
						});
					}
					return this.HeartBeatObservable;
				}
				else
				{
					DisposeHeartBeatSubscriptions();
					return Observable.Empty<TransferRequestInProgressLocationModel>();
				}
			};

			this.HeartBeatObservable = this.HeartBeatSubject.AsObservable().Timeout(TimeSpan.FromSeconds(29)).Catch(heartBeatExceptionHandler);
		}

		private void CurrentLocationChanged(object sender, PositionEventArgs e)
		{
			if (currentLocationSubject != null && !currentLocationSubject.IsDisposed)
			{
				currentLocationSubject.OnNext(new Location { Latitude = e.Position.Latitude, Longitude = e.Position.Longitude });
			}
		}

		private async void CurrentLocationError(object sender, PositionErrorEventArgs e)
		{
			await StopListeningCurrentLocationUpdates();
			await StartListeningCurrentLocationUpdates();
		}

		private async Task StartListeningCurrentLocationUpdates()
		{
			if (CrossGeolocator.Current.IsListening)
				return;

			try
			{
				await CrossGeolocator.Current.StartListeningAsync(minimumTime: TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsCurrentLocationDuration), minimumDistance: 4);

				CrossGeolocator.Current.PositionChanged += CurrentLocationChanged;
				CrossGeolocator.Current.PositionError += CurrentLocationError;
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		private async Task StopListeningCurrentLocationUpdates()
		{
			if (!CrossGeolocator.Current.IsListening)
				return;

			try
			{
				await CrossGeolocator.Current.StopListeningAsync();

				CrossGeolocator.Current.PositionChanged -= CurrentLocationChanged;
				CrossGeolocator.Current.PositionError -= CurrentLocationError;
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		private async Task<Location> GetCurrentLocation()
		{
			Location currentLocation = null;

			try
			{
				this.GetCurrentLocationCts?.Cancel();
				this.GetCurrentLocationCts = new CancellationTokenSource();

				var geolocationRequest = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromMinutes(Constants.GetLocationTimeoutMinutes));
				currentLocation = await Geolocation.GetLocationAsync(geolocationRequest, this.GetCurrentLocationCts.Token);
			}
			catch (Exception ex) when (ex is OperationCanceledException)
			{
				return null;
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}

			return currentLocation;
		}

		private void CheckForInProgressTransferRequests()
		{
			if (ServicesProvider.FirebaseClient.Instance == null)
			{
				ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
				return;
			}

			this.FirebaseGetRequestsQuery?.RemoveAllObservers();

			this.FirebaseGetRequestsQuery = ServicesProvider.FirebaseClient.Instance
				.GetReferenceFromUrl(Framework.Helpers.Utils.GetServiceRequestUrl<TransferRequest>()).GetChild(this.CurrentTransferRequestKey);

			this.FirebaseGetRequestsQuery.ObserveSingleEvent(DataEventType.Value, (snapshot) =>
			{
				var transferRequest = snapshot != null ? TransferRequestModelsFactory.FromFirebaseObject(snapshot) : null;

				if (transferRequest?.Status == Enums.TransferRequestStatus.Paid || transferRequest?.Status == Enums.TransferRequestStatus.InProgress)
				{
					this.CurrentTransferInProgressKey = transferRequest.InProgressKey;

					InitTransferInProgressFlow();
				}
				else
				{
					ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.NoTransferRequestInProgressFound);
				}
			});
		}

		private class TransferInProgressMapViewDelegate : MKMapViewDelegate
		{
			private string ClientMarkerId = "ClientMarkerAnnotation";
			private string DriverMarkerId = "DriverMarkerAnnotation";


			public TransferInProgressMapViewDelegate()
			{

			}

			[Export("mapView:viewForAnnotation:")]
			public override MKAnnotationView GetViewForAnnotation(MKMapView mapView, IMKAnnotation annotation)
			{
				if (annotation is MKUserLocation)
					return null;

				MKAnnotationView pinView;

				if (annotation.GetTitle() == Enums.TransferInProgressMode.Client.ToString())
				{
					MKAnnotationView clientAnnotationView = mapView.DequeueReusableAnnotation(ClientMarkerId) ?? new MKMarkerAnnotationView(annotation, ClientMarkerId);
					if (clientAnnotationView is MKMarkerAnnotationView view)
					{
						view.MarkerTintColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor());//rgb for PrimaryColor
						view.GlyphImage = UIImage.FromBundle("PickUp");
					}

					pinView = clientAnnotationView;
				}
				else
				{
					MKAnnotationView driverAnnotationView = mapView.DequeueReusableAnnotation(DriverMarkerId) ?? new MKMarkerAnnotationView(annotation, DriverMarkerId);
					if (driverAnnotationView is MKMarkerAnnotationView view)
					{
						view.MarkerTintColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor());//rgb for PrimaryColor
						view.GlyphImage = UIImage.FromBundle("Destination");
					}

					pinView = driverAnnotationView;
				}

				return pinView;
			}
		}

		private class TransferInProgressClientAlertDialogListener : IOnClickListener
		{
			private WeakReference<TransferInProgressViewController> weakController;
			private Enums.TransferRequestStatus? action;

			public TransferInProgressClientAlertDialogListener(TransferInProgressViewController transferInProgressViewController, Enums.TransferRequestStatus? status)
			{
				this.weakController = new WeakReference<TransferInProgressViewController>(transferInProgressViewController);
				this.action = status;
			}
			public void OnClick(object input)
			{
				this.weakController.TryGetTarget(out var controller);
				controller?.HandleTransferRequestInProgressDialogSelection(this.action);
			}
		}
	}
}