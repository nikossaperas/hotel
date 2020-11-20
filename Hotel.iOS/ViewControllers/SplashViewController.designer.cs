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
    [Register ("SplashViewController")]
    partial class SplashViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIActivityIndicatorView StartUpActivityIndicator { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel StartUpLabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIImageView StartUpLogo { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (StartUpActivityIndicator != null) {
                StartUpActivityIndicator.Dispose ();
                StartUpActivityIndicator = null;
            }

            if (StartUpLabel != null) {
                StartUpLabel.Dispose ();
                StartUpLabel = null;
            }

            if (StartUpLogo != null) {
                StartUpLogo.Dispose ();
                StartUpLogo = null;
            }
        }
    }
}