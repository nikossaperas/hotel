using Foundation;
using System;
using UIKit;
using ObjCRuntime;

namespace IlianthosHouses
{
    public partial class RequestTransferCell : UIView
    {
        public UILabel CostLabel => this.CostUILabel;
        public UILabel DestinationAddressLabel => this.DestinationAddressUILabel;
        public UILabel PickUpAddressLabel => this.PickUpAddressUILabel;
        public UIActivityIndicatorView RequestTransferActivityIndicator => this.RequestTransferUIActivityIndicator;
        public UIButton SendTransferRequestButton => this.SendTransferRequestUIButton;

        public RequestTransferCell (IntPtr handle) : base (handle)
        {
        }

        public static RequestTransferCell Create()
        {
            var arr = NSBundle.MainBundle.LoadNib("RequestTransferCell", null, null);
            var v = Runtime.GetNSObject<RequestTransferCell>(arr.ValueAt(0));
            return v;
        }

        public override void AwakeFromNib()
        {
            this.RequestTransferUIActivityIndicator.Hidden = true;
        }
    }
}