using System;
using Hotel.iOS.Interfaces;

namespace Hotel.iOS.Listeners
{
    public class NotesDismissedListener : IOnDismissedListener
    {
        private WeakReference<INotesViewCotroller> WeakNotesViewController;

        public NotesDismissedListener(INotesViewCotroller notesViewController)
        {
            this.WeakNotesViewController = new WeakReference<INotesViewCotroller>(notesViewController);
        }

        public void OnDismissed()
        {
            this.WeakNotesViewController.TryGetTarget(out INotesViewCotroller notesViewController);            
            notesViewController?.NotesControllerDismissed();
        }
    }
}
