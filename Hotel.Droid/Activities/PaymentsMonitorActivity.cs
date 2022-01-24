using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using AndroidX.ConstraintLayout.Widget;
using Framework.Helpers;
using Framework.Interfaces;
using Framework.Models;
using Google.Android.Material.Snackbar;
using Google.Android.Material.Tabs;
using Hotel.Droid.Fragments;
using Hotel.Droid.Helpers;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Xamarin.Essentials;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(AdministrationActivity), WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]

	public class PaymentsMonitorActivity : AbstractActivity
	{
		private AppCompatEditText RoomNumberEditText;
		private Button CheckButton;
		private ProgressBar CheckProgressBar;
		private ClickRegulator CheckClickRegulator;
		private RadioGroup MatchingReservationsRadioGroup;
		private AsyncTask GetServicesForReservationCodeTask;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_payments_monitor);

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

			titleBarTextView.Text = "Payments Monitor";
			this.SupportActionBar.CustomView = titleBarView;
		}

		public void Init()
		{
			this.ParentView = FindViewById<ConstraintLayout>(Resource.Id.activity_payments_monitor_constraint_layout);
			this.RoomNumberEditText = this.FindViewById<AppCompatEditText>(Resource.Id.edit_text_payments_monitor_room_number);
			this.CheckButton = this.FindViewById<Button>(Resource.Id.btn_payments_monitor_check_reservations);
			this.CheckProgressBar = this.FindViewById<ProgressBar>(Resource.Id.payments_monitor_check_reservations_progress);
			this.MatchingReservationsRadioGroup = this.FindViewById<RadioGroup>(Resource.Id.payments_monitor_matching_reservations_radio_group);

			if (this.ParentView==null || this.RoomNumberEditText == null
				|| this.CheckButton == null || this.CheckProgressBar == null 
				|| this.MatchingReservationsRadioGroup == null)
				return;

			BindSubscriptions();
			InitFlow();
		}

		private void InitFlow()
		{
			//Get the value from SelectedCheckedRadioButtonIdId saved in the bundle and set the radio button
			int selectedRadioButtonId = this.Intent?.GetIntExtra("SelectedCheckedRadioButtonIdId", default(int)) ?? default(int);
			bool hasReservations = false;
			for (int i = 0; i < this.MatchingReservationsRadioGroup.ChildCount; i++)
			{
				if (this.MatchingReservationsRadioGroup.GetChildAt(i) is RadioButton)
				{
					hasReservations = true;
					break;
				}
			}
			
			if(hasReservations && selectedRadioButtonId!=default)
				this.FindViewById<RadioButton>(selectedRadioButtonId).Checked = true;			
		}

		private void BindSubscriptions()
		{
			this.CheckClickRegulator = new ClickRegulator();
			this.CheckButton.Click += CheckButton_Click;

			this.MatchingReservationsRadioGroup.SetOnCheckedChangeListener(null);
			this.MatchingReservationsRadioGroup.SetOnCheckedChangeListener(new MatchingReservationCheckChangedListener(this));
		}

		private void CheckButton_Click(object sender, System.EventArgs e)
		{
			if (string.IsNullOrEmpty(this.RoomNumberEditText.Text))
				return;

			if (this.CheckClickRegulator.GetAndSet(nameof(CheckButton_Click)))
				return;

			ResetMatchingReservations();

			this.CheckProgressBar.Visibility = ViewStates.Visible;

			GetCurrentReservationsForRoomNumberTask getCurrentReservationsForRoomNumberTask = new GetCurrentReservationsForRoomNumberTask(this, this.RoomNumberEditText.Text);
			getCurrentReservationsForRoomNumberTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		public void HandleGetCurrentReservationsForRoomNumber(List<Reservation> reservations, string message)
		{
			if (!UIHelper.IsActivityVisible(this))
				return;

			this.CheckClickRegulator.Reset(nameof(CheckButton_Click));
			this.CheckProgressBar.Visibility = ViewStates.Gone;

			if (reservations != null && message == null)
			{
				if (reservations.Any())
				{
					SetMatchingReservations(reservations);
					if (reservations.Count() > 1)
						UIHelper.ShowSnackBar(this, "Please Select Reservation", Snackbar.LengthShort);
				}
				else
				{
					UIHelper.ShowSnackBar(this, "No Running Reservations Found", Snackbar.LengthShort);
				}
			}
			else
			{
				UIHelper.ShowSnackBar(this, GetString(Resource.String.general_error_message), Snackbar.LengthShort);
			}
		}

		public void HandleMatchingReservationCheckChanged(int checkedRadioButtonId)
		{
			RadioButton radioBtn = this.FindViewById<RadioButton>(checkedRadioButtonId);
			string reservationCode = radioBtn.Tag.ToString();
			GetServicesForReservation(reservationCode);
		}

		public void HandleReservationRequestsForRoomNumber(List<IRequestModel> reservationRequests)
		{

		}

		private void SetMatchingReservations(List<Reservation> reservations)
		{
			//https://stackoverflow.com/questions/19929295/creating-radiogroup-programmatically
			foreach (Reservation reservation in reservations)
			{
				var radioButton = new RadioButton(this.MatchingReservationsRadioGroup.Context);
				radioButton.Text = $"{reservation.EMail ?? reservation.ReservationCode} - CheckIn:{reservation.CheckInDate.ToString("dd/MM/yyyy")} CheckOut: {reservation.CheckOutDate.ToString("dd/MM/yyyy")}";
				radioButton.Id = View.GenerateViewId();
				radioButton.Tag = reservation.ReservationCode;
				this.MatchingReservationsRadioGroup.AddView(radioButton);

				if (reservations.Count() == 1)
					radioButton.Checked = true;
			}
		}

		private void ResetMatchingReservations()
		{
			this.MatchingReservationsRadioGroup.RemoveAllViews();
		}

		private void GetServicesForReservation(string reservationCode)
		{
			//TODO: Show the Getting Services Reservation loader
			this.GetServicesForReservationCodeTask?.Cancel(true);
			this.GetServicesForReservationCodeTask = new GetServicesForReservationTask(this, reservationCode);
		}

		public void DisposeSubscriptions()
		{
			this.CheckClickRegulator?.Dispose();
			this.CheckClickRegulator = null;
			this.MatchingReservationsRadioGroup.SetOnCheckedChangeListener(null);

			this.CheckButton.Click -= CheckButton_Click;
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();

			int checkedRadioButtonId = this.MatchingReservationsRadioGroup.CheckedRadioButtonId;
			if (checkedRadioButtonId != default)
				existingExtras.PutInt("SelectedCheckedRadioButtonIdId", (int)checkedRadioButtonId);

			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override void OnDestroy()
		{
			//(this.ReservationRequestsRecycler?.GetAdapter() as IHotelAdapter)?.Destroy();
			//this.ReservationRequestsRecycler?.GetAdapter()?.Dispose();
			//this.ReservationRequestsRecycler.SetAdapter(null);

			base.OnDestroy();
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		private class MatchingReservationCheckChangedListener : Java.Lang.Object, RadioGroup.IOnCheckedChangeListener
		{
			private WeakReference<PaymentsMonitorActivity> weakActivity;

			public MatchingReservationCheckChangedListener(PaymentsMonitorActivity paymentsMonitorActivity)
			{
				this.weakActivity = new WeakReference<PaymentsMonitorActivity>(paymentsMonitorActivity);
			}

			public void OnCheckedChanged(RadioGroup group, int checkedId)
			{
				this.weakActivity.TryGetTarget(out PaymentsMonitorActivity activity);
				activity?.HandleMatchingReservationCheckChanged(checkedId);
			}
		}

		private class GetCurrentReservationsForRoomNumberTask : AsyncTask
		{
			private WeakReference<PaymentsMonitorActivity> weakActivity;
			private List<Reservation> Reservations;
			private string RoomNumber;
			private string message;

			public GetCurrentReservationsForRoomNumberTask(PaymentsMonitorActivity paymentsMonitorActivity, string roomNumber)
			{
				this.weakActivity = new WeakReference<PaymentsMonitorActivity>(paymentsMonitorActivity);
				this.RoomNumber = roomNumber;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = null;
				try
				{
					httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> GetCurrentReservationsForRoomNumber = async () =>
					{
						string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

						string partnerToken = await SecureStorage.GetAsync("PartnerToken");
						httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);

						HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetCurrentReservationsForRoomNumberUrl(this.RoomNumber));
						this.Reservations = JsonConvert.DeserializeObject<List<Reservation>>(resultsResponse.Content.ReadAsStringAsync().Result, new JsonSerializerSettings { DateFormatString = "dd/MM/yyyy" });
					};

					GetCurrentReservationsForRoomNumber().Wait();
				}
				catch (Exception ex)
				{
					this.weakActivity.TryGetTarget(out PaymentsMonitorActivity activity);
					if (activity != null)
					{
						//No internet connection
						if (ex.InnerException is Java.Net.UnknownHostException)
						{
							this.message = activity.GetString(Resource.String.no_internet_error);
						}
						//Any other error
						else
						{
							this.message = activity.GetString(Resource.String.general_error);
						}
					}
				}
				finally
				{
					httpClient?.Dispose();
				}
				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weakActivity.TryGetTarget(out PaymentsMonitorActivity activity);
				activity?.HandleGetCurrentReservationsForRoomNumber(this.Reservations, this.message);
			}
		}

		private class GetServicesForReservationTask : AsyncTask
		{
			private WeakReference<PaymentsMonitorActivity> weakActivity;
			private string reservationCode;
			private List<IRequestModel> reservationRequests;

			public GetServicesForReservationTask(PaymentsMonitorActivity paymentsMonitorActivity, string reservationCode)
			{
				this.weakActivity = new WeakReference<PaymentsMonitorActivity>(paymentsMonitorActivity);
				this.reservationCode = reservationCode;

			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				//TODO get all services from Firebase just like in the RequestedServices Fragment for that reservation code
				this.reservationRequests = new List<IRequestModel>();

				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weakActivity.TryGetTarget(out PaymentsMonitorActivity activity);
				activity?.HandleReservationRequestsForRoomNumber(this.reservationRequests);
			}
		}
	}
}