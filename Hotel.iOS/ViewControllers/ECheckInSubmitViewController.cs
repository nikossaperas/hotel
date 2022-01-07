using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Foundation;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Helpers;
using Hotel.iOS.Interfaces;
using Hotel.iOS.Services;
using Microsoft.AppCenter.Analytics;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
using TTGSnackBar;
using UIKit;
using Xamarin.Essentials;

namespace Hotel.iOS
{
    public partial class ECheckInSubmitViewController : AbstractViewController
    {
        private CustomAlertViewController ECheckInDialog { get; set; }

        public ECheckInSubmitViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        private void Initialize()
        {
            this.TermsTextView.AttributedText = UIHelpers.GetHTMLAttributedTextWithSystemFont(iOSConstants.TermsOfServiceHTML);
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            this.Title = "E-Checkin";
            this.NavigationController.NavigationBar.Hidden = false;

            bool isECheckInComplted = ServicesProvider.ECheckInService.IsECheckinServiceCompleted();
            if (isECheckInComplted)
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);

            BindSubscriptions();
            InitFlow();
        }

        public override void ViewDidAppear(bool animated)
        {
            //Scroll terms to top
            this.TermsTextView.ScrollRangeToVisible(new NSRange(0, 0));
            base.ViewDidAppear(animated);
        }

        private void InitFlow()
        {
            byte[] signatureByteArray = ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInSignature") as byte[];
            byte[] identificationDocumentByteArray = ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInIdentificationDocument") as byte[];

            if (signatureByteArray == null || identificationDocumentByteArray == null)
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);

            this.SendActivityIndicator.Hidden = true;
            this.SendActivityIndicator.StopAnimating();

