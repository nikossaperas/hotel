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
using Hotel.Integrated.Droid.Adapters;
using Hotel.Integrated.Droid.Helpers;
using Framework.Common;
using Framework.Helpers;
using Hotel.Integrated.Droid.Services;
using Microsoft.AppCenter.Crashes;
using Hotel.Integrated.Droid.Interfaces;
using Xamarin.Essentials;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
    [Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]

    public class MealRequestActivity : AbstractActivity
    {
        private RecyclerView mealRequestItemsRecycler;
        private TabLayout tabLayout;
        private TextView txtMessage;
        private ProgressBar progressBar;
        private Query firebaseMealVersionQuery;
        private FloatingActionButton goToBasketButton;       
        private ConstraintLayout goToBasketButtonWrapper;
        private TextView goToBasketBadgeTextView;
        private ClickRegulator goToBasketClickgulator;
        private IValueEventListener firebaseMealVersionChildEventListener;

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

        public void Init()
        {
            TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
            if (titleBarTextView != null)
                titleBarTextView.Text = GetString(Resource.String.MealRequest);

            this.ParentView = this.FindViewById<View>(Resource.Id.activity_meal_request_constraint_layout);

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

            if (this.mealRequestItemsRecycler.GetLayoutManager() == null)
                this.mealRequestItemsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

            this.mealRequestItemsRecycler.SaveEnabled = true;

            this.mealRequestItemsRecycler.ClearOnScrollListeners();
            this.mealRequestItemsRecycler.AddOnScrollListener(new MealRequestScrollListener(this));

            if (this.mealRequestItemsRecycler.GetAdapter() == null)
            {
                this.mealRequestItemsRecycler.SetAdapter(new MealRequestItemsAdapter(new List<MealMenuItemFlatModel>() { new MealMenuItemFlatModel() }));
                (this.mealRequestItemsRecycler.GetAdapter() as MealRequestItemsAdapter).SetItemClickListener(new MealRequestItemClickListener(this));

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

            //Hide the keyboard
            this.HideKeyboard();

            BindSubscriptions();
            InitFlow();
        }

        private void TabSelectedListener(object sender, TabLayout.TabSelectedEventArgs args)
        {
            HandleMenuTabSelected(args.Tab.Position);
        }

        private void InitFlow()
        {
            if (ServicesProvider.MealRequestBasket.IsMealRequestCompleted)
            {
                Finish();
                return;
            }

            if (firebaseMealVersionChildEventListener != null)
                firebaseMealVersionQuery?.RemoveEventListener(firebaseMealVersionChildEventListener);

            if (firebaseMealVersionQuery == null)
                firebaseMealVersionQuery = ServicesProvider.FirebaseClient.Instance.GetReference("MealMenu/Version");

            firebaseMealVersionChildEventListener = new FirebaseMealMenuVersionEventListener(this);

            firebaseMealVersionQuery.AddValueEventListener(firebaseMealVersionChildEventListener);
        }

        private void GoToBasketButton_Click(object sender, EventArgs e)
        {
            if (this.goToBasketClickgulator.GetAndSet(nameof(GoToBasketButton_Click)))
                return;

            Intent mealRequestItemDetailsActivity = new Intent(this, typeof(MealRequestBasketActivity));
            this.StartActivity(mealRequestItemDetailsActivity);
        }

        public void HandleMealMenuVersion(string version)
        {
            bool fetchMealMenu = false;

            if (this.mealRequestItemsRecycler.GetAdapter() == null)
            {
                fetchMealMenu = true;
            }
            else if (ServicesProvider.MealRequestBasket.GetMenuVersion() != version)
            {
                fetchMealMenu = true;
            }

            if (fetchMealMenu)
            {
                //Make an Async call to get the model from the server
                Task.Run(async() => {
                    Tuple<MealMenu, string> result = await GetMealMenu();
                    await MainThread.InvokeOnMainThreadAsync(() => {
                        HandleMealMenuModel(result.Item1,result.Item2);
                    });
                });
            }
        }

        public void HandleMealMenuModel(MealMenu menu, string message)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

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

            int oneItemAboveTheCenterItemPosition = scrollingUp ? middleItemPosition + 1 : middleItemPosition - 1;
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
            bool currentMenuVersionChanged = false;

            //Check if The current Menu version has changed
            if (ServicesProvider.MealRequestBasket.GetMenuVersion() != menu.Version)
            {
                if (ServicesProvider.MealRequestBasket.GetMenuVersion() != "InitNoVersion")
                {
                    UIHelper.ShowSnackBar(this, GetString(Resource.String.MealRequestMenuUpdated), Snackbar.LengthShort);
                }
                currentMenuVersionChanged = true;
            }

            ServicesProvider.MealRequestBasket.SetMenuModel(menu.ToMealMenuItemFlatModels(), menu.Version);
            ServicesProvider.MealRequestBasket.UpdateBasketItemsFromLatestMenu();

            List<MealMenuItemFlatModel> menuFlatModel = new List<MealMenuItemFlatModel>() { new MealMenuItemFlatModel() };
            menuFlatModel.AddRange(menu.ToMealMenuItemFlatModels());

            if (!(this.mealRequestItemsRecycler.GetAdapter() is MealRequestItemsAdapter existingAdapter))
            {
                this.mealRequestItemsRecycler.SetAdapter(new MealRequestItemsAdapter(menuFlatModel));
                (this.mealRequestItemsRecycler.GetAdapter() as MealRequestItemsAdapter).SetItemClickListener(new MealRequestItemClickListener(this));
                tabLayout.RemoveAllTabs();
            }
            else
            {
                existingAdapter.SetModel(menuFlatModel);
                existingAdapter.NotifyDataSetChanged();

                if (currentMenuVersionChanged)
                    tabLayout.RemoveAllTabs();
            }

            if (tabLayout.TabCount == 0)
            {
                menu.GetCategories().ForEach(category =>
                {
                    TabLayout.Tab newTab = this.tabLayout.NewTab().SetText(category.Title);
                    this.tabLayout.AddTab(newTab);
                });
            }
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

        public void DisposeSubscriptions()
        {
            if (firebaseMealVersionChildEventListener != null)
                firebaseMealVersionQuery?.RemoveEventListener(firebaseMealVersionChildEventListener);

            this.goToBasketButton.Click -= GoToBasketButton_Click;
            this.tabLayout.TabSelected -= TabSelectedListener;

            firebaseMealVersionChildEventListener = null;
            firebaseMealVersionQuery = null;

            this.mealRequestItemsRecycler?.ClearOnScrollListeners();

            this.goToBasketClickgulator?.Dispose();
            this.goToBasketClickgulator = null; 
        }

        public void BindSubscriptions()
        {
            this.tabLayout.TabSelected -= TabSelectedListener;
            this.tabLayout.TabSelected += TabSelectedListener;

            this.goToBasketClickgulator = new ClickRegulator();
            this.goToBasketButton.Click += GoToBasketButton_Click;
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

        protected override void OnDestroy()
        {
            (this.mealRequestItemsRecycler?.GetAdapter() as IHotelAdapter)?.Destroy();
            this.mealRequestItemsRecycler?.GetAdapter()?.Dispose();
            this.mealRequestItemsRecycler?.SetAdapter(null);

            base.OnDestroy();
        }

        protected override void OnSaveInstanceState(Bundle outState)
        {
            Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
            existingExtras.PutInt("mealRequestTabLayoutPosition", this.tabLayout?.SelectedTabPosition ?? default(int));
            this.Intent?.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
        }

        private async Task<Tuple<MealMenu, string>> GetMealMenu()
        {
            MealMenu mealMenuModel = null;
            string message = null;

            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                HttpResponseMessage resultsresponse = await httpClient.GetAsync(Urls.GetMealMenuUrl());
                mealMenuModel = JsonConvert.DeserializeObject<MealMenu>(resultsresponse.Content.ReadAsStringAsync().Result);
            }
            catch (Exception ex)
            {
                //No internet connection
                if (ex.InnerException is Java.Net.UnknownHostException)
                {
                    message = this.GetString(Resource.String.no_internet_error);
                }
                //Any other error
                else
                {
                    message = this.GetString(Resource.String.general_error);
                }
            }
            finally
            {
                httpClient?.Dispose();
            }

            return new Tuple<MealMenu, string>(mealMenuModel,message);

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
                    string version = snapshot.Value.ToString();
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
