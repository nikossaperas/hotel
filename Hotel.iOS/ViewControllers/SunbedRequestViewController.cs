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

            this.SunbedTextViewB.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewB.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewB.Layer.CornerRadius = 8;
            this.SunbedTextViewB.Layer.MasksToBounds = true;

            
            this.SunbedTextViewC.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewC.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewC.Layer.CornerRadius = 8;
            this.SunbedTextViewC.Layer.MasksToBounds = true;
           
            this.SunbedTextViewD.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewD.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewD.Layer.CornerRadius = 8;
            this.SunbedTextViewD.Layer.MasksToBounds = true;

           
            this.SunbedTextViewE.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewE.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewE.Layer.CornerRadius = 8;
            this.SunbedTextViewE.Layer.MasksToBounds = true;

           
            this.SunbedTextViewF.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewF.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewF.Layer.CornerRadius = 8;
            this.SunbedTextViewF.Layer.MasksToBounds = true;

            
            this.SunbedTextViewG.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewG.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewG.Layer.CornerRadius = 8;
            this.SunbedTextViewG.Layer.MasksToBounds = true;

           
            this.SunbedTextViewH.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewH.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewH.Layer.CornerRadius = 8;
            this.SunbedTextViewH.Layer.MasksToBounds = true;

          
            this.SunbedTextViewI.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewI.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewI.Layer.CornerRadius = 8;
            this.SunbedTextViewI.Layer.MasksToBounds = true;

            
            this.SunbedTextViewJ.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewJ.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewJ.Layer.CornerRadius = 8;
            this.SunbedTextViewJ.Layer.MasksToBounds = true;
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