            Task.Run(() =>
            {

                UIImage signatureImage;
                using (var data = NSData.FromArray(signatureByteArray))
                {
                    signatureImage = UIImage.LoadFromData(data);
                }

                UIImage identificationDocumentImage;
                using (var data = NSData.FromArray(identificationDocumentByteArray))
                {
                    identificationDocumentImage = UIImage.LoadFromData(data);
                }

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    this.SignatureImageView.Image = signatureImage;
                    this.IdentificationDocumentImageView.Image = identificationDocumentImage;
                });

            });
        }

        public override void BindSubscriptions()
        {
            this.SendButton.TouchUpInside += SendButton_TouchUpInside;

            this.ECheckInDialog?.DismissViewController(false, null);
            this.ECheckInDialog = null;

            base.BindSubscriptions();
        }        

        private void SendButton_TouchUpInside(object sender, EventArgs e)
        {
            try
            {
                this.SendActivityIndicator.Hidden = false;
                this.SendActivityIndicator.StartAnimating();

                Task.Run(async () =>
                {
                   //nint iOSTaskId = default;
                   //iOSTaskId = UIApplication.SharedApplication.BeginBackgroundTask("SendECheckInDocuments", expirationHandler:()=> {
                   //     Analytics.TrackEvent("Canceling ECheckIn Submit on background expired");
                   //     UIApplication.SharedApplication.EndBackgroundTask(iOSTaskId);
                   // });

                    string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                    string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();

                    string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();

                    byte[] termsOfServicePhotoByteArray = ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInSignature") as byte[];
                    string termsOfServicePhotoEncodedString = Convert.ToBase64String(termsOfServicePhotoByteArray);

                    byte[] identificationDocumentByteArray = ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInIdentificationDocument") as byte[];
                    string identificationDocumentPhotoEncodedString = Convert.ToBase64String(identificationDocumentByteArray);

                    ECheckInModel eCheckinModel = new ECheckInModel { ReservationCode = reservationCode, IdentificationDocumentPhotoEncodedString = identificationDocumentPhotoEncodedString, TermsOfServicePhotoEncodedString = termsOfServicePhotoEncodedString };

                    CreateECheckInDocumentsBackgroundUploadSession(serverAPIToken, firebaseUserToken, JsonConvert.SerializeObject(eCheckinModel));

                    //var headers = new Dictionary<string, string>();
                    //headers.Add("ServerAPIToken", serverAPIToken);
                    //headers.Add("FirebaseUserToken", firebaseUserToken);

                    //bool success = await iOSUtils.PostJsonAsync(Urls.GetPostECheckInDataUrl(), JsonConvert.SerializeObject(eCheckinModel), CancellationToken.None, headers);

                    //if (success)
                    //    ServicesProvider.ECheckInService.CompleteECheckIn();

                    //UIApplication.SharedApplication.EndBackgroundTask(iOSTaskId);

                    MainThread.BeginInvokeOnMainThread(()=> {
                         
                        if (UIHelpers.IsViewControllerVisible(this))
                        {
                            this.SendActivityIndicator.Hidden = true;
                            this.SendActivityIndicator.StopAnimating();

                            TTGSnackbar messageSnackBar = new TTGSnackbar("Your Documents are uploading...")
                            {
                                Duration = TimeSpan.FromSeconds(5),
                                BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                            };
                            //TODO: Add the OK button
                            messageSnackBar.Show();

                            //if (ServicesProvider.ECheckInService.IsECheckinServiceCompleted())
                            //{
                            //    this.ECheckInDialog?.DismissViewController(false, null);
                            //    this.ECheckInDialog = CustomAlertViewController.Create();
                            //    this.ECheckInDialog.Show("Your documents have beed submited!", "OK", null, "requested_service_accepted", new MessageDialogListener(this, operationFailed: false));                                 
                            //}
                            //else
                            //{
                            //    TTGSnackbar messageSnackBar = new TTGSnackbar(iOSConstants.GeneralErrorMessage)
                            //    {
                            //        Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSeconds),
                            //        BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                            //    };
                            //    messageSnackBar.Show();
                            //}
                        }
                    });                   
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        //https://docs.microsoft.com/en-us/xamarin/ios/app-fundamentals/backgrounding/ios-backgrounding-walkthroughs/background-transfer-walkthrough
        private void CreateECheckInDocumentsBackgroundUploadSession(string serverapiToken,string firebaseuserToken, string body)
        {
            try
            {
                NSUrlSessionConfiguration configuration = NSUrlSessionConfiguration.CreateBackgroundSessionConfiguration("ECheckInDocumentsBackgroundUploadSession");
                configuration.AllowsCellularAccess = true;
                configuration.Discretionary = false;
                configuration.SessionSendsLaunchEvents = false;

                NSUrlSession session = NSUrlSession.FromConfiguration(configuration, new EChecInDocumentsUploadSessionDelegate(), new NSOperationQueue());
                 
                NSMutableUrlRequest request = new NSMutableUrlRequest(url: NSUrl.FromString(Urls.GetPostECheckInDataUrl()));
                request.HttpMethod = "POST";
                request["ServerAPIToken"] = serverapiToken;
                request["FirebaseUserToken"] = firebaseuserToken;
                request["Content-Type"] = "application/json";

                //Error: Upload tasks from NSData are not supported in background sessions prevent using //Create a fileUrl instead
                NSData data = NSData.FromString(body, NSStringEncoding.UTF8);
                string localpath = Path.Combine(FileSystem.CacheDirectory,"tempfile.txt");                 
                data.Save(new NSUrl(localpath,isDir: false), atomically: true);

                NSUrlSessionUploadTask uploadTask = session.CreateUploadTask(request, NSUrl.FromFilename(localpath));

                // Start task
                uploadTask.Resume();                
            }
            catch(Exception ex)
            {
                Crashes.TrackError(ex);
            }           
        }

        public override void DisposeSubscriptions()
        {
            this.SendButton.TouchUpInside -= SendButton_TouchUpInside;
            base.DisposeSubscriptions();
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

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(ECheckInSubmitViewController));
            base.Dispose(disposing);
        }

        public void HandleMessageDialogSelection(bool operationFailed)
        {
            (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
        }

        private class EChecInDocumentsUploadSessionDelegate : NSObject, INSUrlSessionDelegate
        {
            [Export("URLSessionDidFinishEventsForBackgroundURLSession:")]
            public void DidFinishEventsForBackgroundSession(NSUrlSession session)
            {
                try
                {
                    string localpath = Path.Combine(FileSystem.CacheDirectory, "tempfile.txt");
                    File.WriteAllText(localpath, string.Empty);
                }
                catch(Exception ex)
                {

                }

                var appDelegate = UIApplication.SharedApplication.Delegate as AppDelegate;

                // call completion handler when you're done
                if (appDelegate.BackgroundSessionCompletionHandler != null)
                {
                    Action handler = appDelegate.BackgroundSessionCompletionHandler;
                    appDelegate.BackgroundSessionCompletionHandler = null;
                    handler.Invoke();
                }
            }

            [Export("URLSession:didBecomeInvalidWithError:")]
            public void DidBecomeInvalid(NSUrlSession nSUrlSession,NSError nSError)
            {
                var error = nSError;
            }

            [Export("URLSession:didReceiveChallenge:completionHandler:")]
            public void DidReceiveChallenge(NSUrlSession urlsession,NSUrlAuthenticationChallenge challenge, Action<NSUrlSessionAuthChallengeDisposition, NSUrlCredential> action)
            {
                var lksd = "Sdfs";
            }

        }

        private class MessageDialogListener : IOnClickListener
        {
            private readonly WeakReference<ECheckInSubmitViewController> WeakECheckInSubmitViewController;
            private bool OperationFailed { get; }

            public MessageDialogListener(ECheckInSubmitViewController eCheckInSubmitViewController, bool operationFailed)
            {
                this.WeakECheckInSubmitViewController = new WeakReference<ECheckInSubmitViewController>(eCheckInSubmitViewController);
                this.OperationFailed = operationFailed;
            }

            public void OnClick(object input)
            {
                this.WeakECheckInSubmitViewController.TryGetTarget(out ECheckInSubmitViewController eCheckInSubmitViewController);
                eCheckInSubmitViewController?.HandleMessageDialogSelection(this.OperationFailed);
            }
        }
    }
}
