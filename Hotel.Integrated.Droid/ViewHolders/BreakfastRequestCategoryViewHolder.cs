using Android.Views;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using System;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using FFImageLoading;
using Microsoft.AppCenter.Crashes;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
	public class BreakfastRequestCategoryViewHolder : RecyclerView.ViewHolder
	{
		public ConstraintLayout ConstraintItemWrapper { get; private set; }
		public AppCompatImageView Image { get; private set; }
		public TextView CategoryTitleTextView { get; private set; }
		private View.IOnClickListener ItemClickListener { get; set; }
	
		public BreakfastRequestCategoryViewHolder(View itemView, View.IOnClickListener clickListener) : base(itemView)
		{
			this.ConstraintItemWrapper = itemView.FindViewById<ConstraintLayout>(Resource.Id.breakfast_request_category_wrapper_constraintlayout);
			this.CategoryTitleTextView = itemView.FindViewById<TextView>(Resource.Id.holder_breakfast_request_category_title_textView);
			this.Image = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_breakfast_request_category_imageView);
			this.ItemClickListener = clickListener;
		}

		public void SetItemClickListener(View.IOnClickListener clickListener)
		{
			this.ItemClickListener = this.ItemClickListener ?? clickListener;
		}

		public void BindSubscriptions()
		{
			this.ConstraintItemWrapper.Click -= ConstraintItemWrapper_Click;
			this.ConstraintItemWrapper.Click += ConstraintItemWrapper_Click;
		}

		private void ConstraintItemWrapper_Click(object sender, EventArgs e)
		{
			this.ItemClickListener?.OnClick(sender as View);
		}

		public void DisposeSubscriptions()
		{
			this.ConstraintItemWrapper.Click -= ConstraintItemWrapper_Click;

			this.ItemClickListener = null;

			if (this.ConstraintItemWrapper != null)
				this.ConstraintItemWrapper.Tag = null;

			try
			{
				ImageService.Instance.CancelWorkForView(this.Image);
				this.Image.SetImageDrawable(null);
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}
	}
}