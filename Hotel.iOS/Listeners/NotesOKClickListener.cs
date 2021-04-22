using System;
using Hotel.iOS.Interfaces;

namespace Hotel.iOS.Listeners
{
    public class NotesOKClickListener : IOnClickListener
    {
        private WeakReference<INotesViewCotroller> WeakNotesViewController;

        public NotesOKClickListener(INotesViewCotroller notesViewController)
        {
            this.WeakNotesViewController = new WeakReference<INotesViewCotroller>(notesViewController);
        }

        public void OnClick(object input)
        {
            this.WeakNotesViewController.TryGetTarget(out INotesViewCotroller notesViewController);
            if (notesViewController != null && input != null)
            {
                notesViewController?.SetNotesText(input.ToString());
            }
        }
    }
}
