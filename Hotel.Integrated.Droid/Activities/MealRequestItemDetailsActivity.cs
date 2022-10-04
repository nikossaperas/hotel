using System;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Newtonsoft.Json;
using Android.Util;
using FFImageLoading;
using System.Threading.Tasks;
using Android.Content;
using AndroidX.AppCompat.Widget;
using Framework.Common;
using Framework.Models;
using Google.Android.Material.TextField;
using Hotel.Integrated.Droid.Helpers;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;
using Framework.Helpers;
using Hotel.Integrated.Droid.Services;
using Google.Android.Material.Snackbar;
using Hotel.Integrated.Droid.Interfaces;
using System.Collections.Generic;
using Framework.Interfaces;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
    [Activity(Label = "@string/app_name", ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class MealRequestItemDetailsActivity : AbstractActivity, IFirebaseRequestEventListener
    {
        private MealMenuItemFlatModel mealMenuItemModel;
        private AppCompatImageView itemDetailsImageView;
        private TextView subTotalTextView;
        private TextView totalTextView;
        private TextView titleTextView;
        private TextView descriptionTextView;
        private TextView notAvailableTextView;
        private AppCompatImageView removeQuantityButton;
        private AppCompatImageView addQuantityButton;
        private TextInputEditText notesEditText;
        private int quantity;
        private AlertDialog dialog;
        private Button addToBasketButton;
        private ProgressBar addToBasketProgressBar;
        private ClickRegulator addToBasketClickRegulator;
        private ServiceRequestLimitsChecker ServiceRequestLimitsChecker { get; set; }
        private Snackbar MessageSnackBar { get; set; }

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_meal_request_item_details);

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
            string jsonModel = this.Intent?.GetStringExtra("JsonModel");
            if (!string.IsNullOrEmpty(jsonModel))
            {
                this.mealMenuItemModel = JsonConvert.DeserializeObject<MealMenuItemFlatModel>(jsonModel);
            }
            else
            {
                Finish();
            }

            if (this.mealMenuItemModel == null)
                return;

            this.itemDetailsImageView = FindViewById<AppCompatImageView>(Resource.Id.meal_request_item_details_image_view_main);
            this.titleTextView = FindViewById<TextView>(Resource.Id.meal_request_item_details_title_text_view);
            this.descriptionTextView = FindViewById<TextView>(Resource.Id.meal_request_item_details_description_text_view);
            this.subTotalTextView = FindViewById<TextView>(Resource.Id.meal_request_item_details_sub_total_text_view);
            this.totalTextView = FindViewById<TextView>(Resource.Id.meal_request_item_details_total_text_view);
            this.notesEditText = FindViewById<TextInputEditText>(Resource.Id.meal_request_item_details_notes_edit_text);
            this.notAvailableTextView = FindViewById<TextView>(Resource.Id.meal_request_item_details_not_available_text_view);
            this.removeQuantityButton = FindViewById<AppCompatImageView>(Resource.Id.meal_request_item_details_image_view_remove);
            this.addQuantityButton = FindViewById<AppCompatImageView>(Resource.Id.meal_request_item_details_image_view_add);
            this.addToBasketButton = FindViewById<Button>(Resource.Id.meal_request_item_details_add_to_basket_button);
            this.addToBasketProgressBar = FindViewById<ProgressBar>(Resource.Id.meal_request_item_details_add_to_basket_progress);
            this.ParentView = this.FindViewById<RelativeLayout>(Resource.Id.meal_request_item_details_relative_layout);

            if (this.titleTextView == null || this.descriptionTextView == null ||
                this.subTotalTextView == null || this.totalTextView == null ||
                this.notesEditText == null || this.notAvailableTextView == null ||
                this.removeQuantityButton == null || this.addQuantityButton == null ||
                this.addToBasketButton == null || this.itemDetailsImageView == null ||
                this.addToBasketProgressBar == null || this.ParentView == null)
                return;

            int dimensionWidth = (new DisplayMetrics()).WidthPixels;
            int dimensionHeight = DroidUtils.GetPixelsFromDP(this, 200);

            Task.Run(async () =>
            {
                try
                {
                    await ImageService.Instance
                        .LoadUrl(Urls.GetMealImageUrl(this.mealMenuItemModel.Image, dimensionWidth, dimensionHeight))
                        .Success(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.MealRequest.ToString(), this.mealMenuItemModel.Image); })
                        .Retry(Constants.ImageRetryAttempts)
                        .CacheKey(this.mealMenuItemModel.Image)
                        .FadeAnimation(true)
                        .IntoAsync(this.itemDetailsImageView);
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            });

            this.titleTextView.Text = this.mealMenuItemModel.Title;
            this.descriptionTextView.Text = this.mealMenuItemModel.LongDescription;

            this.quantity = this.Intent?.GetIntExtra("Quantity", 1) ?? 1;
            this.mealMenuItemModel.Quantity = this.quantity;

            EvaluateTotals();

            if (this.mealMenuItemModel.IsAvailable)
            {
                this.notAvailableTextView.Visibility = ViewStates.Gone;
            }
            else
            {
                this.notAvailableTextView.Visibility = ViewStates.Visible;
                this.addToBasketButton.Enabled = false;
            }

            TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
            if (titleBarTextView != null)
                titleBarTextView.Text = GetString(Resource.String.MealMenu);

            BindSubscriptions();
            InitFlow();
        }

        private void InitFlow()
        {
            this.addToBasketProgressBar.Visibility = ViewStates.Gone;

            if (ServicesProvider.MealRequestBasket.IsMealRequestCompleted)
            {
                Finish();
                return;
            }
        }

        private void RemoveQuantityButton_Click(object sender, EventArgs e)
        {
            if (!this.mealMenuItemModel.IsAvailable)
                return;

            RemoveQuantity();
        }

        private void AddQuantityButton_Click(object sender, EventArgs e)
        {
            if (!this.mealMenuItemModel.IsAvailable)
                return;

            AddQuantity();
        }

        private async void AddToBasketButton_Click(object sender, EventArgs e)
        {
            if (this.addToBasketClickRegulator.GetAndSet(nameof(AddToBasketButton_Click)))
                return;

            if (!this.mealMenuItemModel.IsAvailable)
                return;

            if (await IsVerifiedUser())
            {
                bool shouldLimitServiceRequests = await this.ServiceRequestLimitsChecker.ShouldLimitServiceRequests(Enums.RoomServices.Meal.ToString());

                if (!shouldLimitServiceRequests)
                {
                    AddToBasket();
                    Finish();
                }
                else
                {
                    this.addToBasketProgressBar.Visibility = ViewStates.Visible;

                    this.ServiceRequestLimitsChecker.CountRequestedServices(this);
                }
            }
            else
            {
                this.addToBasketClickRegulator.Reset(nameof(AddToBasketButton_Click));
            }
        }

        private void RemoveQuantity()
        {
            if (this.quantity == 1)
            {
                Finish();
            }
            else
            {
                this.quantity--;
                this.mealMenuItemModel.Quantity = this.quantity;
                EvaluateTotals();
            }
        }

        private void AddQuantity()
        {
            if (this.quantity >= 20)
            {

            }
            else
            {
                this.quantity++;
                this.mealMenuItemModel.Quantity = this.quantity;
                EvaluateTotals();
            }
        }

        private void AddToBasket()
        {
            this.mealMenuItemModel.Notes = string.IsNullOrEmpty(this.notesEditText.Text) ? string.Empty : $"{this.mealMenuItemModel.Quantity}-{this.notesEditText.Text}";
            ServicesProvider.MealRequestBasket.AddItemToBasket(this.mealMenuItemModel.GetCopy());
        }

        private async Task<bool> IsVerifiedUser()
        {
            if (!(await ServicesProvider.Account.ValidReservation()))
            {
                if (this.dialog != null && this.dialog.IsShowing) { }
                else
                {
                    this.dialog?.Dismiss();
                    this.dialog = UIHelper.GetAlert(this, Constants.HotelName, GetString(Resource.String.NotLoggedInText));
                    this.dialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), (IDialogInterfaceOnClickListener)null);
                    this.dialog.SetCancelable(false);
                    if (UIHelper.IsActivityVisible(this))
                        this.dialog.Show();
                }
                return false;
            }
            else if (await ServicesProvider.Account.IsCurrentDateOutsideReservationDates())
            {
                if (this.dialog != null && this.dialog.IsShowing) { }
                else
                {
                    this.dialog?.Dismiss();
                    this.dialog = UIHelper.GetAlert(this, Constants.HotelName, GetString(Resource.String.ExpiredReservation));
                    this.dialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), (IDialogInterfaceOnClickListener)null);
                    this.dialog.SetCancelable(false);
                    if (UIHelper.IsActivityVisible(this))
                        this.dialog.Show();
                }
                return false;
            }
            else
            {
                bool result = false;
                if (ServicesProvider.FirebaseClient.User == null)
                {
                    await Task.Run(async () =>
                    {
                        await ServicesProvider.FirebaseClient.Authorize();

                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            if (!UIHelper.IsActivityVisible(this))
                                return;

                            if (ServicesProvider.FirebaseClient.User == null)
                            {
                                if (this.dialog != null && this.dialog.IsShowing) { }
                                else
                                {
                                    this.dialog?.Dismiss();
                                    this.dialog = UIHelper.GetAlert(this, "Meal Request", GetString(Resource.String.general_error));
                                    this.dialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), (IDialogInterfaceOnClickListener)null);
                                    this.dialog.SetCancelable(false);
                                    if (UIHelper.IsActivityVisible(this))
                                        this.dialog.Show();
                                }

                                result = false;
                            }
                            else
                            {
                                result = true;
                            }
                        });

                    });
                }
                else
                {
                    result = true;
                }

                return result;
            }
        }

        private void EvaluateTotals()
        {
            subTotalTextView.Text = $"{this.quantity} x {this.mealMenuItemModel.Price} €";
            totalTextView.Text = $"Total: {Utils.MoneyDecimalToString(this.quantity * Utils.MoneyStringToDecimal(this.mealMenuItemModel.Price))} €";
        }

        protected override void OnSaveInstanceState(Bundle outState)
        {
            Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
            existingExtras.PutString("JsonModel", JsonConvert.SerializeObject(this.mealMenuItemModel));
            existingExtras.PutInt("Quantity", this.quantity);
            this.Intent?.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
        }

        private void DisposeSubscriptions()
        {
            removeQuantityButton.Click -= RemoveQuantityButton_Click;
            addToBasketButton.Click -= AddToBasketButton_Click;
            addQuantityButton.Click -= AddQuantityButton_Click;

            this.addToBasketClickRegulator?.Dispose();
            this.addToBasketClickRegulator = null;

            this.ServiceRequestLimitsChecker?.Dispose();
            this.ServiceRequestLimitsChecker = null;

            this.itemDetailsImageView?.SetImageDrawable(null);
        }

        private void BindSubscriptions()
        {
            this.ServiceRequestLimitsChecker = new ServiceRequestLimitsChecker();

            removeQuantityButton.Click += RemoveQuantityButton_Click;
            addQuantityButton.Click += AddQuantityButton_Click;
            addToBasketButton.Click += AddToBasketButton_Click;

            this.addToBasketClickRegulator = new ClickRegulator();
        }

        public void HandleRequestedServices(Type type, List<IRequestModel> serviceModels)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            this.addToBasketProgressBar.Visibility = ViewStates.Gone;

            if (!this.ServiceRequestLimitsChecker.IsServiceRequestLimitReached(serviceModels))
            {
                AddToBasket();
                Finish();
            }
            else
            {
                this.addToBasketClickRegulator.Reset(nameof(AddToBasketButton_Click));

                this.MessageSnackBar?.Dismiss();

                string message = $"{this.GetString(Resource.String.ServiceRequestLimitReached)}";
                this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, message, Snackbar.LengthLong);
                this.MessageSnackBar.Show();
            }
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
    }
}