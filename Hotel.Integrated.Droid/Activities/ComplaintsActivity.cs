using System;
using Android.OS;
using Android.Views;
using Android.App;
using Android.Content.PM;
using Android.Widget;
using Hotel.Integrated.Droid.Helpers;
using AndroidX.AppCompat.Widget;
using Android.Text.Method;
using Android.Views.InputMethods;
using Android.Content;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Hotel.Integrated.Droid.Services;
using Newtonsoft.Json;
using Framework.Models;
using System.Net.Http;
using System.Text;
using Framework.Helpers;
using Hotel.Integrated.Droid.CustomViews;
using Google.Android.Material.Snackbar;
using Microsoft.AppCenter.Crashes;
using AndroidX.ConstraintLayout.Widget;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class ComplaintsActivity : AbstractActivity
	{
		private AppCompatEditText complaintsEditText;
		private Button complaintsSubmitButton;
		private ProgressBar complaintsSubmitProrgessBar;
		private CustomAlertDialog ComplaintSubmitDialog;
		private Snackbar MessageSnackBar { get; set; }

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_complaints);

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

			titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, "Complaints");
			this.SupportActionBar.CustomView = titleBarView;
		}

		public void Init()
		{
			this.ParentView = this.FindViewById<ConstraintLayout>(Resource.Id.activity_complaints_constraint_layout);
			this.complaintsEditText = this.FindViewById<AppCompatEditText>(Resource.Id.activity_complaints_edittext);
			this.complaintsSubmitButton = this.FindViewById<Button>(Resource.Id.activity_complaints_submit_complaints_button);
			this.complaintsSubmitProrgessBar = this.FindViewById<ProgressBar>(Resource.Id.activity_complaints_submit_progressbar);

			if (this.ParentView == null || this.complaintsEditText == null || 
				this.complaintsSubmitButton == null || this.complaintsSubmitProrgessBar == null)
				return;

			this.complaintsEditText.VerticalScrollBarEnabled = true;
			this.complaintsEditText.MovementMethod = new ScrollingMovementMethod();
			this.complaintsEditText.RequestFocus();

			BindSubscriptions();
		}

		private void BindSubscriptions()
		{
			this.complaintsSubmitButton.Click += ComplaintsSubmitButton_Click;
		}

		private void ComplaintsSubmitButton_Click(object sender, EventArgs e)
		{
			try
			{
				this.complaintsSubmitProrgessBar.Visibility = ViewStates.Visible;

				string complaintMessage = this.complaintsEditText.Text;

				_ = Task.Run(async () =>
				{
					using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
					{
						string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

						string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
						httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);

						string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
						string roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();

						string installationId = HotelApplication.Instance.InstallationId;

						Complaint complaintModel = new Complaint { ReservationCode = reservationCode,InstallationId = installationId, RoomNumber = roomNumber, Message = complaintMessage };

						string jsonContent = JsonConvert.SerializeObject(complaintModel);
						StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
 
						HttpResponseMessage complaintPostRequestResultsResponse = await httpClient.PostAsync(Urls.GetPostComplaintUrl(), content);

						MainThread.BeginInvokeOnMainThread(() =>
						{
							if (!UIHelper.IsActivityVisible(this))
								return;

							this.complaintsSubmitProrgessBar.Visibility = ViewStates.Gone;

							if (complaintPostRequestResultsResponse.IsSuccessStatusCode)
							{
									//show succes alert
									this.ComplaintSubmitDialog = new CustomAlertDialog(this, "Your complaint has beed submited", cancelAnimation: false);
								this.ComplaintSubmitDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new CopmlaintSubmitDialogListener(this));
								this.ComplaintSubmitDialog.SetCancelable(false);
								this.ComplaintSubmitDialog.SetAnimationAndPlay("requested_service_accepted.json");

								this.ComplaintSubmitDialog.Show();
							}
							else
							{
								this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, this.GetString(Resource.String.general_error), Snackbar.LengthShort);
								this.MessageSnackBar.Show();
							}
						});

					}
				});
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		public void HandleComplaintSubmitDialogSelection()
		{
			Finish();
		}

		protected override void OnResume()
		{
			Init();
			ShowKeyboard();
			base.OnResume();
		}

		public void DisposeSubscriptions()
		{
			this.complaintsSubmitButton.Click -= ComplaintsSubmitButton_Click;

			this.MessageSnackBar?.Dismiss();
			this.MessageSnackBar = null;

			this.ComplaintSubmitDialog?.Dismiss();
			this.ComplaintSubmitDialog = null;
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		private void ShowKeyboard()
		{
			//Show Keyboard
			InputMethodManager imm = (InputMethodManager)(this).GetSystemService(Context.InputMethodService);
			imm?.ShowSoftInput(this.complaintsEditText,ShowFlags.Implicit);
		}

		private class CopmlaintSubmitDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
		{
			private WeakReference<ComplaintsActivity> weakActivity;

			public CopmlaintSubmitDialogListener(ComplaintsActivity activity)
			{
				this.weakActivity = new WeakReference<ComplaintsActivity>(activity);
			}

			public void OnClick(IDialogInterface dialog, int which)
			{
				this.weakActivity.TryGetTarget(out ComplaintsActivity activity);
				activity?.HandleComplaintSubmitDialogSelection();
			}
		}
	}
}