using System;
using Framework.Common;
using Hotel.iOS.Helpers;
using UIKit;

namespace Hotel.iOS
{
    public partial class ContactViewController : AbstractViewController
    {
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
            this.PhoneUIButton.TouchUpInside -= PhoneUIButton_TouchUpInside;
            this.MailUIButton.TouchUpInside -= MailUIButton_TouchUpInside;

            this.PhoneUIButton?.Dispose();
            this.MailUIButton?.Dispose();

            this.View.DisposeEx();

            base.DisposeSubscriptions();
        }

        public override void BindSubscriptions()
        {
            this.PhoneUIButton.TouchUpInside += PhoneUIButton_TouchUpInside;
            this.MailUIButton.TouchUpInside += MailUIButton_TouchUpInside;

            base.BindSubscriptions();
        }

        private void MailUIButton_TouchUpInside(object sender, EventArgs e)
        {
            UIApplication.SharedApplication.OpenUrl(Foundation.NSUrl.FromString("mailto:" + Constants.MailTo));
        }

        private void PhoneUIButton_TouchUpInside(object sender, EventArgs e)
        {
            UIApplication.SharedApplication.OpenUrl(Foundation.NSUrl.FromString("telprompt://6942487224"));
        }

        protected override void Dispose(bool disposing)
        {            
            base.Dispose(disposing);
        }
    }
}