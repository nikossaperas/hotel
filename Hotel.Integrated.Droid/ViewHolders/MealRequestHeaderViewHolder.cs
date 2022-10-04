using System;
using Android.Runtime;
using Android.Views;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
    public class MealRequestHeaderViewHolder : RecyclerView.ViewHolder
    {
        public ConstraintLayout HeaderView;

        public MealRequestHeaderViewHolder(View itemView) : base(itemView)
        {
            this.HeaderView = itemView.FindViewById<ConstraintLayout>(Resource.Id.meal_request_header_item_image_constraint);
        }

        public MealRequestHeaderViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {

        }
    }
}