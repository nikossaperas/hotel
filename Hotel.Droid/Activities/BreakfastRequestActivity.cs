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
using Android.Views.InputMethods;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Google.Android.Material.FloatingActionButton;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Adapters;
using Hotel.Droid.Helpers;
using Framework.Common;
using Framework.Helpers;
using Hotel.Droid.Services;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class BreakfastRequestActivity : AbstractActivity
	{
		private RecyclerView breakfastRequestCategoriesRecycler;
		private TextView txtMessage;
		private ProgressBar progressBar;
		private Query firebaseBreakfastVersionQuery;
		private IValueEventListener firebaseBreakfastVersionChildEventListener;
		private IDisposable clickBasketObservable;
		private FloatingActionButton goToBasketButton;
		private GetBreakfastMenuTask getMenuTask;
		private ConstraintLayout goToBasketButtonWrapper;
		private TextView goToBasketBadgeTextView;
		private MarginItemDecoration itemDecoration;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_breakfast_request);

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
			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
				titleBarTextView.Text = GetString(Resource.String.BreakfastRequest);

			this.ParentView = this.FindViewById<View>(Resource.Id.activity_breakfast_request_constraint_layout);

			this.breakfastRequestCategoriesRecycler = this.FindViewById<RecyclerView>(Resource.Id.breakfast_request_categories_recyclerView);
			this.progressBar = this.FindViewById<ProgressBar>(Resource.Id.breakfast_request_progressbar_loading);
			this.txtMessage = this.FindViewById<TextView>(Resource.Id.breakfast_request_txt_message);
			this.goToBasketButton = this.FindViewById<FloatingActionButton>(Resource.Id.breakfast_request_go_to_basket_fab);
			this.goToBasketButtonWrapper = this.FindViewById<ConstraintLayout>(Resource.Id.breakfast_request_fab_constraint);
			this.goToBasketBadgeTextView = this.FindViewById<TextView>(Resource.Id.breakfast_request_fab_badge);

			if (this.breakfastRequestCategoriesRecycler == null || this.progressBar == null ||
				this.txtMessage == null || this.goToBasketButton == null || this.goToBasketButtonWrapper == null ||
				this.goToBasketBadgeTextView == null)
				return;

			if (this.itemDecoration != null)
				this.breakfastRequestCategoriesRecycler.RemoveItemDecoration(this.itemDecoration);

			this.itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
			this.breakfastRequestCategoriesRecycler.AddItemDecoration(itemDecoration);

			if (this.breakfastRequestCategoriesRecycler.GetLayoutManager() == null)
			{
				this.breakfastRequestCategoriesRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));
			}
			this.breakfastRequestCategoriesRecycler.SaveEnabled = true;

			//Check the Breakfast Basket if there is a menu withinit
			//if yes create an adapter from this menu
			List<BreakfastMenuItemFlatModel> basketBreakfastMenu = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu();
			if (basketBreakfastMenu != null)
			{
				List<BreakfastMenuItemFlatModel> clonedBreakfastMenuCategories = basketBreakfastMenu.Where(i => i.IsCategory).Select(i => i.GetCopy()).ToList();

				this.breakfastRequestCategoriesRecycler.SetAdapter(new BreakfastRequestCategoriesAdapter(clonedBreakfastMenuCategories, ServicesProvider.BreakfastRequestBasket.GetBreakfastMenuVersion(), new BreakfastRequestItemClickListener(this)));
				this.breakfastRequestCategoriesRecycler.SmoothScrollToPosition(0);
				this.breakfastRequestCategoriesRecycler.Tag = string.Empty;

				//Hide the loader
				this.progressBar.Visibility = ViewStates.Gone;
				//Hide the message                        
				this.txtMessage.Visibility = ViewStates.Gone;
			}
			else if (basketBreakfastMenu == null || this.breakfastRequestCategoriesRecycler.GetAdapter() == null)
			{
				this.breakfastRequestCategoriesRecycler.SetAdapter(new BreakfastRequestCategoriesAdapter(new List<BreakfastMenuItemFlatModel>() { }, "InitNoVersion", new BreakfastRequestItemClickListener(this)));
				this.breakfastRequestCategoriesRecycler.SmoothScrollToPosition(0);
				this.breakfastRequestCategoriesRecycler.Tag = string.Empty;

				//Show the loader
				this.progressBar.Visibility = ViewStates.Visible;
				//Show the message                        
				this.txtMessage.Visibility = ViewStates.Visible;
				this.txtMessage.Text = GetString(Resource.String.BreakfastRequestGettingMenu);
			}

			this.goToBasketButton.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(),
			new int[]
			{
						   UIHelper.GetTransparentColor(),  UIHelper.GetTransparentColor(),
						   UIHelper.GetTransparentColor(),  UIHelper.GetTransparentColor()
			});

			if (ServicesProvider.BreakfastRequestBasket.GetBasketCount() > 0)
			{
				goToBasketButtonWrapper.Visibility = ViewStates.Visible;
				goToBasketBadgeTextView.Text = ServicesProvider.MealRequestBasket.GetBasketCount().ToString();
			}
			else
			{
				goToBasketButtonWrapper.Visibility = ViewStates.Gone;
			}

			CreateBreakfastMenuVersionSubscriptions();

			//Hide the keyboard
			InputMethodManager imm = (InputMethodManager)(this).GetSystemService(Context.InputMethodService);
			imm?.HideSoftInputFromWindow(this.ParentView.WindowToken, HideSoftInputFlags.None);
		}

		private void CreateBreakfastMenuVersionSubscriptions()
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
					Intent breakfastRequestItemDetailsActivity = new Intent(this, typeof(BreakfastRequestBasketActivity));
					this.StartActivity(breakfastRequestItemDetailsActivity);
				});

			if (firebaseBreakfastVersionChildEventListener != null)
				firebaseBreakfastVersionQuery?.RemoveEventListener(firebaseBreakfastVersionChildEventListener);

			if (firebaseBreakfastVersionQuery == null)
				firebaseBreakfastVersionQuery = ServicesProvider.FirebaseClient.Instance.GetReference("BreakfastMenu/Version");

			firebaseBreakfastVersionChildEventListener = new FirebaseBreakfastMenuVersionEventListener(this);
			firebaseBreakfastVersionQuery.AddValueEventListener(firebaseBreakfastVersionChildEventListener);
		}

		public void HandleBreakfastMenuVersion(string version)
		{
			bool fetchBreakfastMenu = false;

			//There is no adapter
			if (this.breakfastRequestCategoriesRecycler.GetAdapter() == null)
			{
				fetchBreakfastMenu = true;
			}
			//There is an adapter but with not the current version
			else if ((this.breakfastRequestCategoriesRecycler.GetAdapter() as BreakfastRequestCategoriesAdapter)?.GetModelVersion() != version)
			{
				fetchBreakfastMenu = true;
			}
			//There is a BreakfastMenu in the Basket but with not the current version
			else if (ServicesProvider.BreakfastRequestBasket.GetBreakfastMenuVersion() != version)
			{
				fetchBreakfastMenu = true;
			}

			if (fetchBreakfastMenu)
			{
				//Make an Async call to get the model from the server
				this.getMenuTask = new GetBreakfastMenuTask(this);
				this.getMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
		}

		public void HandleBreakfstMenuModel(BreakfastMenu menu, string message)
		{
			if (menu != null && string.IsNullOrEmpty(message))
			{
				ApplyModel(menu);
				//Hide the loader
				this.progressBar.Visibility = ViewStates.Gone;
				//Hide the message
				this.txtMessage.Visibility = ViewStates.Gone;
			}
			else
			{
				//Hide the loader
				this.progressBar.Visibility = ViewStates.Gone;

				if ((this.breakfastRequestCategoriesRecycler.GetAdapter() as BreakfastRequestCategoriesAdapter)?.GetModelVersion() == "InitNoVersion")
				{
					//Show the massage
					this.txtMessage.Text = message;
					this.txtMessage.Visibility = ViewStates.Visible;
				}
				else
				{
					UIHelper.ShowSnackBar(this, message, Snackbar.LengthShort);
				}
			}
		}

		public void ApplyModel(BreakfastMenu menu)
		{
			ServicesProvider.BreakfastRequestBasket.SetMenuModel(menu.ToBreakfastMenuItemFlatModels(), menu.Version);
			ServicesProvider.BreakfastRequestBasket.UpdateBasketItemsFromLatestMenu();

			List<BreakfastMenuItemFlatModel> menuFlatModel = new List<BreakfastMenuItemFlatModel>();
			menuFlatModel.AddRange(menu.ToBreakfastMenuItemFlatModels().Where(modelItem => modelItem.IsCategory).Select(i => i.GetCopy()));

			if (!(this.breakfastRequestCategoriesRecycler.GetAdapter() is BreakfastRequestCategoriesAdapter existingAdapter))
			{
				this.breakfastRequestCategoriesRecycler.SetAdapter(new BreakfastRequestCategoriesAdapter(menuFlatModel, string.Copy(menu.Version), new BreakfastRequestItemClickListener(this)));
			}
			else
			{
				//The current Menu version has changed
				if (existingAdapter.GetModelVersion() != menu.Version)
				{
					if (existingAdapter.GetModelVersion() != "InitNoVersion")
					{
						UIHelper.ShowSnackBar(this, GetString(Resource.String.BreakfastRequestMenuUpdated), Snackbar.LengthShort);
					}

					existingAdapter.SetModel(menuFlatModel);
					existingAdapter.SetModelVersion(menu.Version);
					existingAdapter.NotifyDataSetChanged();
				}
			}
		}

		public void DisposeSubscriptions()
		{
			if (firebaseBreakfastVersionChildEventListener != null)
			{
				firebaseBreakfastVersionQuery?.RemoveEventListener(firebaseBreakfastVersionChildEventListener);
			}
			firebaseBreakfastVersionChildEventListener = null;
			firebaseBreakfastVersionQuery = null;

			this.clickBasketObservable?.Dispose();
			this.breakfastRequestCategoriesRecycler?.GetAdapter()?.Dispose();
			this.breakfastRequestCategoriesRecycler?.SetAdapter(null);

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

		public BreakfastMenuItemFlatModel GetBreakfastMenuItemModelCopy(string id)
		{
			BreakfastMenuItemFlatModel originalModel = (this.breakfastRequestCategoriesRecycler.GetAdapter() as BreakfastRequestCategoriesAdapter)?.GetModel().FirstOrDefault(model => model.Id == id);
			return originalModel?.GetCopy();
		}

		private class BreakfastRequestItemClickListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<BreakfastRequestActivity> weakFragment;

			public BreakfastRequestItemClickListener(BreakfastRequestActivity activity)
			{
				this.weakFragment = new WeakReference<BreakfastRequestActivity>(activity);
			}

			public void OnClick(View v)
			{
				this.weakFragment.TryGetTarget(out BreakfastRequestActivity activity);
				if (activity != null && !string.IsNullOrEmpty(v?.Tag?.ToString()))
				{
					string id = v.Tag.ToString();
					BreakfastMenuItemFlatModel model = activity.GetBreakfastMenuItemModelCopy(id);
					Intent mealRequestItemDetailsActivity = new Intent(activity, typeof(BreakfastRequestCategoryItemsActivity));
					mealRequestItemDetailsActivity.PutExtra("JsonModel", JsonConvert.SerializeObject(model));
					activity.StartActivity(mealRequestItemDetailsActivity);
				}
			}
		}

		private class FirebaseBreakfastMenuVersionEventListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<BreakfastRequestActivity> weakFragment;

			public FirebaseBreakfastMenuVersionEventListener(BreakfastRequestActivity activity)
			{
				this.weakFragment = new WeakReference<BreakfastRequestActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakFragment.TryGetTarget(out BreakfastRequestActivity activity);
				if (activity != null && snapshot?.Value != null)
				{
					string version = string.Empty;
					foreach (DataSnapshot childSnapshot in snapshot.Children.ToEnumerable())
					{
						version = childSnapshot.Value.ToString();
					}
					activity.HandleBreakfastMenuVersion(version);
				}
			}
		}

		private class GetBreakfastMenuTask : AsyncTask
		{
			private WeakReference<BreakfastRequestActivity> weakActivity;
			private BreakfastMenu breakfastMenuModel;
			private string message;

			public GetBreakfastMenuTask(BreakfastRequestActivity activity)
			{
				this.weakActivity = new WeakReference<BreakfastRequestActivity>(activity);
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = null;
				try
				{
					httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> GetMealMenuModel = async () =>
					{
						HttpResponseMessage resultsresponse = await httpClient.GetAsync(Urls.GetBreakfastMenuUrl());
						this.breakfastMenuModel = JsonConvert.DeserializeObject<BreakfastMenu>(resultsresponse.Content.ReadAsStringAsync().Result);
					};

					GetMealMenuModel().Wait();
				}
				catch (Exception ex)
				{
					this.weakActivity.TryGetTarget(out BreakfastRequestActivity activity);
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
				finally
				{
					httpClient?.Dispose();
				}

				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weakActivity.TryGetTarget(out BreakfastRequestActivity activity);
				activity?.HandleBreakfstMenuModel(this.breakfastMenuModel, this.message);
			}
		}
	}
}