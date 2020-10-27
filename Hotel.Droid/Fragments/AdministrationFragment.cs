using System;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Views;
using Firebase.Database;
using Hotel.Droid.Activities;
using Plugin.SimpleAudioPlayer;
using Observable = System.Reactive.Linq.Observable;
using System.IO;
using Microsoft.AppCenter.Crashes;
using AndroidX.ConstraintLayout.Widget;
using Hotel.Droid.Helpers;
using Framework.Common;
using Google.Android.Material.Snackbar;

namespace Hotel.Droid.Fragments
{
	public class AdministrationFragment : Android.Support.V4.App.Fragment
	{
		private IDisposable transferRequestClickObservable;
		private IDisposable baggageRequestClickObservable;
		private IDisposable mealRequestClickObservable;
		private IDisposable doNotDisturbClickObservable;

		private IDisposable breakfastInBedClickObservable;
		private IDisposable acOnDemandClickObservable;
		private IDisposable extraAmenitiesClickObservable;
		private IDisposable lateCheckOutClickObservable;
		private IDisposable earlyCheckInClickObservable;

		private ConstraintLayout transferRequestConstraint;
		private ConstraintLayout baggageRequestConstraint;
		private ConstraintLayout mealRequestsConstraint;
		private ConstraintLayout doNotDisturbConstraint;

		private ConstraintLayout breakfastInBedConstraint;
		private ConstraintLayout acOnDemandConstraint;
		private ConstraintLayout extraAmenitiesConstraint;
		private ConstraintLayout lateCheckOutConstraint;
		private ConstraintLayout earlyCheckInConstraint;

		private ISimpleAudioPlayer SimpleAudioPlayer;

		//DoNotDisturb
		private IValueEventListener FirebaseDoNotDisturbReceivedRequestsChildEventListener;
		private Query FirebaseDoNotDisturbReceivedRequestsQuery;

		private IChildEventListener FirebaseDoNotDisturbRequestsChildEventListener;
		private Query FirebaseDoNotDisturbRequestsQuery;

		//ExtraAmenities
		private IValueEventListener FirebaseExtraAmenitiesReceivedRequestsChildEventListener;
		private Query FirebaseExtraAmenitiesReceivedRequestsQuery;
		private IChildEventListener FirebaseExtraAmenitiesRequestsChildEventListener;
		private Query FirebaseExtraAmenitiesRequestsQuery;

		//Meal Requests
		private IValueEventListener FirebaseMealReceivedRequestsChildEventListener;
		private Query FirebaseMealReceivedRequestsQuery;
		private IChildEventListener FirebaseMealRequestsChildEventListener;
		private Query FirebaseMealRequestsQuery;

		//EarlyCheckIn
		private IValueEventListener FirebaseEarlyCheckInReceivedRequestsChildEventListener;
		private Query FirebaseEarlyCheckInReceivedRequestsQuery;
		private IChildEventListener FirebaseEarlyCheckInRequestsChildEventListener;
		private Query FirebaseEarlyCheckInRequestsQuery;

		//LateCheckOut
		private IValueEventListener FirebaseLateCheckOutReceivedRequestsChildEventListener;
		private Query FirebaseLateCheckOutReceivedRequestsQuery;
		private IChildEventListener FirebaseLateCheckOutRequestsChildEventListener;
		private Query FirebaseLateCheckOutRequestsQuery;

		//Transfer Requests
		private IValueEventListener FirebaseTransferReceivedRequestsChildEventListener;
		private Query FirebaseTransferReceivedRequestsQuery;
		private IChildEventListener FirebaseTransferRequestsChildEventListener;
		private Query FirebaseTransferRequestsQuery;

		//Baggage Requests
		private IValueEventListener FirebaseBaggageReceivedRequestsChildEventListener;
		private Query FirebaseBaggageReceivedRequestsQuery;
		private IChildEventListener FirebaseBaggageRequestsChildEventListener;
		private Query FirebaseBaggageRequestsQuery;

