using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Foundation;
using Hotel.iOS.Helpers;
using Microsoft.AppCenter;
using Microsoft.AppCenter.Crashes;
using UIKit;
using ZXing.Mobile;
using CoreGraphics;
using Hotel.iOS.Interfaces;
using Framework.Helpers;
using Hotel.iOS.Services;
using System.Collections.Generic;
using Framework.Common;
using CoreFoundation;
using System.Text.RegularExpressions;
using TTGSnackBar;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel;

namespace Hotel.iOS
{
    public partial class VerifyReservationViewController : UIViewController, IAccountViewController
    {
        private CancellationTokenSource SubmitReservationCts { get; set; }
        private ClickRegulator SubmitReservationClickRegulrator { get; set; }

        //Keyboard Required properties
        //http://www.gooorack.com/2013/08/28/xamarin-moving-the-view-on-keyboard-show/
        public virtual float KeyboardScrollAmount { get; set; } // amount to scroll
        public virtual bool KeyboardMoveViewUp { get; set; } // which direction are we moving
        public virtual NSObject keyboardUpObserver { get; set; } // Keyboard up movement observer
        public virtual NSObject KeyboardDownObserver { get; set; } // Keyboard down movement observer
        public virtual float KeyboardBottomOffset { get { return 187.0f; } }// extra offset
        //Segmented control height = 44 + 22 + 22 = 88 (Segmened control height + top + bottom margins - from Reservations view controller)
        //Submit button heigth = 44 + 22 + 22 = 88 (button heigth + top + bottom margins - from Account View controller)
        //Account label top = 11
        //Total = 187

        private CustomAlertViewController LogOutRequestDialog { get; set; }

        public VerifyReservationViewController(IntPtr handle) : base(handle)
        {
        }

