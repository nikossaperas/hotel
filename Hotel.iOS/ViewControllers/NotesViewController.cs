using Hotel.iOS.Helpers;
using System;
using UIKit;
using Hotel.iOS.Interfaces;

namespace Hotel.iOS
{
    public partial class NotesViewController : UIViewController, IDisposableViewController
    {
        private IOnClickListener ClickListener { get; set; }
        private IOnDismissedListener DismissedListener { get; set; }
         
        public NotesViewController (IntPtr handle) : base (handle)
        {
        }

        public static NotesViewController Create()
        {
            if (!(UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.NotesViewController.ToString()) is NotesViewController notesViewController))
                return null;

            notesViewController.ModalPresentationStyle = UIModalPresentationStyle.OverCurrentContext;
            notesViewController.ModalTransitionStyle = UIModalTransitionStyle.CrossDissolve;
            notesViewController.View.BackgroundColor = UIColor.Black.ColorWithAlpha((nfloat)0.90);

            return notesViewController;
        }
       
        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);
            BindSubscriptions();
        }

        private void Initialize()
        {
            this.NotesUITextView.ClipsToBounds = true;
            this.NotesUITextView.Layer.CornerRadius = 4.0f;
        }

        public void Activated()
        {
            BindSubscriptions();
        }

        private void BindSubscriptions()
        {
            this.NotesOKUIButton.TouchUpInside += NotesOKUIButton_TouchUpInside;
            this.NotesCancelUIButton.TouchUpInside += NotesCancelUIButton_TouchUpInside;           
        }

        private void NotesCancelUIButton_TouchUpInside(object sender, EventArgs e)
        {
            //Hide the keyboard
            this.NotesUITextView.ResignFirstResponder();
            this.DismissViewController(true, null);
        }

        private void NotesOKUIButton_TouchUpInside(object sender, EventArgs e)
        {
            //Hide the keyboard
            this.NotesUITextView.ResignFirstResponder();
            this.ClickListener?.OnClick(this.NotesUITextView.Text);
            this.DismissViewController(true, null);
        }

        public void DeActivated()
        {
            DisposeSubscriptions();
        }

        private void DisposeSubscriptions()
        {
            this.NotesOKUIButton.TouchUpInside -= NotesOKUIButton_TouchUpInside;
            this.NotesCancelUIButton.TouchUpInside -= NotesCancelUIButton_TouchUpInside;

            this.ClickListener = null;
        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        public void Show(string initialText = null)
        { 
            var currentNavigationController = UIHelpers.GetCurrentNavigationController();

            if (currentNavigationController == null)
                return;

            if (!string.IsNullOrEmpty(initialText))
                this.NotesUITextView.Text = initialText;

            currentNavigationController.PresentViewController(this, true, null);

            //Show the keyboard
            this.NotesUITextView.BecomeFirstResponder();
        }

        public NotesViewController SetListener(IOnClickListener listener,IOnDismissedListener dismissedListener)
        {            
            this.ClickListener = listener;
            this.DismissedListener = dismissedListener;
            return this;
        }  

        public override void DismissViewController(bool animated, Action completionHandler)
        {
            DisposeSubscriptions();
            this.DismissedListener?.OnDismissed();
            this.DismissedListener = null;
            base.DismissViewController(animated, completionHandler);
        }
    }
}