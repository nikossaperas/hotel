using Firebase.Database;
using Hotel.Droid.Interfaces;
using System;
using System.Linq;

namespace Hotel.Droid.Listeners
{
	public class BreakfastMenuVersionListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<IBreakfastActivity> weakActivity;

			public BreakfastMenuVersionListener(IBreakfastActivity activity)
			{
				this.weakActivity = new WeakReference<IBreakfastActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakActivity.TryGetTarget(out IBreakfastActivity activity);
				if (activity != null && snapshot?.Value != null)
				{
					string version = snapshot?.Value?.ToString();
					activity.HandleBreakfastMenuVersion(version);
				}
			}
		}
}