using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using CoreLocation;
using Foundation;
using Hotel.iOS.Helpers;
using Hotel.iOS.Models;
using Microsoft.AppCenter;
using Microsoft.AppCenter.Crashes;
using UIKit;
using Xamarin.Essentials;
using ZXing.Mobile;
using CoreGraphics;
using Hotel.iOS.Interfaces;
using Framework.Common;

namespace Hotel.iOS
{
    public partial class AccountViewController : UIViewController, IAccountViewController
    {
        private IDisposable _submitReservationClickObservable;
        private IDisposable _qrCodeScanClickObservable;
        private IDisposable _logOutClickObservable;
        private CancellationTokenSource _submitReservationCts;
        private Task _submitReservationTask;
        private CLLocationManager _CCLocationManager;
        private bool _requestedLocationPermissions;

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

        public AccountViewController (IntPtr handle) : base (handle)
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
        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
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

            Task.Run(async () => {

                if (await Common.ValidReservation())
                {
                    InvokeOnMainThread(() =>
                    {
                        AccountUILabel.Text = iOSConstants.VerifiedReservation;
                        AccountUILabel.Hidden = false;
                        AccountElementsUIView.Hidden = true;
                        LogOutUIButton.Hidden = false;
                    });
                }
                else
                {
                    InvokeOnMainThread(() =>
                    {
                        AccountUILabel.Text = iOSConstants.VerifiedReservationRequired;
                        AccountUILabel.Hidden = false;
                        AccountElementsUIView.Hidden = false;
                        LogOutUIButton.Hidden = true;
                    });
                }
            });
        }

        public void Activated()
        {
            BindSubscriptions();            
        }

        public void DeActivated()
        {
            DisposeSubscriptions();            
        }

        public void BindSubscriptions()
        {
            this._submitReservationClickObservable = this._submitReservationClickObservable ?? Observable.FromEventPattern(
                    handler => this.VerifyReservationUIButton.TouchUpInside += handler,
                    handler => this.VerifyReservationUIButton.TouchUpInside -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                .SelectMany(x => x.Take(1))
                .Select(x => Observable.FromAsync(async () =>
                {
                    this.ReservationFormUIActivityIndicator.Hidden = false;
                    this.ReservationFormUIActivityIndicator.StartAnimating();
                    await SubmitReservationForm();
                }))
                .Concat()
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe();

            this._qrCodeScanClickObservable = this._qrCodeScanClickObservable ?? Observable.FromEventPattern(
                   handler => this.QRCodeUIButton.TouchUpInside += handler,
                   handler => this.QRCodeUIButton.TouchUpInside -= handler)
               .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
               .SelectMany(x => x.Take(1))
               .Select(x => Observable.FromAsync(async () =>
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

                       if (result != null)
                       {
                           string reservationCode = null;
                           Utils.GetQueryStringDictionaryFromURL(result.Text)?.TryGetValue("uniqueId", out reservationCode);

                           if (!string.IsNullOrWhiteSpace(reservationCode))
                           {
                               this.VerifyReservationTextField.Text = reservationCode;
                               this.ReservationFormUIActivityIndicator.Hidden = false;
                               this.ReservationFormUIActivityIndicator.StartAnimating();
                               await SubmitReservationForm();
                           }
                           else
                           {
                               InvokeOnMainThread(() => {
                                   ServicesProvider.AlertProvider.Show(iOSConstants.PleaseTryAgain);
                               });
                           }
                       }
                   }
                   catch (Exception ex)
                   {
                       Crashes.TrackError(ex);
                   }

               }))
               .Concat()
               .SubscribeOn(TaskPoolScheduler.Default)
               .ObserveOn(SynchronizationContext.Current)
               .Subscribe();

            this._logOutClickObservable = this._logOutClickObservable ?? Observable.FromEventPattern(
                   handler => this.LogOutUIButton.TouchUpInside += handler,
                   handler => this.LogOutUIButton.TouchUpInside -= handler)
               .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
               .SelectMany(x => x.Take(1))
               .Select(x => Observable.FromAsync(async () =>
               {
                   await Common.LogOut();

                   MainThread.BeginInvokeOnMainThread(() => {

                       AccountUILabel.Text = iOSConstants.VerifiedReservationRequired;
                       AccountUILabel.Hidden = false;
                       AccountElementsUIView.Hidden = false;
                       LogOutUIButton.Hidden = true;

                   });

               }))
               .Concat()
               .SubscribeOn(TaskPoolScheduler.Default)
               .ObserveOn(SynchronizationContext.Current)
               .Subscribe();
            

