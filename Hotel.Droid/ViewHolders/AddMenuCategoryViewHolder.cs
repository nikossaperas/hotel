using Android.Views;
using AndroidX.RecyclerView.Widget;
using Android.Widget;

namespace Hotel.Droid.ViewHolders
{
	public class AddMenuCategoryViewHolder : RecyclerView.ViewHolder
	{
		public TextView CategoryOrderTextView { get; set; }
		public TextView CategoryNameTextView { get; set; }

		public AddMenuCategoryViewHolder(View itemView) : base(itemView)
		{
			this.CategoryOrderTextView = itemView.FindViewById<TextView>(Resource.Id.holder_add_menu_category_order_textview);
			this.CategoryNameTextView = itemView.FindViewById<TextView>(Resource.Id.holder_add_menu_category_name_textview);
		}		 
	}
}