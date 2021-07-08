using System;
using Framework.Common;
using Framework.Models;
using Hotel.iOS.Helpers;
using Hotel.iOS.Services;
using UIKit;
using static Hotel.iOS.Helpers.NativeDisposer;

namespace Hotel.iOS
{
	public partial class SunbedRequestsTableViewCell : AbstractTableViewCell, ISpecialDisposable
    {
		public SunbedRequestsTableViewCell (IntPtr handle) : base (handle)
		{

		}

        public void MakeLayout()
        {           
            this.SunbedNumberLabel.Layer.CornerRadius = 18;
            this.SunbedNumberLabel.Layer.MasksToBounds = true;
            this.SunbedNumberLabel.BackgroundColor = new UIColor(UIHelpers.GetCyrcleBackgroundColor());

            this.TimeIntervalButtonZero.ImageView.ContentMode = UIViewContentMode.ScaleAspectFit;
            this.TimeIntervalButtonZero.ImageEdgeInsets = new UIEdgeInsets(8, 8, 8, 8);

            this.TimeIntervalButtonOne.ImageView.ContentMode = UIViewContentMode.ScaleAspectFit;
            this.TimeIntervalButtonOne.ImageEdgeInsets = new UIEdgeInsets(8, 8, 8, 8);

            this.TimeIntervalButtonTwo.ImageView.ContentMode = UIViewContentMode.ScaleAspectFit;
            this.TimeIntervalButtonTwo.ImageEdgeInsets = new UIEdgeInsets(8, 8, 8, 8);

            this.TimeIntervalButtonThree.ImageView.ContentMode = UIViewContentMode.ScaleAspectFit;
            this.TimeIntervalButtonThree.ImageEdgeInsets = new UIEdgeInsets(8, 8, 8, 8);
        }       

        public UILabel GetSunbedNumberLabel()
        {
            return this.SunbedNumberLabel;
        }

        public UIButton GetTimeIntervalZeroButton()
        {
            return this.TimeIntervalButtonZero;
        }

        public UIButton GetTimeIntervalOneButton()
        {
            return this.TimeIntervalButtonOne;
        }

        public UIButton GetTimeIntervalTwoButton()
        {
            return this.TimeIntervalButtonTwo;
        }

        public UIButton GetTimeIntervalThreeButton()
        {
            return this.TimeIntervalButtonThree;
        }

        public override void BindSubscriptions()
        {
            this.TimeIntervalButtonZero.TouchUpInside -= TimeIntervalButtonZero_TouchUpInside;
            this.TimeIntervalButtonZero.TouchUpInside += TimeIntervalButtonZero_TouchUpInside;

            this.TimeIntervalButtonOne.TouchUpInside -= TimeIntervalButtonOne_TouchUpInside;
            this.TimeIntervalButtonOne.TouchUpInside += TimeIntervalButtonOne_TouchUpInside;

            this.TimeIntervalButtonTwo.TouchUpInside -= TimeIntervalButtonTwo_TouchUpInside;
            this.TimeIntervalButtonTwo.TouchUpInside += TimeIntervalButtonTwo_TouchUpInside;

            this.TimeIntervalButtonThree.TouchUpInside -= TimeIntervalButtonThree_TouchUpInside;
            this.TimeIntervalButtonThree.TouchUpInside += TimeIntervalButtonThree_TouchUpInside;           
        }       

        private void TimeIntervalButtonZero_TouchUpInside(object sender, EventArgs e)
        {
            UIButton senderButton = sender as UIButton;

            if (senderButton?.Tag == null)
                return;

            Enum.TryParse(senderButton.Tag.ToString(), out Enums.SunbedReservationStatus sunbedStatus);
            string sunbedNumber = this.SunbedNumberLabel.Text;
            ImageView_Click(senderButton, sunbedStatus, sunbedNumber, Enums.SunbedRequestTimeInterval.Zero);
        }

