using System;
using Hotel.iOS.Helpers;
using UIKit;
using static Hotel.iOS.Helpers.NativeDisposer;

namespace Hotel.iOS
{
	public partial class SunbedRequestsNonReservableTableViewCell : AbstractTableViewCell, ISpecialDisposable
	{
		public SunbedRequestsNonReservableTableViewCell (IntPtr handle) : base (handle)
		{

		}

        public void MakeLayout()
        {            
            this.SunbedNumberLabel.Layer.CornerRadius = 18;
            this.SunbedNumberLabel.Layer.MasksToBounds = true;
            this.SunbedNumberLabel.BackgroundColor = new UIColor(UIHelpers.GetCyrcleBackgroundColor());
        }

        public UILabel GetSunbedNumberLabel()
        {
            return this.SunbedNumberLabel;
        }

        public void SpecialDispose()
        {
            this.SunbedNumberLabel?.Dispose();
            this.SunbedNumberLabel = null;

            this.NoReservationRequiredLabel?.Dispose();
            NoReservationRequiredLabel = null;
        }
    }
}
