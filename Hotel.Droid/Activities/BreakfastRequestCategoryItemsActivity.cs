using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Hotel.Droid.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Models;
using Hotel.Droid.Adapters;
using Android.Widget;
using Hotel.Droid.Fragments;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class BreakfastRequestCategoryItemsActivity : AbstractActivity
	{
		private RecyclerView breakfastRequestCategoryItemsRecycler {get;set; }
		private BreakfastRequestItemBottomSheetDialogFragment BreakfastRequestItemBottomSheetDialogFragment{get;set;}
		private string CategoryId{get;set;}

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_breakfast_request_category_items);

			if (this.SupportActionBar == null)
				return;

			this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
			this.SupportActionBar.SetDisplayShowHomeEnabled(true);

			this.SupportActionBar.SetDisplayShowCustomEnabled(true);
			this.SupportActionBar.SetDisplayShowTitleEnabled(false);

			View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
			if (titleBarView != null)
				this.SupportActionBar.CustomView = titleBarView;
		}

		public void Init()
		{
			this.CategoryId = this.Intent?.GetStringExtra("CategoryId");

			if (string.IsNullOrEmpty(this.CategoryId))
				Finish();

			string categoryTitle = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu()?.FirstOrDefault(i => i.IsCategory && i.Id == this.CategoryId)?.Title;
			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
			{
				titleBarTextView.Text = categoryTitle;
			}


			this.breakfastRequestCategoryItemsRecycler = this.FindViewById<RecyclerView>(Resource.Id.activity_breakfast_request_category_items_recyclerView);

			if (this.breakfastRequestCategoryItemsRecycler == null)
				return;

			List<BreakfastMenuItemFlatModel> categoryItems = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu()?
				.Where(i => i.IsCategory == false && i.CategoryId == this.CategoryId)?
				.Select(i => i.GetCopy())?.ToList();

			if (this.breakfastRequestCategoryItemsRecycler.GetLayoutManager() == null)
			{
				this.breakfastRequestCategoryItemsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));
			}
			this.breakfastRequestCategoryItemsRecycler.SaveEnabled = true;

			if (this.breakfastRequestCategoryItemsRecycler.GetAdapter() == null)
			{
				this.breakfastRequestCategoryItemsRecycler.SetAdapter(new BreakfastRequestCategoryItemsAdapter(categoryItems, ServicesProvider.BreakfastRequestBasket.GetBreakfastMenuVersion(), new CategoryItemClickListener(this)));			
			}

			CreateSubscriptions();
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutString("CategoryId", this.CategoryId);
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		private void CreateSubscriptions()
		{
			//Create Basket button click subscription
		}

		public void DisposeSubscriptions()
		{
			this.breakfastRequestCategoryItemsRecycler?.GetAdapter()?.Dispose();
			this.breakfastRequestCategoryItemsRecycler?.SetAdapter(null);
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public override bool OnOptionsItemSelected(IMenuItem item)
		{
			if (item.ItemId == Android.Resource.Id.Home)
			{
				OnBackPressed();
				return true;
			}
			else
			{
				return base.OnOptionsItemSelected(item);
			}
		}

		public void CategoryItemClick(string itemId)
		{
			BreakfastRequestItemBottomSheetDialogFragment bottomSheetDialogFragment = new BreakfastRequestItemBottomSheetDialogFragment(itemId);			
			bottomSheetDialogFragment.Show(this.SupportFragmentManager,itemId);			
		}

		private class CategoryItemClickListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<BreakfastRequestCategoryItemsActivity> BreakfastRequestCategoryItemsWeakActivity;

			public CategoryItemClickListener(BreakfastRequestCategoryItemsActivity breakfastRequestCategoryItemsActivity)
			{
				this.BreakfastRequestCategoryItemsWeakActivity = new WeakReference<BreakfastRequestCategoryItemsActivity>(breakfastRequestCategoryItemsActivity);
			}

			public void OnClick(View v)
			{
				BreakfastRequestCategoryItemsActivity breakfastRequestCategoryItemsActivity;
				if (this.BreakfastRequestCategoryItemsWeakActivity.TryGetTarget(out breakfastRequestCategoryItemsActivity))
				{
					string categoryItemId = v.Tag.ToString();
					breakfastRequestCategoryItemsActivity.CategoryItemClick(categoryItemId);
				}
			}
		}
	}
}