            if (_CCLocationManager == null)
            {
                _CCLocationManager = new CLLocationManager();
                _CCLocationManager.AuthorizationChanged += CCLocationManagerAuthorizationChanged;
            }

            this.VerifyReservationTextField.ShouldChangeCharacters += CheckTexfieldMaxLength; 
        }

        //https://stackoverflow.com/questions/17240655/uitextfield-max-length-in-c-sharp-with-xamarin-ios
        private bool CheckTexfieldMaxLength(UITextField textField, NSRange range, string replacementString)
        {
            int maxLength = 18;

            if (string.IsNullOrEmpty(textField.Text))
                return true;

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

        private void CCLocationManagerAuthorizationChanged(object obj1, CLAuthorizationChangedEventArgs e)
        {
            Task.Factory.StartNew(async () => {
                var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
                if (_requestedLocationPermissions)
                {
                    _requestedLocationPermissions = false;
                    if (status == PermissionStatus.Granted)
                    {
                        InvokeOnMainThread(async () => {
                            await SubmitReservationForm();
                        });
                    }
                    else
                    {
                        InvokeOnMainThread(() => {
                            ServicesProvider.AlertProvider.Show(iOSConstants.DisabledLocationPermissions);
                        });
                    }
                }
            });
        }

        public void DisposeSubscriptions()
        {
            this._submitReservationCts?.Cancel();
            this._submitReservationCts?.Dispose();
            this._submitReservationCts = null;

            this._submitReservationClickObservable?.Dispose();
            this._submitReservationClickObservable = null;

            this._qrCodeScanClickObservable?.Dispose();
            this._qrCodeScanClickObservable = null;

            this._logOutClickObservable?.Dispose();
            this._logOutClickObservable = null;

            this._submitReservationTask = null;

            if (!_requestedLocationPermissions)
            {
                if (_CCLocationManager != null)
                {
                    _CCLocationManager.AuthorizationChanged -= CCLocationManagerAuthorizationChanged;
                    _CCLocationManager = null;
                }
            }

            this.VerifyReservationTextField.ShouldChangeCharacters -= CheckTexfieldMaxLength;

            //Keyboard Notifications
            // Keyboard popup
            if (this.keyboardUpObserver != null)
                NSNotificationCenter.DefaultCenter.RemoveObserver(this.keyboardUpObserver);
            // Keyboard Down
            if (this.KeyboardDownObserver != null)
                NSNotificationCenter.DefaultCenter.RemoveObserver(this.KeyboardDownObserver);

            this.keyboardUpObserver = null;
            this.KeyboardDownObserver = null;           
        }
       
        private void HandleVerifyReservationResult(bool success, string message, Location currentLocation = null, string reservationCode = null)
        {
            this.ReservationFormUIActivityIndicator.Hidden = true;
            this.ReservationFormUIActivityIndicator.StopAnimating();

            if (!string.IsNullOrEmpty(message))
            {
                ServicesProvider.AlertProvider.Show(message);
            }
            else
            {
                this.VerifyReservationTextField.Text = string.Empty;
                this.VerifyReservationTextField.ResignFirstResponder();

                

                if (success)
                {
                    MainThread.BeginInvokeOnMainThread(() => {

                        AccountUILabel.Text = iOSConstants.VerifiedReservation;
                        AccountUILabel.Hidden = false;
                        AccountElementsUIView.Hidden = true;
                        LogOutUIButton.Hidden = false;

                    });

                    ServicesProvider.AlertProvider.Show("Thank you!");

                    GetAddressAndSendMail(currentLocation, reservationCode);
                }
                else
                {
                    MainThread.BeginInvokeOnMainThread(() => {

                        AccountUILabel.Text = iOSConstants.VerifiedReservationRequired;
                        AccountUILabel.Hidden = false;
                        AccountElementsUIView.Hidden = false;
                        LogOutUIButton.Hidden = true;

                    });

                    ServicesProvider.AlertProvider.Show("An error occured please try again.");                    
                }
            }
        }

        private async Task SubmitReservationForm()
        {
            if (string.IsNullOrEmpty(VerifyReservationTextField.Text.Trim()))
                return;

            this._submitReservationCts?.Cancel();
            this._submitReservationCts = new CancellationTokenSource();

            if (this._submitReservationTask != null && this._submitReservationTask.Status.Equals(TaskStatus.Running))
            {
                return;
            }

            string message = default;
            bool success = default;
            Location currentLocation = null;

            try
            {
                var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

                if (status == PermissionStatus.Granted)
                {
                    var geolocationRequest = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromMinutes(Constants.GetLocationTimeoutMinutes));
                    currentLocation = await Geolocation.GetLocationAsync(geolocationRequest, this._submitReservationCts.Token);
                }
                else if (status == PermissionStatus.Unknown)
                {
                    _requestedLocationPermissions = true;
                    var geolocationRequest = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromMinutes(Constants.GetLocationTimeoutMinutes));
                    currentLocation = await Geolocation.GetLocationAsync(geolocationRequest, this._submitReservationCts.Token);
                    return;
                }
                else if (status == PermissionStatus.Denied || status == PermissionStatus.Disabled || status == PermissionStatus.Restricted)
                {
                    InvokeOnMainThread(() => {
                        this.ReservationFormUIActivityIndicator.StopAnimating();
                        ServicesProvider.AlertProvider.Show(iOSConstants.DisabledLocationPermissions);
                    });
                    return;
                }
            }
            catch (Exception ex) when (ex is FeatureNotSupportedException ||
                                      ex is FeatureNotEnabledException ||
                                      ex is PermissionException ||
                                      ex is OperationCanceledException)
            {
                InvokeOnMainThread(() => {
                    this.ReservationFormUIActivityIndicator.Hidden = true;
                    this.ReservationFormUIActivityIndicator.StopAnimating();
                });
                return;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
                success = false;
                message = "Unable to get your current location.Please try again.";

                InvokeOnMainThread(() =>
                {
                    this.HandleVerifyReservationResult(success, message);
                });

                return;
            }

            var reservationCode = VerifyReservationTextField.Text.Trim();
            this._submitReservationTask = Task.Factory.StartNew(async () =>
            {
                try
                {
                    var installationId = (await AppCenter.GetInstallIdAsync()).ToString();
                    var jsonResult = await Utils.GetJson(UIHelpers.GetVerifyReservationUrl(reservationCode, installationId), this._submitReservationCts.Token);

                    if (!string.IsNullOrEmpty(jsonResult))
                    {
                        Framework.Models.Authorization authorizationModel = Newtonsoft.Json.JsonConvert.DeserializeObject<Framework.Models.Authorization>(jsonResult);

                        await SecureStorage.SetAsync("ServerAPIToken", authorizationModel.ServerAPIToken);
                        await SecureStorage.SetAsync("FirebaseUserEmail", authorizationModel.FirebaseUserEmail);
                        await SecureStorage.SetAsync("FirebaseUserPassword", authorizationModel.FirebaseUserPassword);
                        await SecureStorage.SetAsync("StripePublicToken", authorizationModel.StripePublicToken);
                        await SecureStorage.SetAsync("ReservationCode", reservationCode);
                        await SecureStorage.SetAsync("CheckinDate", authorizationModel.CheckinDate);
                        await SecureStorage.SetAsync("CheckoutDate", authorizationModel.CheckoutDate);
                        await SecureStorage.SetAsync("Email", authorizationModel.Email);
                        await SecureStorage.SetAsync("RoomNumber", authorizationModel.RoomNumber);

                        _ = Task.Factory.StartNew(async () =>
                        {
                            await ServicesProvider.FirebaseClient.Authorize();
                            //Starting the Service
                            ServicesProvider.ServicesClient.StartServices();
                        });

                        success = true;
                    }
                    else
                    {
                        success = false;
                        message = "Invalid reservation code";

                        await SecureStorage.SetAsync("FirebaseUserEmail", string.Empty);
                        await SecureStorage.SetAsync("FirebaseUserPassword", string.Empty);
                        await SecureStorage.SetAsync("ReservationCode", string.Empty);
                        await SecureStorage.SetAsync("CheckinDate", string.Empty);
                        await SecureStorage.SetAsync("CheckoutDate", string.Empty);
                        await SecureStorage.SetAsync("Email", string.Empty);
                        await SecureStorage.SetAsync("RoomNumber", string.Empty);

                        _ = Task.Factory.StartNew(() =>
                        {
                            ServicesProvider.FirebaseClient.Unauthorize();
                            ServicesProvider.ServicesClient.StopServices();
                        });
                    }
                }
                catch (Exception ex) when (ex is OperationCanceledException ||
                                           ex is WebException exception && exception.Status == WebExceptionStatus.RequestCanceled)
                {

                    InvokeOnMainThread(() => {
                        this.ReservationFormUIActivityIndicator.Hidden = true;
                        this.ReservationFormUIActivityIndicator.StopAnimating();
                    });
                    return;
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                    success = false;
                    message = "An error occured.Please try again later";
                }

                InvokeOnMainThread(() =>
                {
                    this.HandleVerifyReservationResult(success, message, currentLocation, reservationCode);
                });

            });
        }

        private void GetAddressAndSendMail(Location currentLocation, string reservationCode)
        {
            if (currentLocation == null || string.IsNullOrEmpty(reservationCode))
                return;

            Task.Factory.StartNew(async () =>
            {
                try
                {
                    var evaluatedAddress = string.Empty;
                    var installationId = (await AppCenter.GetInstallIdAsync()).ToString();

                    var addresses = await Geocoding.GetPlacemarksAsync(currentLocation.Latitude, currentLocation.Longitude);
                    var mostProbableAddress = addresses?.FirstOrDefault();
                    if (mostProbableAddress != null)
                    {
                        var firstPart = mostProbableAddress.Thoroughfare == mostProbableAddress.FeatureName ? mostProbableAddress.Thoroughfare : $"{mostProbableAddress.Thoroughfare} {mostProbableAddress.FeatureName}";
                        evaluatedAddress = $"{firstPart} - {mostProbableAddress.Locality}";
                    }

                    var emailObject = new VerifyReservationMail
                    {
                        InstallationId = $" App Center Install Id: {installationId} ",
                        AddressString = $" Address:{evaluatedAddress}",
                        CoordinatesString = $" (Coordinates:{currentLocation.Latitude},{currentLocation.Longitude})",
                        ReservationCode = reservationCode
                    };

                    var headers = new Dictionary<string, string>();
                    headers.Add("ServerAPIToken", (await SecureStorage.GetAsync("ServerAPIToken")).ToString());

                    await Utils.PostJson(UIHelpers.GetVerifyReservationSendMailUrl(), Newtonsoft.Json.JsonConvert.SerializeObject(emailObject), (new CancellationTokenSource()).Token, headers);
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            });
        }

        #region Keyboard Up/Down Methods       
        public virtual void KeyBoardUpNotification(NSNotification notification)
        {
            try
            {
                // Get the keyboard size
                var val = (NSValue)notification.UserInfo.ValueForKey(UIKeyboard.FrameEndUserInfoKey);
                CGRect r = val.CGRectValue;

                // Verify that Reservation TextField opened the keyboard 
                if (!this.VerifyReservationTextField.IsFirstResponder)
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
            catch(Exception ex)
            {
                Crashes.TrackError(ex);
            }            
        }

        public virtual void KeyBoardDownNotification(NSNotification notification)
        {
            try
            {
                if (KeyboardMoveViewUp) { ScrollTheView(false); }
            }
            catch(Exception ex)
            {
                Crashes.TrackError(ex);
            }           
        }

        public void ScrollTheView(bool move)
        {
            // scroll the view up or down
            UIView.BeginAnimations(string.Empty, System.IntPtr.Zero);
            UIView.SetAnimationDuration(0.3);

            CGRect frame = View.Frame;

            if (move)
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