using System;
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
            this.SunbedNumberTextView.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedNumberTextView.TextContainer.LineFragmentPadding = 0;
            this.SunbedNumberTextView.Layer.CornerRadius = 22;
            this.SunbedNumberTextView.Layer.MasksToBounds = true;
        }

        public UITextView GetSunbedNumberTextView()
        {
            return this.SunbedNumberTextView;
        }

        public void SpecialDispose()
        {
            this.SunbedNumberTextView?.Dispose();
            this.SunbedNumberTextView = null;

            this.NoReservationRequiredTextView?.Dispose();
            NoReservationRequiredTextView = null;
        }
    }
}
