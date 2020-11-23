using System;
using Firebase.Database;
using Framework.Common;
using Hotel.Droid.Interfaces;

namespace Hotel.Droid.Listeners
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

		public class FirebaseTransferRequestInProgressEventListener : Java.Lang.Object, IValueEventListener
	{
		private WeakReference<ITransferInProgressActivity> weekTransferInProgressActivity;
		private Enums.TransferInProgressMode mode;

		public FirebaseTransferRequestInProgressEventListener(ITransferInProgressActivity activity, Enums.TransferInProgressMode clientordrivermode)
		{
			this.weekTransferInProgressActivity = new WeakReference<ITransferInProgressActivity>(activity);
			this.mode = clientordrivermode;
		}

		public void OnCancelled(DatabaseError error)
		{

		}

		public void OnDataChange(DataSnapshot snapshot)
		{
			this.weekTransferInProgressActivity.TryGetTarget(out ITransferInProgressActivity activity);
			if (activity != null)
			{
				bool? inprogressTransferRequest = null;
				if (snapshot?.Value != null)
				{
					int status = int.Parse(snapshot.Value.ToString());
					if (this.mode == Enums.TransferInProgressMode.Client)
					{
						inprogressTransferRequest = (status == (int)Enums.TransferRequestStatus.Paid || status == (int)Enums.TransferRequestStatus.InProgress);
					}
					else
					{
						inprogressTransferRequest = status == (int)Enums.TransferRequestStatus.InProgress;
					}
				}

				activity.HandleCheckForInProgressTransferRequests(inprogressTransferRequest);
			}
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