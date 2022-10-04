using System;
using Android.App;
using Android.Content;
using Android.Views;
using AndroidX.Fragment.App;
using AndroidX.RecyclerView.Widget;
using Hotel.Integrated.Droid.Activities;
using Hotel.Integrated.Droid.Helpers;

namespace Hotel.Integrated.Droid.Listeners
{
	public class CarouselItemClickListener : Java.Lang.Object, View.IOnClickListener
	{
		private WeakReference<RecyclerView> carouselRecycler;
		private WeakReference<FragmentActivity> mainActivity;
		private string houseJsonModel;

		public CarouselItemClickListener(RecyclerView recycler, FragmentActivity activity, string houseJson)
		{
			this.carouselRecycler = new WeakReference<RecyclerView>(recycler);
			this.mainActivity = new WeakReference<FragmentActivity>(activity);
			this.houseJsonModel = houseJson;
		}

		public void OnClick(View v)
		{
			carouselRecycler.TryGetTarget(out RecyclerView recycler);
			mainActivity.TryGetTarget(out FragmentActivity activity);

			if (recycler != null && activity != null)
			{
				//int itemPosition = recycler.GetChildLayoutPosition(v);
				//Intent carouselActivityIntent = new Intent(Application.Context, typeof(GalleryActivity));
				//carouselActivityIntent.PutExtra("houseModel", this.houseJsonModel);
				//carouselActivityIntent.PutExtra("galleryPosition", itemPosition);
				//activity.StartActivityForResult(carouselActivityIntent, (int)RequestCodes.GalleryActivity);
			}
		}		
	}
}