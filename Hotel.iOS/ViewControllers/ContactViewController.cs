using System;
using System.Threading.Tasks;
using Framework.Common;
using Framework.Helpers;
using Hotel.iOS.Helpers;
using Hotel.iOS.Services;
using Microsoft.AppCenter.Analytics;
using Microsoft.Maui.ApplicationModel;
using UIKit;

namespace Hotel.iOS
{
    public partial class ContactViewController : AbstractViewController
    {
        private ClickRegulator PhoneUIButtonClickRegulator;
        private ClickRegulator MailUIButtonClickRegulator;
        private ClickRegulator ComplaintsClickRegulator;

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

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            this.NavigationController.NavigationBar.Hidden = false;
            
            if (this.NavigationController.NavigationBar.TopItem != null)
            {
                UIBarButtonItem backButton = new UIBarButtonItem("Home", UIBarButtonItemStyle.Bordered, null, null);
                backButton.SetTitleTextAttributes(new UIStringAttributes { StrokeColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor()) }, UIControlState.Normal);
                backButton.TintColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor());

                this.NavigationController.NavigationBar.TopItem.BackBarButtonItem = backButton;
            }

            this.PhoneUIView.Layer.BorderColor = UIHelpers.GetPrimaryDarkColor();
            this.PhoneUIView.Layer.CornerRadius = 4;
            this.PhoneUIView.Layer.BorderWidth = 2f;

            this.MailUIView.Layer.BorderColor = UIHelpers.GetPrimaryDarkColor();
            this.MailUIView.Layer.CornerRadius = 4;
            this.MailUIView.Layer.BorderWidth = 2f;

            this.ComplaintsUIView.Layer.BorderColor = UIHelpers.GetPrimaryDarkColor();
            this.ComplaintsUIView.Layer.CornerRadius = 4;
            this.ComplaintsUIView.Layer.BorderWidth = 2f;

            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
            base.ViewWillDisappear(animated);
            DisposeSubscriptions();

            if (this.IsMovingFromParentViewController)
                this.View.DisposeEx();
        }

        private void InitFlow()
        {
            _ = Task.Run(async () =>
            {

                bool validReservation = await ServicesProvider.Account.ValidCheckedInReservation();
                bool isCurrentDateBeforeCheckOutDate = await ServicesProvider.Account.IsCurrentDateBeforeCheckOutDate();

                if (validReservation && isCurrentDateBeforeCheckOutDate)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (!UIHelpers.IsViewControllerVisible(this))
                            return;

                        this.ComplaintsUIView.Hidden = false;

                    });
                }
                else
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (!UIHelpers.IsViewControllerVisible(this))
                            return;

                        this.ComplaintsUIView.Hidden = true;

                    });
                }
            });
        }

        public override void DisposeSubscriptions()
        {
            this.PhoneUIButtonClickRegulator?.Dispose();
            this.MailUIButtonClickRegulator?.Dispose();
            this.ComplaintsClickRegulator?.Dispose();

            this.PhoneUIButton.TouchUpInside -= PhoneUIButton_TouchUpInside;
            this.MailUIButton.TouchUpInside -= MailUIButton_TouchUpInside;
            this.ComplaintsUIButton.TouchUpInside -= ComplaintsButton_TouchUpInside;

            base.DisposeSubscriptions();
        }

        public override void BindSubscriptions()
        {
            this.PhoneUIButtonClickRegulator = new ClickRegulator();
            this.MailUIButtonClickRegulator = new ClickRegulator();
            this.ComplaintsClickRegulator = new ClickRegulator();

            this.PhoneUIButton.TouchUpInside += PhoneUIButton_TouchUpInside;
            this.MailUIButton.TouchUpInside += MailUIButton_TouchUpInside;
            this.ComplaintsUIButton.TouchUpInside += ComplaintsButton_TouchUpInside;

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
                UIApplication.SharedApplication.OpenUrl(Foundation.NSUrl.FromString($"telprompt://{Constants.ContactPhone}"));
            }
            finally
            {
                PhoneUIButtonClickRegulator.Reset(nameof(PhoneUIButton_TouchUpInside));
            }            
        }

        private void ComplaintsButton_TouchUpInside(object sender, EventArgs e)
        {
            if (ComplaintsClickRegulator.GetAndSet(nameof(ComplaintsButton_TouchUpInside))) return;

            try
            {
                //Goto ComplaintsViewController   
                var currentNavigationController = UIHelpers.GetCurrentNavigationController();               
                var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.ComplaintsViewController.ToString());

                (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);                
            }
            finally
            {
                ComplaintsClickRegulator.Reset(nameof(ComplaintsButton_TouchUpInside));
            }            
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(ContactViewController));
            base.Dispose(disposing);
        }
    }
}