		private long MonitorLoadTime;

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_administration, container, false);
		}

		public override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		public void DisposeSubscriptions()
		{
			this.transferRequestClickObservable?.Dispose();
			this.baggageRequestClickObservable?.Dispose();
			this.mealRequestClickObservable?.Dispose();
			this.breakfastInBedClickObservable?.Dispose();
			this.acOnDemandClickObservable?.Dispose();
			this.extraAmenitiesClickObservable?.Dispose();
			this.lateCheckOutClickObservable?.Dispose();
			this.earlyCheckInClickObservable?.Dispose();

			//DoNotDisturb
			if (FirebaseDoNotDisturbRequestsChildEventListener != null)
				FirebaseDoNotDisturbRequestsQuery?.RemoveEventListener(FirebaseDoNotDisturbRequestsChildEventListener);

			FirebaseDoNotDisturbRequestsChildEventListener = null;
			FirebaseDoNotDisturbRequestsQuery = null;

			if (FirebaseDoNotDisturbRequestsChildEventListener != null)
				FirebaseDoNotDisturbRequestsQuery?.RemoveEventListener(FirebaseDoNotDisturbRequestsChildEventListener);

			FirebaseDoNotDisturbRequestsChildEventListener = null;
			FirebaseDoNotDisturbRequestsQuery = null;

			//ExtraAmenities
			if (FirebaseExtraAmenitiesRequestsChildEventListener != null)
				FirebaseExtraAmenitiesRequestsQuery?.RemoveEventListener(FirebaseExtraAmenitiesRequestsChildEventListener);

			FirebaseExtraAmenitiesRequestsChildEventListener = null;
			FirebaseExtraAmenitiesRequestsQuery = null;

			if (FirebaseExtraAmenitiesRequestsChildEventListener != null)
				FirebaseExtraAmenitiesRequestsQuery?.RemoveEventListener(FirebaseExtraAmenitiesRequestsChildEventListener);

			FirebaseExtraAmenitiesRequestsChildEventListener = null;
			FirebaseExtraAmenitiesRequestsQuery = null;

			//MealRequests
			if (FirebaseMealRequestsChildEventListener != null)
				FirebaseMealRequestsQuery?.RemoveEventListener(FirebaseMealRequestsChildEventListener);

			FirebaseMealRequestsChildEventListener = null;
			FirebaseMealRequestsQuery = null;

			if (FirebaseMealRequestsChildEventListener != null)
				FirebaseMealRequestsQuery?.RemoveEventListener(FirebaseMealRequestsChildEventListener);

			FirebaseMealRequestsChildEventListener = null;
			FirebaseMealRequestsQuery = null;

			//EarlyCheckIn
			if (FirebaseEarlyCheckInRequestsChildEventListener != null)
				FirebaseEarlyCheckInRequestsQuery?.RemoveEventListener(FirebaseEarlyCheckInRequestsChildEventListener);

			FirebaseEarlyCheckInRequestsChildEventListener = null;
			FirebaseEarlyCheckInRequestsQuery = null;

			if (FirebaseEarlyCheckInRequestsChildEventListener != null)
				FirebaseEarlyCheckInRequestsQuery?.RemoveEventListener(FirebaseEarlyCheckInRequestsChildEventListener);

			FirebaseEarlyCheckInRequestsChildEventListener = null;
			FirebaseEarlyCheckInRequestsQuery = null;

			//LateCheckOut
			if (FirebaseLateCheckOutRequestsChildEventListener != null)
				FirebaseLateCheckOutRequestsQuery?.RemoveEventListener(FirebaseLateCheckOutRequestsChildEventListener);

			FirebaseLateCheckOutRequestsChildEventListener = null;
			FirebaseLateCheckOutRequestsQuery = null;

			if (FirebaseLateCheckOutRequestsChildEventListener != null)
				FirebaseLateCheckOutRequestsQuery?.RemoveEventListener(FirebaseLateCheckOutRequestsChildEventListener);

			FirebaseLateCheckOutRequestsChildEventListener = null;
			FirebaseLateCheckOutRequestsQuery = null;


			//TransferRequests
			if (FirebaseTransferRequestsChildEventListener != null)
				FirebaseTransferRequestsQuery?.RemoveEventListener(FirebaseTransferRequestsChildEventListener);

			FirebaseTransferRequestsChildEventListener = null;
			FirebaseTransferRequestsQuery = null;

			if (FirebaseTransferRequestsChildEventListener != null)
				FirebaseTransferRequestsQuery?.RemoveEventListener(FirebaseTransferRequestsChildEventListener);

			FirebaseTransferRequestsChildEventListener = null;
			FirebaseTransferRequestsQuery = null;


			//Baggage Requests
			if (FirebaseBaggageRequestsChildEventListener != null)
				FirebaseBaggageRequestsQuery?.RemoveEventListener(FirebaseBaggageRequestsChildEventListener);

			FirebaseBaggageRequestsChildEventListener = null;
			FirebaseBaggageRequestsQuery = null;

			if (FirebaseBaggageRequestsChildEventListener != null)
				FirebaseBaggageRequestsQuery?.RemoveEventListener(FirebaseBaggageRequestsChildEventListener);

			FirebaseBaggageRequestsChildEventListener = null;
			FirebaseBaggageRequestsQuery = null;

		}

		public void Init(bool goToMonitorPage = false)
		{
			if (this.Activity is MainActivity mainActivity)
			{
				if (mainActivity.GetCurrentPage() == DroidPages.Administration)
				{
					this.MonitorLoadTime = DroidUtils.GetCurrentUnixTimeInMilliseconds();

					try
					{
						if (SimpleAudioPlayer == null)
						{
							SimpleAudioPlayer = CrossSimpleAudioPlayer.CreateSimpleAudioPlayer();
							Stream beepStream = GetType().Assembly.GetManifestResourceStream("IlianthosHouses.Resources.beep.mp3");
							bool isSuccess = SimpleAudioPlayer.Load(beepStream);
						}
					}
					catch (Exception ex)
					{
						Crashes.TrackError(ex);
					}


					#region clickObservables

					//Transfer Requests
					this.transferRequestConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_transfer_request_constraint);

					this.transferRequestClickObservable?.Dispose();
					this.transferRequestClickObservable = Observable.FromEventPattern(
							handler => transferRequestConstraint.Click += handler,
							handler => transferRequestConstraint.Click -= handler)
						.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
						.SelectMany(x => x.Take(1))
						.Select(x => Observable.FromAsync(async () =>
						{
							await GotToTransferRequestsMonitorActivity();
						}))
						.Concat()
						.SubscribeOn(TaskPoolScheduler.Default)
						.ObserveOn(SynchronizationContext.Current)
						.Subscribe();

					//Baggage Requests
					this.baggageRequestConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_BaggageRequest_request_constraint);

					this.baggageRequestClickObservable?.Dispose();
					this.baggageRequestClickObservable = Observable.FromEventPattern(
							handler => baggageRequestConstraint.Click += handler,
							handler => baggageRequestConstraint.Click -= handler)
						.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
						.SelectMany(x => x.Take(1))
						.Select(x => Observable.FromAsync(async () =>
						{
							await GoToBasicServiceRequestMonitorActivity(Enums.HotelServices.Baggage.ToString());
						}))
						.Concat()
						.SubscribeOn(TaskPoolScheduler.Default)
						.ObserveOn(SynchronizationContext.Current)
						.Subscribe();

					//MeaL Requests
					this.mealRequestsConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_meal_request_constraint);

					this.mealRequestClickObservable?.Dispose();
					this.mealRequestClickObservable = Observable.FromEventPattern(
							handler => mealRequestsConstraint.Click += handler,
							handler => mealRequestsConstraint.Click -= handler)
						.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
						.SelectMany(x => x.Take(1))
						.Select(x => Observable.FromAsync(async () =>
						{
							await GoToMealRequestMonitorActivity();
						}))
						.Concat()
						.SubscribeOn(TaskPoolScheduler.Default)
						.ObserveOn(SynchronizationContext.Current)
						.Subscribe();

					//Do not Disturb
					this.doNotDisturbConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_DoNotDisturb_request_constraint);

					this.doNotDisturbClickObservable?.Dispose();
					this.doNotDisturbClickObservable = Observable.FromEventPattern(
							handler => this.doNotDisturbConstraint.Click += handler,
							handler => this.doNotDisturbConstraint.Click -= handler)
						.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
						.SelectMany(x => x.Take(1))
						.Select(x => Observable.FromAsync(async () =>
						{
							await GoToBasicServiceRequestMonitorActivity(Enums.RoomServices.DoNotDisturb.ToString());
						}))
						.Concat()
						.SubscribeOn(TaskPoolScheduler.Default)
						.ObserveOn(SynchronizationContext.Current)
						.Subscribe();

					//Breakfast in Bed
					this.breakfastInBedConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_BreakfastInBed_request_constraint);

					this.breakfastInBedClickObservable?.Dispose();
					this.breakfastInBedClickObservable = Observable.FromEventPattern(
							handler => this.breakfastInBedConstraint.Click += handler,
							handler => this.breakfastInBedConstraint.Click -= handler)
						.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
						.SelectMany(x => x.Take(1))
						.Select(x => Observable.FromAsync(async () =>
						{
							await GoToBasicServiceRequestMonitorActivity(Enums.RoomServices.BreakfastInBed.ToString());
						}))
						.Concat()
						.SubscribeOn(TaskPoolScheduler.Default)
						.ObserveOn(SynchronizationContext.Current)
						.Subscribe();

					//AC on Demand Request
					this.acOnDemandConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_ACOnDemand_request_constraint);

					this.acOnDemandClickObservable?.Dispose();
					this.acOnDemandClickObservable = Observable.FromEventPattern(
							handler => this.acOnDemandConstraint.Click += handler,
							handler => this.acOnDemandConstraint.Click -= handler)
						.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
						.SelectMany(x => x.Take(1))
						.Select(x => Observable.FromAsync(async () =>
						{
							await GoToBasicServiceRequestMonitorActivity(Enums.RoomServices.ACOnDemand.ToString());
						}))
						.Concat()
						.SubscribeOn(TaskPoolScheduler.Default)
						.ObserveOn(SynchronizationContext.Current)
						.Subscribe();

					//Extra Amenities Requests
					this.extraAmenitiesConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_ExtraAmenities_request_constraint);

					this.extraAmenitiesClickObservable?.Dispose();
					this.extraAmenitiesClickObservable = Observable.FromEventPattern(
							handler => this.extraAmenitiesConstraint.Click += handler,
							handler => this.extraAmenitiesConstraint.Click -= handler)
						.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
						.SelectMany(x => x.Take(1))
						.Select(x => Observable.FromAsync(async () =>
						{
							await GoToBasicServiceRequestMonitorActivity(Enums.RoomServices.Amenities.ToString());
						}))
						.Concat()
						.SubscribeOn(TaskPoolScheduler.Default)
						.ObserveOn(SynchronizationContext.Current)
						.Subscribe();

					//Late Check Out Requests
					this.lateCheckOutConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_LateCheckout_request_constraint);

					this.lateCheckOutClickObservable?.Dispose();
					this.lateCheckOutClickObservable = Observable.FromEventPattern(
							handler => this.lateCheckOutConstraint.Click += handler,
							handler => this.lateCheckOutConstraint.Click -= handler)
						.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
						.SelectMany(x => x.Take(1))
						.Select(x => Observable.FromAsync(async () =>
						{
							await GoToBasicServiceRequestMonitorActivity(Enums.HotelServices.LateCheckOut.ToString());
						}))
						.Concat()
						.SubscribeOn(TaskPoolScheduler.Default)
						.ObserveOn(SynchronizationContext.Current)
						.Subscribe();

					//Early Check in Requests
					this.earlyCheckInConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_EarlyCheckin_request_constraint);

					this.earlyCheckInClickObservable?.Dispose();
					this.earlyCheckInClickObservable = Observable.FromEventPattern(
							handler => this.earlyCheckInConstraint.Click += handler,
							handler => this.earlyCheckInConstraint.Click -= handler)
						.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
						.SelectMany(x => x.Take(1))
						.Select(x => Observable.FromAsync(async () =>
						{
							await GoToBasicServiceRequestMonitorActivity(Enums.HotelServices.EarlyCheckIn.ToString());
						}))
						.Concat()
						.SubscribeOn(TaskPoolScheduler.Default)
						.ObserveOn(SynchronizationContext.Current)
						.Subscribe();

					#endregion

					//DoNotDisturb
					GetDoNotDisturbReceivedRequests();
					InitDoNotDisturbListeners();

					//Extra Amenities
					GetExtraAmenitiesReceivedRequests();
					InitExtraAmenitiesListeners();

					//Meal Requests
					GetMealReceivedRequests();
					InitMealRequestListeners();

					//EarlyCheckIn
					GetEarlyCheckInReceivedRequests();
					InitEarlyCheckInListeners();

					//LateCheckOut
					GetLateCheckOutReceivedRequests();
					InitLateCheckOutListeners();

					//Transfer Requests
					GetTransferReceivedRequests();
					InitTransferRequestListeners();

					//Baggage Requests
					GetBaggageReceivedRequests();
					InitBaggageRequestsListeners();
				}
			}

			//TODO:Maybe this should be moved to the top of the method in order to be invoked from the very start - and have a return statemnt at teh end
			if (goToMonitorPage)
			{
				Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async () =>
				{
					if (HotelApplication.Instance.Role == Enums.Role.Driver.ToString() ||
						HotelApplication.Instance.Role == Enums.Role.Administrator.ToString())
					{
						await GotToTransferRequestsMonitorActivity();
					}
					else if (HotelApplication.Instance.Role == Enums.Role.Chef.ToString() ||
							 HotelApplication.Instance.Role == Enums.Role.Administrator.ToString())
					{
						await GoToMealRequestMonitorActivity();
					}
				});
			}
		}

		#region DoNotDisturb
		private void GetDoNotDisturbReceivedRequests()
		{
			//Get all Requests that have status as received
			if (FirebaseDoNotDisturbReceivedRequestsChildEventListener != null)
				FirebaseDoNotDisturbReceivedRequestsQuery?.RemoveEventListener(FirebaseDoNotDisturbReceivedRequestsChildEventListener);

			if (FirebaseDoNotDisturbReceivedRequestsQuery == null)
				FirebaseDoNotDisturbReceivedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference($"{nameof(Enums.RoomServices.DoNotDisturb)}Requests").OrderByChild("Status").EqualTo(0);

			FirebaseDoNotDisturbReceivedRequestsChildEventListener = new FirebaseBasicServiceReceivedRequestEventListener(this, $"{nameof(Enums.RoomServices.DoNotDisturb)}Requests");
			FirebaseDoNotDisturbReceivedRequestsQuery.AddListenerForSingleValueEvent(FirebaseDoNotDisturbReceivedRequestsChildEventListener);
		}
		private void InitDoNotDisturbListeners()
		{
			//Listen for all changes in the Requests
			if (FirebaseDoNotDisturbRequestsChildEventListener != null)
				FirebaseDoNotDisturbRequestsQuery?.RemoveEventListener(FirebaseDoNotDisturbRequestsChildEventListener);

			if (FirebaseDoNotDisturbRequestsQuery == null)
				FirebaseDoNotDisturbRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference($"{nameof(Enums.RoomServices.DoNotDisturb)}Requests").OrderByChild("Status");

			FirebaseDoNotDisturbRequestsChildEventListener = new FirebaseRequestChildEventListener(this, $"{nameof(Enums.RoomServices.DoNotDisturb)}Requests");

			FirebaseDoNotDisturbRequestsQuery.AddChildEventListener(FirebaseDoNotDisturbRequestsChildEventListener);
		}
		#endregion

		#region ExtraAmenities
		private void GetExtraAmenitiesReceivedRequests()
		{
			//Get all Requests that have status as received
			if (FirebaseExtraAmenitiesReceivedRequestsChildEventListener != null)
				FirebaseExtraAmenitiesReceivedRequestsQuery?.RemoveEventListener(FirebaseExtraAmenitiesReceivedRequestsChildEventListener);

			if (FirebaseExtraAmenitiesReceivedRequestsQuery == null)
				FirebaseExtraAmenitiesReceivedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference($"{nameof(Enums.RoomServices.Amenities)}Requests").OrderByChild("Status").EqualTo(0);

			FirebaseExtraAmenitiesReceivedRequestsChildEventListener = new FirebaseBasicServiceReceivedRequestEventListener(this, $"{nameof(Enums.RoomServices.Amenities)}Requests");
			FirebaseExtraAmenitiesReceivedRequestsQuery.AddListenerForSingleValueEvent(FirebaseExtraAmenitiesReceivedRequestsChildEventListener);
		}
		private void InitExtraAmenitiesListeners()
		{
			//Listen for all changes in the Requests
			if (FirebaseExtraAmenitiesRequestsChildEventListener != null)
				FirebaseExtraAmenitiesRequestsQuery?.RemoveEventListener(FirebaseExtraAmenitiesRequestsChildEventListener);

			if (FirebaseExtraAmenitiesRequestsQuery == null)
				FirebaseExtraAmenitiesRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference($"{nameof(Enums.RoomServices.Amenities)}Requests").OrderByChild("Status");

			FirebaseExtraAmenitiesRequestsChildEventListener = new FirebaseRequestChildEventListener(this, $"{nameof(Enums.RoomServices.Amenities)}Requests");

			FirebaseExtraAmenitiesRequestsQuery.AddChildEventListener(FirebaseExtraAmenitiesRequestsChildEventListener);
		}
		#endregion

		#region MealRequests
		private void GetMealReceivedRequests()
		{
			//Get all Requests that have status as received
			if (FirebaseMealReceivedRequestsChildEventListener != null)
				FirebaseMealReceivedRequestsQuery?.RemoveEventListener(FirebaseMealReceivedRequestsChildEventListener);

			if (FirebaseMealReceivedRequestsQuery == null)
				FirebaseMealReceivedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference($"{nameof(Enums.RoomServices.MealRequest)}s").OrderByChild("Status").EqualTo(0);

			FirebaseMealReceivedRequestsChildEventListener = new FirebaseBasicServiceReceivedRequestEventListener(this, $"{nameof(Enums.RoomServices.MealRequest)}s");
			FirebaseMealReceivedRequestsQuery.AddListenerForSingleValueEvent(FirebaseMealReceivedRequestsChildEventListener);
		}
		private void InitMealRequestListeners()
		{
			//Listen for all changes in the Requests
			if (FirebaseMealRequestsChildEventListener != null)
				FirebaseMealRequestsQuery?.RemoveEventListener(FirebaseMealRequestsChildEventListener);

			if (FirebaseMealRequestsQuery == null)
				FirebaseMealRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference($"{nameof(Enums.RoomServices.MealRequest)}s").OrderByChild("Status");

			FirebaseMealRequestsChildEventListener = new FirebaseRequestChildEventListener(this, $"{nameof(Enums.RoomServices.MealRequest)}s");

			FirebaseMealRequestsQuery.AddChildEventListener(FirebaseMealRequestsChildEventListener);
		}
		#endregion

		#region EarlyCheckIn
		private void GetEarlyCheckInReceivedRequests()
		{
			//Get all Requests that have status as received
			if (FirebaseEarlyCheckInReceivedRequestsChildEventListener != null)
				FirebaseEarlyCheckInReceivedRequestsQuery?.RemoveEventListener(FirebaseEarlyCheckInReceivedRequestsChildEventListener);

			if (FirebaseEarlyCheckInReceivedRequestsQuery == null)
				FirebaseEarlyCheckInReceivedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference($"{nameof(Enums.HotelServices.EarlyCheckIn)}Requests").OrderByChild("Status").EqualTo(0);

			FirebaseEarlyCheckInReceivedRequestsChildEventListener = new FirebaseBasicServiceReceivedRequestEventListener(this, $"{nameof(Enums.HotelServices.EarlyCheckIn)}Requests");
			FirebaseEarlyCheckInReceivedRequestsQuery.AddListenerForSingleValueEvent(FirebaseEarlyCheckInReceivedRequestsChildEventListener);
		}
		private void InitEarlyCheckInListeners()
		{
			//Listen for all changes in the Requests
			if (FirebaseEarlyCheckInRequestsChildEventListener != null)
				FirebaseEarlyCheckInRequestsQuery?.RemoveEventListener(FirebaseEarlyCheckInRequestsChildEventListener);

			if (FirebaseEarlyCheckInRequestsQuery == null)
				FirebaseEarlyCheckInRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference($"{nameof(Enums.HotelServices.EarlyCheckIn)}Requests").OrderByChild("Status");

			FirebaseEarlyCheckInRequestsChildEventListener = new FirebaseRequestChildEventListener(this, $"{nameof(Enums.HotelServices.EarlyCheckIn)}Requests");

			FirebaseEarlyCheckInRequestsQuery.AddChildEventListener(FirebaseEarlyCheckInRequestsChildEventListener);
		}
		#endregion

		#region LateCheckOut
		private void GetLateCheckOutReceivedRequests()
		{
			//Get all Requests that have status as received
			if (FirebaseLateCheckOutReceivedRequestsChildEventListener != null)
				FirebaseLateCheckOutReceivedRequestsQuery?.RemoveEventListener(FirebaseLateCheckOutReceivedRequestsChildEventListener);

			if (FirebaseLateCheckOutReceivedRequestsQuery == null)
				FirebaseLateCheckOutReceivedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference($"{nameof(Enums.HotelServices.LateCheckOut)}Requests").OrderByChild("Status").EqualTo(0);

			FirebaseLateCheckOutReceivedRequestsChildEventListener = new FirebaseBasicServiceReceivedRequestEventListener(this, $"{nameof(Enums.HotelServices.LateCheckOut)}Requests");
			FirebaseLateCheckOutReceivedRequestsQuery.AddListenerForSingleValueEvent(FirebaseLateCheckOutReceivedRequestsChildEventListener);
		}
		private void InitLateCheckOutListeners()
		{
			//Listen for all changes in the Requests
			if (FirebaseLateCheckOutRequestsChildEventListener != null)
				FirebaseLateCheckOutRequestsQuery?.RemoveEventListener(FirebaseLateCheckOutRequestsChildEventListener);

			if (FirebaseLateCheckOutRequestsQuery == null)
				FirebaseLateCheckOutRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference($"{nameof(Enums.HotelServices.LateCheckOut)}Requests").OrderByChild("Status");

			FirebaseLateCheckOutRequestsChildEventListener = new FirebaseRequestChildEventListener(this, $"{nameof(Enums.HotelServices.LateCheckOut)}Requests");

			FirebaseLateCheckOutRequestsQuery.AddChildEventListener(FirebaseLateCheckOutRequestsChildEventListener);
		}
		#endregion

		#region TransferRequests
		private void GetTransferReceivedRequests()
		{
			//Get all Requests that have status as received
			if (FirebaseTransferReceivedRequestsChildEventListener != null)
				FirebaseTransferReceivedRequestsQuery?.RemoveEventListener(FirebaseTransferReceivedRequestsChildEventListener);

			if (FirebaseTransferReceivedRequestsQuery == null)
				FirebaseTransferReceivedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference($"{nameof(Enums.HotelServices.TransferRequest)}s").OrderByChild("Status").EqualTo(0);

			FirebaseTransferReceivedRequestsChildEventListener = new FirebaseBasicServiceReceivedRequestEventListener(this, $"{nameof(Enums.HotelServices.TransferRequest)}s");
			FirebaseTransferReceivedRequestsQuery.AddListenerForSingleValueEvent(FirebaseTransferReceivedRequestsChildEventListener);
		}
		private void InitTransferRequestListeners()
		{
			//Listen for all changes in the Requests
			if (FirebaseTransferRequestsChildEventListener != null)
				FirebaseTransferRequestsQuery?.RemoveEventListener(FirebaseTransferRequestsChildEventListener);

			if (FirebaseTransferRequestsQuery == null)
				FirebaseTransferRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference($"{nameof(Enums.HotelServices.TransferRequest)}s").OrderByChild("Status");

			FirebaseTransferRequestsChildEventListener = new FirebaseRequestChildEventListener(this, $"{nameof(Enums.HotelServices.TransferRequest)}s");

			FirebaseTransferRequestsQuery.AddChildEventListener(FirebaseTransferRequestsChildEventListener);
		}
		#endregion

		#region BaggageRequests

		private void GetBaggageReceivedRequests()
		{
			//Get all Requests that have status as received
			if (FirebaseBaggageReceivedRequestsChildEventListener != null)
				FirebaseBaggageReceivedRequestsQuery?.RemoveEventListener(FirebaseBaggageReceivedRequestsChildEventListener);

			if (FirebaseBaggageReceivedRequestsQuery == null)
				FirebaseBaggageReceivedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference($"{nameof(Enums.HotelServices.Baggage)}Requests").OrderByChild("Status").EqualTo(0);

			FirebaseBaggageReceivedRequestsChildEventListener = new FirebaseBasicServiceReceivedRequestEventListener(this, $"{nameof(Enums.HotelServices.Baggage)}Requests");
			FirebaseBaggageReceivedRequestsQuery.AddListenerForSingleValueEvent(FirebaseBaggageReceivedRequestsChildEventListener);
		}

		private void InitBaggageRequestsListeners()
		{
			//Listen for all changes in the Requests
			if (FirebaseBaggageRequestsChildEventListener != null)
				FirebaseBaggageRequestsQuery?.RemoveEventListener(FirebaseBaggageRequestsChildEventListener);

			if (FirebaseBaggageRequestsQuery == null)
				FirebaseBaggageRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference($"{nameof(Enums.HotelServices.Baggage)}Requests").OrderByChild("Status");

			FirebaseBaggageRequestsChildEventListener = new FirebaseRequestChildEventListener(this, $"{nameof(Enums.HotelServices.Baggage)}Requests");

			FirebaseBaggageRequestsQuery.AddChildEventListener(FirebaseBaggageRequestsChildEventListener);
		}

		#endregion

		public void HandleReceivedItem(string serviceName, long requestTime)
		{
			if (requestTime > MonitorLoadTime)
			{
				switch (serviceName.Replace("Requests", ""))
				{
					case nameof(Enums.RoomServices.DoNotDisturb):
						{
							GetDoNotDisturbReceivedRequests();
							break;
						}
					case nameof(Enums.RoomServices.Amenities):
						{
							GetExtraAmenitiesReceivedRequests();
							break;
						}
					case "Meal":
						{
							GetMealReceivedRequests();
							break;
						}
					case nameof(Enums.HotelServices.EarlyCheckIn):
						{
							GetEarlyCheckInReceivedRequests();
							break;
						}
					case nameof(Enums.HotelServices.LateCheckOut):
						{
							GetLateCheckOutReceivedRequests();
							break;
						}
					case nameof(Enums.HotelServices.Baggage):
						{
							GetBaggageReceivedRequests();
							break;
						}
					case "Transfer":
						{
							GetTransferReceivedRequests();
							break;
						}
						//TODO:Add the rest services!
				}

				if (SimpleAudioPlayer != null && !SimpleAudioPlayer.IsPlaying)
					SimpleAudioPlayer.Play();
			}
		}

		public void HandleUpdatedItem(string serviceName)
		{
			switch (serviceName.Replace("Requests", ""))
			{
				case nameof(Enums.RoomServices.DoNotDisturb):
					{
						GetDoNotDisturbReceivedRequests();
						break;
					}
				case nameof(Enums.RoomServices.Amenities):
					{
						GetExtraAmenitiesReceivedRequests();
						break;
					}
				case "Meal":
					{
						GetMealReceivedRequests();
						break;
					}
				case nameof(Enums.HotelServices.EarlyCheckIn):
					{
						GetEarlyCheckInReceivedRequests();
						break;
					}
				case nameof(Enums.HotelServices.Baggage):
					{
						GetBaggageReceivedRequests();
						break;
					}
				case nameof(Enums.HotelServices.LateCheckOut):
					{
						GetLateCheckOutReceivedRequests();
						break;
					}
				case "Transfer":
					{
						GetTransferReceivedRequests();
						break;
					}
					//TODO:Add the rest services!
			}
		}

		public void HandleRemovedItem(string serviceName)
		{
			switch (serviceName.Replace("Requests", ""))
			{
				case nameof(Enums.RoomServices.DoNotDisturb):
					{
						GetDoNotDisturbReceivedRequests();
						break;
					}
				case nameof(Enums.RoomServices.Amenities):
					{
						GetExtraAmenitiesReceivedRequests();
						break;
					}
				case "Meal":
					{
						GetMealReceivedRequests();
						break;
					}
				case nameof(Enums.HotelServices.EarlyCheckIn):
					{
						GetEarlyCheckInReceivedRequests();
						break;
					}
				case nameof(Enums.HotelServices.Baggage):
					{
						GetBaggageReceivedRequests();
						break;
					}
				case nameof(Enums.HotelServices.LateCheckOut):
					{
						GetLateCheckOutReceivedRequests();
						break;
					}
				case "Transfer":
					{
						GetTransferReceivedRequests();
						break;
					}
					//TODO:Add the rest services!
			}
		}

		public void HandleReceivedItems(string serviceName, int count)
		{
			switch (serviceName.Replace("Requests", ""))
			{
				case nameof(Enums.RoomServices.DoNotDisturb):
					{
						View doNotDisturbBadge = this.View.FindViewById<View>(Resource.Id.fragment_administration_DoNotDisturb_request_badge);
						doNotDisturbBadge.Visibility = count == 0 ? ViewStates.Gone : ViewStates.Visible;
						break;
					}
				case nameof(Enums.RoomServices.Amenities):
					{
						View extraAmenitiesBadge = this.View.FindViewById<View>(Resource.Id.fragment_administration_ExtraAmenities_request_badge);
						extraAmenitiesBadge.Visibility = count == 0 ? ViewStates.Gone : ViewStates.Visible;
						break;
					}
				case "Meal":
					{
						View mealRequestBadge = this.View.FindViewById<View>(Resource.Id.fragment_administration_meal_request_badge);
						mealRequestBadge.Visibility = count == 0 ? ViewStates.Gone : ViewStates.Visible;
						break;
					}
				case nameof(Enums.HotelServices.EarlyCheckIn):
					{
						View earlyCheckInRequestBadge = this.View.FindViewById<View>(Resource.Id.fragment_administration_EarlyCheckIn_request_badge);
						earlyCheckInRequestBadge.Visibility = count == 0 ? ViewStates.Gone : ViewStates.Visible;
						break;
					}
				case nameof(Enums.HotelServices.Baggage):
				{
					View baggageRequestBadge = this.View.FindViewById<View>(Resource.Id.fragment_administration_BaggageRequest_request_badge);
					baggageRequestBadge.Visibility = count == 0 ? ViewStates.Gone : ViewStates.Visible;
					break;
				}
				case nameof(Enums.HotelServices.LateCheckOut):
					{
						View lateCheckOutRequestBadge = this.View.FindViewById<View>(Resource.Id.fragment_administration_LateCheckout_request_badge);
						lateCheckOutRequestBadge.Visibility = count == 0 ? ViewStates.Gone : ViewStates.Visible;
						break;
					}
				case "Transfer":
					{
						View transferRequestBadge = this.View.FindViewById<View>(Resource.Id.fragment_administration_transfer_request_badge);
						transferRequestBadge.Visibility = count == 0 ? ViewStates.Gone : ViewStates.Visible;
						break;
					}
					//TODO:Add the rest services!
			}
		}

		private async Task GoToBasicServiceRequestMonitorActivity(string service)
		{
			await AuthFireBaseIfRequired();

			if (HotelApplication.Instance.Role == Enums.Role.Administrator.ToString())
			{
				var basicServiceRequestMonitorActivityIntent = new Intent(Application.Context, typeof(BasicServiceRequestMonitorActivity));
				basicServiceRequestMonitorActivityIntent.PutExtra("ServiceName", service);
				StartActivity(basicServiceRequestMonitorActivityIntent);
			}
			else
			{
				UIHelper.ShowSnackBar(this.Activity, "You are not authorized to monitor this service", Snackbar.LengthLong);
			}
		}

		private async Task GotToTransferRequestsMonitorActivity()
		{
			await AuthFireBaseIfRequired();

			if (HotelApplication.Instance.Role == Enums.Role.Driver.ToString() || HotelApplication.Instance.Role == Enums.Role.Administrator.ToString())
			{
				var transferRequestsMonitorActivityIntent = new Intent(Application.Context, typeof(TransferRequestsMonitorActivity));
				StartActivity(transferRequestsMonitorActivityIntent);
			}
			else
			{
				UIHelper.ShowSnackBar(this.Activity, "You are not authorized to monitor this service", Snackbar.LengthLong);
			}
		}

		private async Task GoToMealRequestMonitorActivity()
		{
			await AuthFireBaseIfRequired();

			if (HotelApplication.Instance.Role == Enums.Role.Chef.ToString() || HotelApplication.Instance.Role == Enums.Role.Administrator.ToString())
			{
				var mealRequestsMonitorActivityIntent = new Intent(Application.Context, typeof(MealRequestsMonitorActivity));
				StartActivity(mealRequestsMonitorActivityIntent);
			}
			else
			{
				UIHelper.ShowSnackBar(this.Activity, "You are not authorized to monitor this service", Snackbar.LengthLong);
			}
		}

		private async Task AuthFireBaseIfRequired()
		{
			if (ServicesProvider.FirebaseClient.User == null)
			{
				await ServicesProvider.FirebaseClient.Authorize();

				if (ServicesProvider.FirebaseClient.User != null)
					(this.Activity.Application as HotelApplication)?.SetUpIsPartner();
			}
		}

		private class FirebaseRequestChildEventListener : Java.Lang.Object, IChildEventListener
		{
			private WeakReference<AdministrationFragment> weakAdministrationFragment;
			private string ServiceName;

			public FirebaseRequestChildEventListener(AdministrationFragment fragment, string serviceName)
			{
				this.weakAdministrationFragment = new WeakReference<AdministrationFragment>(fragment);
				this.ServiceName = serviceName;
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnChildAdded(DataSnapshot snapshot, string previousChildName)
			{
				this.weakAdministrationFragment.TryGetTarget(out var administrationFragment);
				if (administrationFragment != null && snapshot?.Value != null)
				{
					var requestTime = long.Parse(snapshot.Child("RequestTime").Value.ToString());
					administrationFragment.HandleReceivedItem(this.ServiceName, requestTime);

				}
			}

			public void OnChildChanged(DataSnapshot snapshot, string previousChildName)
			{
				this.weakAdministrationFragment.TryGetTarget(out var administrationFragment);
				if (administrationFragment != null && snapshot?.Value != null)
				{
					administrationFragment.HandleUpdatedItem(this.ServiceName);
				}
			}

			public void OnChildMoved(DataSnapshot snapshot, string previousChildName)
			{

			}

			public void OnChildRemoved(DataSnapshot snapshot)
			{
				this.weakAdministrationFragment.TryGetTarget(out var administrationFragment);
				if (administrationFragment != null && snapshot?.Value != null)
				{
					administrationFragment.HandleRemovedItem(this.ServiceName);
				}
			}
		}

		private class FirebaseBasicServiceReceivedRequestEventListener : Java.Lang.Object, IValueEventListener
		{
			private string ServiceName;
			private WeakReference<AdministrationFragment> weakAdministrationFragment;

			public FirebaseBasicServiceReceivedRequestEventListener(AdministrationFragment fragment, string serviceName)
			{
				this.weakAdministrationFragment = new WeakReference<AdministrationFragment>(fragment);
				this.ServiceName = serviceName;
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakAdministrationFragment.TryGetTarget(out var fragment);
				if (fragment != null)
				{
					var basicRequestModelsCount = 0;
					if (snapshot?.Value != null)
					{
						foreach (DataSnapshot childSnapshot in snapshot.Children.ToEnumerable())
						{
							basicRequestModelsCount++;
						}
					}
					fragment.HandleReceivedItems(this.ServiceName, basicRequestModelsCount);
				}
			}
		}
	}
}