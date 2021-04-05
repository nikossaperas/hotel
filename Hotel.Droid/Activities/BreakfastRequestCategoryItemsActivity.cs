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
using System.Reactive.Concurrency;
using System.Threading;
using System.Reactive.Linq;
using AndroidX.ConstraintLayout.Widget;
using Google.Android.Material.FloatingActionButton;
using Hotel.Droid.Helpers;
using Framework.Common;
using Android.Content;
using Xamarin.Essentials;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class BreakfastRequestCategoryItemsActivity : AbstractActivity
	{
		private RecyclerView BreakfastRequestCategoryItemsRecycler { get; set; }
		private BreakfastRequestItemBottomSheetDialogFragment BreakfastRequestItemBottomSheetDialogFragment { get; set; }
		private ConstraintLayout BasketConstraintLayout { get; set; }
		private TextView BasketCountBadge { get; set; }
		private FloatingActionButton GoToBasketButton { get; set; }
		private string CategoryId { get; set; }
		private IDisposable BasketSubscription { get; set; }
		private IDisposable ClickBasketObservable { get; set; }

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
				titleBarTextView.Text = categoryTitle;

			this.BreakfastRequestCategoryItemsRecycler = this.FindViewById<RecyclerView>(Resource.Id.activity_breakfast_request_category_items_recyclerView);
			this.BasketConstraintLayout = this.FindViewById<ConstraintLayout>(Resource.Id.activity_breakfast_request_category_items_fab_constraint);
			this.BasketCountBadge = this.FindViewById<TextView>(Resource.Id.activity_breakfast_request_category_items_fab_badge);
			this.GoToBasketButton = this.FindViewById<FloatingActionButton>(Resource.Id.activity_breakfast_request_category_items_go_to_basket_fab);

			if (this.BreakfastRequestCategoryItemsRecycler == null || this.BasketConstraintLayout == null || this.BasketCountBadge == null || this.GoToBasketButton == null)
				return;

			List<BreakfastMenuItemFlatModel> categoryItems = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu()?
				.Where(i => i.IsCategory == false && i.CategoryId == this.CategoryId)?
				.Select(i => i.GetCopy())?.ToList();

			if (this.BreakfastRequestCategoryItemsRecycler.GetLayoutManager() == null)
				this.BreakfastRequestCategoryItemsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

			this.BreakfastRequestCategoryItemsRecycler.SaveEnabled = true;

			if (this.BreakfastRequestCategoryItemsRecycler.GetAdapter() == null)
			{
				this.BreakfastRequestCategoryItemsRecycler.SetAdapter(new BreakfastRequestCategoryItemsAdapter(categoryItems, ServicesProvider.BreakfastRequestBasket.GetBreakfastMenuVersion(), new CategoryItemClickListener(this)));
			}

			this.GoToBasketButton.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(),
				new int[]
				{
						   UIHelper.GetTransparentColor(),  UIHelper.GetTransparentColor(),
						   UIHelper.GetTransparentColor(),  UIHelper.GetTransparentColor()
				});

			UpdateBasketView();

			BindSubscriptions();
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutString("CategoryId", this.CategoryId);
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		private void BindSubscriptions()
		{
			////Create Basket subscription
			this.BasketSubscription?.Dispose();
			this.BasketSubscription = ServicesProvider.BreakfastRequestBasket.GetObservable().
			 SubscribeOn(TaskPoolScheduler.Default)
			.ObserveOn(SynchronizationContext.Current)
			.Subscribe(onNext:
				 (obj) =>
				 {
					 MainThread.BeginInvokeOnMainThread(() =>
					 {
						 UpdateBasketView();
					 });
				 });

			//Create Basket button click subscription
			this.ClickBasketObservable?.Dispose();
			this.ClickBasketObservable = Observable.FromEventPattern(
					handler => this.GoToBasketButton.Click += handler,
					handler => this.GoToBasketButton.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					Intent mealRequestItemDetailsActivity = new Intent(this, typeof(BreakfastRequestBasketActivity));
					this.StartActivity(mealRequestItemDetailsActivity);
				});
		}

		public void UpdateBasketView()
		{
			int breakfastItemCount = ServicesProvider.BreakfastRequestBasket.GetBasketCount();
			if (breakfastItemCount == 0)
			{
				//Hide the basket
				this.BasketConstraintLayout.Visibility = ViewStates.Invisible;
			}
			else
			{
				//Set the bakset items count			
				this.BasketConstraintLayout.Visibility = ViewStates.Visible;
				this.BasketCountBadge.Text = breakfastItemCount.ToString();
			}			
		}

		public void DisposeSubscriptions()
		{
			this.BreakfastRequestCategoryItemsRecycler?.GetAdapter()?.Dispose();
			this.BreakfastRequestCategoryItemsRecycler?.SetAdapter(null);
			this.BasketSubscription?.Dispose();
			this.ClickBasketObservable?.Dispose();
			this.BreakfastRequestItemBottomSheetDialogFragment?.Dismiss();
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
			this.BreakfastRequestItemBottomSheetDialogFragment = new BreakfastRequestItemBottomSheetDialogFragment(itemId);
			this.BreakfastRequestItemBottomSheetDialogFragment.Show(this.SupportFragmentManager, itemId);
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