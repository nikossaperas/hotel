using Android.Graphics;
using AndroidX.RecyclerView.Widget;
using Hotel.Integrated.Droid.Interfaces;
using System;

namespace Hotel.Integrated.Droid.Listeners
{
	public class ItemTouchHelperCallBack : ItemTouchHelper.Callback
	{
		private static float ALPHA_FULL = 1.0f;
		private IItemTouchHelperAdapter touchHelperAdapter;

		public ItemTouchHelperCallBack(IItemTouchHelperAdapter adapter)
		{
			this.touchHelperAdapter = adapter;
		}

		public override bool IsLongPressDragEnabled => true;

		public override bool IsItemViewSwipeEnabled => true;

		public override int GetMovementFlags(RecyclerView recyclerView, RecyclerView.ViewHolder viewHolder)
		{
			var dragFalgs = ItemTouchHelper.Up | ItemTouchHelper.Down;
			var swipeFlags = ItemTouchHelper.Start | ItemTouchHelper.End;
			return MakeMovementFlags(dragFalgs, swipeFlags);
		}

		public override bool OnMove(RecyclerView recyclerView, RecyclerView.ViewHolder sourceViewHolder, RecyclerView.ViewHolder targetViewHolder)
		{
			if (sourceViewHolder.ItemViewType != targetViewHolder.ItemViewType)
				return false;

			this.touchHelperAdapter.OnItemMove(sourceViewHolder.BindingAdapterPosition, targetViewHolder.BindingAdapterPosition);
			return true;
		}

		public override void OnSwiped(RecyclerView.ViewHolder viewHolder, int p1)
		{
			this.touchHelperAdapter.OnItemDismiss(viewHolder.BindingAdapterPosition);
		}

		public override void OnChildDraw(Canvas c, RecyclerView recyclerView, RecyclerView.ViewHolder viewHolder, float dX, float dY, int actionState, bool isCurrentlyActive)
		{
			if (actionState == ItemTouchHelper.ActionStateSwipe)
			{
				var alpha = ALPHA_FULL - Math.Abs(dX) / (float)viewHolder.ItemView.Width;
				viewHolder.ItemView.Alpha = alpha;
				viewHolder.ItemView.TranslationX = dX;
			}
			else
			{
				base.OnChildDraw(c, recyclerView, viewHolder, dX, dY, actionState, isCurrentlyActive);
			}
		}

		public override void ClearView(RecyclerView recyclerView, RecyclerView.ViewHolder viewHolder)
		{
			base.ClearView(recyclerView, viewHolder);
			viewHolder.ItemView.Alpha = ALPHA_FULL;
			if (viewHolder is IItemTouchHelperViewHolder touchHelperViewHolder)
			{
				touchHelperViewHolder.OnItemClear();
			}
		}

		public override void OnSelectedChanged(RecyclerView.ViewHolder viewHolder, int actionState)
		{
			if (actionState != ItemTouchHelper.ActionStateIdle)
			{
				if (viewHolder is IItemTouchHelperViewHolder touchHelperViewHolder)
				{
					touchHelperViewHolder.OnItemSelected();
				}
			}
			base.OnSelectedChanged(viewHolder, actionState);
		}

		public void DisposeSubscriptions()
		{
			this.touchHelperAdapter = null;
		}
	}
}