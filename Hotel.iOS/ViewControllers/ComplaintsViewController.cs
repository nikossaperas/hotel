using System;
using Hotel.iOS.Helpers;
using UIKit;
using Foundation;
using CoreGraphics;
using Microsoft.AppCenter.Crashes;

namespace Hotel.iOS
{
	public partial class ComplaintsViewController : AbstractViewController
	{
        private NSObject keyboardUpObserver;

		public ComplaintsViewController (IntPtr handle) : base (handle)
		{

		}

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            this.Title = "Complaints";

            this.NavigationController.NavigationBar.Hidden = false;
            if (this.NavigationController.NavigationBar.TopItem != null)
            {
                var backBatButtonTitle = "Back";

                UIBarButtonItem backButton = new UIBarButtonItem(backBatButtonTitle, UIBarButtonItemStyle.Bordered, null, null);
                backButton.SetTitleTextAttributes(new UITextAttributes { TextColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor()) }, UIControlState.Normal);
                backButton.TintColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor());

                this.NavigationController.NavigationBar.TopItem.BackBarButtonItem = backButton;
            }

            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
            DisposeSubscriptions();

            if (this.IsMovingFromParentViewController)
                this.View.DisposeEx();

            base.ViewWillDisappear(animated);            
        }

        private void Initialize()
        {
            this.ComplaintsTextView.Editable = true;

            //TODO: add border on the text view!
        }

        public virtual void KeyBoardUpNotification(NSNotification notification)
        {
            try
            {
                 //Get the keyboard size
                 var val = (NSValue)notification.UserInfo.ValueForKey(UIKeyboard.FrameEndUserInfoKey);
                 CGRect r = val.CGRectValue;

                 var keyboardheight = r.Height;
             
                 var navigationBarHeight = this.NavigationController.NavigationBar.Frame.Size.Height;
                 float statusBarHeight = (float)UIApplication.SharedApplication.StatusBarFrame.Height;
             
                 int controllsAndMargins = 44 + 11 + 11 + 44 + 11 + 11;

                 this.TextViewConstraint.Constant = - (navigationBarHeight + statusBarHeight + controllsAndMargins + keyboardheight);
            }
            catch(Exception ex)
            {
                Crashes.TrackError(ex);
            }            
        }

        private void InitFlow()
        {
            this.ComplaintsTextView.BecomeFirstResponder();
            this.SubmitComplaintActivityIndicator.Hidden = true;
        }       

        public override void Activated()
        {
            BindSubscriptions();
            InitFlow();
            base.Activated();
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();
            base.DeActivated();
        }

        public override void BindSubscriptions()
        {
            //Keyboard popup
            this.keyboardUpObserver = NSNotificationCenter.DefaultCenter.AddObserver(UIKeyboard.DidShowNotification, KeyBoardUpNotification);
            base.BindSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            this.ComplaintsTextView.ResignFirstResponder();

            //Keyboard popup
            if(this.keyboardUpObserver!=null)
               NSNotificationCenter.DefaultCenter.RemoveObserver(this.keyboardUpObserver);          

            base.DisposeSubscriptions();
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(ComplaintsViewController));            
            base.Dispose(disposing);
        }
    }
}
