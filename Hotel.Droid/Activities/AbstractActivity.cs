using Android.App;
using Android.Content;
using Android.Runtime;
using Android.Views;
using AndroidX.AppCompat.App;
using FFImageLoading;
using Google.Android.Material.Snackbar;
using System.Threading.Tasks;

namespace Hotel.Droid.Activities
{
	[Activity(Label = "AbstractActivity")]
	public abstract class AbstractActivity : AppCompatActivity
	{
		private Snackbar lostInternetAccessSnackBar;
		public View ParentView { get; set; }

		public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
		{
			Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);
			base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
		}

		//public void SetToolBarTitle(string title)
		//{
		//	Toolbar toolbar = FindViewById<Toolbar>(Resource.Id.toolbar);
		//	TextView toolBarTitleTextView = toolbar?.FindViewById<TextView>(Resource.Id.activity_toolbar_title);

		//	if (toolBarTitleTextView != null)
		//		toolBarTitleTextView.Text = title;

		//	SupportActionBar.SetDisplayShowTitleEnabled(false);
		//}

		//public void SetLocale()
		//{
		//	var locale = new Java.Util.Locale("en_US");

		//	if (Build.VERSION.SdkInt >= Android.OS.BuildVersionCodes.N)
		//	{
		//		Java.Util.Locale.SetDefault(Java.Util.Locale.Category.Display, locale);
		//	}

		//	var config = new Android.Content.Res.Configuration { Locale = locale };
		//	this.BaseContext.Resources.UpdateConfiguration(config, this.BaseContext.Resources.DisplayMetrics);
		//}

		public void LostInternetAccess()
		{
			this.lostInternetAccessSnackBar = Snackbar.Make(FindViewById(Android.Resource.Id.Content), Resource.String.InternetAccessLost, Snackbar.LengthIndefinite);
			this.lostInternetAccessSnackBar.View.SetBackgroundColor(Android.Graphics.Color.DarkRed);
			this.lostInternetAccessSnackBar.Show();
		}

		public void RegainedInternetAccess()
		{
			this.lostInternetAccessSnackBar?.Dismiss();
			this.lostInternetAccessSnackBar = null;
			Snackbar snackBar = Snackbar.Make(FindViewById(Android.Resource.Id.Content), Resource.String.InternetAccessReestablished, Snackbar.LengthShort);
			snackBar.View.SetBackgroundColor(Android.Graphics.Color.DarkGreen);
			snackBar.Show();
		}		

		public override void OnTrimMemory([GeneratedEnum] TrimMemory level)
		{
			switch (level)
			{
				case TrimMemory.Moderate:
				case TrimMemory.RunningLow:
				case TrimMemory.RunningCritical:
					{
						Task.Run(async () => { await ImageService.Instance.InvalidateCacheAsync(FFImageLoading.Cache.CacheType.Memory); });
						break;
					}
			}
			base.OnTrimMemory(level);
		}
	}
}