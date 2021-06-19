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

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class SunbedRequestActivity : AbstractActivity
	{
		private Query FirebaseSunbedRequestsQuery { get; set; }
		private ClickRegulator SubmitSunbRequestClickRegulator { get; set; }
		private AlertDialog dialog;
		private CustomAlertDialog SunbedRequestDialog { get; set; }
		private Snackbar MessageSnackBar { get; set; }
		private IValueEventListener RequestsListener { get; set; }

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

			if (this.ParentView == null)
				return;

			BindSubscriptions();
			InitFlow();
		}

		private void BindSubscriptions()
		{
			this.SubmitSunbRequestClickRegulator = new ClickRegulator();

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

		private void InitFlow()
		{

		}

		public void DisposeSubscriptions()
		{
			this.SubmitSunbRequestClickRegulator?.Dispose();
			this.SubmitSunbRequestClickRegulator = null;

			this.MessageSnackBar?.Dismiss();
			this.MessageSnackBar = null;

			this.SunbedRequestDialog?.Dismiss();
			this.SunbedRequestDialog = null;
		}

		public void HandleSunbedRequests()
		{

		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override void OnDestroy()
		{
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

			if (this.SubmitSunbRequestClickRegulator.GetAndSet(nameof(SubmitSunbedRequest), preventOtherClicks: true))
				return;

			await Task.Run(async () =>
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
			});

			this.SubmitSunbRequestClickRegulator.Reset(nameof(SubmitSunbedRequest));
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

				}
			}
		}
	}
}