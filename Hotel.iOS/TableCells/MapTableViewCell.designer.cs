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
    [Register ("MapTableViewCell")]
    partial class MapTableViewCell
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton GoToFullMapButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton GoToMapAppButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView MapViewWrapper { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (GoToFullMapButton != null) {
                GoToFullMapButton.Dispose ();
                GoToFullMapButton = null;
            }

            if (GoToMapAppButton != null) {
                GoToMapAppButton.Dispose ();
                GoToMapAppButton = null;
            }

            if (MapViewWrapper != null) {
                MapViewWrapper.Dispose ();
                MapViewWrapper = null;
            }
        }
    }
}