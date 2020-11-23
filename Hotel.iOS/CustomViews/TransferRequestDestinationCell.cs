using Foundation;
using System;
using UIKit;
using ObjCRuntime;

namespace IlianthosHouses
{
    public partial class TransferRequestDestinationCell : UIView
    {
        public UILabel DestinationAdrressLabel => this.DestinationAddressUILabel;
        public UIButton DestinationLocationButton => this.SetDestinationLocationUIButton;
        public UIActivityIndicatorView DestinationLocationLoading => this.DestinationLocationUIActivityIndicator;

        public TransferRequestDestinationCell (IntPtr handle) : base (handle)
        {
        }

        public static TransferRequestDestinationCell Create()
        {
            var arr = NSBundle.MainBundle.LoadNib("TransferRequestDestinationCell", null, null);
            var v = Runtime.GetNSObject<TransferRequestDestinationCell>(arr.ValueAt(0));
            return v;
        }

        public override void AwakeFromNib()
        {
            this.DestinationLocationUIActivityIndicator.Hidden = true;
        }
    }
}