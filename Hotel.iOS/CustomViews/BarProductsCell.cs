using Foundation;
using System;
using UIKit;
using ObjCRuntime;

namespace Hotel.iOS.CustomViews
{
    public partial class BarProductsCell : UIView
    {
        public UIImageView ImageViewOne => this.ProductOneImageView;
        public UIImageView ImageViewTwo => this.ProductTwoImageView;

        public BarProductsCell(IntPtr handle) : base(handle)
        {

        }

        public static BarProductsCell Create()
        {
            var arr = NSBundle.MainBundle.LoadNib("BarProductsCell", null, null);
            var v = Runtime.GetNSObject<BarProductsCell>(arr.ValueAt(0));
            return v;
        }
    }
}
