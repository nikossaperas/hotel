using System;
using Android.App;
using Android.Content;
using Android.Graphics;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Com.Airbnb.Lottie;
using Hotel.Integrated.Droid.Helpers;
using Microsoft.AppCenter.Crashes;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.CustomViews
{
	public sealed class CustomAlertDialog : AlertDialog
	{
		public enum Selection
		{
			Positive,
			Negative
		}

		private View titleView { get; }

		public CustomAlertDialog(Context context, string message, bool cancelAnimation = false) : base(context)
		{
			this.titleView = LayoutInflater.From(context)?.Inflate(Resource.Layout.alert_custom_title, null);
			this.SetCustomTitle(this.titleView);
			this.SetMessage(message);
			this.SetOnDismissListener(new CustomAlertDialogDismissListener());
			this.SetOnShowListener(new CustomAlertDialogShowListener());

			if (this.titleView?.FindViewById(Resource.Id.custom_alert_loading_animation) is LottieAnimationView loadingAnimation)
			{
				if (cancelAnimation)
				{
					loadingAnimation.CancelAnimation();
					loadingAnimation.Visibility = ViewStates.Gone;
				}
				else
				{
					loadingAnimation.Progress = 0f;
					loadingAnimation.Speed = 2;
					loadingAnimation.RepeatCount = LottieDrawable.Infinite;
					loadingAnimation.Visibility = ViewStates.Visible;
					loadingAnimation.PlayAnimation();
				}
			}
		}

		public void SetTextAlignCenter()
		{
			try
			{
				TextView messageText = (TextView)this.FindViewById(Android.Resource.Id.Message);
				if (messageText != null)
				{					   	
					messageText.Gravity = GravityFlags.Center;
				}
			}
			catch(Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		public void SetAnimationAndPlay(string lottieFileName)
		{
			if (this.titleView?.FindViewById(Resource.Id.custom_alert_loading_animation) is LottieAnimationView loadingAnimation)
			{
				loadingAnimation.SetAnimation(lottieFileName);
				loadingAnimation.Progress = 0f;
				loadingAnimation.Speed = 2;
				loadingAnimation.RepeatCount = LottieDrawable.Infinite;
				loadingAnimation.Visibility = ViewStates.Visible;
				loadingAnimation.RepeatCount = 1;
				loadingAnimation.PlayAnimation();
			}
		}

		public void SetMessageAndAnimation(string message, bool cancelAnimation = false)
		{
			this.SetMessage(message);

			if (this.titleView?.FindViewById(Resource.Id.custom_alert_loading_animation) is LottieAnimationView loadingAnimation)
			{
				if (cancelAnimation)
				{
					loadingAnimation.CancelAnimation();
					loadingAnimation.Visibility = ViewStates.Gone;
				}
				else
				{
					if (loadingAnimation.Visibility == ViewStates.Gone)
					{
						loadingAnimation.Progress = 0f;
						loadingAnimation.Speed = 2;
						loadingAnimation.RepeatCount = LottieDrawable.Infinite;
						loadingAnimation.Visibility = ViewStates.Visible;
						loadingAnimation.PlayAnimation();
					}
				}
			}
		}

		public void SetMessageAndResetAnimation(string message)
		{
			this.SetMessage(message);

			if (this.titleView?.FindViewById(Resource.Id.custom_alert_loading_animation) is LottieAnimationView loadingAnimation)
			{
				if (loadingAnimation.Visibility == ViewStates.Visible)
				{
					loadingAnimation.PauseAnimation();
					loadingAnimation.Progress = 0f;
					loadingAnimation.CancelAnimation();
				}
			}
		}

		private CustomAlertDialog(Context context) : base(context)
		{
		}

		private CustomAlertDialog(Context context, bool cancelable, EventHandler cancelHandler) : base(context, cancelable, cancelHandler)
		{
		}

		private CustomAlertDialog(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		private CustomAlertDialog(Context context, bool cancelable, IDialogInterfaceOnCancelListener cancelListener) : base(context, cancelable, cancelListener)
		{
		}

		private CustomAlertDialog(Context context, int themeResId) : base(context, themeResId)
		{
		}

		private class CustomAlertDialogDismissListener : Java.Lang.Object, IDialogInterfaceOnDismissListener
		{
			public void OnDismiss(IDialogInterface dialog)
			{
				if (dialog is AlertDialog alertDialog)
				{
					LottieAnimationView loadingAnimation = alertDialog.FindViewById<LottieAnimationView>(Resource.Id.custom_alert_loading_animation);
					if (loadingAnimation != null)
					{
						loadingAnimation.CancelAnimation();
						loadingAnimation.Visibility = ViewStates.Gone;
					}
				}
			}
		}

		private class CustomAlertDialogShowListener : Java.Lang.Object, IDialogInterfaceOnShowListener
		{
			public void OnShow(IDialogInterface dialog)
			{
				if (dialog is AlertDialog alertDialog)
				{
					Button negativeButton = alertDialog.GetButton((int)DialogButtonType.Negative);
					Button positiveButton = alertDialog.GetButton((int)DialogButtonType.Positive);

					var marginsInDP = DroidUtils.GetPixelsFromDP(alertDialog.Context, 4);
					if (negativeButton != null && alertDialog.Context.Resources != null && negativeButton.LayoutParameters is LinearLayout.LayoutParams negativeButtonLayoutParams)
					{
						//Adding margin to the buttons
						negativeButtonLayoutParams?.SetMargins(marginsInDP, marginsInDP, marginsInDP, marginsInDP);
						negativeButton.LayoutParameters = negativeButtonLayoutParams;

						negativeButton.SetTextColor(Color.White);
						negativeButton.SetBackgroundColor(Color.ParseColor(alertDialog.Context.GetString(Resource.Color.colorPrimaryDark)));
					}

					if (positiveButton != null && alertDialog.Context.Resources != null && positiveButton.LayoutParameters is LinearLayout.LayoutParams positiveButtonLayoutParams)
					{
						//Adding margin to the buttons
						positiveButtonLayoutParams?.SetMargins(marginsInDP, marginsInDP, marginsInDP, marginsInDP);
						positiveButton.LayoutParameters = positiveButtonLayoutParams;

						positiveButton.SetTextColor(Color.White);
						positiveButton.SetBackgroundColor(Color.ParseColor(alertDialog.Context.GetString(Resource.Color.colorPrimaryDark)));
					}
				}
			}
		}
	}
}