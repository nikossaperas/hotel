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
    [Register ("AmenitiesUITableViewCell")]
    partial class AmenitiesUITableViewCell
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel ColumnOneAmenitiesUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel ColumnTwoAmenitiesUILabel { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (ColumnOneAmenitiesUILabel != null) {
                ColumnOneAmenitiesUILabel.Dispose ();
                ColumnOneAmenitiesUILabel = null;
            }

            if (ColumnTwoAmenitiesUILabel != null) {
                ColumnTwoAmenitiesUILabel.Dispose ();
                ColumnTwoAmenitiesUILabel = null;
            }
        }
    }
}