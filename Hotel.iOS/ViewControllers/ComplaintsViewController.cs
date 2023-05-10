using System;
using Hotel.iOS.Helpers;
using UIKit;
using Foundation;
using CoreGraphics;
using Microsoft.AppCenter.Crashes;
using System.Threading.Tasks;
using Hotel.iOS.Services;
using Framework.Models;
using Framework.Helpers;
using Newtonsoft.Json;
using System.Threading;
using System.Collections.Generic;
using Hotel.iOS.Interfaces;
using TTGSnackBar;
using Framework.Common;
using Microsoft.AppCenter;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel;

namespace Hotel.iOS
{
    public partial class ComplaintsViewController : AbstractViewController
    {
        private NSObject keyboardUpObserver;
        private CustomAlertViewController ComplaintSubmitDialog { get; set; }

        public ComplaintsViewController(IntPtr handle) : base(handle)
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
                backButton.SetTitleTextAttributes(new UIStringAttributes { StrokeColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor()) }, UIControlState.Normal);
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
            this.ComplaintsTextView.Layer.BorderColor = UIHelpers.GetPrimaryLightColor();
            this.ComplaintsTextView.Layer.CornerRadius = 4;
            this.ComplaintsTextView.Layer.BorderWidth = 2f;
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

                this.TextViewConstraint.Constant = -(navigationBarHeight + statusBarHeight + controllsAndMargins + keyboardheight);
            }
            catch (Exception ex)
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

            this.SubmitComplaintButton.TouchUpInside += SubmitComplaintButton_TouchUpInside;
        }

        private void SubmitComplaintButton_TouchUpInside(object sender, EventArgs e)
        {
            try
            {
                this.SubmitComplaintActivityIndicator.Hidden = false;
                this.SubmitComplaintActivityIndicator.StartAnimating();

                string complaintMessage = this.ComplaintsTextView.Text;

                _ = Task.Run(async () =>
                {
                    string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
                    string roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();
                    string installationId = (await AppCenter.GetInstallIdAsync()).ToString();

                    Complaint complaintModel = new Complaint { ReservationCode = reservationCode, InstallationId = installationId, RoomNumber = roomNumber, Message = complaintMessage };

                    string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                    string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();

                    Dictionary<string, string> headers = new Dictionary<string, string>();
                    headers.Add("ServerAPIToken", serverAPIToken);
                    headers.Add("FirebaseUserToken", firebaseUserToken);

                    bool success = await iOSUtils.PostJsonAsync(Urls.GetPostComplaintUrl(), JsonConvert.SerializeObject(complaintModel), CancellationToken.None, headers);

                    MainThread.BeginInvokeOnMainThread(() =>
                        {
                            if (!UIHelpers.IsViewControllerVisible(this))
                                return;

                            this.SubmitComplaintActivityIndicator.Hidden = true;
                            this.SubmitComplaintActivityIndicator.StopAnimating();

                            if (success)
                            {
                                //show succes alert
                                this.ComplaintSubmitDialog?.DismissViewController(false, null);
                                this.ComplaintSubmitDialog = CustomAlertViewController.Create();
                                this.ComplaintSubmitDialog.Show("Your complaint has beed submited.", "OK", null, "requested_service_accepted", new MessageDialogListener(this, operationFailed: false));                               
                            }
                            else
                            {
                                TTGSnackbar messageSnackBar = new TTGSnackbar(iOSConstants.GeneralErrorMessage)
                                {
                                    Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSecondsShort),
                                    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                                };
                                messageSnackBar.Show();
                            }
                        });
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public void HandleMessageDialogSelection(bool operationFailed)
        {
            (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
        }

        public override void DisposeSubscriptions()
        {
            this.ComplaintsTextView.ResignFirstResponder();

            //Keyboard popup
            if (this.keyboardUpObserver != null)
                NSNotificationCenter.DefaultCenter.RemoveObserver(this.keyboardUpObserver);

            this.SubmitComplaintButton.TouchUpInside -= SubmitComplaintButton_TouchUpInside;

            base.DisposeSubscriptions();
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(ComplaintsViewController));            
            base.Dispose(disposing);
        }

        private class MessageDialogListener : IOnClickListener
        {
            private readonly WeakReference<ComplaintsViewController> WeakECheckInSubmitViewController;
            private bool OperationFailed { get; }

            public MessageDialogListener(ComplaintsViewController complaintsViewController, bool operationFailed)
            {
                this.WeakECheckInSubmitViewController = new WeakReference<ComplaintsViewController>(complaintsViewController);
                this.OperationFailed = operationFailed;
            }

            public void OnClick(object input)
            {
                this.WeakECheckInSubmitViewController.TryGetTarget(out ComplaintsViewController complaintsViewController);
                complaintsViewController?.HandleMessageDialogSelection(this.OperationFailed);
            }
        }
    }
}
