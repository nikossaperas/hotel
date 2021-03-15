using System;
using System.Net.Http;
using System.Threading.Tasks;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using FFImageLoading;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.Helpers;
using Hotel.Droid.Services;
using Microsoft.AppCenter.Crashes;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class EventActivity : AbstractActivity
	{
		private GetNotificationTask getNotificationTask;
		private TextView notificationTextView;
		private ImageView notificationImageView;
		private TextView notificationMessageTextView;
		private ProgressBar progressBar;
		private string notificationId;
		private string notificationMessage;
		private bool comingFromEvent;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_event);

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

		private void Init()
		{
			this.notificationId = this.Intent?.GetStringExtra("NotificationId");
			if (string.IsNullOrEmpty(this.notificationId))
			{
				Finish();
			}

			this.comingFromEvent = this.Intent?.GetBooleanExtra("Event", default(bool)) ?? default(bool);

			this.notificationTextView = FindViewById<TextView>(Resource.Id.notification_textview);
			this.progressBar = FindViewById<ProgressBar>(Resource.Id.notification_progressbar_loading);
			this.notificationMessageTextView = FindViewById<TextView>(Resource.Id.notification_txt_message);
			this.notificationImageView = FindViewById<ImageView>(Resource.Id.notification_imageView);

			if (int.TryParse(this.notificationId, out int eventNotificationId) && eventNotificationId > 0)
			{
				this.progressBar.Visibility = ViewStates.Visible;
				this.notificationTextView.Visibility = ViewStates.Gone;
				this.notificationMessageTextView.Visibility = ViewStates.Gone;

				this.getNotificationTask = new GetNotificationTask(this, int.Parse(this.notificationId));
				this.getNotificationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
			else
			{
				this.notificationMessage = this.Intent?.GetStringExtra("NotificationMessage");
				this.notificationTextView.Text = this.notificationMessage;
				this.notificationMessageTextView.Text = string.Empty;

				//Weather notification message
				if (int.TryParse(this.notificationId, out int intNotificationId) && intNotificationId == -99)
				{
					Task.Run(async () =>
					{
						try
						{
							await ImageService.Instance
								.LoadUrl(Urls.GetWeatherNotificationImageUrl())
								.Success(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.Norifiacation.ToString(), "WeatherNotificationMessage"); })
								.Retry(3)
								.CacheKey("WeatherNotificationMessage")
								.FadeAnimation(true)
								.IntoAsync(this.notificationImageView);
						}
						catch (Exception ex)
						{
							Crashes.TrackError(ex);
						}
					});
				}

				this.progressBar.Visibility = ViewStates.Gone;
				this.notificationTextView.Visibility = ViewStates.Visible;
				this.notificationMessageTextView.Visibility = ViewStates.Gone;
			}

			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
			{
				string titleString = this.comingFromEvent ? GetString(Resource.String.Event) : GetString(Resource.String.Notification);
				titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, titleString);
			}
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutString("NotificationId", this.notificationId);
			existingExtras.PutString("NotificationMessage", this.notificationMessage);
			existingExtras.PutBoolean("Event", this.comingFromEvent);
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		private void DisposeSubscriptions()
		{
			this.notificationImageView?.SetImageDrawable(null);
			try
			{
				ImageService.Instance.CancelWorkForView(this.notificationImageView);
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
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

		public void HandleModel(EventItem eventItem, string message)
		{
			if (eventItem != null)
			{
				this.notificationTextView.Visibility = ViewStates.Visible;
				this.notificationTextView.Text = eventItem.Text;

				Task.Run(async () =>
				{
					try
					{
						await ImageService.Instance
							.LoadUrl(Urls.GetEventsImageUrl(eventItem.ImageName))
							.Success(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.Norifiacation.ToString(), eventItem.ImageName); })
							.Retry(3)
							.CacheKey(eventItem.ImageName)
							.FadeAnimation(true)
							.IntoAsync(this.notificationImageView);
					}
					catch (Exception ex)
					{
						Crashes.TrackError(ex);
					}
				});

				this.progressBar.Visibility = ViewStates.Gone;
				this.notificationMessageTextView.Visibility = ViewStates.Gone;
			}
			else
			{
				this.progressBar.Visibility = ViewStates.Gone;
				this.notificationMessageTextView.Visibility = ViewStates.Visible;
				this.notificationMessageTextView.Text = message;
				this.notificationTextView.Visibility = ViewStates.Gone;
			}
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

		private class GetNotificationTask : AsyncTask
		{
			private WeakReference<EventActivity> notificationActivity;
			private EventItem EventItem;
			private string message;
			private int notificationId;

			public GetNotificationTask(EventActivity activity, int notificationId)
			{
				this.notificationActivity = new WeakReference<EventActivity>(activity);
				this.notificationId = notificationId;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = null;
				try
				{
					httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> GetModels = async () =>
					{
						HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetEventUrl(this.notificationId.ToString()));
						this.EventItem = Newtonsoft.Json.JsonConvert.DeserializeObject<EventItem>(resultsResponse.Content.ReadAsStringAsync().Result); ;
					};

					GetModels().Wait();
				}
				catch (Exception ex)
				{
					this.notificationActivity.TryGetTarget(out EventActivity activity);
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
				this.notificationActivity.TryGetTarget(out EventActivity activity);
				activity?.HandleModel(this.EventItem, this.message);
			}
		}
	}
}