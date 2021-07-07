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
            this.SunbedNumberTextView.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedNumberTextView.TextContainer.LineFragmentPadding = 0;
            this.SunbedNumberTextView.Layer.CornerRadius = 18;
            this.SunbedNumberTextView.Layer.MasksToBounds = true;

            this.SunbedNumberTextView.BackgroundColor = new UIColor(UIHelpers.GetCyrcleBackgroundColor());
        }       

        public UITextView GetSunbedNumberTextView()
        {
            return this.SunbedNumberTextView;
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

        private void TimeIntervalButtonThree_TouchUpInside(object sender, EventArgs e)
        {
            UIButton senderButton = sender as UIButton;

            if (senderButton?.Tag == null)
                return;

            Enum.TryParse(senderButton.Tag.ToString(), out Enums.SunbedReservationStatus sunbedStatus);
            string sunbedNumber = this.SunbedNumberTextView.Text;
            ImageView_Click(senderButton, sunbedStatus, sunbedNumber, Enums.SunbedRequestTimeInterval.Three);
        }

        private void TimeIntervalButtonZero_TouchUpInside(object sender, EventArgs e)
        {
            UIButton senderButton = sender as UIButton;

            if (senderButton?.Tag == null)
                return;

            Enum.TryParse(senderButton.Tag.ToString(), out Enums.SunbedReservationStatus sunbedStatus);
            string sunbedNumber = this.SunbedNumberTextView.Text;
            ImageView_Click(senderButton, sunbedStatus, sunbedNumber, Enums.SunbedRequestTimeInterval.Zero);
        }

        private void TimeIntervalButtonTwo_TouchUpInside(object sender, EventArgs e)
        {
            UIButton senderButton = sender as UIButton;

            if (senderButton?.Tag == null)
                return;

            Enum.TryParse(senderButton.Tag.ToString(), out Enums.SunbedReservationStatus sunbedStatus);
            string sunbedNumber = this.SunbedNumberTextView.Text;
            ImageView_Click(senderButton, sunbedStatus, sunbedNumber, Enums.SunbedRequestTimeInterval.One);
        }

        private void TimeIntervalButtonOne_TouchUpInside(object sender, EventArgs e)
        {
            UIButton senderButton = sender as UIButton;

            if (senderButton?.Tag == null)
                return;

            Enum.TryParse(senderButton.Tag.ToString(), out Enums.SunbedReservationStatus sunbedStatus);
            string sunbedNumber = this.SunbedNumberTextView.Text;
            ImageView_Click(senderButton, sunbedStatus, sunbedNumber, Enums.SunbedRequestTimeInterval.Zero);
        }

        private void ImageView_Click(UIButton senderButton, Enums.SunbedReservationStatus sunbedStatus, string sunbedNumber, Enums.SunbedRequestTimeInterval timeInterval)
        {            
            if (sunbedStatus == Enums.SunbedReservationStatus.Reservable)
            {
                if (!ServicesProvider.SunbedRequestBasket.SunbedsResrvationsLimitReached())
                {
                    senderButton.Tag = (int)Enums.SunbedReservationStatus.Selected;
                    senderButton.SetImage(UIImage.FromBundle("Select"),UIControlState.Normal);                    
                    senderButton.TintColor = new UIColor(UIHelpers.GetPrimaryDarkColor());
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
