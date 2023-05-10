using System;
using System.IO; 
using System.Threading.Tasks;
using Foundation;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Helpers;
using Hotel.iOS.Interfaces;
using Hotel.iOS.Services;
using Microsoft.AppCenter;
using Microsoft.AppCenter.Analytics;
using Microsoft.AppCenter.Crashes;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;
using Newtonsoft.Json;
using TTGSnackBar;
using UIKit;

namespace Hotel.iOS
{
    public partial class ECheckInSubmitViewController : AbstractViewController
    {
        private CustomAlertViewController ECheckInDialog { get; set; }
        private ClickRegulator SubmitButtonRegulator;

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

            bool isECheckInUploadComplted = ServicesProvider.ECheckInService.IsECheckinServiceUploadCompleted();
            if (isECheckInUploadComplted)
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
            this.SubmitButtonRegulator = new ClickRegulator();

            this.SendButton.TouchUpInside += SendButton_TouchUpInside;

            this.ECheckInDialog?.DismissViewController(false, null);
            this.ECheckInDialog = null;

            base.BindSubscriptions();
        }        

        private void SendButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.SubmitButtonRegulator.GetAndSet(nameof(SendButton_TouchUpInside)))
                return;

            try
            {
                this.SendActivityIndicator.Hidden = false;
                this.SendActivityIndicator.StartAnimating();

                Task.Run(async () =>
                { 
                    string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                    string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();

                    string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();

                    string installationId = (await AppCenter.GetInstallIdAsync()).ToString();

                    byte[] termsOfServicePhotoByteArray = ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInSignature") as byte[];
                    string termsOfServicePhotoEncodedString = Convert.ToBase64String(termsOfServicePhotoByteArray);

                    byte[] identificationDocumentByteArray = ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInIdentificationDocument") as byte[];
                    string identificationDocumentPhotoEncodedString = Convert.ToBase64String(identificationDocumentByteArray);

                    ECheckInModel eCheckinModel = new ECheckInModel { ReservationCode = reservationCode, InstallationId = installationId, IdentificationDocumentPhotoEncodedString = identificationDocumentPhotoEncodedString, TermsOfServicePhotoEncodedString = termsOfServicePhotoEncodedString };

                    StartUploadingProcess(serverAPIToken, firebaseUserToken, JsonConvert.SerializeObject(eCheckinModel));

                    ServicesProvider.ECheckInService.CompleteECheckInUplaod();

                    MainThread.BeginInvokeOnMainThread(()=> {
                         
                        if (UIHelpers.IsViewControllerVisible(this))
                        {
                            this.SendActivityIndicator.Hidden = true;
                            this.SendActivityIndicator.StopAnimating();

                            TTGSnackbar messageSnackbar = new TTGSnackbar("Your documents are uploading.You will be notified when completed.")
                            {
                                Duration = TimeSpan.FromDays(365),
                                BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                            };
                            messageSnackbar.ActionText = "OK";
                            messageSnackbar.ActionTextColor = UIColor.White;
                            messageSnackbar.ActionBlock = (snackBar) =>
                            {
                                snackBar.Dismiss();
                                HandleECheckInSubmitDialogSelection();
                            };
                            messageSnackbar.Show();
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
        //https://github.com/dannycabrera/SimpleBackgroundUpload/blob/master/SimpleBackgroundUpload/SimpleBackgroundUpload/AppDelegate.cs
        public static void StartUploadingProcess(string serverapiToken,string firebaseuserToken, string body)
        {
            try
            {
                var appDelegate = UIApplication.SharedApplication.Delegate as AppDelegate;

                if (appDelegate == null)
                    return;

                NSUrlSessionConfiguration configuration = NSUrlSessionConfiguration.CreateBackgroundSessionConfiguration("ECheckInDocumentsBackgroundUploadSession");
                configuration.AllowsCellularAccess = true;
                configuration.Discretionary = false;
                configuration.SessionSendsLaunchEvents = false;
                configuration.TimeoutIntervalForRequest = 600.0; //30min allowance; iOS default is 60 seconds.
                configuration.TimeoutIntervalForResource = 600.0; //30min; iOS Default is 7 days

                NSUrlSession ECheckInDocumentsUploadSession = NSUrlSession.FromConfiguration(configuration,(INSUrlSessionDelegate)new EChecInDocumentsUploadSessionDelegate(), new NSOperationQueue());

                NSMutableUrlRequest request = new NSMutableUrlRequest(url: NSUrl.FromString(Urls.GetPostECheckInDataUrl()));
                request.HttpMethod = "POST";
                request["ServerAPIToken"] = serverapiToken;
                request["FirebaseUserToken"] = firebaseuserToken;
                request["Content-Type"] = "application/json";

                //Passing NSData on the CreateUploadTask method for large data size is not supported in background sessions - Creating a fileUrl instead
                NSData data = NSData.FromString(body, NSStringEncoding.UTF8);
                string localpath = Path.Combine(FileSystem.CacheDirectory,"tempfile.txt");                 
                data.Save(new NSUrl(localpath,isDir: false), atomically: true);

                NSUrlSessionUploadTask uploadTask = ECheckInDocumentsUploadSession.CreateUploadTask(request, NSUrl.FromFilename(localpath));

                // Start task
                uploadTask.Resume();                
            }
            catch(Exception ex)
            {
                Crashes.TrackError(ex);
            }           
        }

        private void HandleECheckInSubmitDialogSelection()
        {
            var currentViewController = UIHelpers.GetCurrentViewController();
            if (currentViewController is ECheckInSubmitViewController)
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
        }

        public override void DisposeSubscriptions()
        {
            this.SubmitButtonRegulator?.Dispose();
            this.SubmitButtonRegulator = null;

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

        private class EChecInDocumentsUploadSessionDelegate : NSUrlSessionTaskDelegate, INSUrlSessionDelegate
        {
            //https://stackoverflow.com/questions/25877984/xamarin-ios-background-upload-task-ios-7-didfinisheventsforbackgroundsession
            //Called by iOS when the task finished trasferring data. It's important to note that his is called even when there isn't an error.
            public override void DidCompleteWithError(NSUrlSession session, NSUrlSessionTask task, NSError error)
            {
                try
                {
                    if (task.State == NSUrlSessionTaskState.Completed)
                    {
                        string localpath = Path.Combine(FileSystem.CacheDirectory, "tempfile.txt");
                        File.WriteAllText(localpath, string.Empty);
                    }
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }

                try
                {
                    var appDelegate = UIApplication.SharedApplication.Delegate as AppDelegate;
                    
                    // call completion handler when you're done
                    if (appDelegate?.ECheckInDocumentsBackgroundSessionCompletionHandler != null)
                    {
                        Action handler = appDelegate.ECheckInDocumentsBackgroundSessionCompletionHandler;
                        appDelegate.ECheckInDocumentsBackgroundSessionCompletionHandler = null;
                        handler.Invoke();
                    }
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }               
            }
         
            public override void DidReceiveChallenge(NSUrlSession urlsession,NSUrlAuthenticationChallenge challenge, Action<NSUrlSessionAuthChallengeDisposition, NSUrlCredential> action)
            {
                //https://social.msdn.microsoft.com/Forums/en-US/7ca3aa08-8dfc-43e7-a5a5-24d796eba713/cant-get-uploads-to-work-with-background-transfer-services?forum=xamarinios
                action(NSUrlSessionAuthChallengeDisposition.UseCredential, NSUrlCredential.FromTrust(challenge.ProtectionSpace.ServerSecTrust));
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
