using System;

using Foundation;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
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
            this.SunbedNumberTextView.Layer.CornerRadius = 22;
            this.SunbedNumberTextView.Layer.MasksToBounds = true;
        }

        public void UpdateContent(string sunbedNumber, Enums.SunbedReservationStatus reservationStatus)
        {
            

            this.SunbedNumberTextView.Text = sunbedNumber;

            this.TimeIntervalButtonZero.Tag = (int)reservationStatus;
            this.TimeIntervalButtonOne.Tag = (int)reservationStatus;
            this.TimeIntervalButtonTwo.Tag = (int)reservationStatus;
            this.TimeIntervalButtonThree.Tag = (int)reservationStatus;
        }

        public override void BindSubscriptions()
        {
            this.TimeIntervalButtonOne.TouchUpInside -= TimeIntervalButtonOne_TouchUpInside;
            this.TimeIntervalButtonOne.TouchUpInside += TimeIntervalButtonOne_TouchUpInside;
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
                senderButton.SetImage(UIImage.FromBundle("Reserve"),UIControlState.Normal);

                //Remove it from the Sunbed Requests Basket
                ServicesProvider.SunbedRequestBasket.RemoveSunbedRequest(new SunbedRequest { SunbedNumber = sunbedNumber, TimeInterval = timeInterval });
            }
        }


        public override void DisposeSubscriptions()
        {
            this.TimeIntervalButtonOne.TouchUpInside -= TimeIntervalButtonOne_TouchUpInside;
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
