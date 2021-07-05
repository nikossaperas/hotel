using System;
using Hotel.iOS.Helpers;
using UIKit;

namespace Hotel.iOS
{
	public partial class SunbedRequestViewController : AbstractViewController
	{
		public SunbedRequestViewController (IntPtr handle) : base (handle)
		{

		}

		public override void ViewDidLoad()
		{
			base.ViewDidLoad();
			Initialize();
		}

        private void Initialize()
        {            
            this.PoolOuterUIView.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.PoolOuterUIView.Layer.BorderWidth = 1f;

            this.PoolInnerUIView.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.PoolInnerUIView.Layer.BorderWidth = 1f;

            this.SunbedAButton.Layer.CornerRadius = 4;
            this.SunbedAButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedAButton.Layer.BorderWidth = 0.5f;

            this.SunbedBButton.Layer.CornerRadius = 4;
            this.SunbedBButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedBButton.Layer.BorderWidth = 0.5f;

            this.SunbedCButton.Layer.CornerRadius = 4;
            this.SunbedCButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedCButton.Layer.BorderWidth = 0.5f;

            this.SunbedDButton.Layer.CornerRadius = 4;
            this.SunbedDButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedDButton.Layer.BorderWidth = 0.5f;

            this.SunbedEButton.Layer.CornerRadius = 4;
            this.SunbedEButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedEButton.Layer.BorderWidth = 0.5f;

            this.SunbedFButton.Layer.CornerRadius = 4;
            this.SunbedFButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedFButton.Layer.BorderWidth = 0.5f;

            this.SunbedGButton.Layer.CornerRadius = 4;
            this.SunbedGButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedGButton.Layer.BorderWidth = 0.5f;

            this.SunbedHButton.Layer.CornerRadius = 4;
            this.SunbedHButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedHButton.Layer.BorderWidth = 0.5f;

            this.SunbedIButton.Layer.CornerRadius = 4;
            this.SunbedIButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedIButton.Layer.BorderWidth = 0.5f;

            this.SunbedJButton.Layer.CornerRadius = 4;
            this.SunbedJButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedJButton.Layer.BorderWidth = 0.5f;


            //Remove pading from textviews and cyrcle background
            this.SunbedTextViewA.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewA.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewA.Layer.CornerRadius = 8;
            this.SunbedTextViewA.Layer.MasksToBounds = true;

        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            this.Title = "Subed Request";
            this.NavigationController.NavigationBar.Hidden = false;

            BindSubscriptions();
            InitFlow();
        }


        public override void BindSubscriptions()
        {

        }

        public override void DisposeSubscriptions()
        {

        }

        private void InitFlow()
        {

        }

        public override void ViewWillDisappear(bool animated)
        {
            base.ViewWillDisappear(animated);
            DisposeSubscriptions();

            if (this.IsMovingFromParentViewController)
                this.View.DisposeEx();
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
    }
}
