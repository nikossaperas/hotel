using System;
using Android.App;
using Android.Content;
using Android.Graphics;
using Android.Support.V4.Content.Res;
using Android.Text;
using Android.Text.Style;
using Android.Views;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Activities;
using Framework.Common;

namespace Hotel.Droid.Helpers
{
	public static class UIHelper
	{
		public static int LWidth { get; set; }
		public static int LHeight { get; set; }
		public static int PWidth { get; set; }
		public static int PHeight { get; set; }

		public static void SetLandscapeResizeDimensions(int w, int h)
		{
			LWidth = w;
			LHeight = h;
		}

		public static void SetPortraitResizeDimensions(int w, int h)
		{
			PWidth = w;
			PHeight = h;
		}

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

		public static void ShowAlert(Context context, string message)
		{
			AlertDialog.Builder dialogBuilder = new AlertDialog.Builder(context);
			AlertDialog alertDialog = dialogBuilder.Create();
			alertDialog.SetTitle(Constants.HotelName);
			alertDialog.SetMessage(message);
			alertDialog.SetButton((int)DialogButtonType.Neutral, "OK", new AlertDialogListener(alertDialog));
			alertDialog.Show();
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

		public static string GetThingsToDoImageUrl(string imageName)
		{
			return string.Format("http://ilianthoshouses.com/ThingsToDoItemsImages/{0}", imageName);
		}
		public static string GetWeatherNotificationImageUrl()
		{
			return string.Format("http://www.ilianthoshouses.com/Images/General/PlatformSelector_Small.jpg");
		}
		public static string GetMealMenuUrl()
		{
			return string.Format("http://ilianthoshouses.com/GetMealMenu");
		}

		public static string GetPostMealMenuUrl()
		{
			return string.Format("http://ilianthoshouses.com/PostMealMenu");
		}
		public static string GetPostMealMenuItemUrl()
		{
			return string.Format("http://ilianthoshouses.com/AddMealMenuItem");
		}
		public static string GetinfoItemImageUrl(string imageName)
		{
			return string.Format("http://ilianthoshouses.com/InfoItemsImages/{0}", imageName);
		}
		public static string GetVerifyPartnerUrl(string partnerCode, string installationId)
		{
			return $"https://ilianthoshouses.com/VerifyPartner/{partnerCode}/{installationId}";
		}
		public static string GetNotificationImageUrl(string imageName)
		{
			return string.Format("http://ilianthoshouses.com/NotificationImages/{0}", imageName);
		}
		public static string GetMealImageUrl(string imageName, int quality, int width, int height)
		{
			return string.Format("http://ilianthoshouses.com/MealImages/{0}/{1}/{2}/{3}", imageName, quality, width, height);
		}

		public static string GetNotificationUrl(string notificationId)
		{
			return string.Format("http://ilianthoshouses.com/Notifications/en/{0}?type=json", notificationId);
		}

		public static string GetSubmitPaymentUrl(string requestKey, string requestType, string installationId, string paymentId)
		{
			return $"https://www.ilianthoshouses.com/Checkouts/SubmitPayment/{requestKey}/{requestType}/{installationId}/{paymentId}";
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

		public static SpannableStringBuilder GetBoldPartString(string title, string baseText)
		{
			var spannable = new SpannableStringBuilder(title + baseText);
			spannable.SetSpan(new StyleSpan(TypefaceStyle.Bold), 0, title.Length, SpanTypes.ExclusiveExclusive);
			return spannable;
		}

		public static SpannableString GetBoldString(char[] chars)
		{
			var actualTitle = new System.String(chars);
			var spannable = new SpannableString(actualTitle);
			spannable.SetSpan(new StyleSpan(TypefaceStyle.Bold), 0, actualTitle.Length, SpanTypes.ExclusiveExclusive);
			return spannable;
		}

		public static SpannableString GetSpannableWithFontForString(Context context, string input)
		{
			SpannableString result = new SpannableString(input);
			result.SetSpan(new CustomTypefaceSpan(ResourcesCompat.GetFont(context, Resource.Font.Laila)), 0, result.Length(), SpanTypes.ExclusiveExclusive);
			return result;
		}

		public static Android.Graphics.Color GetTransparentColor()
		{
			return Android.Graphics.Color.ParseColor("#70beccdb");
		}

		public static Android.Graphics.Color GetDarkTransparentColor()
		{
			return Android.Graphics.Color.ParseColor("#95beccdb");
		}
	}
}