        private void TimeIntervalButtonOne_TouchUpInside(object sender, EventArgs e)
        {
            UIButton senderButton = sender as UIButton;

            if (senderButton?.Tag == null)
                return;

            Enum.TryParse(senderButton.Tag.ToString(), out Enums.SunbedReservationStatus sunbedStatus);
            string sunbedNumber = this.SunbedNumberLabel.Text;
            ImageView_Click(senderButton, sunbedStatus, sunbedNumber, Enums.SunbedRequestTimeInterval.One);
        }

        private void TimeIntervalButtonTwo_TouchUpInside(object sender, EventArgs e)
        {
            UIButton senderButton = sender as UIButton;

            if (senderButton?.Tag == null)
                return;

            Enum.TryParse(senderButton.Tag.ToString(), out Enums.SunbedReservationStatus sunbedStatus);
            string sunbedNumber = this.SunbedNumberLabel.Text;
            ImageView_Click(senderButton, sunbedStatus, sunbedNumber, Enums.SunbedRequestTimeInterval.Two);
        }

        private void TimeIntervalButtonThree_TouchUpInside(object sender, EventArgs e)
        {
            UIButton senderButton = sender as UIButton;

            if (senderButton?.Tag == null)
                return;

            Enum.TryParse(senderButton.Tag.ToString(), out Enums.SunbedReservationStatus sunbedStatus);
            string sunbedNumber = this.SunbedNumberLabel.Text;
            ImageView_Click(senderButton, sunbedStatus, sunbedNumber, Enums.SunbedRequestTimeInterval.Three);
        }

        private void ImageView_Click(UIButton senderButton, Enums.SunbedReservationStatus sunbedStatus, string sunbedNumber, Enums.SunbedRequestTimeInterval timeInterval)
        {            
            if (sunbedStatus == Enums.SunbedReservationStatus.Reservable)
            {
                if (!ServicesProvider.SunbedRequestBasket.SunbedsResrvationsLimitReached())
                {
                    senderButton.Tag = (int)Enums.SunbedReservationStatus.Selected;
                    senderButton.SetImage(UIImage.FromBundle("Selected"),UIControlState.Normal);                   
                    
                    //Add it to the SundebRequests Basket
                    ServicesProvider.SunbedRequestBasket.AddSunbedRequest(new SunbedRequest { SunbedNumber = sunbedNumber, TimeInterval = timeInterval });
                }
                else
                {
                    ServicesProvider.SunbedRequestBasket.AddSunbedRequest(null);
                }
            }
            else if (sunbedStatus == Enums.SunbedReservationStatus.Selected)
            {
                senderButton.Tag = (int)Enums.SunbedReservationStatus.Reservable;
                senderButton.SetImage(UIImage.FromBundle("Select"),UIControlState.Normal);
                senderButton.TintColor = new UIColor(UIHelpers.GetPrimaryLightColor());

                //Remove it from the Sunbed Requests Basket
                ServicesProvider.SunbedRequestBasket.RemoveSunbedRequest(new SunbedRequest { SunbedNumber = sunbedNumber, TimeInterval = timeInterval });
            }
        }

        public override void DisposeSubscriptions()
        {            
            this.TimeIntervalButtonZero.TouchUpInside -= TimeIntervalButtonZero_TouchUpInside;
            this.TimeIntervalButtonOne.TouchUpInside -= TimeIntervalButtonOne_TouchUpInside;
            this.TimeIntervalButtonTwo.TouchUpInside -= TimeIntervalButtonTwo_TouchUpInside;
            this.TimeIntervalButtonThree.TouchUpInside -= TimeIntervalButtonThree_TouchUpInside;
        }

        public void SpecialDispose()
        {
            this.SunbedNumberLabel?.Dispose();
            this.SunbedNumberLabel = null;

            this.TimeIntervalButtonZero?.Dispose();
            this.TimeIntervalButtonZero = null;

            this.TimeIntervalButtonOne?.Dispose();
            this.TimeIntervalButtonOne = null;

            this.TimeIntervalButtonTwo?.Dispose();
            this.TimeIntervalButtonTwo = null;

            this.TimeIntervalButtonThree?.Dispose();
            this.TimeIntervalButtonThree = null;
        }
    }
}
