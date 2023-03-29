using System;
using Android.App;
using Android.Content;
using Android.Graphics;
using Android.Text;
using Android.Text.Style;
using Android.Views;
using AndroidX.Core.Content.Resources;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Activities;
using Framework.Common;
using Hotel.Droid.Listeners;
using Microsoft.AppCenter.Crashes;
using System.Collections.Generic;
using Android.OS;
using System.Threading.Tasks;
using FFImageLoading;
using Hotel.Droid.Services;
using Framework.Helpers;
using Android.Util;

namespace Hotel.Droid.Helpers
{
    public static class UIHelper
    {
        public static Snackbar GetSnackBar(View parentView, string message, int duration)
        {
            Snackbar snackBar = Snackbar.Make(
             parentView,
             message,
             duration);

            return snackBar;
        }

        public static void ShowSnackBar(Activity activity, string message, int duration, View view = null, bool centerMessage = false)
        {
            View parentView = view ?? (activity as AbstractActivity)?.ParentView;

            //check if current Activity is visible
            if (IsActivityVisible(activity) && parentView != null)
            {
                Snackbar snackBar = Snackbar.Make(parentView, message, duration);

                if (activity is MainActivity mainActivity)
                {
                    var bottomNavigationView = mainActivity.GetBottomNamvigationView();
                    if (bottomNavigationView != null)
                        snackBar.SetAnchorView(bottomNavigationView);
                }

                //https://stackoverflow.com/questions/32668217/android-snackbar-textalignment-in-center
                if (centerMessage)
                {
                    var snackabarTextView = snackBar.View.FindViewById(Resource.Id.snackbar_text) as Android.Widget.TextView;
                    if (snackabarTextView != null)
                    {
                        snackabarTextView.Gravity = GravityFlags.CenterHorizontal;
                        if (Build.VERSION.SdkInt >= BuildVersionCodes.JellyBeanMr1)
                            snackabarTextView.TextAlignment = TextAlignment.Center;
                    }
                }

                snackBar.Show();
            }
        }

        public static bool IsActivityVisible(Activity activity)
        {
            try
            {
                if (activity == null || activity.IsFinishing || activity.IsDestroyed)
                    return false;

                //Current activity is null when this method is called from OnResume event
                AbstractActivity currentActivity = HotelApplication.Instance?.GetCurrentActivity();

                if (currentActivity != null)
                {
                    if (activity.GetType() != currentActivity.GetType() || !ReferenceEquals(activity, currentActivity))
                        return false;
                }

                if (activity is AndroidX.AppCompat.App.AppCompatActivity appCompatActivity)
                {
                    if (appCompatActivity.Lifecycle.CurrentState.IsAtLeast(AndroidX.Lifecycle.Lifecycle.State.Started))
                    {
                        return true;
                    }
                }

                return false;
            }
            catch (ObjectDisposedException)
            {
                return false;
            }
        }

        public static DroidPages? GetCurrentPage(Activity activity)
        {
            MainActivity mainactivity = activity as MainActivity;
            if (mainactivity == null)
                return null;

            return mainactivity.GetCurrentPage();
        }

        public static AlertDialog GetAlert(Context context, string title, string message)
        {
            AlertDialog.Builder dialogBuilder = new AlertDialog.Builder(context);
            AlertDialog alertDialog = dialogBuilder.Create();
            alertDialog?.SetTitle(title);
            alertDialog?.SetMessage(message);
            return alertDialog;
        }

