using System;
using Framework.Common;
using Framework.Helpers;
using Hotel.iOS.Helpers;
using Microsoft.AppCenter.Analytics;
using UIKit;

namespace Hotel.iOS
{
    public partial class ContactViewController : AbstractViewController
    {
        private ClickRegulator PhoneUIButtonClickRegulator;
        private ClickRegulator MailUIButtonClickRegulator;

        public ContactViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();            
        }

        private void Initialize()
        {
            this.Title = "Contact";
        }

        public override void Activated()
        {
            BindSubscriptions();
            base.Activated();
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();
            base.DeActivated();
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);
            this.NavigationController.NavigationBar.Hidden = false;
            if (this.NavigationController.NavigationBar.TopItem != null)
            {
                this.NavigationController.NavigationBar.TopItem.Title = "Home";
            }

            BindSubscriptions();
        }

        public override void ViewWillDisappear(bool animated)
        {
            base.ViewWillDisappear(animated);
            DisposeSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            this.PhoneUIButtonClickRegulator?.Dispose();
            this.MailUIButtonClickRegulator?.Dispose();

            this.PhoneUIButton.TouchUpInside -= PhoneUIButton_TouchUpInside;
            this.MailUIButton.TouchUpInside -= MailUIButton_TouchUpInside;

            this.PhoneUIButton?.Dispose();
            this.MailUIButton?.Dispose();

            this.View.DisposeEx();

            base.DisposeSubscriptions();
        }

        public override void BindSubscriptions()
        {
            this.PhoneUIButtonClickRegulator = new ClickRegulator();
            this.MailUIButtonClickRegulator = new ClickRegulator();

            this.PhoneUIButton.TouchUpInside += PhoneUIButton_TouchUpInside;
            this.MailUIButton.TouchUpInside += MailUIButton_TouchUpInside;

            base.BindSubscriptions();
        }

        private void MailUIButton_TouchUpInside(object sender, EventArgs e)
        {
            if (MailUIButtonClickRegulator.GetAndSet(nameof(MailUIButton_TouchUpInside))) return;

            try
            {
                UIApplication.SharedApplication.OpenUrl(Foundation.NSUrl.FromString("mailto:" + Constants.MailTo));
            }
            finally
            {
                MailUIButtonClickRegulator.Reset(nameof(MailUIButton_TouchUpInside));
            }
        }

        private void PhoneUIButton_TouchUpInside(object sender, EventArgs e)
        {
            if (PhoneUIButtonClickRegulator.GetAndSet(nameof(PhoneUIButton_TouchUpInside))) return;

            try
            {
                UIApplication.SharedApplication.OpenUrl(Foundation.NSUrl.FromString("telprompt://6942487224"));
            }
            finally
            {
                PhoneUIButtonClickRegulator.Reset(nameof(PhoneUIButton_TouchUpInside));
            }            
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent("--> ContactViewController Disposed!");
            base.Dispose(disposing);
        }
    }
}