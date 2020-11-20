// WARNING
//
// This file has been generated automatically by Visual Studio from the outlets and
// actions declared in your storyboard file.
// Manual changes to this file will not be maintained.
//
using Foundation;
using System;
using System.CodeDom.Compiler;
using UIKit;

namespace IlianthosHouses
{
    [Register ("CarouselUITableViewCell")]
    partial class CarouselUITableViewCell
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton CarouselBackButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton CarouselNextButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UICollectionView CarouselUICollectionView { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (CarouselBackButton != null) {
                CarouselBackButton.Dispose ();
                CarouselBackButton = null;
            }

            if (CarouselNextButton != null) {
                CarouselNextButton.Dispose ();
                CarouselNextButton = null;
            }

            if (CarouselUICollectionView != null) {
                CarouselUICollectionView.Dispose ();
                CarouselUICollectionView = null;
            }
        }
    }
}