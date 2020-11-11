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
using Hotel.Droid.Activities;

namespace Hotel.Droid.Fragments
{
	public class MealRequestFragment : Android.Support.V4.App.Fragment
	{
		private RecyclerView MealRequestItemsRecycler;
		private TabLayout TabLayout;
		private TextView txtMessage;
		private ProgressBar progressBar;
		private Query FirebaseMealVersionQuery;
		private IValueEventListener FirebaseMealVersionChildEventListener;
		private ConstraintLayout FragmentWrapperConstraint;
		private IDisposable clickBasketObservable;
		private FloatingActionButton GoToBasketButton;
		private LinearSmoothScroller SmoothScroller;
		private GetMealMenuTask GetMenuTask;

		public MealRequestFragment()
		{
			// Required empty public constructor
			this.Arguments = new Bundle();
		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_meal_request_items, container, false);
		}

		public void Init(bool reset = false)
		{
			this.FragmentWrapperConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.meal_request_single_item_wrapper_constraint);

			this.TabLayout = this.View.FindViewById<TabLayout>(Resource.Id.meal_request_single_item_tabLayout);

			this.TabLayout.ClearOnTabSelectedListeners();
			this.TabLayout.AddOnTabSelectedListener(new OnMealRequestTabSelectedListener(this));

