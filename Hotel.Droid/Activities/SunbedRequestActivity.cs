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

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class SunbedRequestActivity : AbstractActivity
	{
		private Query FirebaseSunbedRequestsQuery { get; set; }
		private ClickRegulator SubmitSunbedRequestClickRegulator { get; set; }
		private AlertDialog dialog;
		private CustomAlertDialog SunbedRequestDialog { get; set; }
		private Snackbar MessageSnackBar { get; set; }
		private IValueEventListener RequestsListener { get; set; }
		private Button TodayTimeButton { get; set; }
		private Button TomorrowTimeButton { get; set; }
		private ProgressBar SunbedRequestsProgressBar { get; set; }
		private RecyclerView SunbedRequestsRecycler { get; set; }
		private List<SunbedRequest> ExistingSunbedRequests { get; set; }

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
			this.ParentView = this.FindViewById<ConstraintLayout>(Resource.Id.activity_sunbed_request_constraint_layout);
			this.SunbedRequestsProgressBar = this.FindViewById<ProgressBar>(Resource.Id.activity_sunbed_request_requests_progress);
			this.SunbedRequestsRecycler = this.FindViewById<RecyclerView>(Resource.Id.activity_sunbed_request_times_recyclerView);
			this.TodayTimeButton = this.FindViewById<Button>(Resource.Id.activity_sunbed_request_date_selection_today_button);
			this.TomorrowTimeButton = this.FindViewById<Button>(Resource.Id.activity_sunbed_request_date_selection_tomorrow_button);

			if (this.ParentView == null || this.SunbedRequestsProgressBar == null ||
				this.SunbedRequestsRecycler == null || this.TodayTimeButton == null ||
				this.TomorrowTimeButton == null)
				return;

			if (this.SunbedRequestsRecycler.GetLayoutManager() == null)
				this.SunbedRequestsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

			this.SunbedRequestsRecycler.SaveEnabled = true;

			BindSubscriptions();
			InitFlow();
		}

		private void BindSubscriptions()
		{
			this.SubmitSunbedRequestClickRegulator = new ClickRegulator();

			this.TodayTimeButton.Click += TodayTimeButton_Click;
			this.TomorrowTimeButton.Click += TomorrowTimeButton_Click;

			//Create SunbedRequests Firebase Listener
			if (this.RequestsListener != null)
				this.FirebaseSunbedRequestsQuery?.RemoveEventListener(this.RequestsListener);

			if (this.FirebaseSunbedRequestsQuery == null)
			{
				string todayUnixTime = DroidUtils.GetCurrentDateUnixTimeMilliseconds().ToString();
				string tommorrowUnixTime = DroidUtils.GetTommorowDateUnixTimeMilliseconds().ToString();
				this.FirebaseSunbedRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.HotelServices.Sunbed)).OrderByChild("Date").StartAt(todayUnixTime).EndAt(tommorrowUnixTime);
			}

			this.RequestsListener = new SunbedRequestsListener(this);
			this.FirebaseSunbedRequestsQuery.AddListenerForSingleValueEvent(this.RequestsListener);
		}

		private void TomorrowTimeButton_Click(object sender, EventArgs e)
		{
			if (this.ExistingSunbedRequests == null)
			{
				this.TomorrowTimeButton.Selected = false;
				return;
			}

			this.TomorrowTimeButton.Selected = true;
			this.TodayTimeButton.Selected = false;

			DisplaySunbedRequests();
		}

		private void TodayTimeButton_Click(object sender, EventArgs e)
		{
			if (this.ExistingSunbedRequests == null)
			{
				this.TodayTimeButton.Selected = false;
				return;
			}

			this.TodayTimeButton.Selected = true;
			this.TomorrowTimeButton.Selected = false;
			DisplaySunbedRequests();
		}

		private void InitFlow()
		{
			this.SunbedRequestsRecycler.Visibility = ViewStates.Gone;
			this.SunbedRequestsProgressBar.Visibility = ViewStates.Visible;
			this.TodayTimeButton.Selected = true;
			this.TomorrowTimeButton.Selected = false;
		}

		public void DisposeSubscriptions()
		{
			this.ExistingSunbedRequests = null;

			this.SubmitSunbedRequestClickRegulator?.Dispose();
			this.SubmitSunbedRequestClickRegulator = null;

			this.TodayTimeButton.Click -= TodayTimeButton_Click;
			this.TomorrowTimeButton.Click -= TomorrowTimeButton_Click;

			this.MessageSnackBar?.Dismiss();
			this.MessageSnackBar = null;

			this.SunbedRequestDialog?.Dismiss();
			this.SunbedRequestDialog = null;
		}

		public void HandleSunbedRequests(List<SunbedRequest> sunbedRequests)
		{
			this.ExistingSunbedRequests = sunbedRequests;

			this.SunbedRequestsProgressBar.Visibility = ViewStates.Gone;

			DisplaySunbedRequests();

			this.SunbedRequestsRecycler.Visibility = ViewStates.Visible;
		}

		private void DisplaySunbedRequests()
		{
			if (this.TodayTimeButton.Selected)
			{
				List<SunbedRequest> existingSundebRequestsForToday = this.ExistingSunbedRequests.Where(request => request.Day == DroidUtils.GetCurrentDateUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();
				this.SunbedRequestsRecycler.SetAdapter(new SunbedRequestsAdapter(existingSundebRequestsForToday));
				this.SunbedRequestsRecycler.GetAdapter().NotifyDataSetChanged();
			}
			else if (this.TomorrowTimeButton.Selected)
			{
				List<SunbedRequest> existingSundebRequestsForTomorrow = this.ExistingSunbedRequests.Where(request => request.Day == DroidUtils.GetTommorowDateUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();
				this.SunbedRequestsRecycler.SetAdapter(new SunbedRequestsAdapter(existingSundebRequestsForTomorrow));
				this.SunbedRequestsRecycler.GetAdapter().NotifyDataSetChanged();
			}

			SunbedRequestsAdapter sunbedAdapter = this.SunbedRequestsRecycler.GetAdapter() as SunbedRequestsAdapter;
			if (sunbedAdapter == null)
				return;

			if (!sunbedAdapter.IsItemClickListenerSet())
				sunbedAdapter.SetItemClickListener(new SunbedRecyclerItemClickListener(this));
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

		public async Task SubmitSunbedRequest(string sunbedNumber, Enums.SunbedRequestTimeInterval timeInterval, string day)
		{
			bool isVerifiedUser = await IsVerifiedUser();
			if (!isVerifiedUser)
				return;

			if (this.SubmitSunbedRequestClickRegulator.GetAndSet(nameof(SubmitSunbedRequest), preventOtherClicks: true))
				return;

			_ = Task.Run(async () =>
			{
				string appCenterInstallId = HotelApplication.Instance.InstallationId;
				string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
				string roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();
				string email = (await SecureStorage.GetAsync("Email")).ToString();
				string userIdentifier = Utils.GetUserIdentifier(roomNumber, email);

				SunbedRequest sunbedRequest = SunbedRequestModelFactory.NewSunbedRequest(appCenterInstallId, reservationCode, int.Parse(roomNumber), userIdentifier, sunbedNumber, timeInterval, day);

				try
				{
					SubmitSunbedRequestResult submitSunbedRequestResult = null;
					using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
					{
						string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

						string jsonContent = JsonConvert.SerializeObject(sunbedRequest);
						StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

						HttpResponseMessage breakfastRequestResultsResponse = await httpClient.PostAsync(Urls.GetPostSunbedRequestUrl(), content);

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
							this.SunbedRequestDialog = new CustomAlertDialog(this, $"You reserver the sunbed {sunbedNumber}!", cancelAnimation: false);
							this.SunbedRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new SunbedRequestAlertDialogListener(this));
							this.SunbedRequestDialog.SetCancelable(false);
							this.SunbedRequestDialog.SetAnimationAndPlay("requested_service_accepted.json");
							this.SunbedRequestDialog.Show();
						});
					}
					else
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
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

				this.SubmitSunbedRequestClickRegulator.Reset(nameof(SubmitSunbedRequest));
			});
		}

		public void HandleBreakfastRequestDialogSelection()
		{
			this.Finish();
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
			else if (await ServicesProvider.Account.IsCurrentDateOutsizeReservationDates())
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

						if (!UIHelper.IsActivityVisible(this))
							return;

						MainThread.BeginInvokeOnMainThread(() =>
						{
							if (ServicesProvider.FirebaseClient.User == null)
							{
								if (this.dialog != null && this.dialog.IsShowing) { }
								else
								{
									this.dialog?.Dismiss();
									this.dialog = UIHelper.GetAlert(this, "Breakfast Request", GetString(Resource.String.general_error));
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

		private class SunbedRecyclerItemClickListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<SunbedRequestActivity> WeakSunbedRequestActivity { get; set; }
			public SunbedRecyclerItemClickListener(SunbedRequestActivity sunbedRequestActivity)
			{
				this.WeakSunbedRequestActivity = new WeakReference<SunbedRequestActivity>(sunbedRequestActivity);
			}

			public void OnClick(View v)
			{
				if (this.WeakSunbedRequestActivity.TryGetTarget(out SunbedRequestActivity sundebRequestActivity))
				{

				}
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
				if (activity != null && snapshot?.Value != null)
				{
					//TODO:
					//Handle the Snapshots if no entries found return a new emtpy list
					activity.HandleSunbedRequests(new List<SunbedRequest>());
				}
			}
		}
	}
}