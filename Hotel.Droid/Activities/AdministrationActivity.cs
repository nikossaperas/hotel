using System;
using System.Linq;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Views;
using Firebase.Database;
using Plugin.SimpleAudioPlayer;
using System.IO;
using Microsoft.AppCenter.Crashes;
using AndroidX.ConstraintLayout.Widget;
using Hotel.Droid.Helpers;
using Framework.Common;
using Google.Android.Material.Snackbar;
using Framework.Helpers;
using Hotel.Droid.Services;
using Android.Content.PM;
using Android.Widget;
using Xamarin.Essentials;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]

	public class AdministrationActivity : AbstractActivity
	{
		private ClickRegulator buttonsClickRregulator;

		private ConstraintLayout transferRequestConstraint;
		private ConstraintLayout baggageRequestConstraint;
		private ConstraintLayout mealRequestsConstraint;
		private ConstraintLayout breakfastRequestConstraint;
		private ConstraintLayout doNotDisturbConstraint;
		private ConstraintLayout acOnDemandConstraint;
		private ConstraintLayout extraAmenitiesConstraint;
		private ConstraintLayout lateCheckOutConstraint;
		private ConstraintLayout earlyCheckInConstraint;
		private ConstraintLayout wineRequestConstraint;

		private ISimpleAudioPlayer simpleAudioPlayer;

		//DoNotDisturb
		private IValueEventListener firebaseDoNotDisturbReceivedRequestsChildEventListener;
		private Query firebaseDoNotDisturbReceivedRequestsQuery;
		private IChildEventListener firebaseDoNotDisturbRequestsChildEventListener;
		private Query firebaseDoNotDisturbRequestsQuery;
		//ExtraAmenities
		private IValueEventListener firebaseExtraAmenitiesReceivedRequestsChildEventListener;
		private Query firebaseExtraAmenitiesReceivedRequestsQuery;
		private IChildEventListener firebaseExtraAmenitiesRequestsChildEventListener;
		private Query firebaseExtraAmenitiesRequestsQuery;
		//Meal Requests
		private IValueEventListener firebaseMealReceivedRequestsChildEventListener;
		private Query firebaseMealReceivedRequestsQuery;
		private IChildEventListener firebaseMealRequestsChildEventListener;
		private Query firebaseMealRequestsQuery;
		//Breakfast Requests
		private IValueEventListener firebaseBreakfastReceivedRequestsChildEventListener;
		private Query firebaseBreakfastReceivedRequestsQuery;
		private IChildEventListener firebaseBreakfastRequestsChildEventListener;
		private Query firebaseBreakfastRequestsQuery;
		//Wine Requests
		private IValueEventListener firebaseWineReceivedRequestsChildEventListener;
		private Query firebaseWineReceivedRequestsQuery;
		private IChildEventListener firebaseWineRequestsChildEventListener;
		private Query firebaseWineRequestsQuery;
		//EarlyCheckIn
		private IValueEventListener FirebaseEarlyCheckInReceivedRequestsChildEventListener;
		private Query FirebaseEarlyCheckInReceivedRequestsQuery;
		private IChildEventListener FirebaseEarlyCheckInRequestsChildEventListener;
		private Query FirebaseEarlyCheckInRequestsQuery;
		//LateCheckOut
		private IValueEventListener firebaseLateCheckOutReceivedRequestsChildEventListener;
		private Query firebaseLateCheckOutReceivedRequestsQuery;
		private IChildEventListener firebaseLateCheckOutRequestsChildEventListener;
		private Query firebaseLateCheckOutRequestsQuery;
		//Transfer Requests
		private IValueEventListener firebaseTransferReceivedRequestsChildEventListener;
		private Query firebaseTransferReceivedRequestsQuery;
		private IChildEventListener firebaseTransferRequestsChildEventListener;
		private Query firebaseTransferRequestsQuery;
		//Baggage Requests
		private IValueEventListener firebaseBaggageReceivedRequestsChildEventListener;
		private Query firebaseBaggageReceivedRequestsQuery;
		private IChildEventListener firebaseBaggageRequestsChildEventListener;
		private Query firebaseBaggageRequestsQuery;

		private long monitorLoadTime;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_administration);

			if (this.SupportActionBar == null)
				return;

			this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
			this.SupportActionBar.SetDisplayShowHomeEnabled(true);

			this.SupportActionBar.SetDisplayShowCustomEnabled(true);
			this.SupportActionBar.SetDisplayShowTitleEnabled(false);

			View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
			if (titleBarView != null)
				this.SupportActionBar.CustomView = titleBarView;
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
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

		public void DisposeSubscriptions()
		{
			this.buttonsClickRregulator?.Dispose();
			this.buttonsClickRregulator = null;

			this.transferRequestConstraint.Click -= TransferRequestConstraint_Click;
			this.baggageRequestConstraint.Click -= BaggageRequestConstraint_Click;
			this.mealRequestsConstraint.Click -= MealRequestsConstraint_Click;
			this.breakfastRequestConstraint.Click -= BreakfastRequestsConstraint_Click;
			this.doNotDisturbConstraint.Click -= DoNotDisturbConstraint_Click;
			this.acOnDemandConstraint.Click -= AcOnDemandConstraint_Click;
			this.extraAmenitiesConstraint.Click -= ExtraAmenitiesConstraint_Click;
			this.lateCheckOutConstraint.Click -= LateCheckOutConstraint_Click;
			this.earlyCheckInConstraint.Click -= EarlyCheckInConstraint_Click;

			//DoNotDisturb
			if (firebaseDoNotDisturbRequestsChildEventListener != null)
				firebaseDoNotDisturbRequestsQuery?.RemoveEventListener(firebaseDoNotDisturbRequestsChildEventListener);

			firebaseDoNotDisturbRequestsChildEventListener = null;
			firebaseDoNotDisturbRequestsQuery = null;

			if (firebaseDoNotDisturbRequestsChildEventListener != null)
				firebaseDoNotDisturbRequestsQuery?.RemoveEventListener(firebaseDoNotDisturbRequestsChildEventListener);

			firebaseDoNotDisturbRequestsChildEventListener = null;
			firebaseDoNotDisturbRequestsQuery = null;

			//ExtraAmenities
			if (firebaseExtraAmenitiesRequestsChildEventListener != null)
				firebaseExtraAmenitiesRequestsQuery?.RemoveEventListener(firebaseExtraAmenitiesRequestsChildEventListener);

			firebaseExtraAmenitiesRequestsChildEventListener = null;
			firebaseExtraAmenitiesRequestsQuery = null;

			if (firebaseExtraAmenitiesRequestsChildEventListener != null)
				firebaseExtraAmenitiesRequestsQuery?.RemoveEventListener(firebaseExtraAmenitiesRequestsChildEventListener);

			firebaseExtraAmenitiesRequestsChildEventListener = null;
			firebaseExtraAmenitiesRequestsQuery = null;

			//MealRequests
			if (firebaseMealRequestsChildEventListener != null)
				firebaseMealRequestsQuery?.RemoveEventListener(firebaseMealRequestsChildEventListener);

			firebaseMealRequestsChildEventListener = null;
			firebaseMealRequestsQuery = null;

			if (firebaseMealRequestsChildEventListener != null)
				firebaseMealRequestsQuery?.RemoveEventListener(firebaseMealRequestsChildEventListener);

			firebaseMealRequestsChildEventListener = null;
			firebaseMealRequestsQuery = null;

			//BreakfastRequests
			if (firebaseBreakfastRequestsChildEventListener != null)
				firebaseBreakfastRequestsQuery?.RemoveEventListener(firebaseBreakfastRequestsChildEventListener);

			firebaseBreakfastRequestsChildEventListener = null;
			firebaseBreakfastRequestsQuery = null;

			if (firebaseBreakfastRequestsChildEventListener != null)
				firebaseBreakfastRequestsQuery?.RemoveEventListener(firebaseBreakfastRequestsChildEventListener);

			firebaseBreakfastRequestsChildEventListener = null;
			firebaseBreakfastRequestsQuery = null;

			//WineRequests
			if (firebaseWineRequestsChildEventListener != null)
				firebaseWineRequestsQuery?.RemoveEventListener(firebaseWineRequestsChildEventListener);

			firebaseWineRequestsChildEventListener = null;
			firebaseWineRequestsQuery = null;

			if (firebaseWineRequestsChildEventListener != null)
				firebaseWineRequestsQuery?.RemoveEventListener(firebaseWineRequestsChildEventListener);

			firebaseWineRequestsChildEventListener = null;
			firebaseWineRequestsQuery = null;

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
			if (firebaseLateCheckOutRequestsChildEventListener != null)
				firebaseLateCheckOutRequestsQuery?.RemoveEventListener(firebaseLateCheckOutRequestsChildEventListener);

			firebaseLateCheckOutRequestsChildEventListener = null;
			firebaseLateCheckOutRequestsQuery = null;

			if (firebaseLateCheckOutRequestsChildEventListener != null)
				firebaseLateCheckOutRequestsQuery?.RemoveEventListener(firebaseLateCheckOutRequestsChildEventListener);

			firebaseLateCheckOutRequestsChildEventListener = null;
			firebaseLateCheckOutRequestsQuery = null;


			//TransferRequests
			if (firebaseTransferRequestsChildEventListener != null)
				firebaseTransferRequestsQuery?.RemoveEventListener(firebaseTransferRequestsChildEventListener);

			firebaseTransferRequestsChildEventListener = null;
			firebaseTransferRequestsQuery = null;

			if (firebaseTransferRequestsChildEventListener != null)
				firebaseTransferRequestsQuery?.RemoveEventListener(firebaseTransferRequestsChildEventListener);

			firebaseTransferRequestsChildEventListener = null;
			firebaseTransferRequestsQuery = null;


			//Baggage Requests
			if (firebaseBaggageRequestsChildEventListener != null)
				firebaseBaggageRequestsQuery?.RemoveEventListener(firebaseBaggageRequestsChildEventListener);

			firebaseBaggageRequestsChildEventListener = null;
			firebaseBaggageRequestsQuery = null;

			if (firebaseBaggageRequestsChildEventListener != null)
				firebaseBaggageRequestsQuery?.RemoveEventListener(firebaseBaggageRequestsChildEventListener);

			firebaseBaggageRequestsChildEventListener = null;
			firebaseBaggageRequestsQuery = null;

		}

		public void Init()
		{
			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
				titleBarTextView.Text = GetString(Resource.String.AdministrationTitle);

			this.ParentView = this.FindViewById<ScrollView>(Resource.Id.activity_administration_scrollview);

			this.monitorLoadTime = DroidUtils.GetCurrentUnixTimeInMilliseconds();

			try
			{
				if (simpleAudioPlayer == null)
				{
					simpleAudioPlayer = CrossSimpleAudioPlayer.CreateSimpleAudioPlayer();
					Stream beepStream = GetType().Assembly.GetManifestResourceStream("Hotel.Droid.Resources.beep.mp3");
					simpleAudioPlayer.Load(beepStream);
				}
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}

			BindSubscriptions();
		}

		private void BindSubscriptions()
		{
			this.buttonsClickRregulator = new ClickRegulator();

			Task.Run(async () =>
			{
				string role = await SecureStorage.GetAsync("Role");
				switch (role)
				{
					case nameof(Enums.Role.Driver):
						{
							MainThread.BeginInvokeOnMainThread(() =>
							{
								SetTransferRequests();
							});
							break;
						}
					case nameof(Enums.Role.Chef):
						{
							MainThread.BeginInvokeOnMainThread(() =>
							{
								SetBreakfastRequests();
								SetWineRequests();
								SetMealRequests();
							});
							break;
						}
					case nameof(Enums.Role.PartnersAdministrator):
						{
							MainThread.BeginInvokeOnMainThread(() =>
							{
								SetBasicServiceRequests();
								SetTransferRequests();
								SetBreakfastRequests();
								SetWineRequests();
								SetMealRequests();
							});
							break;
						}
					default:
						{
							break;
						}
				}
			});
		}

		private void SetBasicServiceRequests()
		{
			//Baggage Requests
			this.baggageRequestConstraint = this.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_BaggageRequest_request_constraint);
			baggageRequestConstraint.Click += BaggageRequestConstraint_Click;

			//Do not Disturb
			this.doNotDisturbConstraint = this.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_DoNotDisturb_request_constraint);
			this.doNotDisturbConstraint.Click += DoNotDisturbConstraint_Click;

			//AC on Demand Request
			this.acOnDemandConstraint = this.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_ACOnDemand_request_constraint);
			this.acOnDemandConstraint.Click += AcOnDemandConstraint_Click;

			//Extra Amenities Requests
			this.extraAmenitiesConstraint = this.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_ExtraAmenities_request_constraint);
			this.extraAmenitiesConstraint.Click += ExtraAmenitiesConstraint_Click;

			//Late Check Out Requests
			this.lateCheckOutConstraint = this.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_LateCheckout_request_constraint);
			this.lateCheckOutConstraint.Click += LateCheckOutConstraint_Click;

			//Early Check in Requests
			this.earlyCheckInConstraint = this.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_EarlyCheckin_request_constraint);
			this.earlyCheckInConstraint.Click += EarlyCheckInConstraint_Click;

			//DoNotDisturb
			GetDoNotDisturbReceivedRequests();
			InitDoNotDisturbListeners();

			//Extra Amenities
			GetExtraAmenitiesReceivedRequests();
			InitExtraAmenitiesListeners();

			//EarlyCheckIn
			GetEarlyCheckInReceivedRequests();
			InitEarlyCheckInListeners();

			//LateCheckOut
			GetLateCheckOutReceivedRequests();
			InitLateCheckOutListeners();

			//Baggage Requests
			GetBaggageReceivedRequests();
			InitBaggageRequestsListeners();
		}

		private async void EarlyCheckInConstraint_Click(object sender, EventArgs e)
		{
			await GoToBasicServiceRequestMonitorActivity(Enums.HotelServices.EarlyCheckIn.ToString());
		}

		private async void LateCheckOutConstraint_Click(object sender, EventArgs e)
		{
			if (this.buttonsClickRregulator.GetAndSet(nameof(AdministrationActivity)))
				return;

			await GoToBasicServiceRequestMonitorActivity(Enums.HotelServices.LateCheckOut.ToString());
		}

		private async void ExtraAmenitiesConstraint_Click(object sender, EventArgs e)
		{
			if (this.buttonsClickRregulator.GetAndSet(nameof(AdministrationActivity)))
				return;

			await GoToBasicServiceRequestMonitorActivity(Enums.RoomServices.Amenities.ToString());
		}

		private async void AcOnDemandConstraint_Click(object sender, EventArgs e)
		{
			if (this.buttonsClickRregulator.GetAndSet(nameof(AdministrationActivity)))
				return;

			await GoToBasicServiceRequestMonitorActivity(Enums.RoomServices.ACOnDemand.ToString());
		}

		private async void DoNotDisturbConstraint_Click(object sender, EventArgs e)
		{
			if (this.buttonsClickRregulator.GetAndSet(nameof(AdministrationActivity)))
				return;

			await GoToBasicServiceRequestMonitorActivity(Enums.RoomServices.DoNotDisturb.ToString());
		}

		private async void BaggageRequestConstraint_Click(object sender, EventArgs e)
		{
			if (this.buttonsClickRregulator.GetAndSet(nameof(AdministrationActivity)))
				return;

			await GoToBasicServiceRequestMonitorActivity(Enums.HotelServices.Baggage.ToString());
		}

		private void SetTransferRequests()
		{
			//Transfer Requests
			this.transferRequestConstraint = this.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_transfer_request_constraint);
			transferRequestConstraint.Click += TransferRequestConstraint_Click;

			//Transfer Requests
			GetTransferReceivedRequests();
			InitTransferRequestListeners();
		}

		private async void TransferRequestConstraint_Click(object sender, EventArgs e)
		{
			if (this.buttonsClickRregulator.GetAndSet(nameof(AdministrationActivity)))
				return;

			await GotToTransferRequestsMonitorActivity();
		}

		private void SetMealRequests()
		{
			//MeaL Requests
			this.mealRequestsConstraint = this.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_meal_request_constraint);
			mealRequestsConstraint.Click += MealRequestsConstraint_Click;

			//Meal Requests
			GetMealReceivedRequests();
			InitMealRequestListeners();
		}

		private async void MealRequestsConstraint_Click(object sender, EventArgs e)
		{
			if (this.buttonsClickRregulator.GetAndSet(nameof(AdministrationActivity)))
				return;

			await GoToMealRequestMonitorActivity();
		}

		private void SetBreakfastRequests()
		{
			//Breakfast Requests
			this.breakfastRequestConstraint = this.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_BreakfastInBed_request_constraint);
			this.breakfastRequestConstraint.Click += BreakfastRequestsConstraint_Click;

			//Breakfast Requests
			GetBreakfastReceivedRequests();
			InitBreakfastRequestListeners();
		}

		private void SetWineRequests()
		{
			//Wine Requests
			this.wineRequestConstraint = this.FindViewById<ConstraintLayout>(Resource.Id.fragment_administration_Wine_request_constraint);
			this.wineRequestConstraint.Click += WineRequestConstraint_Click;

			//Wine Requests
			GetWineReceivedRequests();
			InitWineRequestListeners();
		}

		private async void WineRequestConstraint_Click(object sender, EventArgs e)
		{
			if (this.buttonsClickRregulator.GetAndSet(nameof(AdministrationActivity)))
				return;

			await GotToWineRequestsMonitorActivity();
		}

		private async void BreakfastRequestsConstraint_Click(object sender, EventArgs e)
		{
			if (this.buttonsClickRregulator.GetAndSet(nameof(AdministrationActivity)))
				return;

			await GotToBreakfastRequestsMonitorActivity();
		}

		#region DoNotDisturb
		private void GetDoNotDisturbReceivedRequests()
		{
			//Get all Requests that have status as received
			if (firebaseDoNotDisturbReceivedRequestsChildEventListener != null)
				firebaseDoNotDisturbReceivedRequestsQuery?.RemoveEventListener(firebaseDoNotDisturbReceivedRequestsChildEventListener);

			if (firebaseDoNotDisturbReceivedRequestsQuery == null)
				firebaseDoNotDisturbReceivedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.DoNotDisturb)).OrderByChild("Status").StartAt((int)Enums.BasicServiceRequestsStatus.Received).EndAt((int)Enums.BasicServiceRequestsStatus.Keep);

			firebaseDoNotDisturbReceivedRequestsChildEventListener = new FirebaseBasicServiceReceivedRequestEventListener(this, Utils.GetCollectionName(Enums.RoomServices.DoNotDisturb));
			firebaseDoNotDisturbReceivedRequestsQuery.AddListenerForSingleValueEvent(firebaseDoNotDisturbReceivedRequestsChildEventListener);
		}
		private void InitDoNotDisturbListeners()
		{
			//Listen for all changes in the Requests
			if (firebaseDoNotDisturbRequestsChildEventListener != null)
				firebaseDoNotDisturbRequestsQuery?.RemoveEventListener(firebaseDoNotDisturbRequestsChildEventListener);

			if (firebaseDoNotDisturbRequestsQuery == null)
				firebaseDoNotDisturbRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.DoNotDisturb)).OrderByChild("Status");

			firebaseDoNotDisturbRequestsChildEventListener = new FirebaseRequestChildEventListener(this, Utils.GetCollectionName(Enums.RoomServices.DoNotDisturb));

			firebaseDoNotDisturbRequestsQuery.AddChildEventListener(firebaseDoNotDisturbRequestsChildEventListener);
		}
		#endregion

		#region ExtraAmenities
		private void GetExtraAmenitiesReceivedRequests()
		{
			//Get all Requests that have status as received
			if (firebaseExtraAmenitiesReceivedRequestsChildEventListener != null)
				firebaseExtraAmenitiesReceivedRequestsQuery?.RemoveEventListener(firebaseExtraAmenitiesReceivedRequestsChildEventListener);

			if (firebaseExtraAmenitiesReceivedRequestsQuery == null)
				firebaseExtraAmenitiesReceivedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.Amenities)).OrderByChild("Status").StartAt((int)Enums.BasicServiceRequestsStatus.Received).EndAt((int)Enums.BasicServiceRequestsStatus.Keep);

			firebaseExtraAmenitiesReceivedRequestsChildEventListener = new FirebaseBasicServiceReceivedRequestEventListener(this, Utils.GetCollectionName(Enums.RoomServices.Amenities));
			firebaseExtraAmenitiesReceivedRequestsQuery.AddListenerForSingleValueEvent(firebaseExtraAmenitiesReceivedRequestsChildEventListener);
		}
		private void InitExtraAmenitiesListeners()
		{
			//Listen for all changes in the Requests
			if (firebaseExtraAmenitiesRequestsChildEventListener != null)
				firebaseExtraAmenitiesRequestsQuery?.RemoveEventListener(firebaseExtraAmenitiesRequestsChildEventListener);

			if (firebaseExtraAmenitiesRequestsQuery == null)
				firebaseExtraAmenitiesRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.Amenities)).OrderByChild("Status");

			firebaseExtraAmenitiesRequestsChildEventListener = new FirebaseRequestChildEventListener(this, Utils.GetCollectionName(Enums.RoomServices.Amenities));

			firebaseExtraAmenitiesRequestsQuery.AddChildEventListener(firebaseExtraAmenitiesRequestsChildEventListener);
		}
		#endregion

		#region MealRequests
		private void GetMealReceivedRequests()
		{
			//Get all Requests that have status as received
			if (firebaseMealReceivedRequestsChildEventListener != null)
				firebaseMealReceivedRequestsQuery?.RemoveEventListener(firebaseMealReceivedRequestsChildEventListener);

			if (firebaseMealReceivedRequestsQuery == null)
				firebaseMealReceivedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.Meal)).OrderByChild("Status").EqualTo((int)Enums.MealRequestStatus.Received);

			firebaseMealReceivedRequestsChildEventListener = new FirebaseBasicServiceReceivedRequestEventListener(this, Utils.GetCollectionName(Enums.RoomServices.Meal));
			firebaseMealReceivedRequestsQuery.AddListenerForSingleValueEvent(firebaseMealReceivedRequestsChildEventListener);
		}
		private void InitMealRequestListeners()
		{
			//Listen for all changes in the Requests
			if (firebaseMealRequestsChildEventListener != null)
				firebaseMealRequestsQuery?.RemoveEventListener(firebaseMealRequestsChildEventListener);

			if (firebaseMealRequestsQuery == null)
				firebaseMealRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.Meal)).OrderByChild("Status");

			firebaseMealRequestsChildEventListener = new FirebaseRequestChildEventListener(this, Utils.GetCollectionName(Enums.RoomServices.Meal));

			firebaseMealRequestsQuery.AddChildEventListener(firebaseMealRequestsChildEventListener);
		}
		#endregion

		#region BreakfastRequests

		private void GetBreakfastReceivedRequests()
		{
			//Get all Requests that have status as received
			if (firebaseBreakfastReceivedRequestsChildEventListener != null)
				firebaseBreakfastReceivedRequestsQuery?.RemoveEventListener(firebaseBreakfastReceivedRequestsChildEventListener);

			if (firebaseBreakfastReceivedRequestsQuery == null)
				firebaseBreakfastReceivedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.Breakfast)).OrderByChild("Status").StartAt((int)Enums.BasicServiceRequestsStatus.Received).EndAt((int)Enums.BasicServiceRequestsStatus.Keep);

			firebaseBreakfastReceivedRequestsChildEventListener = new FirebaseBasicServiceReceivedRequestEventListener(this, Utils.GetCollectionName(Enums.RoomServices.Breakfast));
			firebaseBreakfastReceivedRequestsQuery.AddListenerForSingleValueEvent(firebaseBreakfastReceivedRequestsChildEventListener);
		}

		private void InitBreakfastRequestListeners()
		{
			//Listen for all changes in the Requests
			if (firebaseBreakfastRequestsChildEventListener != null)
				firebaseBreakfastRequestsQuery?.RemoveEventListener(firebaseBreakfastRequestsChildEventListener);

			if (firebaseBreakfastRequestsQuery == null)
				firebaseBreakfastRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.Breakfast)).OrderByChild("Status");

			firebaseBreakfastRequestsChildEventListener = new FirebaseRequestChildEventListener(this, Utils.GetCollectionName(Enums.RoomServices.Breakfast));

			firebaseBreakfastRequestsQuery.AddChildEventListener(firebaseBreakfastRequestsChildEventListener);
		}

		#endregion

		#region WineRequests

		private void GetWineReceivedRequests()
		{
			//Get all Requests that have status as received
			if (firebaseWineReceivedRequestsChildEventListener != null)
				firebaseWineReceivedRequestsQuery?.RemoveEventListener(firebaseWineReceivedRequestsChildEventListener);

			if (firebaseWineReceivedRequestsQuery == null)
				firebaseWineReceivedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.Wine)).OrderByChild("Status").EqualTo((int)Enums.WineRequestStatus.Received);

			firebaseWineReceivedRequestsChildEventListener = new FirebaseBasicServiceReceivedRequestEventListener(this, Utils.GetCollectionName(Enums.RoomServices.Wine));
			firebaseWineReceivedRequestsQuery.AddListenerForSingleValueEvent(firebaseWineReceivedRequestsChildEventListener);
		}

		private void InitWineRequestListeners()
		{
			//Listen for all changes in the Requests
			if (firebaseWineRequestsChildEventListener != null)
				firebaseWineRequestsQuery?.RemoveEventListener(firebaseWineRequestsChildEventListener);

			if (firebaseWineRequestsQuery == null)
				firebaseWineRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.Wine)).OrderByChild("Status");

			firebaseWineRequestsChildEventListener = new FirebaseRequestChildEventListener(this, Utils.GetCollectionName(Enums.RoomServices.Wine));

			firebaseWineRequestsQuery.AddChildEventListener(firebaseWineRequestsChildEventListener);
		}

		#endregion

		#region EarlyCheckIn
		private void GetEarlyCheckInReceivedRequests()
		{
			//Get all Requests that have status as received
			if (FirebaseEarlyCheckInReceivedRequestsChildEventListener != null)
				FirebaseEarlyCheckInReceivedRequestsQuery?.RemoveEventListener(FirebaseEarlyCheckInReceivedRequestsChildEventListener);

			if (FirebaseEarlyCheckInReceivedRequestsQuery == null)
				FirebaseEarlyCheckInReceivedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.HotelServices.EarlyCheckIn)).OrderByChild("Status").StartAt((int)Enums.BasicServiceRequestsStatus.Received).EndAt((int)Enums.BasicServiceRequestsStatus.Keep);

			FirebaseEarlyCheckInReceivedRequestsChildEventListener = new FirebaseBasicServiceReceivedRequestEventListener(this, Utils.GetCollectionName(Enums.HotelServices.EarlyCheckIn));
			FirebaseEarlyCheckInReceivedRequestsQuery.AddListenerForSingleValueEvent(FirebaseEarlyCheckInReceivedRequestsChildEventListener);
		}
		private void InitEarlyCheckInListeners()
		{
			//Listen for all changes in the Requests
			if (FirebaseEarlyCheckInRequestsChildEventListener != null)
				FirebaseEarlyCheckInRequestsQuery?.RemoveEventListener(FirebaseEarlyCheckInRequestsChildEventListener);

			if (FirebaseEarlyCheckInRequestsQuery == null)
				FirebaseEarlyCheckInRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.HotelServices.EarlyCheckIn)).OrderByChild("Status");

			FirebaseEarlyCheckInRequestsChildEventListener = new FirebaseRequestChildEventListener(this, Utils.GetCollectionName(Enums.HotelServices.EarlyCheckIn));

			FirebaseEarlyCheckInRequestsQuery.AddChildEventListener(FirebaseEarlyCheckInRequestsChildEventListener);
		}
		#endregion

		#region LateCheckOut
		private void GetLateCheckOutReceivedRequests()
		{
			//Get all Requests that have status as received
			if (firebaseLateCheckOutReceivedRequestsChildEventListener != null)
				firebaseLateCheckOutReceivedRequestsQuery?.RemoveEventListener(firebaseLateCheckOutReceivedRequestsChildEventListener);

			if (firebaseLateCheckOutReceivedRequestsQuery == null)
				firebaseLateCheckOutReceivedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.HotelServices.LateCheckOut)).OrderByChild("Status").StartAt((int)Enums.BasicServiceRequestsStatus.Received).EndAt((int)Enums.BasicServiceRequestsStatus.Keep);

			firebaseLateCheckOutReceivedRequestsChildEventListener = new FirebaseBasicServiceReceivedRequestEventListener(this, Utils.GetCollectionName(Enums.HotelServices.LateCheckOut));
			firebaseLateCheckOutReceivedRequestsQuery.AddListenerForSingleValueEvent(firebaseLateCheckOutReceivedRequestsChildEventListener);
		}
		private void InitLateCheckOutListeners()
		{
			//Listen for all changes in the Requests
			if (firebaseLateCheckOutRequestsChildEventListener != null)
				firebaseLateCheckOutRequestsQuery?.RemoveEventListener(firebaseLateCheckOutRequestsChildEventListener);

			if (firebaseLateCheckOutRequestsQuery == null)
				firebaseLateCheckOutRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.HotelServices.LateCheckOut)).OrderByChild("Status");

			firebaseLateCheckOutRequestsChildEventListener = new FirebaseRequestChildEventListener(this, Utils.GetCollectionName(Enums.HotelServices.LateCheckOut));

			firebaseLateCheckOutRequestsQuery.AddChildEventListener(firebaseLateCheckOutRequestsChildEventListener);
		}
		#endregion

		#region TransferRequests
		private void GetTransferReceivedRequests()
		{
			//Get all Requests that have status as received
			if (firebaseTransferReceivedRequestsChildEventListener != null)
				firebaseTransferReceivedRequestsQuery?.RemoveEventListener(firebaseTransferReceivedRequestsChildEventListener);

			if (firebaseTransferReceivedRequestsQuery == null)
				firebaseTransferReceivedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.HotelServices.Transfer)).OrderByChild("Status").EqualTo((int)Enums.TransferRequestStatus.Received);

			firebaseTransferReceivedRequestsChildEventListener = new FirebaseBasicServiceReceivedRequestEventListener(this, Utils.GetCollectionName(Enums.HotelServices.Transfer));
			firebaseTransferReceivedRequestsQuery.AddListenerForSingleValueEvent(firebaseTransferReceivedRequestsChildEventListener);
		}
		private void InitTransferRequestListeners()
		{
			//Listen for all changes in the Requests
			if (firebaseTransferRequestsChildEventListener != null)
				firebaseTransferRequestsQuery?.RemoveEventListener(firebaseTransferRequestsChildEventListener);

			if (firebaseTransferRequestsQuery == null)
				firebaseTransferRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.HotelServices.Transfer)).OrderByChild("Status");

			firebaseTransferRequestsChildEventListener = new FirebaseRequestChildEventListener(this, Utils.GetCollectionName(Enums.HotelServices.Transfer));

			firebaseTransferRequestsQuery.AddChildEventListener(firebaseTransferRequestsChildEventListener);
		}
		#endregion

		#region BaggageRequests

		private void GetBaggageReceivedRequests()
		{
			//Get all Requests that have status as received
			if (firebaseBaggageReceivedRequestsChildEventListener != null)
				firebaseBaggageReceivedRequestsQuery?.RemoveEventListener(firebaseBaggageReceivedRequestsChildEventListener);

			if (firebaseBaggageReceivedRequestsQuery == null)
				firebaseBaggageReceivedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.HotelServices.Baggage)).OrderByChild("Status").StartAt((int)Enums.BasicServiceRequestsStatus.Received).EndAt((int)Enums.BasicServiceRequestsStatus.Keep);

			firebaseBaggageReceivedRequestsChildEventListener = new FirebaseBasicServiceReceivedRequestEventListener(this, Utils.GetCollectionName(Enums.HotelServices.Baggage));
			firebaseBaggageReceivedRequestsQuery.AddListenerForSingleValueEvent(firebaseBaggageReceivedRequestsChildEventListener);
		}

		private void InitBaggageRequestsListeners()
		{
			//Listen for all changes in the Requests
			if (firebaseBaggageRequestsChildEventListener != null)
				firebaseBaggageRequestsQuery?.RemoveEventListener(firebaseBaggageRequestsChildEventListener);

			if (firebaseBaggageRequestsQuery == null)
				firebaseBaggageRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.HotelServices.Baggage)).OrderByChild("Status");

			firebaseBaggageRequestsChildEventListener = new FirebaseRequestChildEventListener(this, Utils.GetCollectionName(Enums.HotelServices.Baggage));

			firebaseBaggageRequestsQuery.AddChildEventListener(firebaseBaggageRequestsChildEventListener);
		}

		#endregion

		public void HandleReceivedItem(string serviceName, long requestTime)
		{
			if (requestTime > monitorLoadTime)
			{
				switch (Utils.GetServiceNameFromCollectionName(serviceName))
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
					case nameof(Enums.RoomServices.Meal):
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
					case nameof(Enums.HotelServices.Transfer):
						{
							GetTransferReceivedRequests();
							break;
						}
					case nameof(Enums.RoomServices.Breakfast):
						{
							GetBreakfastReceivedRequests();
							break;
						}
					case nameof(Enums.RoomServices.Wine):
						{
							GetWineReceivedRequests();
							break;
						}
				}

				if (simpleAudioPlayer != null && !simpleAudioPlayer.IsPlaying)
					simpleAudioPlayer.Play();
			}
		}

		public void HandleUpdatedItem(string serviceName)
		{
			switch (Utils.GetServiceNameFromCollectionName(serviceName))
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
				case nameof(Enums.RoomServices.Meal):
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
				case nameof(Enums.HotelServices.Transfer):
					{
						GetTransferReceivedRequests();
						break;
					}
				case nameof(Enums.RoomServices.Breakfast):
					{
						GetBreakfastReceivedRequests();
						break;
					}
				case nameof(Enums.RoomServices.Wine):
					{
						GetWineReceivedRequests();
						break;
					}
			}
		}

		public void HandleRemovedItem(string serviceName)
		{
			switch (Utils.GetServiceNameFromCollectionName(serviceName))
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
				case nameof(Enums.RoomServices.Meal):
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
				case nameof(Enums.HotelServices.Transfer):
					{
						GetTransferReceivedRequests();
						break;
					}
				case nameof(Enums.RoomServices.Breakfast):
					{
						GetBreakfastReceivedRequests();
						break;
					}
				case nameof(Enums.RoomServices.Wine):
					{
						GetWineReceivedRequests();
						break;
					}
			}
		}

		public void HandleReceivedItems(string serviceName, int count)
		{
			switch (Utils.GetServiceNameFromCollectionName(serviceName))
			{
				case nameof(Enums.RoomServices.DoNotDisturb):
					{
						View doNotDisturbBadge = this.FindViewById<View>(Resource.Id.fragment_administration_DoNotDisturb_request_badge);
						if (doNotDisturbBadge != null)
							doNotDisturbBadge.Visibility = count == 0 ? ViewStates.Gone : ViewStates.Visible;
						break;
					}
				case nameof(Enums.RoomServices.Amenities):
					{
						View extraAmenitiesBadge = this.FindViewById<View>(Resource.Id.fragment_administration_ExtraAmenities_request_badge);
						if (extraAmenitiesBadge != null)
							extraAmenitiesBadge.Visibility = count == 0 ? ViewStates.Gone : ViewStates.Visible;
						break;
					}
				case nameof(Enums.RoomServices.Meal):
					{
						View mealRequestBadge = this.FindViewById<View>(Resource.Id.fragment_administration_meal_request_badge);
						if (mealRequestBadge != null)
							mealRequestBadge.Visibility = count == 0 ? ViewStates.Gone : ViewStates.Visible;
						break;
					}
				case nameof(Enums.HotelServices.EarlyCheckIn):
					{
						View earlyCheckInRequestBadge = this.FindViewById<View>(Resource.Id.fragment_administration_EarlyCheckIn_request_badge);
						if (earlyCheckInRequestBadge != null)
							earlyCheckInRequestBadge.Visibility = count == 0 ? ViewStates.Gone : ViewStates.Visible;
						break;
					}
				case nameof(Enums.HotelServices.Baggage):
					{
						View baggageRequestBadge = this.FindViewById<View>(Resource.Id.fragment_administration_BaggageRequest_request_badge);
						if (baggageRequestBadge != null)
							baggageRequestBadge.Visibility = count == 0 ? ViewStates.Gone : ViewStates.Visible;
						break;
					}
				case nameof(Enums.HotelServices.LateCheckOut):
					{
						View lateCheckOutRequestBadge = this.FindViewById<View>(Resource.Id.fragment_administration_LateCheckout_request_badge);
						if (lateCheckOutRequestBadge != null)
							lateCheckOutRequestBadge.Visibility = count == 0 ? ViewStates.Gone : ViewStates.Visible;
						break;
					}
				case nameof(Enums.HotelServices.Transfer):
					{
						View transferRequestBadge = this.FindViewById<View>(Resource.Id.fragment_administration_transfer_request_badge);
						if (transferRequestBadge != null)
							transferRequestBadge.Visibility = count == 0 ? ViewStates.Gone : ViewStates.Visible;
						break;
					}
				case nameof(Enums.RoomServices.Breakfast):
					{
						View breakfastRequestBadge = this.FindViewById<View>(Resource.Id.fragment_administration_BreakfastInBed_request_badge);
						if (breakfastRequestBadge != null)
							breakfastRequestBadge.Visibility = count == 0 ? ViewStates.Gone : ViewStates.Visible;
						break;
					}
					case nameof(Enums.RoomServices.Wine):
					{
						View wineRequestBadge = this.FindViewById<View>(Resource.Id.fragment_administration_Wine_request_badge);
						if (wineRequestBadge != null)
							wineRequestBadge.Visibility = count == 0 ? ViewStates.Gone : ViewStates.Visible;
						break;
					}
			}
		}

		private async Task GoToBasicServiceRequestMonitorActivity(string service)
		{
			await AuthFireBaseIfRequired();

			string role = await SecureStorage.GetAsync("Role");

			if (role == Enums.Role.PartnersAdministrator.ToString())
			{
				Intent basicServiceRequestMonitorActivityIntent = new Intent(Application.Context, typeof(BasicServiceRequestMonitorActivity));
				basicServiceRequestMonitorActivityIntent.PutExtra("ServiceName", service);
				StartActivity(basicServiceRequestMonitorActivityIntent);
			}
			else
			{
				UIHelper.ShowSnackBar(this, GetString(Resource.String.UnauthorizedOnMonitor), Snackbar.LengthLong, this.ParentView);
			}
		}

		private async Task GotToTransferRequestsMonitorActivity()
		{
			await AuthFireBaseIfRequired();

			string role = await SecureStorage.GetAsync("Role");

			if (role == Enums.Role.Driver.ToString() || role == Enums.Role.PartnersAdministrator.ToString())
			{
				Intent transferRequestsMonitorActivityIntent = new Intent(Application.Context, typeof(TransferRequestsMonitorActivity));
				StartActivity(transferRequestsMonitorActivityIntent);
			}
			else
			{
				UIHelper.ShowSnackBar(this, GetString(Resource.String.UnauthorizedOnMonitor), Snackbar.LengthLong, this.ParentView);
			}
		}

		private async Task GoToMealRequestMonitorActivity()
		{
			await AuthFireBaseIfRequired();

			string role = await SecureStorage.GetAsync("Role");

			if (role == Enums.Role.Chef.ToString() || role == Enums.Role.PartnersAdministrator.ToString())
			{
				Intent mealRequestsMonitorActivityIntent = new Intent(Application.Context, typeof(MealRequestsMonitorActivity));
				StartActivity(mealRequestsMonitorActivityIntent);
			}
			else
			{
				UIHelper.ShowSnackBar(this, GetString(Resource.String.UnauthorizedOnMonitor), Snackbar.LengthLong, this.ParentView);
			}
		}

		private async Task GotToBreakfastRequestsMonitorActivity()
		{
			await AuthFireBaseIfRequired();

			string role = await SecureStorage.GetAsync("Role");

			if (role == Enums.Role.Chef.ToString() || role == Enums.Role.PartnersAdministrator.ToString())
			{
				Intent breakfastRequestsMonitorActivityIntent = new Intent(Application.Context, typeof(BreakfastRequestsMonitorActivity));
				StartActivity(breakfastRequestsMonitorActivityIntent);
			}
			else
			{
				UIHelper.ShowSnackBar(this, GetString(Resource.String.UnauthorizedOnMonitor), Snackbar.LengthLong, this.ParentView);
			}
		}

		private async Task GotToWineRequestsMonitorActivity()
		{
			await AuthFireBaseIfRequired();

			string role = await SecureStorage.GetAsync("Role");

			if (role == Enums.Role.Chef.ToString() || role == Enums.Role.PartnersAdministrator.ToString())
			{
				Intent wineRequestsMonitorActivityIntent = new Intent(Application.Context, typeof(WineRequestsMonitorActivity));
				StartActivity(wineRequestsMonitorActivityIntent);
			}
			else
			{
				UIHelper.ShowSnackBar(this, GetString(Resource.String.UnauthorizedOnMonitor), Snackbar.LengthLong, this.ParentView);
			}
		}

		private async Task AuthFireBaseIfRequired()
		{
			if (ServicesProvider.FirebaseClient.User == null)
			{
				await ServicesProvider.FirebaseClient.Authorize();
			}
		}

		private class FirebaseRequestChildEventListener : Java.Lang.Object, IChildEventListener
		{
			private WeakReference<AdministrationActivity> weakAdministrationFragment;
			private string ServiceName;

			public FirebaseRequestChildEventListener(AdministrationActivity activity, string serviceName)
			{
				this.weakAdministrationFragment = new WeakReference<AdministrationActivity>(activity);
				this.ServiceName = serviceName;
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnChildAdded(DataSnapshot snapshot, string previousChildName)
			{
				this.weakAdministrationFragment.TryGetTarget(out AdministrationActivity administrationFragment);
				if (administrationFragment != null && snapshot?.Value != null)
				{
					long requestTime = long.Parse(snapshot.Child("RequestTime").Value.ToString());
					administrationFragment.HandleReceivedItem(this.ServiceName, requestTime);

				}
			}

			public void OnChildChanged(DataSnapshot snapshot, string previousChildName)
			{
				this.weakAdministrationFragment.TryGetTarget(out AdministrationActivity administrationFragment);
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
				this.weakAdministrationFragment.TryGetTarget(out AdministrationActivity administrationFragment);
				if (administrationFragment != null && snapshot?.Value != null)
				{
					administrationFragment.HandleRemovedItem(this.ServiceName);
				}
			}
		}

		private class FirebaseBasicServiceReceivedRequestEventListener : Java.Lang.Object, IValueEventListener
		{
			private string ServiceName;
			private WeakReference<AdministrationActivity> weakAdministrationFragment;

			public FirebaseBasicServiceReceivedRequestEventListener(AdministrationActivity activity, string serviceName)
			{
				this.weakAdministrationFragment = new WeakReference<AdministrationActivity>(activity);
				this.ServiceName = serviceName;
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakAdministrationFragment.TryGetTarget(out AdministrationActivity fragment);
				if (fragment != null)
				{
					int basicRequestModelsCount = 0;
					if (snapshot?.Value != null)
					{
						foreach (DataSnapshot unused in snapshot.Children.ToEnumerable())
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