        public static void ShowAlert(Activity activity, string message)
        {
            AlertDialog.Builder dialogBuilder = new AlertDialog.Builder(activity);
            AlertDialog alertDialog = dialogBuilder.Create();
            alertDialog?.SetTitle(Constants.HotelName);
            alertDialog?.SetMessage(message);
            alertDialog?.SetButton((int)DialogButtonType.Positive, "OK", new AlertDialogListener(alertDialog));
            if (IsActivityVisible(activity))
                alertDialog?.Show();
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

        public static float GetStandardImageWidth()
        {
            DisplayMetrics displayMetrics = HotelApplication.Context.Resources.DisplayMetrics;
            float dpWidth = displayMetrics.WidthPixels / displayMetrics.Density;
            return dpWidth;
        }

        public static float GetStandardImageHeight()
        {
            var width = GetStandardImageWidth();
            return (float)(2.0 / 3.0) * width;
        }

        public static SpannableStringBuilder GetBoldPartString(string title, string baseText)
        {
            SpannableStringBuilder spannable = new SpannableStringBuilder(title + baseText);
            spannable.SetSpan(new StyleSpan(TypefaceStyle.Bold), 0, title.Length, SpanTypes.ExclusiveExclusive);
            return spannable;
        }

        public static SpannableString GetBoldString(char[] chars)
        {
            string actualTitle = new string(chars);
            SpannableString spannable = new SpannableString(actualTitle);
            spannable.SetSpan(new StyleSpan(TypefaceStyle.Bold), 0, actualTitle.Length, SpanTypes.ExclusiveExclusive);
            return spannable;
        }

        public static SpannableString GetSpannableWithFontForString(Context context, string input)
        {
            SpannableString result = new SpannableString(input);
            result.SetSpan(new CustomTypefaceSpan(ResourcesCompat.GetFont(context, Resource.Font.Laila)), 0, result.Length(), SpanTypes.ExclusiveExclusive);
            return result;
        }

        public static Color GetTransparentColor()
        {
            return Color.ParseColor("#70beccdb");
        }

        public static Color GetDarkTransparentColor()
        {
            return Color.ParseColor("#95beccdb");
        }

        public static Color GetPrimaryDarkColor()
        {
            return Color.ParseColor("#1B3147");
        }

        public static Color GetRedColor()
        {
            return Color.ParseColor("#990000");
        }

        public static Color GetWhiteColor()
        {
            return Color.ParseColor("#FFFFFF");
        }

        public static Bitmap CovertBitmapToGrayscale(Bitmap srcImage)
        {
            try
            {
                Bitmap bmpGrayscale = Bitmap.CreateBitmap(srcImage.Width, srcImage.Height, Bitmap.Config.Argb8888);

                Canvas canvas = new Canvas(bmpGrayscale);
                Paint paint = new Paint();

                ColorMatrix cm = new ColorMatrix();
                cm.SetSaturation(0);
                paint.SetColorFilter(new ColorMatrixColorFilter(cm));
                canvas.DrawBitmap(srcImage, 0, 0, paint);

                return bmpGrayscale;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
                return null;
            }
        }

        public static int GetFadeOutAnimationDuration()
        {
            return 3000;
        }

        public static List<View> GetAllChildren(View v)
        {

            if (!(v is ViewGroup))
            {
                List<View> viewArrayList = new List<View>();
                viewArrayList.Add(v);
                return viewArrayList;
            }

            List<View> result = new List<View>();

            ViewGroup viewGroup = (ViewGroup)v;
            for (int i = 0; i < viewGroup.ChildCount; i++)
            {
                View child = viewGroup.GetChildAt(i);

                //Do not add any parents, just add child elements
                result.AddRange(GetAllChildren(child));
            }
            return result;
        }

        public static int GetStandardImageHalfHeightInPixels()
        {
            int standardImageHeightInPixels = DroidUtils.GetPixelsFromDP(HotelApplication.Context, (int)GetStandardImageHeight());
            return  (int)Math.Ceiling(standardImageHeightInPixels/2.0);
        }

        public static void PreloadRequiredImages()
        {
            try
            {
                if (!ServicesProvider.ImageKeysHolder.IsImageInCache($"ImageLoading_{default(int)}_{UIHelper.GetStandardImageHalfHeightInPixels()}", Enums.ImageType.Common.ToString()))
                    UIHelper.PreloadRequiredImage("ImageLoading", default(int), UIHelper.GetStandardImageHalfHeightInPixels());
            }
            catch (Exception)
            {

            }
        }

        public static void PreloadRequiredImage(string imageName, int width, int height)
        {
            try
            {
                Task.Run(async () =>
                    {
                        FFImageLoading.Work.TaskParameter getLoadingImageTask = ImageService.Instance
                        .LoadUrl(Urls.GetGifImageUrl(imageName, width, height))
                        .CacheKey($"{imageName}_{width}_{height}")
                        .DownSample(width, height)
                        .Retry(Constants.ImageRetryAttempts)
                        .Success(() =>
                        {
                            ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.Common.ToString(), $"{imageName}_{width}_{height}");
                        });
                        await getLoadingImageTask.PreloadAsync();
                    });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }
    }
}