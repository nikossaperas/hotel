using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
    public class MealRequestCategoryItemViewHolder : RecyclerView.ViewHolder
    {
        public TextView TextViewCategoryTitle { get; private set; }

        public MealRequestCategoryItemViewHolder(View itemView) : base(itemView)
        {
            TextViewCategoryTitle = itemView.FindViewById<TextView>(Resource.Id.meal_request_category_item_title_textview);
        }
    }
}