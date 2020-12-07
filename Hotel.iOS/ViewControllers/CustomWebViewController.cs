using Foundation;
using Hotel.iOS.Helpers;
using System;
using UIKit;
using Hotel.iOS.Interfaces;

namespace Hotel.iOS
{
    public partial class CustomWebViewController : UIViewController, IDisposableViewController
    {
        public CustomWebViewController (IntPtr handle) : base (handle)
        {
        }

        public static CustomWebViewController Create()
        {
            if (!(UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.CustomWebViewController.ToString()) is CustomWebViewController customWebViewController))
                return null;

            customWebViewController.ModalPresentationStyle = UIModalPresentationStyle.OverCurrentContext;
            customWebViewController.ModalTransitionStyle = UIModalTransitionStyle.CrossDissolve;
            customWebViewController.View.BackgroundColor = UIColor.Black.ColorWithAlpha((nfloat)0.75);

            return customWebViewController;
        }

        public void Activated()
        {
            BindSubscriptions();
        }

        private void BindSubscriptions()
        {

        }

        public void DeActivated()
        {
            DisposeSubscriptions();
        }

        private void DisposeSubscriptions()
        {


        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        public void Show(string targetUrl)
        {
            var currentNavigationController = UIHelpers.GetCurrentNavigationController();

            if (currentNavigationController == null)
                return;

            var url = new NSUrl(targetUrl);
            var request = new NSUrlRequest(url);

            WebView.LoadRequest(request);

            currentNavigationController.PresentViewController(this, true, null);
        }
    }
}