			this.MealRequestItemsRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.meal_request_single_item_recyclerView);
			if (this.MealRequestItemsRecycler.GetLayoutManager() == null)
			{
				this.MealRequestItemsRecycler.SetLayoutManager(new LinearLayoutManager(this.Activity, LinearLayoutManager.Vertical, false));
			}
			this.MealRequestItemsRecycler.SaveEnabled = true;

			this.SmoothScroller = new MealRequestItemsSmoothScroller(this.Activity);

			this.MealRequestItemsRecycler.ClearOnScrollListeners();
			this.MealRequestItemsRecycler.AddOnScrollListener(new MealRequestScrollListener(this));

			this.progressBar = this.View.FindViewById<ProgressBar>(Resource.Id.meal_request_single_item_fragment_progressbar_loading);
			this.txtMessage = this.View.FindViewById<TextView>(Resource.Id.meal_request_single_item_fragment_txt_message);

			if (reset)
			{
				this.MealRequestItemsRecycler.SetAdapter(null);
				this.Arguments?.PutInt("mealRequestTabLayoutPosition", default(int));
			}

			if (this.MealRequestItemsRecycler.GetAdapter() == null)
			{
				this.MealRequestItemsRecycler.SetAdapter(new MealRequestItemsAdapter(new List<MealMenuItemFlatModel>() { new MealMenuItemFlatModel() }, "InitNoVersion", new MealRequestItemClickListener(this)));
				this.TabLayout.TranslationY = -DroidUtils.GetTabLayoutDefaultHeightPixels(this.Activity);
				this.MealRequestItemsRecycler.SmoothScrollToPosition(0);

				//Show the loader
				this.progressBar.Visibility = ViewStates.Visible;
				//Hide the tabLayout 
				this.TabLayout.Visibility = ViewStates.Gone;
				//Hide the message                        
				this.txtMessage.Visibility = ViewStates.Visible;
				this.txtMessage.Text = "Getting today's menu";
			}

			int currentTabLayoutPosition = this.Arguments?.GetInt("mealRequestTabLayoutPosition") ?? default(int);
			if (this.TabLayout.TabCount > 0 && currentTabLayoutPosition <= (this.TabLayout.TabCount - 1))
			{
				int existingTabPosition = this.TabLayout.SelectedTabPosition;
				if (existingTabPosition != currentTabLayoutPosition)
				{
					TabLayout.Tab previouslySelectedTab = this.TabLayout.GetTabAt((int)currentTabLayoutPosition);
					previouslySelectedTab.Select();
				}
			}

			this.GoToBasketButton = this.View.FindViewById<FloatingActionButton>(Resource.Id.meal_request_single_item_go_to_basket_fab);
			this.GoToBasketButton.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(),
				new int[]
				{
						   UIHelper.GetTransparentColor(),  UIHelper.GetTransparentColor(),
						   UIHelper.GetTransparentColor(),  UIHelper.GetTransparentColor()
				});

			ConstraintLayout goToBasketButtonWrapper = this.View.FindViewById<ConstraintLayout>(Resource.Id.meal_request_single_item_fab_constraint);

			if (ServicesProvider.MealRequestBasket.GetBasketCount() > 0)
			{
				goToBasketButtonWrapper.Visibility = ViewStates.Visible;
				TextView goToBasketBadgeTextView = this.View.FindViewById<TextView>(Resource.Id.meal_request_single_item_fab_badge);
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
					handler => this.GoToBasketButton.Click += handler,
					handler => this.GoToBasketButton.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					Intent mealRequestItemDetailsActivity = new Intent(this.Activity, typeof(MealRequestBasketActivity));
					this.Activity.StartActivity(mealRequestItemDetailsActivity);
				});

			if (FirebaseMealVersionChildEventListener != null)
			{
				FirebaseMealVersionQuery?.RemoveEventListener(FirebaseMealVersionChildEventListener);
			}

			if (FirebaseMealVersionQuery == null)
			{
				FirebaseMealVersionQuery = ServicesProvider.FirebaseClient.Instance.GetReference("MealMenu/Version");
			}

			FirebaseMealVersionChildEventListener = new FirebaseMealMenuVersionEventListener(this);

			FirebaseMealVersionQuery.AddValueEventListener(FirebaseMealVersionChildEventListener);
		}

		public void HandleMealMenuVersion(string version)
		{
			bool fetchMealMenu = false;

			if (this.MealRequestItemsRecycler.GetAdapter() == null)
			{
				fetchMealMenu = true;
			}
			else if ((this.MealRequestItemsRecycler.GetAdapter() as MealRequestItemsAdapter)?.GetModelVersion() != version)
			{
				fetchMealMenu = true;
			}

			if (fetchMealMenu)
			{
				//Make an Async call to get the model from the server
				this.GetMenuTask = new GetMealMenuTask(this);
				this.GetMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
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
				this.TabLayout.Visibility = ViewStates.Visible;
				//Hide the message
				this.txtMessage.Visibility = ViewStates.Gone;
			}
			else
			{
				//Hide the loader
				this.progressBar.Visibility = ViewStates.Gone;
				//Hide the tabLayout 
				this.TabLayout.Visibility = ViewStates.Gone;
				//Show the massage
				this.txtMessage.Text = message;
				this.txtMessage.Visibility = ViewStates.Visible;
			}
		}

		public void HandleMealRequestScroll(bool scrollingUp, bool reachedTheTop, bool reachedTheBottom)
		{
			View headerView = this.MealRequestItemsRecycler.GetChildAt(0);

			if (headerView != null && this.MealRequestItemsRecycler.GetChildAdapterPosition(headerView) == 0)
			{
				headerView.TranslationY = (-(headerView.Top / 2));

				int visibleOffset = ((-(headerView.Top / 2)));
				int halfHeight = ((headerView.MeasuredHeight / 2)) / 2;

				HandleTabLayoutVisibility(show: visibleOffset > halfHeight);
			}

			if (scrollingUp)
			{
				int? firstVisibleItemPosition = (this.MealRequestItemsRecycler.GetLayoutManager() as LinearLayoutManager)?.FindFirstCompletelyVisibleItemPosition();
				if (firstVisibleItemPosition != null && firstVisibleItemPosition != -1)
				{
					List<MealMenuItemFlatModel> model = (this.MealRequestItemsRecycler.GetAdapter() as MealRequestItemsAdapter)?.GetModel();
					int nextItemPosition = (int)firstVisibleItemPosition + 2;

					if (nextItemPosition > model.Count - 1)
					{
						nextItemPosition = model.Count - 1;
					}

					MealMenuItemFlatModel nextVisibleItem = model.ElementAt(nextItemPosition);

					if (nextVisibleItem != null && nextVisibleItem.IsCategory)
					{
						this.TabLayout.GetTabAt(nextVisibleItem.CategoryOrder).Select();
					}
				}
			}
			else
			{
				int? lastVisibleItemPosition = (this.MealRequestItemsRecycler.GetLayoutManager() as LinearLayoutManager)?.FindLastCompletelyVisibleItemPosition();
				if (lastVisibleItemPosition != null && lastVisibleItemPosition != -1)
				{
					List<MealMenuItemFlatModel> model = (this.MealRequestItemsRecycler.GetAdapter() as MealRequestItemsAdapter)?.GetModel();

					MealMenuItemFlatModel lastVisibleItem = model.ElementAt((int)lastVisibleItemPosition);
					if (lastVisibleItem != null && lastVisibleItem.IsCategory)
					{
						if (lastVisibleItem.CategoryOrder - 1 >= 0)
						{
							this.TabLayout.GetTabAt(lastVisibleItem.CategoryOrder - 1).Select();
						}
					}
				}
			}

			if (this.TabLayout.TabCount > 0)
			{
				if (reachedTheTop)
				{
					this.TabLayout.GetTabAt(0).Select();
				}
				else if (reachedTheBottom)
				{
					this.TabLayout.GetTabAt(this.TabLayout.TabCount - 1).Select();
				}
			}
		}

		public void ApplyModel(MealMenu menu)
		{
			ServicesProvider.MealRequestBasket.SetMenuModel(menu.ToMealMenuItemFlatModels(), menu.Version);
			ServicesProvider.MealRequestBasket.UpdateBasketItemsFromLatestMenu();

			List<MealMenuItemFlatModel> menuFlatModel = new List<MealMenuItemFlatModel>() { new MealMenuItemFlatModel() };
			menuFlatModel.AddRange(menu.ToMealMenuItemFlatModels());

			if (!(this.MealRequestItemsRecycler.GetAdapter() is MealRequestItemsAdapter existingAdapter))
			{
				this.MealRequestItemsRecycler.SetAdapter(new MealRequestItemsAdapter(menuFlatModel, menu.Version, new MealRequestItemClickListener(this)));

				TabLayout.RemoveAllTabs();
			}
			else
			{
				//The current Menu version has changed
				if (existingAdapter.GetModelVersion() != menu.Version)
				{
					if (existingAdapter.GetModelVersion() != "InitNoVersion")
					{
						UIHelper.ShowSnackBar(this.Activity, "Meal Menu just updated!", Snackbar.LengthShort);
					}

					existingAdapter.SetModel(menuFlatModel);
					existingAdapter.SetModelVersion(menu.Version);
					existingAdapter.NotifyDataSetChanged();

					TabLayout.RemoveAllTabs();
				}
			}

			if (TabLayout.TabCount == 0)
			{
				menu.GetCategories().ForEach(category =>
				{
					TabLayout.Tab newTab = this.TabLayout.NewTab().SetText(category.Title);
					this.TabLayout.AddTab(newTab);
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
			catch (System.Exception)
			{

			}
		}

		public MealMenuItemFlatModel GetMealMenuItemModelCopy(string id)
		{
			MealMenuItemFlatModel originalModel = (this.MealRequestItemsRecycler.GetAdapter() as MealRequestItemsAdapter)?.GetModel().FirstOrDefault(model => model.Id == id);
			return originalModel?.GetCopy();
		}

		public void HandleTabLayoutVisibility(bool show)
		{
			if (show)
			{
				this.TabLayout.TranslationY = 0;
			}
			else
			{
				this.TabLayout.TranslationY = -DroidUtils.GetTabLayoutDefaultHeightPixels(this.Activity);
			}
		}

		public void HandleMenuTabSelected(int position)
		{
			List<MealMenuItemFlatModel> menuModel = (this.MealRequestItemsRecycler.GetAdapter() as MealRequestItemsAdapter)?.GetModel();
			MealMenuItemFlatModel selectedCategory = menuModel?.FirstOrDefault(model => model.IsCategory && model.CategoryOrder == position);
			if (selectedCategory != null)
			{
				if (this.MealRequestItemsRecycler.ScrollState == RecyclerView.ScrollStateIdle)
				{
					this.MealRequestItemsRecycler.SmoothScrollToPosition(selectedCategory.Order);
				}
			}
		}

		public void DisposeSubscriptions(bool reset = false)
		{
			if (FirebaseMealVersionChildEventListener != null)
			{
				FirebaseMealVersionQuery?.RemoveEventListener(FirebaseMealVersionChildEventListener);
			}
			FirebaseMealVersionChildEventListener = null;
			FirebaseMealVersionQuery = null;

			this.TabLayout?.ClearOnTabSelectedListeners();
			this.MealRequestItemsRecycler?.ClearOnScrollListeners();
			if (reset)
			{
				this.MealRequestItemsRecycler?.SetLayoutManager(null);
				this.MealRequestItemsRecycler?.SetAdapter(null);
			}

			this.clickBasketObservable?.Dispose();

			this.GetMenuTask?.Cancel(true);
			this.GetMenuTask = null;
		}

		public override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		public override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public override void OnSaveInstanceState(Bundle outState)
		{
			this.Arguments?.PutInt("mealRequestTabLayoutPosition", this.TabLayout?.SelectedTabPosition ?? default(int));
			base.OnSaveInstanceState(outState);
		}

		private class MealRequestItemsSmoothScroller : LinearSmoothScroller
		{
			public MealRequestItemsSmoothScroller(Context context) : base(context)
			{

			}
			protected override int VerticalSnapPreference => LinearSmoothScroller.SnapToStart;
		}

		private class OnMealRequestTabSelectedListener : Java.Lang.Object, TabLayout.IOnTabSelectedListener
		{
			private WeakReference<MealRequestFragment> weakFragment;

			public OnMealRequestTabSelectedListener(MealRequestFragment fragment)
			{
				this.weakFragment = new WeakReference<MealRequestFragment>(fragment);
			}

			public void OnTabReselected(TabLayout.Tab tab)
			{

			}

			public void OnTabSelected(TabLayout.Tab tab)
			{
				this.weakFragment.TryGetTarget(out MealRequestFragment fragment);
				fragment?.HandleMenuTabSelected(tab.Position);
			}

			public void OnTabUnselected(TabLayout.Tab tab)
			{

			}
		}

		public class MealRequestItemClickListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<MealRequestFragment> weakFragment;

			public MealRequestItemClickListener(MealRequestFragment fragment)
			{
				this.weakFragment = new WeakReference<MealRequestFragment>(fragment);
			}

			public void OnClick(View v)
			{
				this.weakFragment.TryGetTarget(out MealRequestFragment fragment);
				if (fragment != null && !string.IsNullOrEmpty(v?.Tag?.ToString()))
				{
					string id = v.Tag.ToString();
					MealMenuItemFlatModel model = fragment.GetMealMenuItemModelCopy(id);
					Intent mealRequestItemDetailsActivity = new Intent(fragment.Activity, typeof(MealRequestItemDetailsActivity));
					mealRequestItemDetailsActivity.PutExtra("JsonModel", JsonConvert.SerializeObject(model));
					mealRequestItemDetailsActivity.PutExtra("Quantity", 1);
					fragment.Activity.StartActivity(mealRequestItemDetailsActivity);
				}
			}
		}

		private class MealRequestScrollListener : RecyclerView.OnScrollListener
		{
			private WeakReference<MealRequestFragment> weakFragment;

			public MealRequestScrollListener(MealRequestFragment fragment)
			{
				this.weakFragment = new WeakReference<MealRequestFragment>(fragment);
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

				this.weakFragment.TryGetTarget(out MealRequestFragment fragment);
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
						//ImageService.Instance.SetPauseWork(false);
						break;
					default:
						break;
				}
			}
		}

		private class GetMealMenuTask : AsyncTask
		{
			private WeakReference<MealRequestFragment> weakFragment;
			private MealMenu mealMenuModel;
			private string message;

			public GetMealMenuTask(MealRequestFragment fragment)
			{
				this.weakFragment = new WeakReference<MealRequestFragment>(fragment);
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
				Task<HttpResponseMessage> getModelsTask = httpClient.GetAsync(UIHelper.GetMealMenuUrl());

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
					this.weakFragment.TryGetTarget(out MealRequestFragment fragment);
					if (fragment != null)
					{
						//No internet connection
						if (ex.InnerException is Java.Net.UnknownHostException)
						{
							this.message = fragment.Activity.GetString(Resource.String.no_internet_error);
						}
						//Any other error
						else
						{
							this.message = fragment.Activity.GetString(Resource.String.general_error);
						}
					}
				}
				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weakFragment.TryGetTarget(out MealRequestFragment fragment);
				fragment?.HandleMealMenuModel(this.mealMenuModel, this.message);
			}
		}

		public class FirebaseMealMenuVersionEventListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<MealRequestFragment> weakFragment;

			public FirebaseMealMenuVersionEventListener(MealRequestFragment fragment)
			{
				this.weakFragment = new WeakReference<MealRequestFragment>(fragment);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakFragment.TryGetTarget(out MealRequestFragment fragment);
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
	}
}
