using System;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
    public class MealRequestItemViewHolder : RecyclerView.ViewHolder
    {
        private View.IOnClickListener ItemClickListener { get; set; }
        public TextView TextViewMealItemTitle { get; private set; }
        public TextView TextViewMealItemShortDescription { get; private set; }
        public TextView TextViewMealItemPrice { get; private set; }        
        public ConstraintLayout ConstraintItemWrapper { get; private set; }

        public MealRequestItemViewHolder(View itemView) : base(itemView)
        {
            TextViewMealItemTitle = itemView.FindViewById<TextView>(Resource.Id.meal_request_item_title_textview);
            TextViewMealItemShortDescription = itemView.FindViewById<TextView>(Resource.Id.meal_request_item_short_description_textview);
            TextViewMealItemPrice = itemView.FindViewById<TextView>(Resource.Id.meal_request_item_price_textview);
            ConstraintItemWrapper = itemView.FindViewById<ConstraintLayout>(Resource.Id.meal_request_item_constraint);          
        }

        public MealRequestItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {

        }

        public void SetItemClickListener(View.IOnClickListener clickListener)
		{
              this.ItemClickListener = this.ItemClickListener ?? clickListener;
		}

        public void BindSubscriptions()
        {
            ConstraintItemWrapper.Click -= ConstraintItemWrapper_Click;
			ConstraintItemWrapper.Click += ConstraintItemWrapper_Click;
        }

		private void ConstraintItemWrapper_Click(object sender, EventArgs e)
		{
			 this.ItemClickListener?.OnClick(sender as View);
		}

		public void DisposeSubscriptions()
        {
            ConstraintItemWrapper.Click -= ConstraintItemWrapper_Click;
            this.ItemClickListener = null;
        }
    }
}