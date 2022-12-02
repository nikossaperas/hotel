using System;
using System.Collections.Generic;
using Android.OS;
using Android.Views;
using Android.Widget;
using Android.App;
using Android.Content.PM;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Droid.Adapters;
using Hotel.Droid.Helpers;
using Hotel.Droid.Services;
using Hotel.Droid.Interfaces;
using Framework.Helpers;
using Newtonsoft.Json;
using Framework.Common;
using Xamarin.Essentials;
using Google.Android.Material.Snackbar;
using System.Threading.Tasks;
using System.Net.Http;
using Microsoft.AppCenter.Crashes;
using Google.Android.Material.FloatingActionButton;
using Android.Content;

namespace Hotel.Droid.Activities
{
    [Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class WineRequestActivity : AbstractActivity
    {
        private RecyclerView WinesRecycler { get; set; }
        private Button CategoryButtonZero { get; set; }
        private Button CategoryButtonOne { get; set; }
        private Button CategoryButtonTwo { get; set; }
        private Button CategoryButtonThree { get; set; }
        private TextView BarmanSpeechBubbleTextView { get; set; }
        private ConstraintLayout BarBasketConstraintLayout { get; set; }
        private TextView BasketCountBadge { get; set; }
        private int? SelectedCategoryIndex { get; set; }
        private HotelBarConfiguration HotelBarConfiguration { get; set; }
        private FloatingActionButton GoToBasketButton { get; set; }

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_wine_request);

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
                titleBarTextView.Text = GetString(Resource.String.WineRequest);

            this.ParentView = this.FindViewById<ConstraintLayout>(Resource.Id.activity_wine_request_constraint_layout);
            this.BarmanSpeechBubbleTextView = this.FindViewById<TextView>(Resource.Id.activity_wine_request_barman_speech_bubble_textview);
            this.CategoryButtonZero = this.FindViewById<Button>(Resource.Id.activity_wine_request_category_button_zero);
            this.CategoryButtonOne = this.FindViewById<Button>(Resource.Id.activity_wine_request_category_button_one);
            this.CategoryButtonTwo = this.FindViewById<Button>(Resource.Id.activity_wine_request_category_button_two);
            this.CategoryButtonThree = this.FindViewById<Button>(Resource.Id.activity_wine_request_category_button_three);
            this.WinesRecycler = this.FindViewById<RecyclerView>(Resource.Id.activity_wine_request_wines_recyclerView);
            this.BarBasketConstraintLayout = this.FindViewById<ConstraintLayout>(Resource.Id.activity_wine_request_fab_constraint);
            this.BasketCountBadge = this.FindViewById<TextView>(Resource.Id.activity_wine_request_fab_badge);
            this.GoToBasketButton = this.FindViewById<FloatingActionButton>(Resource.Id.activity_wine_request_go_to_basket_fab);

            if (this.ParentView == null || this.CategoryButtonZero == null ||
                this.CategoryButtonOne == null || this.CategoryButtonTwo == null ||
                this.CategoryButtonThree == null || this.WinesRecycler == null || this.BarBasketConstraintLayout == null ||
                this.BarmanSpeechBubbleTextView == null || this.BasketCountBadge == null || this.GoToBasketButton == null)
                return;

            if (this.WinesRecycler.GetLayoutManager() == null)
                this.WinesRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Horizontal, false));

            if (this.WinesRecycler.GetOnFlingListener() == null)
                new PagerSnapHelper().AttachToRecyclerView(this.WinesRecycler);

            this.WinesRecycler.SaveEnabled = true;

            this.GoToBasketButton.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(),
            new int[]
            {
                UIHelper.GetTransparentColor(),  UIHelper.GetTransparentColor(),
                UIHelper.GetTransparentColor(),  UIHelper.GetTransparentColor()
            });

            BindSubscriptions();
            InitFlow();
        }

        private void BindSubscriptions()
        {
            this.CategoryButtonZero.Click += CategoryButtonZero_Click;
            this.CategoryButtonOne.Click += CategoryButtonOne_Click;
            this.CategoryButtonTwo.Click += CategoryButtonTwo_Click;
            this.CategoryButtonThree.Click += CategoryButtonThree_Click;
            this.GoToBasketButton.Click += GoToBasketButton_Click;
        }

        private void GoToBasketButton_Click(object sender, EventArgs e)
        {
            Intent wineRequestBasketActivity = new Intent(this, typeof(WineRequestBasketActivity));
            this.StartActivity(wineRequestBasketActivity);
        }

        private void CategoryButtonZero_Click(object sender, EventArgs e)
        {
            if (this.SelectedCategoryIndex == null || this.SelectedCategoryIndex == 0)
                return;

            ResetSelectedCategoryButton();
            this.SelectedCategoryIndex = 0;
            SetSelectedCategoryButton(0);
            ShowCategoryProducts();
        }

        private void CategoryButtonOne_Click(object sender, EventArgs e)
        {
            if (this.SelectedCategoryIndex == null || this.SelectedCategoryIndex == 1)
                return;

            ResetSelectedCategoryButton();
            this.SelectedCategoryIndex = 1;
            SetSelectedCategoryButton(1);
            ShowCategoryProducts();
        }

        private void CategoryButtonTwo_Click(object sender, EventArgs e)
        {
            if (this.SelectedCategoryIndex == null || this.SelectedCategoryIndex == 2)
                return;

            ResetSelectedCategoryButton();
            this.SelectedCategoryIndex = 2;
            SetSelectedCategoryButton(2);
            ShowCategoryProducts();
        }

        private void CategoryButtonThree_Click(object sender, EventArgs e)
        {
            if (this.SelectedCategoryIndex == null || this.SelectedCategoryIndex == 3)
                return;

            ResetSelectedCategoryButton();
            this.SelectedCategoryIndex = 3;
            SetSelectedCategoryButton(3);
            ShowCategoryProducts();
        }

        private void ResetSelectedCategoryButton()
        {
            if (this.SelectedCategoryIndex == null)
                return;

            var unselectedBackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(),
                        new int[]
                        {
                             UIHelper.GetPrimaryDarkColor(),  UIHelper.GetPrimaryDarkColor(),
                             UIHelper.GetPrimaryDarkColor(),  UIHelper.GetPrimaryDarkColor()
                        });

            switch (this.SelectedCategoryIndex)
            {
                case 0:
                    {
                        this.CategoryButtonZero.BackgroundTintList = unselectedBackgroundTintList;
                        this.CategoryButtonZero.SetTextColor(unselectedBackgroundTintList);
                        break;
                    }
                case 1:
                    {
                        this.CategoryButtonOne.BackgroundTintList = unselectedBackgroundTintList;
                        this.CategoryButtonOne.SetTextColor(unselectedBackgroundTintList);
                        break;
                    }
                case 2:
                    {
                        this.CategoryButtonTwo.BackgroundTintList = unselectedBackgroundTintList;
                        this.CategoryButtonTwo.SetTextColor(unselectedBackgroundTintList);
                        break;
                    }
                case 3:
                    {
                        this.CategoryButtonThree.BackgroundTintList = unselectedBackgroundTintList;
                        this.CategoryButtonThree.SetTextColor(unselectedBackgroundTintList);
                        break;
                    }
                default:
                    {
                        break;
                    }
            }
        }

        private void SetSelectedCategoryButton(int selectedIndex)
        {
            if (this.SelectedCategoryIndex == null)
                return;

            var selectedBackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(),
                        new int[]
                        {
                             UIHelper.GetWhiteColor(),  UIHelper.GetWhiteColor(),
                             UIHelper.GetWhiteColor(),  UIHelper.GetWhiteColor()
                        });

            switch (selectedIndex)
            {
                case 0:
                    {
                        this.CategoryButtonZero.BackgroundTintList = selectedBackgroundTintList;
                        this.CategoryButtonZero.SetTextColor(selectedBackgroundTintList);
                        break;
                    }
                case 1:
                    {
                        this.CategoryButtonOne.BackgroundTintList = selectedBackgroundTintList;
                        this.CategoryButtonOne.SetTextColor(selectedBackgroundTintList);
                        break;
                    }
                case 2:
                    {
                        this.CategoryButtonTwo.BackgroundTintList = selectedBackgroundTintList;
                        this.CategoryButtonTwo.SetTextColor(selectedBackgroundTintList);
                        break;
                    }
                case 3:
                    {
                        this.CategoryButtonThree.BackgroundTintList = selectedBackgroundTintList;
                        this.CategoryButtonThree.SetTextColor(selectedBackgroundTintList);
                        break;
                    }
                default:
                    {
                        break;
                    }
            }
        }

        private void ShowCategoryProducts()
        {
            this.WinesRecycler.Visibility = ViewStates.Visible;
            HideBarManDialog(animate: true);

            //Clear the existing showing Products
            if (this.WinesRecycler.GetAdapter() == null)
                this.WinesRecycler.SetAdapter(new BarProductsAdapter(new BarProducts() { ProductCategories = new List<BarProductCategory>() }));
            else
                (this.WinesRecycler.GetAdapter() as BarProductsAdapter)?.SetModel(new BarProducts() { ProductCategories = new List<BarProductCategory>() });

            this.WinesRecycler.GetAdapter().NotifyDataSetChanged();
            this.WinesRecycler.ScrollToPosition(default);

            BarProducts barProducts = ServicesProvider.WineRequestBasket.GetMenuModel();
            if (barProducts?.ProductCategories == null || this.SelectedCategoryIndex == null)
            {
                var snackbar = UIHelper.GetSnackBar(this.ParentView, this.GetString(Resource.String.general_error), Snackbar.LengthShort);
                snackbar.Show();
                return;
            }

            (this.WinesRecycler.GetAdapter() as BarProductsAdapter)?.SetModel(barProducts.Clone());
            (this.WinesRecycler.GetAdapter() as BarProductsAdapter)?.SetSelectedCategoryIndex((int)this.SelectedCategoryIndex);

            this.WinesRecycler.GetAdapter().NotifyDataSetChanged();
        }

        private void InitFlow()
        {
            if (ServicesProvider.WineRequestBasket.IsWineRequestCompleted)
            {
                Finish();
                return;
            }

            //Check the Cache first for the Hotelconfiguration object - if not exists show error and return
            string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
            if (string.IsNullOrEmpty(hotelConfigurationJsonString))
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    var snackbar = UIHelper.GetSnackBar(this.ParentView, this.GetString(Resource.String.general_error), Snackbar.LengthShort);
                    snackbar.Show();
                });
                return;
            }
            else
            {
                this.HotelBarConfiguration = (JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString)).HotelBarConfiguration.Clone();
            }

            var currentLocalTime = DroidUtils.GetCurrentLocalDateTime();
            var barOpeningTime = currentLocalTime.Date.AddHours(this.HotelBarConfiguration.BarOpeningHour).AddMinutes(this.HotelBarConfiguration.BarOpeningMinutes);
            var barClosingTime = currentLocalTime.Date.AddDays(1).AddHours(this.HotelBarConfiguration.BarClosingHour).AddMinutes(this.HotelBarConfiguration.BarClosingMinutes);

            //if (!(currentLocalTime >= barOpeningTime && currentLocalTime < barClosingTime))
            //{
            //	ShowBarmanDialog($"Hello! The Bar is open from {this.HotelBarConfiguration.BarOpeningHour.ToString("00")}:{this.HotelBarConfiguration.BarOpeningMinutes.ToString("00")} unntil {this.HotelBarConfiguration.BarClosingHour.ToString("00")}:{this.HotelBarConfiguration.BarClosingMinutes.ToString("00")}.");
            //	this.SelectedCategoryIndex = null;
            //	ShowBasket();
            //	return;
            //}

            var barProductsMenu = ServicesProvider.WineRequestBasket.GetMenuModel();
            if (barProductsMenu == null)
            {
                this.WinesRecycler.Visibility = ViewStates.Gone;
                ShowBarmanDialog("Welcome!\nGetting you our menu!");

                _ = Task.Run(async () =>
                {
                    HotelHttpClient httpClient = null;
                    try
                    {
                        httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                        HttpResponseMessage resultsresponse = await httpClient.GetAsync(Urls.GetBarProductsUrl());

                        string barProductsJsonString = resultsresponse.Content.ReadAsStringAsync().Result;

                        if (!string.IsNullOrEmpty(barProductsJsonString))
                        {
                            ServicesProvider.WineRequestBasket.SetMenuModel(JsonConvert.DeserializeObject<BarProducts>(barProductsJsonString));
                            this.SelectedCategoryIndex = default(int);
                        }
                        else
                            this.SelectedCategoryIndex = null;
                    }
                    catch (Exception ex)
                    {
                        this.SelectedCategoryIndex = null;
                        Crashes.TrackError(ex);
                    }
                    finally
                    {
                        httpClient?.Dispose();
                    }

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (!UIHelper.IsActivityVisible(this))
                            return;

                        ShowCategoryProducts();

                        if (this.SelectedCategoryIndex != null)
                            SetSelectedCategoryButton((int)this.SelectedCategoryIndex);

                        ShowBasket();

                    });
                });
            }
            else
            {
                this.SelectedCategoryIndex = this.Intent?.GetIntExtra("SelectedCategoryIndex", default(int)) ?? default(int);

                ShowCategoryProducts();

                if (this.SelectedCategoryIndex != null)
                    SetSelectedCategoryButton((int)this.SelectedCategoryIndex);

                int? selectedWineRecyclerIndex = this.Intent?.GetIntExtra("SelectedWineRecyclerIndex", default(int)) ?? default(int);
                if (selectedWineRecyclerIndex != null)
                    (this.WinesRecycler.GetLayoutManager() as LinearLayoutManager).ScrollToPosition((int)selectedWineRecyclerIndex);

                ShowBasket();
            }
        }

        private void ShowBasket()
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            if (ServicesProvider.WineRequestBasket.GetBasketCount() > 0 && this.SelectedCategoryIndex != null)
            {
                this.BarBasketConstraintLayout.Visibility = ViewStates.Visible;
                this.BasketCountBadge.Text = ServicesProvider.WineRequestBasket.GetBasketCount().ToString();
            }
            else
            {
                this.BarBasketConstraintLayout.Visibility = ViewStates.Gone;
                this.BasketCountBadge.Text = null;
            }
        }

        private void ShowBarmanDialog(string message)
        {
            this.BarmanSpeechBubbleTextView.Alpha = 1;
            this.BarmanSpeechBubbleTextView.Visibility = ViewStates.Visible;
            this.BarmanSpeechBubbleTextView.Text = message;
        }

        public void HideBarManDialog(bool animate = false)
        {
            if (animate)
            {
                this.BarmanSpeechBubbleTextView.Animate().Alpha(0).SetDuration(UIHelper.GetFadeOutAnimationDuration()).WithEndAction(new BarmanBubbleChatHideAnimationEnded(this)).Start();
            }
            else
            {
                this.BarmanSpeechBubbleTextView.Visibility = ViewStates.Gone;
                this.BarmanSpeechBubbleTextView.Text = string.Empty;
            }
        }

        public void DisposeSubscriptions()
        {
            this.CategoryButtonZero.Click -= CategoryButtonZero_Click;
            this.CategoryButtonOne.Click -= CategoryButtonOne_Click;
            this.CategoryButtonTwo.Click -= CategoryButtonTwo_Click;
            this.CategoryButtonThree.Click -= CategoryButtonThree_Click;
            this.GoToBasketButton.Click -= GoToBasketButton_Click;
        }

        protected override void OnSaveInstanceState(Bundle outState)
        {
            Bundle existingExtras = this.Intent?.Extras ?? new Bundle();

            if (this.SelectedCategoryIndex != null)
                existingExtras.PutInt("SelectedCategoryIndex", (int)this.SelectedCategoryIndex);

            int? selectedWineRecyclerIndex = (this.WinesRecycler.GetLayoutManager() as LinearLayoutManager)?.FindLastCompletelyVisibleItemPosition();
            if (selectedWineRecyclerIndex != null)
                existingExtras.PutInt("SelectedWineRecyclerIndex", (int)selectedWineRecyclerIndex);

            this.Intent?.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
        }

        protected override void OnStop()
        {
            DisposeSubscriptions();
            base.OnStop();
        }

        protected override void OnDestroy()
        {
            (this.WinesRecycler?.GetAdapter() as IHotelAdapter)?.Destroy();
            this.WinesRecycler?.GetAdapter()?.Dispose();
            this.WinesRecycler?.SetAdapter(null);
            base.OnDestroy();
        }

        protected override void OnResume()
        {
            Init();
            base.OnResume();
        }

        public void ShowItemNotAvailableSnackbar()
        {
            var snackbar = UIHelper.GetSnackBar(this.ParentView, this.GetString(Resource.String.CategoryItemNotAvailiable), Snackbar.LengthShort);
            snackbar.Show();
        }

        private class BarmanBubbleChatHideAnimationEnded : Java.Lang.Object, Java.Lang.IRunnable
        {
            private WeakReference<WineRequestActivity> WeakWineRequestActivity;

            public BarmanBubbleChatHideAnimationEnded(WineRequestActivity wineRequestActivity)
            {
                this.WeakWineRequestActivity = new WeakReference<WineRequestActivity>(wineRequestActivity);
            }

            public void Run()
            {
                if (this.WeakWineRequestActivity.TryGetTarget(out WineRequestActivity wineRequestActivity))
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        wineRequestActivity.HideBarManDialog(animate: false);
                    });
                }
            }
        }
    }
}