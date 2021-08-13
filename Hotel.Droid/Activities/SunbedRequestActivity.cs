using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Firebase.Database;
using Framework.Common;
using Framework.Helpers;
using Hotel.Droid.Helpers;
using Hotel.Droid.Services;
using System;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Google.Android.Material.Snackbar;
using Microsoft.AppCenter.Crashes;
using Framework.Models;
using Hotel.Droid.Factories;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using AndroidX.ConstraintLayout.Widget;
using Hotel.Droid.CustomViews;
using System.Collections.Generic;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Hotel.Droid.Adapters;
using System.Linq;
using Hotel.Droid.Interfaces;
using AndroidX.Core.Content;
using Android.Graphics;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class SunbedRequestActivity : AbstractActivity
	{
		private Query FirebaseSunbedRequestsQuery { get; set; }
		private Query FirebaseSunbedRequestsListenerQuery { get; set; }
		private IChildEventListener FirebaseSunbedRequestsChildEventListener { get; set; }
		private IDisposable SunbedRequestsSubscription { get; set; }
		private ClickRegulator SubmitSunbedRequestClickRegulator { get; set; }

		private AlertDialog dialog;
		private CustomAlertDialog SunbedRequestDialog { get; set; }
		private Snackbar MessageSnackBar { get; set; }
		private IValueEventListener RequestsListener { get; set; }
		private Button TodayTimeButton { get; set; }
		private Button TomorrowTimeButton { get; set; }
		private ProgressBar SunbedRequestsProgressBar { get; set; }
		private ProgressBar SunbedRequestsSubmitProgressBar { get; set; }
		private Button SunbedRequestSubmitButton { get; set; }
		private RecyclerView SunbedRequestsRecycler { get; set; }
		private TextView MessageTextView { get; set; }
		private ConstraintLayout SunbedsContraintLayout { get; set; }
		private List<SunbedRequest> ExistingSunbedRequests { get; set; }
		private TextView SunbedTextViewA { get; set; }
		private TextView SunbedTextViewB { get; set; }
		private TextView SunbedTextViewC { get; set; }
		private TextView SunbedTextViewD { get; set; }
		private TextView SunbedTextViewE { get; set; }
		private TextView SunbedTextViewF { get; set; }
		private TextView SunbedTextViewG { get; set; }
		private TextView SunbedTextViewH { get; set; }
		private TextView SunbedTextViewI { get; set; }
		private TextView SunbedTextViewJ { get; set; }
		private ImageView SunbedImageViewA { get; set; }
		private ImageView SunbedImageViewB { get; set; }
		private ImageView SunbedImageViewC { get; set; }
		private ImageView SunbedImageViewD { get; set; }
		private ImageView SunbedImageViewE { get; set; }
		private ImageView SunbedImageViewF { get; set; }
		private ImageView SunbedImageViewG { get; set; }
		private ImageView SunbedImageViewH { get; set; }
		private ImageView SunbedImageViewI { get; set; }
		private ImageView SunbedImageViewJ { get; set; }
		private HotelConfiguration HotelConfiguration { get; set; }


		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_sunbed_request);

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

		public void Init()
		{
			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
				titleBarTextView.Text = GetString(Resource.String.SunbedRequest);

			this.ParentView = this.FindViewById<ConstraintLayout>(Resource.Id.activity_sunbed_request_constraint_layout);
			this.SunbedRequestsProgressBar = this.FindViewById<ProgressBar>(Resource.Id.activity_sunbed_request_requests_progress);
			this.SunbedRequestSubmitButton = this.FindViewById<Button>(Resource.Id.activity_sunbed_request_submit_sunbed_request_button);
			this.SunbedRequestsSubmitProgressBar = this.FindViewById<ProgressBar>(Resource.Id.activity_sunbed_request_submit_request_progress);
			this.SunbedRequestsRecycler = this.FindViewById<RecyclerView>(Resource.Id.activity_sunbed_request_times_recyclerView);
			this.TodayTimeButton = this.FindViewById<Button>(Resource.Id.activity_sunbed_request_date_selection_today_button);
			this.TomorrowTimeButton = this.FindViewById<Button>(Resource.Id.activity_sunbed_request_date_selection_tomorrow_button);
			this.MessageTextView = this.FindViewById<TextView>(Resource.Id.activity_sunbed_request_message_textview);

			this.SunbedsContraintLayout = this.FindViewById<ConstraintLayout>(Resource.Id.activity_sunbed_request_pool_wraper_constraint_layout);

			this.SunbedTextViewA = this.FindViewById<TextView>(Resource.Id.activity_sunbed_request_sunbed_A_txtView);
			this.SunbedTextViewB = this.FindViewById<TextView>(Resource.Id.activity_sunbed_request_sunbed_B_txtView);
			this.SunbedTextViewC = this.FindViewById<TextView>(Resource.Id.activity_sunbed_request_sunbed_C_txtView);
			this.SunbedTextViewD = this.FindViewById<TextView>(Resource.Id.activity_sunbed_request_sunbed_D_txtView);
			this.SunbedTextViewE = this.FindViewById<TextView>(Resource.Id.activity_sunbed_request_sunbed_E_txtView);
			this.SunbedTextViewF = this.FindViewById<TextView>(Resource.Id.activity_sunbed_request_sunbed_F_txtView);
			this.SunbedTextViewG = this.FindViewById<TextView>(Resource.Id.activity_sunbed_request_sunbed_G_txtView);
			this.SunbedTextViewH = this.FindViewById<TextView>(Resource.Id.activity_sunbed_request_sunbed_H_txtView);
			this.SunbedTextViewI = this.FindViewById<TextView>(Resource.Id.activity_sunbed_request_sunbed_I_txtView);
			this.SunbedTextViewJ = this.FindViewById<TextView>(Resource.Id.activity_sunbed_request_sunbed_J_txtView);

			this.SunbedImageViewA = this.FindViewById<ImageView>(Resource.Id.activity_sunbed_request_sunbed_left_A);
			this.SunbedImageViewB = this.FindViewById<ImageView>(Resource.Id.activity_sunbed_request_sunbed_left_B);
			this.SunbedImageViewC = this.FindViewById<ImageView>(Resource.Id.activity_sunbed_request_sunbed_left_C);
			this.SunbedImageViewD = this.FindViewById<ImageView>(Resource.Id.activity_sunbed_request_sunbed_left_D);
			this.SunbedImageViewE = this.FindViewById<ImageView>(Resource.Id.activity_sunbed_request_sunbed_left_E);
			this.SunbedImageViewF = this.FindViewById<ImageView>(Resource.Id.activity_sunbed_request_sunbed_left_F);
			this.SunbedImageViewG = this.FindViewById<ImageView>(Resource.Id.activity_sunbed_request_sunbed_left_G);
			this.SunbedImageViewH = this.FindViewById<ImageView>(Resource.Id.activity_sunbed_request_sunbed_left_H);
			this.SunbedImageViewI = this.FindViewById<ImageView>(Resource.Id.activity_sunbed_request_sunbed_left_I);
			this.SunbedImageViewJ = this.FindViewById<ImageView>(Resource.Id.activity_sunbed_request_sunbed_left_J);


			if (this.ParentView == null || this.SunbedRequestsProgressBar == null ||
				this.SunbedRequestsRecycler == null || this.TodayTimeButton == null ||
				this.TomorrowTimeButton == null || this.MessageTextView == null ||
				this.SunbedsContraintLayout == null || this.SunbedRequestsSubmitProgressBar == null ||
				this.SunbedRequestSubmitButton == null ||
				this.SunbedTextViewA == null || this.SunbedTextViewB == null ||
				this.SunbedTextViewC == null || this.SunbedTextViewD == null ||
				this.SunbedTextViewE == null || this.SunbedTextViewF == null ||
				this.SunbedTextViewG == null || this.SunbedTextViewH == null ||
				this.SunbedTextViewI == null || this.SunbedTextViewJ == null ||
				this.SunbedImageViewA == null || this.SunbedImageViewB == null ||
				this.SunbedImageViewC == null || this.SunbedImageViewD == null ||
				this.SunbedImageViewE == null || this.SunbedImageViewF == null ||
				this.SunbedImageViewG == null || this.SunbedImageViewH == null ||
				this.SunbedImageViewI == null || this.SunbedImageViewJ == null)
				return;

			this.SunbedTextViewA.Tag = "A";
			this.SunbedTextViewB.Tag = "B";
			this.SunbedTextViewC.Tag = "C";
			this.SunbedTextViewD.Tag = "D";
			this.SunbedTextViewE.Tag = "E";
			this.SunbedTextViewF.Tag = "F";
			this.SunbedTextViewG.Tag = "G";
			this.SunbedTextViewH.Tag = "H";
			this.SunbedTextViewI.Tag = "I";
			this.SunbedTextViewJ.Tag = "J";

			if (this.SunbedRequestsRecycler.GetLayoutManager() == null)
				this.SunbedRequestsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

			this.SunbedRequestsRecycler.SaveEnabled = true;

			this.TodayTimeButton.Selected = true;

			BindSubscriptions();
			InitFlow();
		}

		private void BindSubscriptions()
		{
			this.dialog = null;

			this.SubmitSunbedRequestClickRegulator = new ClickRegulator();

			this.SunbedImageViewA.Click += SunbedImageViewA_Click;
			this.SunbedImageViewB.Click += SunbedImageViewB_Click;
			this.SunbedImageViewC.Click += SunbedImageViewC_Click;
			this.SunbedImageViewD.Click += SunbedImageViewD_Click;
			this.SunbedImageViewE.Click += SunbedImageViewE_Click;
			this.SunbedImageViewF.Click += SunbedImageViewF_Click;
			this.SunbedImageViewG.Click += SunbedImageViewG_Click;
			this.SunbedImageViewH.Click += SunbedImageViewH_Click;
			this.SunbedImageViewI.Click += SunbedImageViewI_Click;
			this.SunbedImageViewJ.Click += SunbedImageViewJ_Click;

			this.TodayTimeButton.Click += TodayTimeButton_Click;
			this.TomorrowTimeButton.Click += TomorrowTimeButton_Click;

			this.SunbedRequestSubmitButton.Click += SunbedRequestSubmitButton_Click;

			this.SunbedRequestsSubscription?.Dispose();
			this.SunbedRequestsSubscription = ServicesProvider.SunbedRequestBasket.Notifications.Subscribe(onNext: (obj) =>
			{
				if (obj == null)
				{
					if (this.HotelConfiguration == null)
						return;

					this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, $"Maximum daily sunbed reservations is {this.HotelConfiguration.SunbedsConfiguration.MaxSunbedReservationsPerDay}.", Snackbar.LengthShort);
					this.MessageSnackBar.Show();
				}
			});

			_ = Task.Run(async () =>
			{
				if (!await ServicesProvider.Account.ValidReservation() || await ServicesProvider.Account.IsCurrentDateOutsideReservationDates())
					return;

				if (ServicesProvider.FirebaseClient.User == null)
				{
					await ServicesProvider.FirebaseClient.Authorize();

					if (!UIHelper.IsActivityVisible(this))
						return;
				}

				ServicesProvider.SunbedRequestBasket.SetTomorrowSelected(false);

				if (ServicesProvider.FirebaseClient.User == null)
					return;

				//Create SunbedRequests Firebase Listener
				if (this.RequestsListener != null)
					this.FirebaseSunbedRequestsQuery?.RemoveEventListener(this.RequestsListener);

				if (this.FirebaseSunbedRequestsQuery == null)
				{
					string todayUnixTime = DroidUtils.GetTodayUnixTimeMilliseconds().ToString();
					string tommorrowUnixTime = DroidUtils.GetTomorrowUnixTimeMilliseconds().ToString();
					this.FirebaseSunbedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.HotelServices.Sunbed)).OrderByChild("Day").StartAt(todayUnixTime).EndAt(tommorrowUnixTime);
				}

				this.RequestsListener = new SunbedRequestsListener(this);
				this.FirebaseSunbedRequestsQuery.AddListenerForSingleValueEvent(this.RequestsListener);

			});
		}

		private void SunbedImageViewA_Click(object sender, EventArgs e)
		{
			SunbedClick("A");
		}

		private void SunbedImageViewB_Click(object sender, EventArgs e)
		{
			SunbedClick("B");
		}

		private void SunbedImageViewC_Click(object sender, EventArgs e)
		{
			SunbedClick("C");
		}

		private void SunbedImageViewD_Click(object sender, EventArgs e)
		{
			SunbedClick("D");
		}

		private void SunbedImageViewE_Click(object sender, EventArgs e)
		{
			SunbedClick("E");
		}

		private void SunbedImageViewF_Click(object sender, EventArgs e)
		{
			SunbedClick("F");
		}

		private void SunbedImageViewG_Click(object sender, EventArgs e)
		{
			SunbedClick("G");
		}

		private void SunbedImageViewH_Click(object sender, EventArgs e)
		{
			SunbedClick("H");
		}

		private void SunbedImageViewI_Click(object sender, EventArgs e)
		{
			SunbedClick("I");
		}

		private void SunbedImageViewJ_Click(object sender, EventArgs e)
		{
			SunbedClick("J");
		}

		private void SunbedClick(string sunbedNumber)
		{
			int sunbedPosition = Utils.GetSunbexIndex(sunbedNumber);
			this.SunbedRequestsRecycler.SmoothScrollToPosition(sunbedPosition);
		}

		private async void SunbedRequestSubmitButton_Click(object sender, EventArgs e)
		{
			await SubmitSunbedRequest();
		}

		private void TodayTimeButton_Click(object sender, EventArgs e)
		{
			if (this.SubmitSunbedRequestClickRegulator.GetAndSet(nameof(SunbedRequestActivity), preventOtherClicks: true))
			{
				this.TodayTimeButton.Selected = false;
				return;
			}

			if (this.ExistingSunbedRequests == null)
			{
				this.TodayTimeButton.Selected = false;
				this.SubmitSunbedRequestClickRegulator.Reset(nameof(SunbedRequestActivity));
				return;
			}

			if (this.TodayTimeButton.Selected)
				return;

			this.TodayTimeButton.Selected = true;
			this.TomorrowTimeButton.Selected = false;

			ServicesProvider.SunbedRequestBasket.SetTomorrowSelected(false);

			DisplaySunbedRequests();

			this.SubmitSunbedRequestClickRegulator.Reset(nameof(SunbedRequestActivity));
		}

		private void TomorrowTimeButton_Click(object sender, EventArgs e)
		{
			if (this.SubmitSunbedRequestClickRegulator.GetAndSet(nameof(SunbedRequestActivity), preventOtherClicks: true))
			{
				this.TomorrowTimeButton.Selected = false;
				return;
			}

			if (this.ExistingSunbedRequests == null)
			{
				this.TomorrowTimeButton.Selected = false;
				this.SubmitSunbedRequestClickRegulator.Reset(nameof(SunbedRequestActivity));
				return;
			}

			if (this.TomorrowTimeButton.Selected)
				return;

			this.TomorrowTimeButton.Selected = true;
			this.TodayTimeButton.Selected = false;

			ServicesProvider.SunbedRequestBasket.SetTomorrowSelected(true);

			DisplaySunbedRequests();

			this.SubmitSunbedRequestClickRegulator.Reset(nameof(SunbedRequestActivity));
		}

		private void InitFlow()
		{
			MainThread.BeginInvokeOnMainThread(async () =>
			{
				this.TodayTimeButton.Selected = true;
				this.TomorrowTimeButton.Selected = false;

				if (!await ServicesProvider.Account.ValidReservation())
				{
					this.MessageTextView.Text = GetString(Resource.String.NotLoggedInText);
					this.MessageTextView.Visibility = ViewStates.Visible;

					this.SunbedRequestsRecycler.Visibility = ViewStates.Gone;
					this.SunbedRequestsProgressBar.Visibility = ViewStates.Gone;

				}
				else if (await ServicesProvider.Account.IsCurrentDateOutsideReservationDates())
				{
					this.MessageTextView.Text = GetString(Resource.String.ExpiredReservation);
					this.MessageTextView.Visibility = ViewStates.Visible;

					this.SunbedRequestsRecycler.Visibility = ViewStates.Gone;
					this.SunbedRequestsProgressBar.Visibility = ViewStates.Gone;
				}
				else
				{
					this.MessageTextView.Visibility = ViewStates.Gone;
					this.SunbedRequestsRecycler.Visibility = ViewStates.Gone;
					this.SunbedRequestsProgressBar.Visibility = ViewStates.Visible;
					this.TodayTimeButton.Selected = true;
					this.TomorrowTimeButton.Selected = false;
				}
			});
		}

		public void DisposeSubscriptions()
		{
			if (this.RequestsListener != null)
			{
				this.FirebaseSunbedRequestsQuery?.RemoveEventListener(this.RequestsListener);
				this.RequestsListener = null;
				this.FirebaseSunbedRequestsQuery = null;
			}

			if (this.FirebaseSunbedRequestsChildEventListener != null)
				this.FirebaseSunbedRequestsListenerQuery?.RemoveEventListener(this.FirebaseSunbedRequestsChildEventListener);

			this.FirebaseSunbedRequestsChildEventListener = null;
			this.FirebaseSunbedRequestsListenerQuery = null;

			this.SunbedRequestsSubscription?.Dispose();

			this.ExistingSunbedRequests = null;

			this.SubmitSunbedRequestClickRegulator?.Dispose();
			this.SubmitSunbedRequestClickRegulator = null;

			this.TodayTimeButton.Click -= TodayTimeButton_Click;
			this.TomorrowTimeButton.Click -= TomorrowTimeButton_Click;
			this.SunbedRequestSubmitButton.Click -= SunbedRequestSubmitButton_Click;

			this.SunbedImageViewA.Click -= SunbedImageViewA_Click;
			this.SunbedImageViewB.Click -= SunbedImageViewB_Click;
			this.SunbedImageViewC.Click -= SunbedImageViewC_Click;
			this.SunbedImageViewD.Click -= SunbedImageViewD_Click;
			this.SunbedImageViewE.Click -= SunbedImageViewE_Click;
			this.SunbedImageViewF.Click -= SunbedImageViewF_Click;
			this.SunbedImageViewG.Click -= SunbedImageViewG_Click;
			this.SunbedImageViewH.Click -= SunbedImageViewH_Click;
			this.SunbedImageViewI.Click -= SunbedImageViewI_Click;
			this.SunbedImageViewJ.Click -= SunbedImageViewJ_Click;

			this.MessageSnackBar?.Dismiss();
			this.MessageSnackBar = null;

			this.dialog?.Dismiss();

			this.SunbedRequestDialog?.Dismiss();
			this.SunbedRequestDialog = null;
		}

		public void HandleExistingSunbedRequests(List<SunbedRequest> existingSunbedRequests)
		{
			this.ExistingSunbedRequests = existingSunbedRequests;

			this.SunbedRequestsProgressBar.Visibility = ViewStates.Gone;

			DisplaySunbedRequests();

			CreateSunbedRequestsListener();

			this.SunbedRequestsRecycler.Visibility = ViewStates.Visible;
		}

		public void HandleSunbedRequestAdded(SunbedRequest sunbedRequest)
		{
			if (this.ExistingSunbedRequests.Any(r => r.Id == sunbedRequest.Id))
				return;

			this.ExistingSunbedRequests.Add(sunbedRequest);

			List<SunbedRequest> updateExistingSundebRequests;
			if (this.TodayTimeButton.Selected)
				updateExistingSundebRequests = this.ExistingSunbedRequests.Where(request => request.Day == DroidUtils.GetTodayUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();
			else
				updateExistingSundebRequests = this.ExistingSunbedRequests.Where(request => request.Day == DroidUtils.GetTomorrowUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();

			(this.SunbedRequestsRecycler.GetAdapter() as SunbedRequestsAdapter)?.SetModel(updateExistingSundebRequests);
			ColorizeSunbedNumbers(this.ExistingSunbedRequests);
			this.SunbedRequestsRecycler.GetAdapter()?.NotifyDataSetChanged();

		}

		public void HandleSunbedRequestUpdated(SunbedRequest sunbedRequest)
		{
			SunbedRequest itemtoRemove = this.ExistingSunbedRequests.FirstOrDefault(r => r.Id == sunbedRequest.Id);
			if (itemtoRemove == null)
				return;

			this.ExistingSunbedRequests.Remove(itemtoRemove);
			this.ExistingSunbedRequests.Add(sunbedRequest);

			List<SunbedRequest> updateExistingSundebRequests;
			if (this.TodayTimeButton.Selected)
				updateExistingSundebRequests = this.ExistingSunbedRequests.Where(request => request.Day == DroidUtils.GetTodayUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();
			else
				updateExistingSundebRequests = this.ExistingSunbedRequests.Where(request => request.Day == DroidUtils.GetTomorrowUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();

			(this.SunbedRequestsRecycler.GetAdapter() as SunbedRequestsAdapter)?.SetModel(updateExistingSundebRequests);
			ColorizeSunbedNumbers(this.ExistingSunbedRequests);
			this.SunbedRequestsRecycler.GetAdapter()?.NotifyDataSetChanged();
		}

		public void HandleSunbedRequestRemoved(SunbedRequest sunbedRequest)
		{
			SunbedRequest itemtoRemove = this.ExistingSunbedRequests.FirstOrDefault(r => r.Id == sunbedRequest.Id);
			if (itemtoRemove == null)
				return;

			this.ExistingSunbedRequests.Remove(itemtoRemove);

			List<SunbedRequest> updateExistingSundebRequests;
			if (this.TodayTimeButton.Selected)
				updateExistingSundebRequests = this.ExistingSunbedRequests.Where(request => request.Day == DroidUtils.GetTodayUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();
			else
				updateExistingSundebRequests = this.ExistingSunbedRequests.Where(request => request.Day == DroidUtils.GetTomorrowUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();

			(this.SunbedRequestsRecycler.GetAdapter() as SunbedRequestsAdapter)?.SetModel(updateExistingSundebRequests);
			ColorizeSunbedNumbers(this.ExistingSunbedRequests);
			this.SunbedRequestsRecycler.GetAdapter()?.NotifyDataSetChanged();
		}

		private void CreateSunbedRequestsListener()
		{			
			if (this.FirebaseSunbedRequestsChildEventListener != null)
			  this.FirebaseSunbedRequestsListenerQuery?.RemoveEventListener(this.FirebaseSunbedRequestsChildEventListener);
						
			if (this.FirebaseSunbedRequestsListenerQuery == null)
			{
				string todayUnixTime = DroidUtils.GetTodayUnixTimeMilliseconds().ToString();
				string tommorrowUnixTime = DroidUtils.GetTomorrowUnixTimeMilliseconds().ToString();
				this.FirebaseSunbedRequestsListenerQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.HotelServices.Sunbed)).OrderByChild("Day").StartAt(todayUnixTime).EndAt(tommorrowUnixTime);
			}

			this.FirebaseSunbedRequestsChildEventListener = new FirebaseSumbedRequestsChildEventListener(this);
			this.FirebaseSunbedRequestsListenerQuery.AddChildEventListener(this.FirebaseSunbedRequestsChildEventListener);
		}

		private void DisplaySunbedRequests()
		{
			if (this.TodayTimeButton.Selected)
			{
				List<SunbedRequest> existingSundebRequestsForToday = this.ExistingSunbedRequests.Where(request => request.Day == DroidUtils.GetTodayUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();

				ColorizeSunbedNumbers(existingSundebRequestsForToday);

				this.SunbedRequestsRecycler.SetAdapter(new SunbedRequestsAdapter(existingSundebRequestsForToday));
				this.SunbedRequestsRecycler.GetAdapter().NotifyDataSetChanged();
			}
			else if (this.TomorrowTimeButton.Selected)
			{
				List<SunbedRequest> existingSundebRequestsForTomorrow = this.ExistingSunbedRequests.Where(request => request.Day == DroidUtils.GetTomorrowUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();

				ColorizeSunbedNumbers(existingSundebRequestsForTomorrow);

				this.SunbedRequestsRecycler.SetAdapter(new SunbedRequestsAdapter(existingSundebRequestsForTomorrow));
				this.SunbedRequestsRecycler.GetAdapter().NotifyDataSetChanged();
			}
		}

		private void ColorizeSunbedNumbers(List<SunbedRequest> existingSundebRequests)
		{
			if (this.HotelConfiguration == null)
			{
				string hotelConfigurationModelJson = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
				if (string.IsNullOrEmpty(hotelConfigurationModelJson))
					return;

				this.HotelConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationModelJson);
				if (this.HotelConfiguration == null)
					return;
			}

			List<View> allSunbedTextViews = UIHelper.GetAllChildren(this.SunbedsContraintLayout);
			for (int sunbedIndex = 0; sunbedIndex < this.HotelConfiguration.SunbedsConfiguration.Sunbeds.Count; sunbedIndex++)
			{
				string sunbedNumber = Utils.GetSunbedNumber(sunbedIndex);
				TextView sunbedTextView = allSunbedTextViews.FirstOrDefault(stv => stv.Tag != null && stv.Tag.ToString() == sunbedNumber) as TextView;
				SunbedConfiguration sunbedConfiguration = this.HotelConfiguration.SunbedsConfiguration.Sunbeds.FirstOrDefault(s => s.Number == sunbedNumber);
				if (sunbedTextView != null && sunbedConfiguration != null)
				{
					//Non Reservable
					if (!sunbedConfiguration.IsReservable)
					{
						sunbedTextView.SetTextColor(new Color(ContextCompat.GetColor(this, Resource.Color.colorPrimaryLight)));
					}
					else
					{
						//Reservable but reservations exists for this sunded 
						long day = TodayTimeButton.Selected ? DroidUtils.GetTodayUnixTimeMilliseconds() : DroidUtils.GetTomorrowUnixTimeMilliseconds();
						IEnumerable<SunbedRequest> existingSunbedRequestsForSunded = existingSundebRequests.Where(sr => sr.SunbedNumber == sunbedNumber && sr.Day == day.ToString());
						if (existingSunbedRequestsForSunded.Any())
						{
							//No TimeIntervals available
							int timeIntervalsCount = HotelConfiguration.SunbedsConfiguration.SunbedRequestTimeIntervals.Count;
							if (existingSunbedRequestsForSunded.Count() == timeIntervalsCount)
							{
								sunbedTextView.SetTextColor(new Color(ContextCompat.GetColor(this, Resource.Color.colorRed)));
							}
							//Time intervals available
							else
							{
								sunbedTextView.SetTextColor(new Color(ContextCompat.GetColor(this, Resource.Color.colorPrimaryDark)));
							}
						}
						//Reservable and no reservations exists for this sunded 
						else
						{
							sunbedTextView.SetTextColor(new Color(ContextCompat.GetColor(this, Resource.Color.colorPrimaryDark)));
						}
					}
				}
			}
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override void OnDestroy()
		{
			(this.SunbedRequestsRecycler?.GetAdapter() as IHotelAdapter)?.Destroy();
			this.SunbedRequestsRecycler?.GetAdapter()?.Dispose();
			this.SunbedRequestsRecycler?.SetAdapter(null);

			base.OnDestroy();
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

		public async Task SubmitSunbedRequest()
		{
			bool isVerifiedUser = await IsVerifiedUser();
			if (!isVerifiedUser)
				return;

			if (ServicesProvider.SunbedRequestBasket.GetSunbedRequestsCount() == 0)
				return;

			if (this.SubmitSunbedRequestClickRegulator.GetAndSet(nameof(SunbedRequestActivity), preventOtherClicks: true))
				return;

			this.SunbedRequestsSubmitProgressBar.Visibility = ViewStates.Visible;

			_ = Task.Run(async () =>
			{
				string appCenterInstallId = HotelApplication.Instance.InstallationId;
				string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
				string roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();
				string email = (await SecureStorage.GetAsync("Email")).ToString();
				string userIdentifier = Utils.GetUserIdentifier(roomNumber, email);

				List<SunbedRequest> sunbedRequests = new List<SunbedRequest>();
				foreach (SunbedRequest sunbedRequest in ServicesProvider.SunbedRequestBasket.GetSunbedRequests())
				{
					sunbedRequests.Add(SunbedRequestModelFactory.NewSunbedRequest(appCenterInstallId, reservationCode, int.Parse(roomNumber), userIdentifier, sunbedRequest.SunbedNumber, sunbedRequest.TimeInterval, sunbedRequest.Day));
				}

				try
				{
					SubmitSunbedRequestResult submitSunbedRequestResult = null;
					using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
					{
						string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

						string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
						httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);

						string jsonContent = JsonConvert.SerializeObject(sunbedRequests.ToArray());
						StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

						HttpResponseMessage breakfastRequestResultsResponse = await httpClient.PostAsync(Urls.GetPostSunbedRequestsUrl(), content);

						if (breakfastRequestResultsResponse.IsSuccessStatusCode)
						{
							string sunbedRequestResultJsonString = breakfastRequestResultsResponse.Content.ReadAsStringAsync().Result;
							submitSunbedRequestResult = JsonConvert.DeserializeObject<SubmitSunbedRequestResult>(sunbedRequestResultJsonString);
						}
					}

					if (submitSunbedRequestResult != null && submitSunbedRequestResult.Success)
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							this.SunbedRequestsSubmitProgressBar.Visibility = ViewStates.Gone;

							this.SunbedRequestDialog = new CustomAlertDialog(this, sunbedRequests.Select(sr => sr.SunbedNumber).Distinct().Count() > 1 ? $"You reserved sunbeds {string.Join(',', sunbedRequests.Select(sr => sr.SunbedNumber).Distinct())}." : $"You reserved sunbed {sunbedRequests.Select(sr => sr.SunbedNumber).FirstOrDefault()}.", cancelAnimation: false);
							this.SunbedRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new SunbedRequestAlertDialogListener(this));
							this.SunbedRequestDialog.SetCancelable(false);
							this.SunbedRequestDialog.SetAnimationAndPlay("requested_service_accepted.json");
							this.SunbedRequestDialog.Show();
							this.SunbedRequestDialog.SetTextAlignCenter();
						});
					}
					else
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							this.SunbedRequestsSubmitProgressBar.Visibility = ViewStates.Gone;
							//Show Snack Bar
							string message = !string.IsNullOrEmpty(submitSunbedRequestResult?.Message) ? submitSunbedRequestResult.Message : this.GetString(Resource.String.general_error);
							this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, message, Snackbar.LengthShort);
							this.MessageSnackBar.Show();
						});
					}
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}
				finally
				{
					this.SubmitSunbedRequestClickRegulator.Reset(nameof(SubmitSunbedRequest));
				}
			});
		}

		public void HandleBreakfastRequestDialogSelection()
		{
			ServicesProvider.SunbedRequestBasket.ClearBasket();
			this.SubmitSunbedRequestClickRegulator.Reset(nameof(SunbedRequestActivity));
			this.dialog?.Dismiss();
			this.dialog = null;
		}

		private async Task<bool> IsVerifiedUser()
		{
			if (!(await ServicesProvider.Account.ValidReservation()))
			{
				if (this.dialog != null && this.dialog.IsShowing) { }
				else
				{
					this.dialog?.Dismiss();
					this.dialog = UIHelper.GetAlert(this, Constants.HotelName, GetString(Resource.String.NotLoggedInText));
					this.dialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), (IDialogInterfaceOnClickListener)null);
					this.dialog.SetCancelable(false);
					if (UIHelper.IsActivityVisible(this))
						this.dialog.Show();
				}
				return false;
			}
			else if (await ServicesProvider.Account.IsCurrentDateOutsideReservationDates())
			{
				if (this.dialog != null && this.dialog.IsShowing) { }
				else
				{
					this.dialog?.Dismiss();
					this.dialog = UIHelper.GetAlert(this, Constants.HotelName, GetString(Resource.String.ExpiredReservation));
					this.dialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), (IDialogInterfaceOnClickListener)null);
					this.dialog.SetCancelable(false);
					if (UIHelper.IsActivityVisible(this))
						this.dialog.Show();
				}
				return false;
			}
			else
			{
				bool result = false;
				if (ServicesProvider.FirebaseClient.User == null)
				{
					await Task.Run(action: async () =>
					{
						await ServicesProvider.FirebaseClient.Authorize();

						MainThread.BeginInvokeOnMainThread(() =>
						{
							if (!UIHelper.IsActivityVisible(this))
							return;

							if (ServicesProvider.FirebaseClient.User == null)
							{
								if (this.dialog != null && this.dialog.IsShowing) { }
								else
								{
									this.dialog?.Dismiss();
									this.dialog = UIHelper.GetAlert(this, "Sunbed Request", GetString(Resource.String.general_error));
									this.dialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), (IDialogInterfaceOnClickListener)null);
									this.dialog.SetCancelable(false);
									if (UIHelper.IsActivityVisible(this))
										this.dialog.Show();
								}

								result = false;
							}
							else
							{
								result = true;
							}
						});
					});
				}
				else
				{
					result = true;
				}

				return result;
			}
		}

		private class SunbedRequestAlertDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
		{
			private WeakReference<SunbedRequestActivity> weakActivity;

			public SunbedRequestAlertDialogListener(SunbedRequestActivity activity)
			{
				this.weakActivity = new WeakReference<SunbedRequestActivity>(activity);
			}

			public void OnClick(IDialogInterface dialog, int which)
			{
				this.weakActivity.TryGetTarget(out SunbedRequestActivity activity);
				activity?.HandleBreakfastRequestDialogSelection();
			}
		}

		private class SunbedRequestsListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<SunbedRequestActivity> weakActivity;

			public SunbedRequestsListener(SunbedRequestActivity activity)
			{
				this.weakActivity = new WeakReference<SunbedRequestActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakActivity.TryGetTarget(out SunbedRequestActivity activity);
				if (activity != null && snapshot?.Value == null)
				{

					activity.HandleExistingSunbedRequests(new List<SunbedRequest>());
				}
				else
				{
					List<SunbedRequest> existingSunbedRequests = new List<SunbedRequest>();
					foreach (DataSnapshot childSnapshot in snapshot.Children.ToEnumerable())
					{
						SunbedRequest model = SunbedRequestModelFactory.FromSnapshot(childSnapshot);
						existingSunbedRequests.Add(model);
					}
					activity.HandleExistingSunbedRequests(existingSunbedRequests);
				}
			}
		}

		private class FirebaseSumbedRequestsChildEventListener : Java.Lang.Object, IChildEventListener
		{
			private WeakReference<SunbedRequestActivity> weakActivity;

			public FirebaseSumbedRequestsChildEventListener(SunbedRequestActivity activity)
			{
				this.weakActivity = new WeakReference<SunbedRequestActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnChildAdded(DataSnapshot snapshot, string previousChildName)
			{
				if (this.weakActivity.TryGetTarget(out SunbedRequestActivity sunbedRequestActivity) && snapshot != null)
				{
					SunbedRequest newSunbedRequest = SunbedRequestModelFactory.FromSnapshot(snapshot);
					sunbedRequestActivity.HandleSunbedRequestAdded(newSunbedRequest);
				}
			}

			public void OnChildChanged(DataSnapshot snapshot, string previousChildName)
			{
				if (this.weakActivity.TryGetTarget(out SunbedRequestActivity sunbedRequestActivity))
				{
					SunbedRequest updatedSunbedRequest = SunbedRequestModelFactory.FromSnapshot(snapshot);
					sunbedRequestActivity.HandleSunbedRequestUpdated(updatedSunbedRequest);
				}
			}

			public void OnChildMoved(DataSnapshot snapshot, string previousChildName)
			{

			}

			public void OnChildRemoved(DataSnapshot snapshot)
			{
				if (this.weakActivity.TryGetTarget(out SunbedRequestActivity sunbedRequestActivity))
				{
					SunbedRequest removedSunbedRequest = SunbedRequestModelFactory.FromSnapshot(snapshot);
					sunbedRequestActivity.HandleSunbedRequestRemoved(removedSunbedRequest);
				}
			}
		}
	}
}