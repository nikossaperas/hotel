using AndroidX.RecyclerView.Widget;
using Hotel.Integrated.Droid.Interfaces;
using System;

namespace Hotel.Integrated.Droid.Listeners
{
	public class MenuCategoryStartDragListener : IOnStartDragListener
	{
		private WeakReference<IStartDragListenerActivity> weakIStartDragListenerActivity;

		public MenuCategoryStartDragListener(IStartDragListenerActivity startDragListenerActivity)
		{
			this.weakIStartDragListenerActivity = new WeakReference<IStartDragListenerActivity>(startDragListenerActivity);
		}

		public void OnStartDrag(RecyclerView.ViewHolder viewHolder)
		{
			this.weakIStartDragListenerActivity.TryGetTarget(out IStartDragListenerActivity startDragListenerActivity);

			if (startDragListenerActivity != null)
				startDragListenerActivity.StartDrag(viewHolder);
		}
	}
}