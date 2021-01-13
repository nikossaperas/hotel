using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Hotel.Droid.Helpers;
using Xamarin.Essentials;
using System.Threading.Tasks;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class ServiceRequestNotificationActivity: AbstractActivity
	{
		private TextView messageTextView;
		private string notificationId;
		private string notificationMessage;
		private string notificationData;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_service_request_notification);
			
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

			titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, "Requested Service Notification");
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

			this.messageTextView = this.FindViewById<TextView>(Resource.Id.activity_service_request_message_textview);

			Task.Run(async () =>
			{
				string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");

				MainThread.BeginInvokeOnMainThread(() =>
				{
					this.messageTextView.Text = serverApiToken;


				});
			});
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

	}
}