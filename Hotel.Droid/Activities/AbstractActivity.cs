using Android.App;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Android.Support.V7.App;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Helpers;

namespace Hotel.Droid.Activities
{
	[Activity(Label = "AbstractActivity")]
	public abstract class AbstractActivity : AppCompatActivity
	{
		private Snackbar LostInternetAccessSnackBar;
		private Android.App.AlertDialog ImportantMessageAlertDialog;
		public View ParentView { get; set; }

		public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
		{
			Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

			base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
		}

		public void SetToolBarTitle(string title)
		{
			var toolbar = FindViewById<Android.Support.V7.Widget.Toolbar>(Resource.Id.toolbar);
			TextView mTitle = toolbar.FindViewById<TextView>(Resource.Id.activity_toolbar_title);
			mTitle.Text = title;
			SupportActionBar.SetDisplayShowTitleEnabled(false);
		}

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

		public void ShowAlertMessage(string message)
		{
			this.ImportantMessageAlertDialog?.Dismiss();
			this.ImportantMessageAlertDialog = UIHelper.GetAlert(this, "Important!", message);
			this.ImportantMessageAlertDialog.Show();
		}

		public void LostInternetAccess()
		{
			this.LostInternetAccessSnackBar = Snackbar.Make(FindViewById(Android.Resource.Id.Content), "Internet Access Lost!", Snackbar.LengthIndefinite);
			this.LostInternetAccessSnackBar.View.SetBackgroundColor(Android.Graphics.Color.DarkRed);
			this.LostInternetAccessSnackBar.Show();
		}

		public void RegainedInternetAccess()
		{
			this.LostInternetAccessSnackBar?.Dismiss();
			this.LostInternetAccessSnackBar = null;
			Snackbar snackbar = Snackbar.Make(FindViewById(Android.Resource.Id.Content), "Internet Access Reestablished!", Snackbar.LengthShort);
			snackbar.View.SetBackgroundColor(Android.Graphics.Color.DarkGreen);
			snackbar.Show();
		}
	}
}