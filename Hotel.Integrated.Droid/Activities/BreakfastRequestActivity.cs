using System;
using System.Collections.Generic;
using System.Linq;
using Android.OS;
using Android.Views;
using Android.Widget;
using Firebase.Database;
using Android.Content;
using System.Reactive.Linq;
using Android.App;
using Android.Content.PM;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Google.Android.Material.FloatingActionButton;
using Hotel.Integrated.Droid.Adapters;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Services;
using Hotel.Integrated.Droid.Interfaces;
using Hotel.Integrated.Droid.Listeners;
using Framework.Helpers;
using System.Threading.Tasks;
using System.Net.Http;
using Framework.Common;
using Newtonsoft.Json;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
    [Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class BreakfastRequestActivity : AbstractActivity, IBreakfastHandler
    {
        private RecyclerView breakfastRequestCategoriesRecycler;
        private TextView txtMessage;
        private ProgressBar progressBar;
        private Query firebaseBreakfastVersionQuery;
        private IValueEventListener firebaseBreakfastVersionChildEventListener;
        private FloatingActionButton goToBasketButton;
        private ClickRegulator goToBasketClickRegulator;    
        private ConstraintLayout goToBasketButtonWrapper;
        private TextView goToBasketBadgeTextView;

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
            if (ServicesProvider.BreakfastRequestBasket.IsBreakfastRequestCompleted)
                Finish();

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

            if (this.breakfastRequestCategoriesRecycler.ItemDecorationCount == 0)
            {
                MarginItemDecoration itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
                this.breakfastRequestCategoriesRecycler.AddItemDecoration(itemDecoration);
            }

            if (this.breakfastRequestCategoriesRecycler.GetLayoutManager() == null)
                this.breakfastRequestCategoriesRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

            this.breakfastRequestCategoriesRecycler.SaveEnabled = true;

            //Check the Breakfast Basket if there is a menu withinit
            List<BreakfastMenuItemFlatModel> basketBreakfastMenu = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu();
            if (basketBreakfastMenu != null)
            {
                List<BreakfastMenuItemFlatModel> clonedBreakfastMenuCategories = basketBreakfastMenu.Where(i => i.IsCategory).Select(i => i.GetCopy()).ToList();

                if (this.breakfastRequestCategoriesRecycler.GetAdapter() == null)
                {
                    this.breakfastRequestCategoriesRecycler.SetAdapter(new BreakfastRequestCategoriesAdapter(clonedBreakfastMenuCategories, ServicesProvider.BreakfastRequestBasket.GetBreakfastMenuVersion()));
                    (this.breakfastRequestCategoriesRecycler.GetAdapter() as BreakfastRequestCategoriesAdapter)?.SetItemClickListener(new BreakfastRequestCategoryClickListener(this));
                    this.breakfastRequestCategoriesRecycler.SmoothScrollToPosition(0);
                }
                else
                {
                    (this.breakfastRequestCategoriesRecycler.GetAdapter() as BreakfastRequestCategoriesAdapter)?.SetModel(clonedBreakfastMenuCategories, ServicesProvider.BreakfastRequestBasket.GetBreakfastMenuVersion());
                    (this.breakfastRequestCategoriesRecycler.GetAdapter() as BreakfastRequestCategoriesAdapter)?.SetItemClickListener(new BreakfastRequestCategoryClickListener(this));
                    this.breakfastRequestCategoriesRecycler.GetAdapter().NotifyDataSetChanged();
                }

                this.breakfastRequestCategoriesRecycler.Tag = string.Empty;

                //Hide the loader
                this.progressBar.Visibility = ViewStates.Gone;
                //Hide the message                        
                this.txtMessage.Visibility = ViewStates.Gone;
            }
            else
            {
                this.breakfastRequestCategoriesRecycler.SetAdapter(new BreakfastRequestCategoriesAdapter(new List<BreakfastMenuItemFlatModel>() { }, "InitNoVersion"));
                (this.breakfastRequestCategoriesRecycler.GetAdapter() as BreakfastRequestCategoriesAdapter)?.SetItemClickListener(new BreakfastRequestCategoryClickListener(this));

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

            if (ServicesProvider.BreakfastRequestBasket.GetBasketCount() == 0)
            {
                goToBasketButtonWrapper.Visibility = ViewStates.Gone;
            }
            else
            {
                goToBasketButtonWrapper.Visibility = ViewStates.Visible;
                goToBasketBadgeTextView.Text = ServicesProvider.BreakfastRequestBasket.GetBasketCount().ToString();
            }

            BindSubscriptions();
        }

        private void BindSubscriptions()
        {
            this.goToBasketClickRegulator = new ClickRegulator();
            this.goToBasketButton.Click += GoToBasketButton_Click;

            if (firebaseBreakfastVersionChildEventListener != null)
                firebaseBreakfastVersionQuery?.RemoveEventListener(firebaseBreakfastVersionChildEventListener);

            if (firebaseBreakfastVersionQuery == null)
                firebaseBreakfastVersionQuery = ServicesProvider.FirebaseClient.Instance.GetReference("BreakfastMenu/Version");

            firebaseBreakfastVersionChildEventListener = new BreakfastMenuVersionListener(this);
            firebaseBreakfastVersionQuery.AddValueEventListener(firebaseBreakfastVersionChildEventListener);
        }

        private void GoToBasketButton_Click(object sender, EventArgs e)
        {
            if (this.goToBasketClickRegulator.GetAndSet(nameof(GoToBasketButton_Click)))
                return;

            Intent breakfastRequestItemDetailsActivity = new Intent(this, typeof(BreakfastRequestBasketActivity));
            this.StartActivity(breakfastRequestItemDetailsActivity);
        }

        public void HandleBreakfastMenuVersion(string version)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            bool fetchBreakfastMenu = false;

            //There is no adapter
            if (this.breakfastRequestCategoriesRecycler.GetAdapter() == null)
            {
                fetchBreakfastMenu = true;
            }
            //There is an adapter but with not the current version
            else if ((this.breakfastRequestCategoriesRecycler.GetAdapter() as BreakfastRequestCategoriesAdapter)?.GetMemuVersion() != version)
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
                Task.Run(async () => {
                    Tuple<BreakfastMenu, string> result = await GetBreakfastMenu();
                    await MainThread.InvokeOnMainThreadAsync(() => {
                        HandleBreakfastMenuModel(result.Item1, result.Item2);
                    });
                });              
            }
        }

        public void HandleBreakfastMenuModel(BreakfastMenu menu, string message)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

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

                if ((this.breakfastRequestCategoriesRecycler.GetAdapter() as BreakfastRequestCategoriesAdapter)?.GetMemuVersion() == "InitNoVersion")
                {
                    //Show the massage
                    this.txtMessage.Text = message;
                    this.txtMessage.Visibility = ViewStates.Visible;
                }
            }
        }

        public void ApplyModel(BreakfastMenu menu)
        {
            ServicesProvider.BreakfastRequestBasket.SetMenuModel(menu.ToBreakfastMenuItemFlatModels(), menu.Version);

            List<BreakfastMenuItemFlatModel> menuFlatModel = new List<BreakfastMenuItemFlatModel>();
            menuFlatModel.AddRange(menu.ToBreakfastMenuItemFlatModels().Where(modelItem => modelItem.IsCategory).Select(i => i.GetCopy()));

            if (!(this.breakfastRequestCategoriesRecycler.GetAdapter() is BreakfastRequestCategoriesAdapter existingAdapter))
            {
                this.breakfastRequestCategoriesRecycler.SetAdapter(new BreakfastRequestCategoriesAdapter(menuFlatModel, menu.Version));
                (this.breakfastRequestCategoriesRecycler.GetAdapter() as BreakfastRequestCategoriesAdapter).SetItemClickListener(new BreakfastRequestCategoryClickListener(this));
            }
            else
            {
                //The current Menu has changed
                if (existingAdapter.GetMemuVersion() != menu.Version)
                {
                    existingAdapter.SetModel(menuFlatModel, menu.Version);
                    existingAdapter.NotifyDataSetChanged();
                }
            }
        }

        public void DisposeSubscriptions()
        {
            if (firebaseBreakfastVersionChildEventListener != null)
                firebaseBreakfastVersionQuery?.RemoveEventListener(firebaseBreakfastVersionChildEventListener);

            firebaseBreakfastVersionChildEventListener = null;
            firebaseBreakfastVersionQuery = null;

            this.goToBasketClickRegulator?.Dispose();
            this.goToBasketClickRegulator = null;
            this.goToBasketButton.Click -= GoToBasketButton_Click;            
        }

        protected override void OnStop()
        {
            DisposeSubscriptions();
            base.OnStop();
        }

        protected override void OnDestroy()
        {
            (this.breakfastRequestCategoriesRecycler?.GetAdapter() as IHotelAdapter)?.Destroy();
            this.breakfastRequestCategoriesRecycler?.GetAdapter()?.Dispose();
            this.breakfastRequestCategoriesRecycler.SetAdapter(null);

            base.OnDestroy();
        }

        protected override void OnResume()
        {
            Init();
            base.OnResume();
        }

        private async Task<Tuple<BreakfastMenu, string>> GetBreakfastMenu()
        {
            BreakfastMenu breakfastMenuModel = null;
            string message = null;

            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                HttpResponseMessage resultsresponse = await httpClient.GetAsync(Urls.GetBreakfastMenuUrl());

                string menuJsonString = resultsresponse.Content.ReadAsStringAsync().Result;

                ServicesProvider.Cache.Set(Enums.CacheItem.BreakfastMenu.ToString(), menuJsonString, TimeSpan.FromDays(360));

                breakfastMenuModel = JsonConvert.DeserializeObject<BreakfastMenu>(menuJsonString);
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);

                //No internet connection
                if (ex.InnerException is Java.Net.UnknownHostException)
                {
                    message = HotelApplication.Instance?.BaseContext?.GetString(Resource.String.no_internet_error);
                }
                //Any other error
                else
                {
                    message = HotelApplication.Instance?.BaseContext?.GetString(Resource.String.general_error);
                }
            }
            finally
            {
                httpClient?.Dispose();
            }

            return new Tuple<BreakfastMenu, string>(breakfastMenuModel, message);
        }

        private class BreakfastRequestCategoryClickListener : Java.Lang.Object, View.IOnClickListener
        {
            private WeakReference<BreakfastRequestActivity> weakFragment;

            public BreakfastRequestCategoryClickListener(BreakfastRequestActivity activity)
            {
                this.weakFragment = new WeakReference<BreakfastRequestActivity>(activity);
            }

            public void OnClick(View v)
            {
                this.weakFragment.TryGetTarget(out BreakfastRequestActivity activity);
                if (activity != null && !string.IsNullOrEmpty(v?.Tag?.ToString()))
                {
                    string categoryId = v.Tag.ToString();
                    Intent mealRequestItemDetailsActivity = new Intent(activity, typeof(BreakfastRequestCategoryItemsActivity));
                    mealRequestItemDetailsActivity.PutExtra("CategoryId", categoryId);
                    activity.StartActivity(mealRequestItemDetailsActivity);
                }
            }
        }
    }
}