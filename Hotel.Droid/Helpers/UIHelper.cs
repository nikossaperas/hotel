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
		public static int LWidth { get; set; }
		public static int LHeight { get; set; }
		public static int PWidth { get; set; }
		public static int PHeight { get; set; }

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

		public static int GetResizeImageWidth(string image)
		{
			if (!string.IsNullOrEmpty(image) && image.StartsWith("Portrait"))
			{
				return PWidth;
			}
			else
			{
				return LWidth;
			}
		}

		public static int GetResizeImageHeight(string image)
		{
			if (!string.IsNullOrEmpty(image) && image.StartsWith("Portrait"))
			{
				return PHeight;
			}
			else
			{
				return LHeight;
			}
		}

		public static string GetHouseImageUrl(string imageName, int quality, int width, int height)
		{
			return string.Format("http://ilianthoshouses.com/HouseImages/{0}/{1}/{2}/{3}", imageName, quality, width, height);
		}

		public static string GetinfoItemImageUrl(string imageName)
		{
			return string.Format("http://ilianthoshouses.com/InfoItemsImages/{0}", imageName);
		}

		public static string GetDimensionRatio(string image)
		{
			if (!string.IsNullOrEmpty(image) && image.StartsWith("Portrait"))
			{
				return "h 2,3";
			}
			else
			{
				return "h 3,2";
			}
		}

		public static string GetUserIdentifierDisplayText(string userIdentifierText)
		{
			int index = userIdentifierText.IndexOf("(", StringComparison.OrdinalIgnoreCase);
			if (index > 0)
			{
				return userIdentifierText.Substring(0, index).Trim();
			}
			else
			{
				return userIdentifierText;
			}
		}
	}
}