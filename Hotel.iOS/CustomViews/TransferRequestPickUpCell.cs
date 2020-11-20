using Foundation;
using System;
using UIKit;
using ObjCRuntime;

namespace IlianthosHouses
{
    public partial class TransferRequestPickUpCell : UIView
    {
        public UILabel PickUpAdrressLabel => this.PickUpAddressUILabel;
        public UIButton PickUpLocationButton => this.SetPickUpLocationUIButton;
        public UIActivityIndicatorView PickUpLocationLoading => this.PickUpLocationUIActivityIndicator;

        public TransferRequestPickUpCell (IntPtr handle) : base (handle)
        {
        }

        public static TransferRequestPickUpCell Create()
        {
            var arr = NSBundle.MainBundle.LoadNib("TransferRequestPickUpCell", null, null);
            var v = Runtime.GetNSObject<TransferRequestPickUpCell>(arr.ValueAt(0));
            return v;
        }

        public override void AwakeFromNib()
        {
            this.PickUpLocationUIActivityIndicator.Hidden = true;            
        }
    }
}