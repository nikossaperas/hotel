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
    [Register ("NotesViewController")]
    partial class NotesViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton NotesCancelUIButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton NotesOKUIButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITextView NotesUITextView { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (NotesCancelUIButton != null) {
                NotesCancelUIButton.Dispose ();
                NotesCancelUIButton = null;
            }

            if (NotesOKUIButton != null) {
                NotesOKUIButton.Dispose ();
                NotesOKUIButton = null;
            }

            if (NotesUITextView != null) {
                NotesUITextView.Dispose ();
                NotesUITextView = null;
            }
        }
    }
}