using System;
using Hotel.iOS.Helpers;
using UIKit; 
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
			this.TermsTextView.AttributedText = UIHelpers.GetHTMLAttributedTextWithSystemFont(iOSConstants.TermsOfServiceHTML);
		}

		public override void ViewWillAppear(bool animated)
		{
			base.ViewWillAppear(animated);

			this.Title = "Terms of Service";
			this.NavigationController.NavigationBar.Hidden = false;
			if (this.NavigationController.NavigationBar.TopItem != null)
			{
				var backBatButtonTitle = "Back";

				UIBarButtonItem backButton = new UIBarButtonItem(backBatButtonTitle, UIBarButtonItemStyle.Bordered, null, null);
				backButton.SetTitleTextAttributes(new UIStringAttributes { StrokeColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor()) }, UIControlState.Normal);
				backButton.TintColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor());

				this.NavigationController.NavigationBar.TopItem.BackBarButtonItem = backButton;
			}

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
				this.SignButton.SetTitle("SIGN", UIControlState.Normal);
				this.SignButton.Enabled = true;

				this.GoToStepTwoButton.BackgroundColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(190f, 204f, 219f));
				this.GoToStepTwoButton.Enabled = false;

				this.SignatureImageView.Hidden = true;
			}
            else
            {
				this.SignButton.BackgroundColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(0f, 128f, 0f));
				this.SignButton.SetTitle("SIGNED", UIControlState.Normal);
				this.SignButton.Enabled = false;

				
				this.SignatureImageView.Hidden = false;
				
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
