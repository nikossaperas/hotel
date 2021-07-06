using System;
using static Hotel.iOS.Helpers.NativeDisposer;

namespace Hotel.iOS
{
	public partial class SunbedRequestsNonReservableTableViewCell : AbstractTableViewCell, ISpecialDisposable
	{
		public SunbedRequestsNonReservableTableViewCell (IntPtr handle) : base (handle)
		{
		}

        public void SpecialDispose()
        {
            this.NoReservationRequiredTextView?.Dispose();
            NoReservationRequiredTextView = null;
        }
    }
}
