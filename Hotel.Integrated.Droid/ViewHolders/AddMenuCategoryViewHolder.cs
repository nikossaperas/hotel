using Android.Views;
using AndroidX.RecyclerView.Widget;
using Android.Widget;
using Hotel.Integrated.Droid.Interfaces;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
	public class AddMenuCategoryViewHolder : RecyclerView.ViewHolder, IItemTouchHelperViewHolder
	{
		public TextView CategoryOrderTextView { get; set; }
		public TextView CategoryNameTextView { get; set; }
		private MenuCategoryLongClickListener menuCategoryLongClickListener { get; set; }
		private View.IOnClickListener menuCategoryClickListener { get; set; }

		public AddMenuCategoryViewHolder(View itemView) : base(itemView)
		{
			this.CategoryOrderTextView = itemView.FindViewById<TextView>(Resource.Id.holder_add_menu_category_order_textview);
			this.CategoryNameTextView = itemView.FindViewById<TextView>(Resource.Id.holder_add_menu_category_name_textview);
		}

		public void SetMenuCategoryLongClickListener(IOnStartDragListener listener)
		{
			if (this.menuCategoryLongClickListener == null)
				this.menuCategoryLongClickListener = new MenuCategoryLongClickListener(this, listener);
		}

		public void SetMenuCategoryClickListener(View.IOnClickListener onClickListener)
		{
			if (this.menuCategoryClickListener == null)
				this.menuCategoryClickListener = onClickListener;
		}

		public void BindSubscriptions()
		{
			this.ItemView.SetOnLongClickListener(this.menuCategoryLongClickListener);
			this.ItemView.SetOnClickListener(this.menuCategoryClickListener);
		}

		public void DisposeSubscriptions()
		{
			this.menuCategoryLongClickListener?.DisposeSubsciptions();
			this.menuCategoryLongClickListener = null;
			this.menuCategoryClickListener = null;
			this.ItemView.SetOnLongClickListener(null);
			this.ItemView.SetOnClickListener(null);
		}

		public void OnItemSelected()
		{

		}

		public void OnItemClear()
		{

		}

		private class MenuCategoryLongClickListener : Java.Lang.Object, View.IOnLongClickListener
		{
			private RecyclerView.ViewHolder viewHolder;
			private IOnStartDragListener dragListener;

			public MenuCategoryLongClickListener(RecyclerView.ViewHolder holder, IOnStartDragListener listener)
			{
				this.viewHolder = holder;
				this.dragListener = listener;
			}

			public bool OnLongClick(View v)
			{
				dragListener?.OnStartDrag(viewHolder);
				return true;
			}

			public void DisposeSubsciptions()
			{
				this.viewHolder = null;
				this.dragListener = null;
			}
		}
	}
}