        public iOSEnums.Account AccountItem { get; set; }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);
            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
            DisposeSubscriptions();
            base.ViewWillDisappear(animated);
        }

        private void Initialize()
        {
            //Hide keyboard on every parent View click
            var gestureRecognizer = new UITapGestureRecognizer(() =>
            {
                View.EndEditing(true);
            });

            View.AddGestureRecognizer(gestureRecognizer);

            this.ReservationFormUIActivityIndicator.Hidden = true;
            this.ReservationFormUIActivityIndicator.StopAnimating();

            // Keyboard popup
            NSNotificationCenter.DefaultCenter.AddObserver
            (UIKeyboard.DidShowNotification, KeyBoardUpNotification);

            // Keyboard Down
            NSNotificationCenter.DefaultCenter.AddObserver
            (UIKeyboard.WillHideNotification, KeyBoardDownNotification);

            this.LogOutUIButton.ImageEdgeInsets = new UIEdgeInsets(11, 11, 11, 11);
            this.VerifyReservationTextField.Layer.BorderColor = UIHelpers.GetPrimaryLightColor();
            this.VerifyReservationTextField.Layer.CornerRadius = 4;
            this.VerifyReservationTextField.Layer.BorderWidth = 2f;
        }

        private void InitFlow()
        {
            Task.Run(async () =>
            {
                bool validReservation = await ServicesProvider.Account.ValidReservation();
                bool isCurrentDateBeforeCheckOutDate = await ServicesProvider.Account.IsCurrentDateBeforeCheckOutDate();
                string roomNumber = await SecureStorage.GetAsync("RoomNumber");
                string checkOutDate = await SecureStorage.GetAsync("CheckoutDate");

                bool validReservationWithinDates = validReservation && isCurrentDateBeforeCheckOutDate;

                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    AccountUILabel.Text = validReservationWithinDates ?
                    (roomNumber == Constants.NonCheckedInRoomNumber ? string.Format(iOSConstants.VerifiedReservation, checkOutDate) : string.Format(iOSConstants.VerifiedReservationWithRoomNumber, roomNumber, checkOutDate))
                    : iOSConstants.VerifiedReservationRequired;

                    AccountUILabel.Hidden = false;
                    AccountElementsUIView.Hidden = validReservationWithinDates;
                    LogOutUIButton.Hidden = !validReservationWithinDates;
                    ECheckInButton.Hidden = !validReservationWithinDates;
                });

                if (!validReservationWithinDates)
                    await ShowQRCodeHelpSnackbar();

                await SetECheckInButton();

            });
        }

        private async Task ShowQRCodeHelpSnackbar()
        {
            string qrCodeHelpTextShown = await SecureStorage.GetAsync("QRCodeHelpTextShown");
            if (string.IsNullOrEmpty(qrCodeHelpTextShown))
            {
                await SecureStorage.SetAsync("QRCodeHelpTextShown", Boolean.TrueString);
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    TTGSnackbar messageSnackBar = new TTGSnackbar("Tap the QR code icon to scan!")
                    {
                        Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSecondsShort),
                        BottomMargin = UIHelpers.GetSnackBarBottomMargin(),
                        MessageTextAlign = UITextAlignment.Center
                    };
                    messageSnackBar.Show();
                });
            }
        }

        private async Task SetECheckInButton()
        {
            bool isECheckInCompleted = await ServicesProvider.ECheckInService.IsECheckinServiceCompleted();

            if (!isECheckInCompleted)
            {
                await SetEcheckInButtonUI(false);

                isECheckInCompleted = await ServicesProvider.ECheckInService.CheckECheckInSubmition();

                if (isECheckInCompleted)
                    await SetEcheckInButtonUI(true);
            }
            else
            {
                await SetEcheckInButtonUI(true);
            }
        }

        private async Task SetEcheckInButtonUI(bool isECheckInCompleted)
        {
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                if (!isECheckInCompleted)
                {
                    ECheckInButton.SetTitle("E-CHECKIN", UIControlState.Normal);
                    this.ECheckInButton.BackgroundColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB((float)27.0, (float)49.0, (float)71.0));
                }
                else
                {
                    ECheckInButton.SetTitle("E-CHECKEDIN", UIControlState.Normal);
                    this.ECheckInButton.BackgroundColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB((float)0.0, (float)128.0, (float)0.0));
                }
            });
        }

        public void Activated()
        {
            BindSubscriptions();
            InitFlow();
        }

        public void DeActivated()
        {
            DisposeSubscriptions();
        }

        public void BindSubscriptions()
        {
            this.SubmitReservationClickRegulrator = new ClickRegulator();
            this.VerifyReservationUIButton.TouchUpInside += VerifyReservationUIButton_TouchUpInside;
            this.QRCodeUIButton.TouchUpInside += QRCodeUIButton_TouchUpInside;
            this.LogOutUIButton.TouchUpInside += LogOutUIButton_TouchUpInside;
            this.VerifyReservationTextField.ShouldChangeCharacters += CheckTexfieldMaxLength;
            this.VerifyReservationTextField.EditingChanged += VerifyReservationTextField_EditingChanged;
            this.ECheckInButton.TouchUpInside += ECheckInButton_TouchUpInside;
        }

        private void VerifyReservationTextField_EditingChanged(object sender, EventArgs e)
        {
            int currentStringCharsCount = this.VerifyReservationTextField.Text.Length;

            if (currentStringCharsCount == 6 || currentStringCharsCount == 13)
                this.VerifyReservationTextField.Text = this.VerifyReservationTextField.Text + "-";
        }

        public void HandleLogOutDialogSelection(bool logout)
        {
            if (logout)
                LogOut();
            else
                this.LogOutRequestDialog?.DismissViewController(false, null);
        }

        private async void ECheckInButton_TouchUpInside(object sender, EventArgs e)
        {
            bool isECheckInCompleted = await ServicesProvider.ECheckInService.IsECheckinServiceCompleted();
            if (isECheckInCompleted)
                return;

            ServicesProvider.ECheckInService.ResetECheckInUplaod();

            //Goto ECheckInTermsViewController
            var currentNavigationController = UIHelpers.GetCurrentNavigationController();
            if (currentNavigationController.Title == iOSEnums.NavigationControllers.AccountUINavigationController.ToString())
            {
                var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.ECheckInTermsViewController.ToString());

                (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
            }
        }

        private void VerifyReservationUIButton_TouchUpInside(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(VerifyReservationTextField.Text.Trim()))
                return;

            this.ReservationFormUIActivityIndicator.Hidden = false;
            this.ReservationFormUIActivityIndicator.StartAnimating();
            SubmitReservationForm(VerifyReservationTextField.Text.Trim());
        }

        private async void QRCodeUIButton_TouchUpInside(object sender, EventArgs e)
        {
            try
            {
                var scanner = new MobileBarcodeScanner();
                //Tell our scanner to use the default overlay
                scanner.UseCustomOverlay = false;

                //We can customize the top and bottom text of the default overlay
                scanner.TopText = "Hold the camera up to the barcode\nAbout 6 inches away";
                scanner.BottomText = "Wait for the barcode to automatically scan!";

                var result = await scanner.Scan();

                if (!string.IsNullOrEmpty(result?.Text))
                {
                    string reservationCode = null;
                    iOSUtils.GetQueryStringDictionaryFromURL(result.Text)?.TryGetValue("uniqueId", out reservationCode);

                    if (!string.IsNullOrEmpty(reservationCode))
                    {
                        this.ReservationFormUIActivityIndicator.Hidden = false;
                        this.ReservationFormUIActivityIndicator.StartAnimating();
                        SubmitReservationForm(reservationCode);
                    }
                    else
                    {
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.PleaseTryAgain);
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private void LogOutUIButton_TouchUpInside(object sender, EventArgs e)
        {
            this.LogOutRequestDialog = this.LogOutRequestDialog ?? CustomAlertViewController.Create();
            this.LogOutRequestDialog.Show("By loging out all your account information will be deleted.", "OK", "Cancel", "warning", new LogoutAlertDialogClickListener(this));
        }

        private void LogOut()
        {
            Task.Run(async () =>
            {

                var reservationCode = await SecureStorage.GetAsync("ReservationCode");
                var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                await ServicesProvider.Account.Logout();
                ServicesProvider.ECheckInService.ResetECheckIn();

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (!UIHelpers.IsViewControllerVisible(this))
                        return;

                    AccountUILabel.Text = iOSConstants.VerifiedReservationRequired;
                    AccountUILabel.Hidden = false;
                    AccountElementsUIView.Hidden = false;
                    LogOutUIButton.Hidden = true;
                    this.LogOutRequestDialog?.DismissViewController(true, null);
                });

                await DeleteECheckInData(reservationCode, serverAPIToken);
            });
        }

        private async Task DeleteECheckInData(string reservationCode, string serverAPIToken)
        {
            try
            {
                var headers = new Dictionary<string, string>();
                headers.Add("ServerAPIToken", serverAPIToken);

                await iOSUtils.GetJson(Urls.GetDeleteECheckInData(reservationCode), CancellationToken.None, headers);
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        //https://stackoverflow.com/questions/17240655/uitextfield-max-length-in-c-sharp-with-xamarin-ios
        private bool CheckTexfieldMaxLength(UITextField textField, NSRange range, string replacementString)
        {
            int maxLength = 20;

            if (string.IsNullOrEmpty(textField.Text))
                return true;

            //Deleting manualy
            if (replacementString.Trim() == string.Empty)
            {
                this.VerifyReservationTextField.Text = this.VerifyReservationTextField.Text.Remove(this.VerifyReservationTextField.Text.Length - 1);
                return false;
            }

            int newLength = (textField.Text.Length - (int)range.Length) + replacementString.Length;
            if (newLength <= maxLength)
            {
                return true;
            }
            else
            {
                if (range.Length == 0 && range.Location > 0 && replacementString.Length > 0 && textField.Text.Length >= maxLength)
                    return false;

                int emptySpace = maxLength - (textField.Text.Length - (int)range.Length);

                textField.Text = textField.Text.Substring(0, (int)range.Location)
                + replacementString.Substring(0, emptySpace)
                + textField.Text.Substring((int)range.Location + (int)range.Length, emptySpace >= maxLength ? 0 : (maxLength - (int)range.Location - emptySpace));
                return false;
            }
        }

        public void DisposeSubscriptions()
        {
            this.SubmitReservationCts?.Cancel(true);
            this.SubmitReservationCts = null;

            this.SubmitReservationClickRegulrator?.Dispose();
            this.SubmitReservationClickRegulrator = null;

            this.VerifyReservationUIButton.TouchUpInside -= VerifyReservationUIButton_TouchUpInside;
            this.QRCodeUIButton.TouchUpInside -= QRCodeUIButton_TouchUpInside;
            this.LogOutUIButton.TouchUpInside -= LogOutUIButton_TouchUpInside;
            this.VerifyReservationTextField.ShouldChangeCharacters -= CheckTexfieldMaxLength;
            this.VerifyReservationTextField.EditingChanged -= VerifyReservationTextField_EditingChanged;
            this.ECheckInButton.TouchUpInside -= ECheckInButton_TouchUpInside;

            //Keyboard Notifications
            // Keyboard popup
            if (this.keyboardUpObserver != null)
                NSNotificationCenter.DefaultCenter.RemoveObserver(this.keyboardUpObserver);
            // Keyboard Down
            if (this.KeyboardDownObserver != null)
                NSNotificationCenter.DefaultCenter.RemoveObserver(this.KeyboardDownObserver);

            this.keyboardUpObserver = null;
            this.KeyboardDownObserver = null;

            this.LogOutRequestDialog?.DismissViewController(false, null);
        }

        private void HandleVerifyReservationResult(bool success, string message, string roomNumber, string checkinDate, string checkoutDate, string reservationCode = null)
        {
            if (!UIHelpers.IsViewControllerVisible(this))
                return;

            this.ReservationFormUIActivityIndicator.Hidden = true;
            this.ReservationFormUIActivityIndicator.StopAnimating();

            if (!string.IsNullOrEmpty(message))
            {
                ServicesProvider.AlertProvider.ShowAndAutoDismiss(message);
            }
            else
            {
                this.VerifyReservationTextField.Text = string.Empty;
                this.VerifyReservationTextField.ResignFirstResponder();

                if (success)
                {
                    AccountUILabel.Text = string.Format(iOSConstants.VerifiedReservation, checkoutDate);
                    ServicesProvider.AlertProvider.ShowAndAutoDismiss("Thank you!");
                    AccountUILabel.Hidden = false;
                    AccountElementsUIView.Hidden = true;
                    LogOutUIButton.Hidden = false;
                    ECheckInButton.Hidden = false;
                }
                else
                {
                    AccountUILabel.Text = iOSConstants.VerifiedReservationRequired;
                    ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
                    AccountUILabel.Hidden = false;
                    AccountElementsUIView.Hidden = false;
                    LogOutUIButton.Hidden = true;
                    ECheckInButton.Hidden = true;
                }
            }
        }

        private void SubmitReservationForm(string reservationCode)
        {
            if (string.IsNullOrEmpty(reservationCode))
                return;

            if (this.SubmitReservationClickRegulrator.GetAndSet(nameof(VerifyReservationUIButton_TouchUpInside)))
                return;

            string message = default;
            bool success = default;
            string roomNumber = default;
            string checkinDate = default;
            string checkoutDate = default;

            Task.Run(async () =>
            {
                try
                {
                    this.SubmitReservationCts?.Cancel();
                    this.SubmitReservationCts = new CancellationTokenSource();

                    string installationId = (await AppCenter.GetInstallIdAsync()).ToString();
                    Tuple<bool, string, HttpStatusCode?> result = await iOSUtils.GetJsonAsync(Urls.GetVerifyReservationUrl(reservationCode, installationId), this.SubmitReservationCts.Token);

                    bool requestSuccess = result.Item1;
                    string jsonStringResult = result.Item2;
                    HttpStatusCode? statusCode = result.Item3;

                    if (requestSuccess && !string.IsNullOrEmpty(jsonStringResult))
                    {
                        Framework.Models.Authorization authorizationModel = Newtonsoft.Json.JsonConvert.DeserializeObject<Framework.Models.Authorization>(jsonStringResult);

                        await SecureStorage.SetAsync("ServerAPIToken", authorizationModel.ServerAPIToken);
                        await SecureStorage.SetAsync("FirebaseUserEmail", authorizationModel.FirebaseUserEmail);
                        await SecureStorage.SetAsync("FirebaseUserPassword", authorizationModel.FirebaseUserPassword);
                        await SecureStorage.SetAsync("StripePublicToken", authorizationModel.StripePublicToken);
                        await SecureStorage.SetAsync("ReservationCode", reservationCode);
                        await SecureStorage.SetAsync("CheckinDate", authorizationModel.CheckinDate);
                        await SecureStorage.SetAsync("CheckoutDate", authorizationModel.CheckoutDate);
                        await SecureStorage.SetAsync("RoomNumber", authorizationModel.RoomNumber);

                        roomNumber = authorizationModel.RoomNumber;
                        checkinDate = authorizationModel.CheckinDate;
                        checkoutDate = authorizationModel.CheckoutDate;

                        _ = Task.Run(async () =>
                        {
                            await ServicesProvider.FirebaseClient.Authorize();
                        });

                        success = true;
                    }
                    else
                    {
                        success = false;
                        if (statusCode != null && statusCode == HttpStatusCode.Unauthorized)
                            message = "Invalid reservation code";
                        else
                            message = iOSConstants.GeneralErrorMessage;

                        await SecureStorage.SetAsync("FirebaseUserEmail", string.Empty);
                        await SecureStorage.SetAsync("FirebaseUserPassword", string.Empty);
                        await SecureStorage.SetAsync("ReservationCode", string.Empty);
                        await SecureStorage.SetAsync("CheckinDate", string.Empty);
                        await SecureStorage.SetAsync("CheckoutDate", string.Empty);
                        await SecureStorage.SetAsync("RoomNumber", string.Empty);

                        _ = Task.Run(() =>
                        {
                            ServicesProvider.FirebaseClient.Unauthorize();
                        });
                    }
                }
                catch (Exception ex) when (ex is OperationCanceledException ||
                                           ex is WebException exception && exception.Status == WebExceptionStatus.RequestCanceled)
                {
                    success = false;
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                    success = false;
                    message = iOSConstants.GeneralErrorMessage + ".Please try again later";
                }
                finally
                {
                    this.SubmitReservationClickRegulrator.Reset(nameof(VerifyReservationUIButton_TouchUpInside));
                }

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    this.HandleVerifyReservationResult(success, message, roomNumber, checkinDate, checkoutDate, reservationCode);
                });

            });

            return;
        }

        private class LogoutAlertDialogClickListener : IOnClickListener
        {
            private WeakReference<VerifyReservationViewController> WeakVerifyReservationViewController;

            public LogoutAlertDialogClickListener(VerifyReservationViewController verifyReservationViewController)
            {
                this.WeakVerifyReservationViewController = new WeakReference<VerifyReservationViewController>(verifyReservationViewController);
            }

            public void OnClick(object input)
            {
                this.WeakVerifyReservationViewController.TryGetTarget(out VerifyReservationViewController verifyReservationViewController);

                bool logout = input.ToString() == "DISCARD";

                verifyReservationViewController?.HandleLogOutDialogSelection(logout);
            }
        }

        #region Keyboard Up/Down Methods       
        public virtual void KeyBoardUpNotification(NSNotification notification)
        {
            try
            {
                // Get the keyboard size
                var val = (NSValue)notification.UserInfo.ValueForKey(UIKeyboard.FrameEndUserInfoKey);
                CGRect r = val.CGRectValue;

                // Verify that Reservation TextField opened the keyboard or the keyboard is alerady up 
                if (!this.VerifyReservationTextField.IsFirstResponder || KeyboardMoveViewUp)
                    return;

                // Bottom of the controller = initial position + height + offset      
                var keyboardBottomPoint = (float)(this.VerifyReservationTextField.Superview.Frame.Y + this.VerifyReservationTextField.Frame.Height + KeyboardBottomOffset);

                // Calculate how far we need to scroll
                this.KeyboardScrollAmount = (float)(r.Height - (View.Frame.Size.Height - keyboardBottomPoint));

                // Perform the scrolling
                if (this.KeyboardScrollAmount > 0)
                {
                    KeyboardMoveViewUp = true;
                    ScrollTheView(KeyboardMoveViewUp);
                }
                else
                {
                    KeyboardMoveViewUp = false;
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public virtual void KeyBoardDownNotification(NSNotification notification)
        {
            try
            {
                if (KeyboardMoveViewUp)
                {
                    KeyboardMoveViewUp = false;
                    ScrollTheView(false);
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public void ScrollTheView(bool moveUp)
        {
            // scroll the view up or down
            UIView.BeginAnimations(string.Empty, System.IntPtr.Zero);
            UIView.SetAnimationDuration(0.3);

            CGRect frame = View.Frame;

            if (moveUp)
            {
                frame.Y -= KeyboardScrollAmount;
            }
            else
            {
                frame.Y += KeyboardScrollAmount;
                KeyboardScrollAmount = 0;
            }

            View.Frame = frame;
            UIView.CommitAnimations();
        }
        #endregion      
    }
}