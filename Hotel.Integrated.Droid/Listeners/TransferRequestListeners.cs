using System;
using Firebase.Database;
using Hotel.Integrated.Droid.Interfaces;

namespace Hotel.Integrated.Droid.Listeners
{
	
	public class FirebaseTransferRequestInProgressStatusChangeListener : Java.Lang.Object, IValueEventListener
	{
		private WeakReference<ITransferInProgressActivity> weakActivity;
		private string key;

		public FirebaseTransferRequestInProgressStatusChangeListener(ITransferInProgressActivity activity, string key)
		{
			this.weakActivity = new WeakReference<ITransferInProgressActivity>(activity);
			this.key = key;
		}

		public void OnCancelled(DatabaseError error)
		{

		}

		public void OnDataChange(DataSnapshot snapshot)
		{
			this.weakActivity.TryGetTarget(out ITransferInProgressActivity activity);
			activity?.HandleTransferRequestInProgressStatusChange(snapshot.Value.ToString(), this.key);
		}
	}

	public class FirebaseTransferRequestInProgressLocationChangeEventListener : Java.Lang.Object, IValueEventListener
	{
		private WeakReference<ITransferInProgressActivity> weakActivity;

		public FirebaseTransferRequestInProgressLocationChangeEventListener(ITransferInProgressActivity activity)
		{
			this.weakActivity = new WeakReference<ITransferInProgressActivity>(activity);
		}

		public void OnCancelled(DatabaseError error)
		{

		}

		public void OnDataChange(DataSnapshot snapshot)
		{
			this.weakActivity.TryGetTarget(out ITransferInProgressActivity activity);
			if (activity != null && snapshot?.Value != null && !string.IsNullOrEmpty(snapshot.Value.ToString()))
			{
				activity.HandleTransferInProgressOtherLocationChange(snapshot.Value.ToString());
			}
		}
	}
}