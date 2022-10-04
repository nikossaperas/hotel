using Firebase.Database;
using Hotel.Integrated.Droid.Interfaces;
using System;

namespace Hotel.Integrated.Droid.Listeners
{
	public class BreakfastMenuVersionListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<IBreakfastHandler> weakActivity;

			public BreakfastMenuVersionListener(IBreakfastHandler activity)
			{
				this.weakActivity = new WeakReference<IBreakfastHandler>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakActivity.TryGetTarget(out IBreakfastHandler activity);
				if (activity != null && snapshot?.Value != null)
				{
					string version = snapshot?.Value?.ToString();
					activity.HandleBreakfastMenuVersion(version);
				}
			}
		}
}