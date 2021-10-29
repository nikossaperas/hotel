using System;
using Hotel.iOS.Helpers;
using UIKit;
using Microsoft.AppCenter.Crashes;
using System.IO;
using Hotel.iOS.CustomViews.SignaturePad;
using Foundation;
using Hotel.iOS.Services;

namespace Hotel.iOS
{
	public partial class ECheckInTermsViewController : AbstractViewController
	{
		public ECheckInTermsViewController (IntPtr handle) : base (handle)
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

			this.Title = "E-Cehck In";
			this.NavigationController.NavigationBar.Hidden = false;

			BindSubscriptions();
			InitFlow();
		}

		public override void ViewWillDisappear(bool animated)
		{
			base.ViewWillDisappear(animated);
			DisposeSubscriptions();

			if (this.IsMovingFromParentViewController)
            {
				ServicesProvider.StaticDataHolder.RemoveStaticObject("ECheckInSignature");
				this.View.DisposeEx();
			}				
		}

		private void InitFlow()
		{
			var signatureByteArray = ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInSignature") as byte[];
			if (signatureByteArray == null)
            {
				this.SignButton.BackgroundColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f));
				this.SignButton.SetTitle("Sign", UIControlState.Normal);
				this.SignButton.Enabled = true;

				this.GoToStepTwoButton.BackgroundColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(190f, 204f, 219f));
				this.GoToStepTwoButton.Enabled = false;

				this.SignatureImageView.Hidden = true;
			}
            else
            {
				this.SignButton.BackgroundColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(0f, 128f, 0f));
				this.SignButton.SetTitle("Signed", UIControlState.Normal);
				this.SignButton.Enabled = false;

				
				this.SignatureImageView.Hidden = false;
				//Set the image				
				//This is the way to get the UIImage from the stream and show it
				//using (var data = NSData.FromStream(signatureImageStream))
				UIImage image;
				using (var data = NSData.FromArray(signatureByteArray))
				{
					image = UIImage.LoadFromData(data);
				}
				this.SignatureImageView.Image = image;

				this.GoToStepTwoButton.BackgroundColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f));
				this.GoToStepTwoButton.Enabled = true;
			}
		}

		public override void BindSubscriptions()
		{
			if(ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInSignature") == null)
              this.SignButton.TouchUpInside += SignButton_TouchUpInside;
			else
              this.GoToStepTwoButton.TouchUpInside += GoToStepTwoButton_TouchUpInside; 	

			base.BindSubscriptions();
		}

        private void GoToStepTwoButton_TouchUpInside(object sender, EventArgs e)
        {
			//Goto ECheckInIdentificationDocumentViewController            
			var currentNavigationController = UIHelpers.GetCurrentNavigationController();
			if (currentNavigationController.Title == iOSEnums.NavigationControllers.AccountUINavigationController.ToString())
			{
				var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.ECheckInIdentificationDocumentViewController.ToString());

				(currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
			}
		}

        private void SignButton_TouchUpInside(object sender, EventArgs e)
        {
            //GoTO
			//Goto ECheckInIdentificationDocumentViewController            
			var currentNavigationController = UIHelpers.GetCurrentNavigationController();
			if (currentNavigationController.Title == iOSEnums.NavigationControllers.AccountUINavigationController.ToString())
			{
				var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.ECheckInSignViewController.ToString());

				(currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
			}
        }

        public override void DisposeSubscriptions()
		{
			this.SignButton.TouchUpInside -= SignButton_TouchUpInside;
			this.GoToStepTwoButton.TouchUpInside -= GoToStepTwoButton_TouchUpInside;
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
			//Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(ECheckInTermsViewController));
			base.Dispose(disposing);
		}
	}
}
