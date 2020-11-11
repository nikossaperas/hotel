using System;
using Android.App;
using Android.Content;
using Android.Runtime;
using Android.Views;
using Com.Airbnb.Lottie;

namespace Hotel.Droid.CustomViews
{
    public sealed class CustomAlertDialog : AlertDialog
    {
        private View TitleView { get; }

        public CustomAlertDialog(Context context, string message, bool cancelAnimation = false) : base(context)
        {
            this.TitleView = LayoutInflater.From(context).Inflate(Resource.Layout.alert_custom_title, null);
            this.SetCustomTitle(this.TitleView);
            this.SetMessage(message);
            this.SetOnDismissListener(new CustomAlertDialogDismissListener());

            if (this.TitleView?.FindViewById(Resource.Id.custom_alert_loading_animation) is LottieAnimationView loadingAnimation)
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

        public void SetMessageAndAnimation(string message, bool cancelAnimation = false)
        {
            this.SetMessage(message);

            if (this.TitleView?.FindViewById(Resource.Id.custom_alert_loading_animation) is LottieAnimationView loadingAnimation)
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

            if (this.TitleView?.FindViewById(Resource.Id.custom_alert_loading_animation) is LottieAnimationView loadingAnimation)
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
                    loadingAnimation.CancelAnimation();
                    loadingAnimation.Visibility = ViewStates.Gone;
                }
            }
        }
    }
}