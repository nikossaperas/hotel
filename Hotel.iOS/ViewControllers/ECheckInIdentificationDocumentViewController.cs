using System;
using Hotel.iOS.Helpers;
using UIKit;
using Foundation;
using Hotel.iOS.Services;
using System.Threading.Tasks;
using Microsoft.AppCenter.Crashes;
using System.IO;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Media;
using Microsoft.Maui.ApplicationModel;

namespace Hotel.iOS
{
    public partial class ECheckInIdentificationDocumentViewController : AbstractViewController
    {
        public ECheckInIdentificationDocumentViewController(IntPtr handle) : base(handle)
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

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            this.Title = "Identification Document";
            this.NavigationController.NavigationBar.Hidden = false;

            bool isECheckInUploadComplted = ServicesProvider.ECheckInService.IsECheckinServiceUploadCompleted();
            if (isECheckInUploadComplted)
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);

            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
            base.ViewWillDisappear(animated);
            DisposeSubscriptions();

            if (this.IsMovingFromParentViewController)
            {
                ServicesProvider.StaticDataHolder.RemoveStaticObject("ECheckInIdentificationDocument");
                this.View.DisposeEx();
            }
        }

        private void InitFlow()
        {
            var identificationDocumentByteArray = ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInIdentificationDocument") as byte[];
            if (identificationDocumentByteArray == null)
            {
                this.CaptureButton.BackgroundColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f));
                this.CaptureButton.SetTitle("CAPTURE", UIControlState.Normal);
                this.CaptureButton.Enabled = true;

                this.CaptureOKButton.BackgroundColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(190f, 204f, 219f));
                this.CaptureOKButton.Enabled = false;

                this.IdentityImageView.Image = UIImage.FromBundle("Identity");
            }
            else
            {
                this.CaptureButton.BackgroundColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(0f, 128f, 0f));
                this.CaptureButton.SetTitle("CAPTURED", UIControlState.Normal);
                this.CaptureButton.Enabled = false;

                UIImage image;
                using (var data = NSData.FromArray(identificationDocumentByteArray))
                {
                    image = UIImage.LoadFromData(data);
                }

                this.IdentityImageView.Image = image;

                this.CaptureOKButton.BackgroundColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f));
                this.CaptureOKButton.Enabled = true;
            }
        }

        public override void BindSubscriptions()
        {
            this.CaptureButton.TouchUpInside += CaptureButton_TouchUpInside;
            this.CaptureOKButton.TouchUpInside += CaptureOKButton_TouchUpInside;

            base.BindSubscriptions();
        }

        private void CaptureOKButton_TouchUpInside(object sender, EventArgs e)
        {
            //Goto ECheckInSubmitViewController            
            var currentNavigationController = UIHelpers.GetCurrentNavigationController();
            if (currentNavigationController.Title == iOSEnums.NavigationControllers.AccountUINavigationController.ToString())
            {
                var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.ECheckInSubmitViewController.ToString());

                (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
            }
        }

        private async Task SetIdentityImage(FileResult fileResult)
        {
            try
            {
                if (fileResult != null)
                {
                    await Task.Run(async () =>
                    {
                        Stream stream = await fileResult.OpenReadAsync();
                        byte[] identificationDocumentByteArray = null;
                        using (MemoryStream ms = new MemoryStream())
                        {
                            await stream.CopyToAsync(ms);
                            identificationDocumentByteArray = ms.ToArray();
                        }

                        ServicesProvider.StaticDataHolder.AddStaticObject("ECheckInIdentificationDocument", identificationDocumentByteArray);

                        UIImage image;
                        using (var data = NSData.FromArray(identificationDocumentByteArray))
                        {
                            image = UIImage.LoadFromData(data);
                        }

                        MainThread.BeginInvokeOnMainThread(() =>
                        {

                            this.CaptureButton.BackgroundColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(0f, 128f, 0f));
                            this.CaptureButton.SetTitle("CAPTURED", UIControlState.Normal);
                            this.CaptureButton.Enabled = false;

                            this.CaptureOKButton.BackgroundColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f));
                            this.CaptureOKButton.Enabled = true;

                            this.IdentityImageView.Image = image;
                        });

                    });
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private async void CaptureButton_TouchUpInside(object sender, EventArgs e)
        {
            if (!MediaPicker.IsCaptureSupported)
            {
                ServicesProvider.AlertProvider.ShowAndAutoDismiss("Photo Capture not supported");
                return;
            }

            PermissionStatus cameraStatus = await Permissions.CheckStatusAsync<Permissions.Camera>();
            if (cameraStatus != PermissionStatus.Granted)
            {
                cameraStatus = await Permissions.RequestAsync<Permissions.Camera>();
            }

            if (cameraStatus != PermissionStatus.Granted)
                return;

            FileResult fileResult = await MediaPicker.CapturePhotoAsync(new MediaPickerOptions { Title = "Take a photo of your Identification Document" });
            await SetIdentityImage(fileResult);
        }

        public override void DisposeSubscriptions()
        {
            this.CaptureButton.TouchUpInside -= CaptureButton_TouchUpInside;
            this.CaptureOKButton.TouchUpInside -= CaptureOKButton_TouchUpInside;
            this.IdentityImageView.Image = null;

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
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(ECheckInIdentificationDocumentViewController));
            base.Dispose(disposing);
        }
    }
}
