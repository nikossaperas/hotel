using System;
using Android.App;
using Android.Content;

namespace Hotel.Droid.Listeners
{
	public class AlertDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
	{
		private WeakReference<AlertDialog> alertDialog;
		public AlertDialogListener(AlertDialog alertDialog)
		{
			this.alertDialog = new WeakReference<AlertDialog>(alertDialog);
		}

		public void OnClick(IDialogInterface dialog, int which)
		{
			AlertDialog alertdialog;
			this.alertDialog.TryGetTarget(out alertdialog);
			if (alertdialog != null)
			{
				if (alertdialog.IsShowing)
				{
					alertdialog.Dismiss();
				}
			}
		}
	}
}