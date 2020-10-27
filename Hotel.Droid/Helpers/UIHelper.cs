using System;
using Android.App;
using Android.Content;
using Android.Views;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Activities;

namespace Hotel.Droid.Helpers
{
	public static class UIHelper
	{
		public static Snackbar GetSnackBar(View parentView, String message, int duration)
		{
			var snackBar = Snackbar.Make(
			 parentView,
			 message,
			 duration);

			return snackBar;
		}

		public static void ShowSnackBar(Activity forActivity, String message, int duration)
		{
			AbstractActivity currentActivity = (forActivity.Application as HotelApplication)?.GetCurrentActivity();
			View parentView = (forActivity as AbstractActivity)?.ParentView;

			//check if current Activity is visible
			if (forActivity.GetType() == currentActivity?.GetType() && parentView != null)
			{
				var snackBar = Snackbar.Make(
					parentView,
					message,
					duration);

				snackBar.Show();
			}
		}
		public static AlertDialog GetAlert(Context context, string title, string message)
		{
			AlertDialog.Builder dialogBuilder = new AlertDialog.Builder(context);
			AlertDialog alertDialog = dialogBuilder.Create();
			alertDialog.SetTitle(title);
			alertDialog.SetMessage(message);
			return alertDialog;
		}

		public static int[][] GetStates()
		{
			int[][] states = new int[][] {
				new int[] { Android.Resource.Attribute.StateEnabled}, // enabled
				new int[] {-Android.Resource.Attribute.StateEnabled}, // disabled
				new int[] {-Android.Resource.Attribute.StateChecked}, // unchecked
				new int[] { Android.Resource.Attribute.StatePressed}  // pressed
			};

			return states;
		}

	}
}