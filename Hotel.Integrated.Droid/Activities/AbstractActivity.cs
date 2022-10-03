using Android;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Views.InputMethods;
using AndroidX.AppCompat.App;
using FFImageLoading;
using Google.Android.Material.Snackbar;
using System;
using System.Threading.Tasks;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Droid.Activities
{
	[Activity(Label = "AbstractActivity")]
	public abstract class AbstractActivity : AppCompatActivity
	{
		private Snackbar lostInternetAccessSnackBar;
		public View ParentView { get; set; }

		protected override void OnCreate(Bundle savedInstanceState)
		{ 
			Xamarin.Essentials.Platform.Init(this, savedInstanceState);
			base.OnCreate(savedInstanceState);
		}

		public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
		{
			Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);
			base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
		}

		public void HideKeyboard()
		{
			//Hide the keyboard		
			var windowtoken = this.ParentView?.WindowToken;
			if (windowtoken == null)
				return;

			InputMethodManager imm = (InputMethodManager)(this).GetSystemService(Context.InputMethodService);
			imm?.HideSoftInputFromWindow(windowtoken, HideSoftInputFlags.None);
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

		public void LostInternetAccess()
		{
			this.lostInternetAccessSnackBar = Snackbar.Make(FindViewById(Android.Resource.Id.Content), Resource.String.InternetAccessLost, Snackbar.LengthIndefinite);
			this.lostInternetAccessSnackBar.View.SetBackgroundColor(Android.Graphics.Color.DarkRed);
			this.lostInternetAccessSnackBar.Show();
		}

		public virtual void RegainedInternetAccessAction()
		{

		}

		public void RegainedInternetAccess()
		{
			this.lostInternetAccessSnackBar?.Dismiss();
			this.lostInternetAccessSnackBar = null;
			Snackbar snackBar = Snackbar.Make(FindViewById(Android.Resource.Id.Content), Resource.String.InternetAccessReestablished, Snackbar.LengthShort);
			snackBar.View.SetBackgroundColor(Android.Graphics.Color.DarkGreen);
			snackBar.Show();

			RegainedInternetAccessAction();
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

			GC.Collect(0);
			base.OnTrimMemory(level);
		}

		protected override void OnDestroy()
		{			
			base.OnDestroy();
		}

		public override void OnLowMemory()
		{
			GC.Collect(GC.MaxGeneration);
			base.OnLowMemory();
		}
	}
}