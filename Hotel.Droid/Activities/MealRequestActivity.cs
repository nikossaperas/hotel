using System;
using System.Collections.Generic;
using System.Linq;
using Android.OS;
using Android.Views;
using Newtonsoft.Json;
using Android.Widget;
using System.Net.Http;
using System.Threading.Tasks;
using Firebase.Database;
using Android.Content;
using System.Reactive.Linq;
using System.Reactive.Concurrency;
using System.Threading;
using Android.App;
using Android.Content.PM;
using Android.Runtime;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Framework.Models;
using Google.Android.Material.FloatingActionButton;
using Google.Android.Material.Snackbar;
using Google.Android.Material.Tabs;
using Hotel.Droid.Adapters;
using Hotel.Droid.Helpers;
using Framework.Common;
using Framework.Helpers;
using Hotel.Droid.Services;
using Microsoft.AppCenter.Crashes;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]

	public class MealRequestActivity : AbstractActivity
	{
		private RecyclerView mealRequestItemsRecycler;
		private TabLayout tabLayout;
		private TextView txtMessage;
		private ProgressBar progressBar;
		private Query firebaseMealVersionQuery;
		private IValueEventListener firebaseMealVersionChildEventListener;
		private IDisposable clickBasketObservable;
		private FloatingActionButton goToBasketButton;
		private GetMealMenuTask getMenuTask;
		private ConstraintLayout goToBasketButtonWrapper;
		private TextView goToBasketBadgeTextView;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_meal_request);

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

		public void Init(bool reset = false)
		{
			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
				titleBarTextView.Text = GetString(Resource.String.MealRequest);

			ParentView = this.FindViewById<View>(Resource.Id.activity_meal_request_constraint_layout);


			this.tabLayout = this.FindViewById<TabLayout>(Resource.Id.meal_request_single_item_tabLayout);
			this.mealRequestItemsRecycler = this.FindViewById<RecyclerView>(Resource.Id.meal_request_single_item_recyclerView);
			this.progressBar = this.FindViewById<ProgressBar>(Resource.Id.meal_request_single_item_fragment_progressbar_loading);
			this.txtMessage = this.FindViewById<TextView>(Resource.Id.meal_request_single_item_fragment_txt_message);
			this.goToBasketButton = this.FindViewById<FloatingActionButton>(Resource.Id.meal_request_single_item_go_to_basket_fab);
			this.goToBasketButtonWrapper = this.FindViewById<ConstraintLayout>(Resource.Id.meal_request_single_item_fab_constraint);
			this.goToBasketBadgeTextView = this.FindViewById<TextView>(Resource.Id.meal_request_single_item_fab_badge);

			if (this.tabLayout == null || this.mealRequestItemsRecycler == null || this.progressBar == null ||
				this.txtMessage == null || this.goToBasketButton == null || this.goToBasketButtonWrapper == null ||
				this.goToBasketBadgeTextView == null)
				return;

			this.tabLayout.ClearOnTabSelectedListeners();
			this.tabLayout.AddOnTabSelectedListener(new OnMealRequestTabSelectedListener(this));

			if (this.mealRequestItemsRecycler.GetLayoutManager() == null)
			{
				this.mealRequestItemsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));
			}
			this.mealRequestItemsRecycler.SaveEnabled = true;

			this.mealRequestItemsRecycler.ClearOnScrollListeners();
			this.mealRequestItemsRecycler.AddOnScrollListener(new MealRequestScrollListener(this));

			if (reset)
			{
				this.mealRequestItemsRecycler.SetAdapter(null);
				this.Intent?.PutExtra("mealRequestTabLayoutPosition", default(int));
			}

			if (this.mealRequestItemsRecycler.GetAdapter() == null)
			{
				this.mealRequestItemsRecycler.SetAdapter(new MealRequestItemsAdapter(new List<MealMenuItemFlatModel>() { new MealMenuItemFlatModel() }, "InitNoVersion", new MealRequestItemClickListener(this)));
				this.tabLayout.TranslationY = -DroidUtils.GetTabLayoutDefaultHeightPixels(this);
				this.mealRequestItemsRecycler.SmoothScrollToPosition(0);
				this.mealRequestItemsRecycler.Tag = string.Empty;

				//Show the loader
				this.progressBar.Visibility = ViewStates.Visible;
				//Hide the tabLayout 
				this.tabLayout.Visibility = ViewStates.Gone;
				//Hide the message                        
				this.txtMessage.Visibility = ViewStates.Visible;
				this.txtMessage.Text = GetString(Resource.String.MealRequestGettingMenu);
			}

			int currentTabLayoutPosition = this.Intent?.GetIntExtra("mealRequestTabLayoutPosition", default(int)) ?? default(int);
			if (this.tabLayout.TabCount > 0 && currentTabLayoutPosition <= (this.tabLayout.TabCount - 1))
			{
				int existingTabPosition = this.tabLayout.SelectedTabPosition;
				if (existingTabPosition != currentTabLayoutPosition)
				{
					TabLayout.Tab previouslySelectedTab = this.tabLayout.GetTabAt((int)currentTabLayoutPosition);
					previouslySelectedTab.Select();
				}
			}

			this.goToBasketButton.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(),
				new int[]
				{
						   UIHelper.GetTransparentColor(),  UIHelper.GetTransparentColor(),
						   UIHelper.GetTransparentColor(),  UIHelper.GetTransparentColor()
				});


			if (ServicesProvider.MealRequestBasket.GetBasketCount() > 0)
			{
				goToBasketButtonWrapper.Visibility = ViewStates.Visible;

				goToBasketBadgeTextView.Text = ServicesProvider.MealRequestBasket.GetBasketCount().ToString();
			}
			else
			{
				goToBasketButtonWrapper.Visibility = ViewStates.Gone;
			}

			CreateMealMenuVersionSubscriptions();
		}

		private void CreateMealMenuVersionSubscriptions()
		{
			this.clickBasketObservable?.Dispose();
			this.clickBasketObservable = Observable.FromEventPattern(
					handler => this.goToBasketButton.Click += handler,
					handler => this.goToBasketButton.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					Intent mealRequestItemDetailsActivity = new Intent(this, typeof(MealRequestBasketActivity));
					this.StartActivity(mealRequestItemDetailsActivity);
				});

			if (firebaseMealVersionChildEventListener != null)
				firebaseMealVersionQuery?.RemoveEventListener(firebaseMealVersionChildEventListener);

			if (firebaseMealVersionQuery == null)
				firebaseMealVersionQuery = ServicesProvider.FirebaseClient.Instance.GetReference("MealMenu/Version");

			firebaseMealVersionChildEventListener = new FirebaseMealMenuVersionEventListener(this);

			firebaseMealVersionQuery.AddValueEventListener(firebaseMealVersionChildEventListener);
		}

		public void HandleMealMenuVersion(string version)
		{
			bool fetchMealMenu = false;

			if (this.mealRequestItemsRecycler.GetAdapter() == null)
			{
				fetchMealMenu = true;
			}
			else if ((this.mealRequestItemsRecycler.GetAdapter() as MealRequestItemsAdapter)?.GetModelVersion() != version)
			{
				fetchMealMenu = true;
			}

			if (fetchMealMenu)
			{
				//Make an Async call to get the model from the server
				this.getMenuTask = new GetMealMenuTask(this);
				this.getMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
		}

		public void HandleMealMenuModel(MealMenu menu, string message)
		{
			if (menu != null && string.IsNullOrEmpty(message))
			{
				ApplyModel(menu);
				//Hide the loader
				this.progressBar.Visibility = ViewStates.Gone;
				//Show the tabLayout 
				this.tabLayout.Visibility = ViewStates.Visible;
				//Hide the message
				this.txtMessage.Visibility = ViewStates.Gone;
			}
			else
			{
				//Hide the loader
				this.progressBar.Visibility = ViewStates.Gone;
				//Hide the tabLayout 
				this.tabLayout.Visibility = ViewStates.Gone;
				//Show the massage
				this.txtMessage.Text = message;
				this.txtMessage.Visibility = ViewStates.Visible;
			}
		}

		public void HandleMealRequestScroll(bool scrollingUp, bool reachedTheTop, bool reachedTheBottom)
		{
			if (this.mealRequestItemsRecycler.Tag?.ToString() == "MenuItemSelected")
				return;

			View headerView = this.mealRequestItemsRecycler.GetChildAt(0);

			if (headerView != null && this.mealRequestItemsRecycler.GetChildAdapterPosition(headerView) == 0)
			{
				headerView.TranslationY = (-(headerView.Top / 2));

				int visibleOffset = ((-(headerView.Top / 2)));
				int halfHeight = ((headerView.MeasuredHeight / 2)) / 2;

				HandleTabLayoutVisibility(show: visibleOffset > halfHeight);
			}


			int? firstVisibleItemPosition = (this.mealRequestItemsRecycler.GetLayoutManager() as LinearLayoutManager)?.FindFirstCompletelyVisibleItemPosition();
			int? lastVisibleItemPosition = (this.mealRequestItemsRecycler.GetLayoutManager() as LinearLayoutManager)?.FindLastCompletelyVisibleItemPosition();

			if (firstVisibleItemPosition == null || lastVisibleItemPosition == null)
				return;

			int middleItemOffset = (int)Math.Floor((decimal)((int)lastVisibleItemPosition - (int)firstVisibleItemPosition) / 3);
			int middleItemPosition = (int)firstVisibleItemPosition + middleItemOffset;
			List<MealMenuItemFlatModel> models = (this.mealRequestItemsRecycler.GetAdapter() as MealRequestItemsAdapter)?.GetModel();

			int oneItemAboveTheCenterItemPosition = scrollingUp?middleItemPosition + 1: middleItemPosition - 1;
			if (models != null && oneItemAboveTheCenterItemPosition > 0 && oneItemAboveTheCenterItemPosition < models.Count)
			{
				MealMenuItemFlatModel visibleItem = models.ElementAt(oneItemAboveTheCenterItemPosition);
				if (visibleItem != null && visibleItem.IsCategory)
				{
					this.tabLayout.GetTabAt(visibleItem.CategoryOrder).Select();
				}
			}


			if (this.tabLayout.TabCount > 0)
			{
				if (reachedTheTop)
				{
					this.tabLayout.GetTabAt(0).Select();
				}
				else if (reachedTheBottom)
				{
					this.tabLayout.GetTabAt(this.tabLayout.TabCount - 1).Select();
				}
			}
		}

		public void HandleMealRequestScrollStateIdle()
		{
			this.mealRequestItemsRecycler.Tag = string.Empty;
		}

		public void ApplyModel(MealMenu menu)
		{
			ServicesProvider.MealRequestBasket.SetMenuModel(menu.ToMealMenuItemFlatModels(), menu.Version);
			ServicesProvider.MealRequestBasket.UpdateBasketItemsFromLatestMenu();

			List<MealMenuItemFlatModel> menuFlatModel = new List<MealMenuItemFlatModel>() { new MealMenuItemFlatModel() };
			menuFlatModel.AddRange(menu.ToMealMenuItemFlatModels());

			if (!(this.mealRequestItemsRecycler.GetAdapter() is MealRequestItemsAdapter existingAdapter))
			{
				this.mealRequestItemsRecycler.SetAdapter(new MealRequestItemsAdapter(menuFlatModel, menu.Version, new MealRequestItemClickListener(this)));

				tabLayout.RemoveAllTabs();
			}
			else
			{
				//The current Menu version has changed
				if (existingAdapter.GetModelVersion() != menu.Version)
				{
					if (existingAdapter.GetModelVersion() != "InitNoVersion")
					{
						UIHelper.ShowSnackBar(this, GetString(Resource.String.MealRequestMenuUpdated), Snackbar.LengthShort);
					}

					existingAdapter.SetModel(menuFlatModel);
					existingAdapter.SetModelVersion(menu.Version);
					existingAdapter.NotifyDataSetChanged();

					tabLayout.RemoveAllTabs();
				}
			}

			if (tabLayout.TabCount == 0)
			{
				menu.GetCategories().ForEach(category =>
				{
					TabLayout.Tab newTab = this.tabLayout.NewTab().SetText(category.Title);
					this.tabLayout.AddTab(newTab);
				});
			}

			//var dimensionWidth = (new DisplayMetrics()).WidthPixels;
			//var dimensionHeight = Utils.GetPixelsFromDP(this.Activity, 200);
			//var downloadImagesDictionary = menu.ToMealMenuItemFlatModels().
			//	Where(item => !item.IsCategory).
			//	Where(item=> !ServicesProvider.ImageKeysHolder.IsImageInCache(item.Image, ImageType.MealRequest.ToString())).
			//	ToDictionary(i => i.Image, i => UIHelper.GetMealImageUrl(i.Image, 100, dimensionWidth, dimensionHeight));

			//foreach (var imageKey in downloadImagesDictionary.Keys)
			//{
			//	//Task.Run(() =>
			//	//{
			//	//	ThreadPool.QueueUserWorkItem(_ => PreLoadImage(imageKey, downloadImagesDictionary[imageKey]));
			//	//});
			//	ThreadPool.QueueUserWorkItem(async _ => await PreLoadImage(imageKey, downloadImagesDictionary[imageKey]));
			//}
			//var downloadImagesTask = new LoadImagesOnBackgroundTask(downloadImagesDictionary);
			//downloadImagesTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private async Task PreLoadImage(string imageKey, string imageUrl)
		{
			try
			{
				await ImageService.Instance
					.LoadUrl(imageUrl)
					.Success(() =>
					{
						ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.MealRequest.ToString(), imageKey);
					})
					.CacheKey(imageKey)
					.PreloadAsync();
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		public MealMenuItemFlatModel GetMealMenuItemModelCopy(string id)
		{
			MealMenuItemFlatModel originalModel = (this.mealRequestItemsRecycler.GetAdapter() as MealRequestItemsAdapter)?.GetModel().FirstOrDefault(model => model.Id == id);
			return originalModel?.GetCopy();
		}

		public void HandleTabLayoutVisibility(bool show)
		{
			if (show)
			{
				this.tabLayout.TranslationY = 0;
			}
			else
			{
				this.tabLayout.TranslationY = -DroidUtils.GetTabLayoutDefaultHeightPixels(this);
			}
		}

		public void HandleMenuTabSelected(int position)
		{
			if (this.mealRequestItemsRecycler.ScrollState != RecyclerView.ScrollStateIdle)
				return;
			
			List<MealMenuItemFlatModel> menuModel = (this.mealRequestItemsRecycler.GetAdapter() as MealRequestItemsAdapter)?.GetModel();
			MealMenuItemFlatModel selectedCategory = menuModel?.FirstOrDefault(model => model.IsCategory && model.CategoryOrder == position);
			if (selectedCategory == null)
				return;

			if (selectedCategory.CategoryOrder != 0)
			{
				this.mealRequestItemsRecycler.Tag = "MenuItemSelected";
				CustomSmoothScroller scroller = new CustomSmoothScroller(this)
				{
					TargetPosition = selectedCategory.Order
				};
				this.mealRequestItemsRecycler.GetLayoutManager().StartSmoothScroll(scroller);
			}
			else
			{
				this.mealRequestItemsRecycler.SmoothScrollToPosition(0);
			}
		}

		public void DisposeSubscriptions(bool reset = false)
		{
			if (firebaseMealVersionChildEventListener != null)
			{
				firebaseMealVersionQuery?.RemoveEventListener(firebaseMealVersionChildEventListener);
			}
			firebaseMealVersionChildEventListener = null;
			firebaseMealVersionQuery = null;

			this.tabLayout?.ClearOnTabSelectedListeners();
			this.mealRequestItemsRecycler?.ClearOnScrollListeners();
			if (reset)
			{
				this.mealRequestItemsRecycler?.SetLayoutManager(null);
				this.mealRequestItemsRecycler?.SetAdapter(null);
			}

			this.clickBasketObservable?.Dispose();

			this.getMenuTask?.Cancel(true);
			this.getMenuTask = null;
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

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutInt("mealRequestTabLayoutPosition", this.tabLayout?.SelectedTabPosition ?? default(int));
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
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

		private class OnMealRequestTabSelectedListener : Java.Lang.Object, TabLayout.IOnTabSelectedListener
		{
			private WeakReference<MealRequestActivity> weakFragment;

			public OnMealRequestTabSelectedListener(MealRequestActivity activity)
			{
				this.weakFragment = new WeakReference<MealRequestActivity>(activity);
			}

			public void OnTabReselected(TabLayout.Tab tab)
			{

			}

			public void OnTabSelected(TabLayout.Tab tab)
			{
				this.weakFragment.TryGetTarget(out MealRequestActivity fragment);
				fragment?.HandleMenuTabSelected(tab.Position);
			}

			public void OnTabUnselected(TabLayout.Tab tab)
			{

			}
		}

		private class MealRequestItemClickListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<MealRequestActivity> weakFragment;

			public MealRequestItemClickListener(MealRequestActivity activity)
			{
				this.weakFragment = new WeakReference<MealRequestActivity>(activity);
			}

			public void OnClick(View v)
			{
				this.weakFragment.TryGetTarget(out MealRequestActivity activity);
				if (activity != null && !string.IsNullOrEmpty(v?.Tag?.ToString()))
				{
					string id = v.Tag.ToString();
					MealMenuItemFlatModel model = activity.GetMealMenuItemModelCopy(id);
					Intent mealRequestItemDetailsActivity = new Intent(activity, typeof(MealRequestItemDetailsActivity));
					mealRequestItemDetailsActivity.PutExtra("JsonModel", JsonConvert.SerializeObject(model));
					mealRequestItemDetailsActivity.PutExtra("Quantity", 1);
					activity.StartActivity(mealRequestItemDetailsActivity);
				}
			}
		}

		private class MealRequestScrollListener : RecyclerView.OnScrollListener
		{
			private WeakReference<MealRequestActivity> weakFragment;

			public MealRequestScrollListener(MealRequestActivity activity)
			{
				this.weakFragment = new WeakReference<MealRequestActivity>(activity);
			}

			public override void OnScrolled(RecyclerView recyclerView, int dx, int dy)
			{
				base.OnScrolled(recyclerView, dx, dy);

				bool reachedTheBottom = false;
				bool reachedTheTop = false;
				if (!recyclerView.CanScrollVertically(1))
				{
					// bottom of scroll view
					reachedTheBottom = true;
					reachedTheTop = false;
				}
				if (!recyclerView.CanScrollVertically(-1))
				{
					// top of scroll view
					reachedTheTop = true;
					reachedTheBottom = false;
				}

				bool scrollingUp = dy > 0;

				this.weakFragment.TryGetTarget(out MealRequestActivity fragment);
				fragment?.HandleMealRequestScroll(scrollingUp, reachedTheTop, reachedTheBottom);
			}

			public override void OnScrollStateChanged(RecyclerView recyclerView, int newState)
			{
				base.OnScrollStateChanged(recyclerView, newState);
				switch (newState)
				{
					case RecyclerView.ScrollStateDragging:
						//ImageService.Instance.SetPauseWork(true);
						break;
					case RecyclerView.ScrollStateIdle:
						{
							this.weakFragment.TryGetTarget(out MealRequestActivity fragment);
							fragment?.HandleMealRequestScrollStateIdle();
							//ImageService.Instance.SetPauseWork(false);
						}
						break;
					case RecyclerView.ScrollStateSettling:
						//ImageService.Instance.SetPauseWork(true);
						break;
					default:
						break;
				}
			}
		}

		private class GetMealMenuTask : AsyncTask
		{
			private WeakReference<MealRequestActivity> weakActivity;
			private MealMenu mealMenuModel;
			private string message;

			public GetMealMenuTask(MealRequestActivity activity)
			{
				this.weakActivity = new WeakReference<MealRequestActivity>(activity);
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
				Task<HttpResponseMessage> getModelsTask = httpClient.GetAsync(Urls.GetMealMenuUrl());

				Func<Task> getMealMenuModel = async () =>
				{
					HttpResponseMessage resultsresponse = await getModelsTask;
					this.mealMenuModel = JsonConvert.DeserializeObject<MealMenu>(resultsresponse.Content.ReadAsStringAsync().Result);
				};

				try
				{
					getMealMenuModel().Wait();
				}
				catch (Exception ex)
				{
					this.weakActivity.TryGetTarget(out MealRequestActivity activity);
					if (activity != null)
					{
						//No internet connection
						if (ex.InnerException is Java.Net.UnknownHostException)
						{
							this.message = activity.GetString(Resource.String.no_internet_error);
						}
						//Any other error
						else
						{
							this.message = activity.GetString(Resource.String.general_error);
						}
					}
				}
				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weakActivity.TryGetTarget(out MealRequestActivity fragment);
				fragment?.HandleMealMenuModel(this.mealMenuModel, this.message);
			}
		}

		private class FirebaseMealMenuVersionEventListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<MealRequestActivity> weakFragment;

			public FirebaseMealMenuVersionEventListener(MealRequestActivity activity)
			{
				this.weakFragment = new WeakReference<MealRequestActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakFragment.TryGetTarget(out MealRequestActivity fragment);
				if (fragment != null && snapshot?.Value != null)
				{
					string version = string.Empty;
					foreach (DataSnapshot childSnapshot in snapshot.Children.ToEnumerable())
					{
						version = childSnapshot.Value.ToString();
					}
					fragment.HandleMealMenuVersion(version);
				}
			}
		}

		private class CustomSmoothScroller : LinearSmoothScroller
		{
			protected CustomSmoothScroller(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
			{
			}

			public CustomSmoothScroller(Context context) : base(context)
			{
			}

			protected override int VerticalSnapPreference => LinearSmoothScroller.SnapToStart;
		}
	}
}
