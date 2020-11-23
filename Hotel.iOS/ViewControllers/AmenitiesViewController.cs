using Foundation;
using System;
using UIKit;

namespace IlianthosHouses
{
    public partial class AmenitiesViewController : UIViewController
    {
        public AmenitiesViewController (IntPtr handle) : base (handle)
        {
        }

        public override void ViewWillAppear(bool animated)
        {
            Initialize();
            base.ViewWillAppear(animated);
        }

        private void Initialize()
        {
            this.NavigationController.NavigationBar.Hidden = false;
        }
    }
}