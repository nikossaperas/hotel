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
	public partial class ECheckInSignViewController : AbstractViewController
	{
		//private CGPoint[] points;

		public ECheckInSignViewController(IntPtr handle) : base(handle)
		{

		}

		public override void ViewDidLoad()
		{
			base.ViewDidLoad();
			Initialize();
		}

		private void Initialize()
		{
			this.ECheckInSignaturePadView.SignatureLineColor = UIColor.Black;
			this.ECheckInSignaturePadView.CaptionTextColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f));
			this.ECheckInSignaturePadView.SignaturePromptTextColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f));
			this.ECheckInSignaturePadView.ClearLabelTextColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f));
			this.ECheckInSignaturePadView.BackgroundImageContentMode = UIViewContentMode.ScaleToFill;

			this.ECheckInSignaturePadView.Layer.BorderColor = UIHelpers.GetPrimaryDarkColor();
			this.ECheckInSignaturePadView.Layer.CornerRadius = 4;
			this.ECheckInSignaturePadView.Layer.BorderWidth = 2f;
			 
            this.ECheckInSignaturePadView.StrokeCompleted += ECheckInSignaturePadView_StrokeCompleted;
            this.ECheckInSignaturePadView.Cleared += ECheckInSignaturePadView_Cleared;			 
		}

        private void ECheckInSignaturePadView_Cleared(object sender, EventArgs e)
        {
			UpdateControls();
		}

        private void ECheckInSignaturePadView_StrokeCompleted(object sender, EventArgs e)
        {
			UpdateControls();
		}

        private void UpdateControls()
		{
			this.SignatureOKButton.Enabled = !this.ECheckInSignaturePadView.IsBlank;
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

		}

		public override void BindSubscriptions()
		{
			this.SignatureOKButton.TouchUpInside += SignatureOKButton_TouchUpInside;
			base.BindSubscriptions();
		}

		private async void SignatureOKButton_TouchUpInside(object sender, EventArgs e)
		{
			try
			{
				//https://stackoverflow.com/questions/17112314/converting-uiimage-to-byte-array
				//Using JPeg to keep the orientation
				//Maybe use 2f for the stroke width
				Stream signatureImageStream = await this.ECheckInSignaturePadView.GetImageStreamAsync(SignatureImageFormat.Jpeg, UIColor.Black, UIColor.White, 1f);

				byte[] byteArrayImage = null;
				using (MemoryStream ms = new MemoryStream())
				{
					await signatureImageStream.CopyToAsync(ms);
					byteArrayImage = ms.ToArray();
				}

				ServicesProvider.StaticDataHolder.AddStaticObject("ECheckInSignature", byteArrayImage);

				this.ECheckInSignaturePadView.Clear();

				(UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		public override void DisposeSubscriptions()
		{
			this.SignatureOKButton.TouchUpInside -= SignatureOKButton_TouchUpInside;
			this.ECheckInSignaturePadView.StrokeCompleted -= ECheckInSignaturePadView_StrokeCompleted;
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
			//Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(ECheckInSignViewController));
			base.Dispose(disposing);
		}
	}
}
