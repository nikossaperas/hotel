using System;
using Hotel.iOS.Helpers;
using UIKit;
using CoreGraphics;

namespace Hotel.iOS
{
	public partial class ECheckInSignViewController : AbstractViewController
	{
		private CGPoint[] points;

		public ECheckInSignViewController (IntPtr handle) : base (handle)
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

			this.ECheckInSignaturePadView.Layer.BorderColor = UIColor.FromRGBA(184, 134, 11, 255).CGColor;
			this.ECheckInSignaturePadView.Layer.BorderWidth = 1f;

			this.ECheckInSignaturePadView.StrokeCompleted += (sender, e) => UpdateControls();
			this.ECheckInSignaturePadView.Cleared += (sender, e) => UpdateControls();
		}

		private void UpdateControls()
		{
			this.SignatureOKButton.Enabled = !this.ECheckInSignaturePadView.IsBlank;
		}

		public override void ViewWillAppear(bool animated)
		{
			base.ViewWillAppear(animated);

			this.Title = "Sign Terms of Service";
			this.NavigationController.NavigationBar.Hidden = false;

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

        private void SignatureOKButton_TouchUpInside(object sender, EventArgs e)
        {
            
        }

        public override void DisposeSubscriptions()
        {
			this.SignatureOKButton.TouchUpInside -= SignatureOKButton_TouchUpInside;
		}

		protected override void Dispose(bool disposing)
		{
			//Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(ECheckInSignViewController));
			base.Dispose(disposing);
		}
	}
}
