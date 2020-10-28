using System;
using System.Globalization;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Support.V7.Widget;
using Android.Views;
using Android.Widget;
using Newtonsoft.Json;
using Android.Util;
using FFImageLoading;
using System.Threading.Tasks;
using Android.Content;
using Framework.Common;
using Framework.Models;
using Google.Android.Material.TextField;
using Hotel.Droid.Helpers;
using Microsoft.AppCenter.Crashes;

namespace Hotel.Droid.Activities
{
    [Activity(Label = "@string/app_name", ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class MealRequestItemDetailsActivity : AbstractActivity
    {
        private MealMenuItemFlatModel MealMenuItemModel;
        private IDisposable clickObservable;
        private IDisposable removeQuantityObservable;
        private IDisposable addQuantityObservable;
        private AppCompatImageView Image;
        private TextView SubTotalTextView;
        private TextView TotalTextView;
        private TextInputEditText NotesEditText;
        private int Quantity;
        private AlertDialog Dialog;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_meal_request_item_details);

            if (this.SupportActionBar != null)
            {
                this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
                this.SupportActionBar.SetDisplayShowHomeEnabled(true);

                this.SupportActionBar.SetDisplayShowCustomEnabled(true);
                this.SupportActionBar.SetDisplayShowTitleEnabled(false);

                var titleBarView = LayoutInflater.From(this).Inflate(Resource.Layout.activity_title_bar, null);               
                this.SupportActionBar.CustomView = titleBarView;
            }
        }

        public void Init()
        {
            if (!string.IsNullOrEmpty(this.Intent.GetStringExtra("ModelJson")))
            {
                this.MealMenuItemModel = JsonConvert.DeserializeObject<MealMenuItemFlatModel>(this.Intent.GetStringExtra("ModelJson"));
            }
            else
            {
                Finish();
            }

            if (this.MealMenuItemModel != null)
            {
                this.Image = FindViewById<AppCompatImageView>(Resource.Id.meal_request_item_details_image_view_main);

                var dimensionWidth = (new DisplayMetrics()).WidthPixels;
                var dimensionHeight = DroidUtils.GetPixelsFromDP(this, 200);

                _ = Task.Run(async () =>
                {
	                try
	                {
		                await ImageService.Instance
			                .LoadUrl(UIHelper.GetMealImageUrl(this.MealMenuItemModel.Image, 100, dimensionWidth, dimensionHeight))
			                .Success(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.MealRequest.ToString(), this.MealMenuItemModel.Image); })
			                .Retry(3)
			                .CacheKey(this.MealMenuItemModel.Image)
			                .FadeAnimation(true)
			                .IntoAsync(this.Image);
                    }
	                catch (Exception)
	                {
		               
	                }
                });

                var titleTextView = FindViewById<TextView>(Resource.Id.meal_request_item_details_title_text_view);
                titleTextView.Text = this.MealMenuItemModel.Title;

                if (this.SupportActionBar != null)
                    this.SupportActionBar.CustomView.FindViewById<TextView>(Resource.Id.activity_title_bar_textview).Text = "Meal Menu";
                
                var descriptionTextView = FindViewById<TextView>(Resource.Id.meal_request_item_details_description_text_view);
                descriptionTextView.Text = this.MealMenuItemModel.LongDescription;

                this.Quantity = this.Intent.GetIntExtra("Quantity", 1);
                this.MealMenuItemModel.Quantity = this.Quantity;

                SubTotalTextView = FindViewById<TextView>(Resource.Id.meal_request_item_details_sub_total_text_view);
                TotalTextView = FindViewById<TextView>(Resource.Id.meal_request_item_details_total_text_view);
                EvaluateTotals();

                this.NotesEditText = FindViewById<TextInputEditText>(Resource.Id.meal_request_item_details_notes_edit_text);

                if (this.MealMenuItemModel.IsAvailable)
                {
                    var notAvailableTextView = FindViewById<TextView>(Resource.Id.meal_request_item_details_not_available_text_view);
                    notAvailableTextView.Visibility = ViewStates.Gone;

                    var removeQuantityButton = FindViewById<AppCompatImageView>(Resource.Id.meal_request_item_details_image_view_remove);
                    removeQuantityObservable?.Dispose();
                    removeQuantityObservable = Observable.FromEventPattern(
                            handler => removeQuantityButton.Click += handler,
                            handler => removeQuantityButton.Click -= handler)
                        .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                        .SelectMany(x => x.Take(1))
                        .SubscribeOn(TaskPoolScheduler.Default)
                        .ObserveOn(SynchronizationContext.Current)
                        .Subscribe(onNext:
                            (obj) => { RemoveQuantity(); });

                    var addQuantityButton = FindViewById<AppCompatImageView>(Resource.Id.meal_request_item_details_image_view_add);
                    addQuantityObservable?.Dispose();
                    addQuantityObservable = Observable.FromEventPattern(
                            handler => addQuantityButton.Click += handler,
                            handler => addQuantityButton.Click -= handler)
                        .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                        .SelectMany(x => x.Take(1))
                        .SubscribeOn(TaskPoolScheduler.Default)
                        .ObserveOn(SynchronizationContext.Current)
                        .Subscribe(onNext:
                            (obj) => { AddQuantity(); });

                    var basketButton = FindViewById<Button>(Resource.Id.meal_request_item_details_add_to_basket_button);
                    clickObservable?.Dispose();
                    clickObservable = Observable.FromEventPattern(
                            handler => basketButton.Click += handler,
                            handler => basketButton.Click -= handler)
                        .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                        .SelectMany(x => x.Take(1))
                        .Select(x=> Observable.FromAsync(async () =>
                        {
	                        if (await IsVerifiedUser())
	                        {
		                        AddToBasket();
		                        Finish();
	                        }
						}))
                        .Concat()
                        .SubscribeOn(TaskPoolScheduler.Default)
                        .ObserveOn(SynchronizationContext.Current)
                        .Subscribe();
                }
                else
                {
                    var notAvailableTextView = FindViewById<TextView>(Resource.Id.meal_request_item_details_not_available_text_view);
                    notAvailableTextView.Visibility = ViewStates.Visible;

                    var basketButton = FindViewById<Button>(Resource.Id.meal_request_item_details_add_to_basket_button);
                    basketButton.Enabled = false;
                }
            }
        }

        private void RemoveQuantity()
        {
            if (this.Quantity == 1)
            {
                Finish();
            }
            else
            {
                this.Quantity--;
                this.MealMenuItemModel.Quantity = this.Quantity;
                EvaluateTotals();
            }
        }

        private void AddQuantity()
        {
            if (this.Quantity >= 20)
            {

            }
            else
            {
                this.Quantity++;
                this.MealMenuItemModel.Quantity = this.Quantity;
                EvaluateTotals();
            }
        }

        private void AddToBasket()
        {
            this.MealMenuItemModel.Notes = string.IsNullOrEmpty(this.NotesEditText.Text) ? string.Empty : $"{this.MealMenuItemModel.Quantity.ToString()}-{this.NotesEditText.Text}";
            ServicesProvider.MealRequestBasket.AddItemToBasket(this.MealMenuItemModel.GetCopy());
        }

        private async Task<bool> IsVerifiedUser()
        {
	        if (!(await Account.ValidReservation()))
	        {
		        if (this.Dialog != null && this.Dialog.IsShowing)
		        {

		        }
		        else
		        {
			        this.Dialog?.Dismiss();
			        this.Dialog = UIHelper.GetAlert(this, Constants.HotelName, "Please verify your reservation first!");
			        this.Dialog.SetButton((int)DialogButtonType.Positive, "OK", (IDialogInterfaceOnClickListener)null);
			        this.Dialog.SetCancelable(false);
			        this.Dialog.Show();
		        }
		        return false;
            }
	        else if(await Account.HasReservationExpired())
	        {
		        if (this.Dialog != null && this.Dialog.IsShowing)
		        {

		        }
		        else
		        {
			        this.Dialog?.Dismiss();
			        this.Dialog = UIHelper.GetAlert(this, Constants.HotelName, "Services are provided between check in and check out dates.");
			        this.Dialog.SetButton((int)DialogButtonType.Positive, "OK", (IDialogInterfaceOnClickListener)null);
			        this.Dialog.SetCancelable(false);
			        this.Dialog.Show();
		        }
		        return false;
            }
	        else
	        {
		        bool result = false;
		        if (ServicesProvider.FirebaseClient.User == null)
		        {
			        await Task.Factory.StartNew(action:async () =>
			        {
				        await ServicesProvider.FirebaseClient.Authorize();

				        if ((this.Application as HotelApplication).IsAppInBackground ||
					        !((this.Application as HotelApplication).GetCurrentActivity() is MealRequestItemDetailsActivity))
				        {
					        return;
				        }

				        Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
				        {
					        if (ServicesProvider.FirebaseClient.User == null)
					        {
						        if (this.Dialog != null && this.Dialog.IsShowing)
						        {

						        }
						        else
						        {
							        this.Dialog?.Dismiss();
							        this.Dialog = UIHelper.GetAlert(this, "Meal Request", GetString(Resource.String.general_error));
							        this.Dialog.SetButton((int)DialogButtonType.Positive, "OK", (IDialogInterfaceOnClickListener)null);
							        this.Dialog.SetCancelable(false);
							        this.Dialog.Show();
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
            SubTotalTextView.Text = $"{this.Quantity} x {this.MealMenuItemModel.Price} €";
            TotalTextView.Text = $"Total: {(this.Quantity * decimal.Parse(this.MealMenuItemModel.Price, new NumberFormatInfo() { NumberDecimalSeparator = ".", NumberDecimalDigits = 2 })).ToString("N", CultureInfo.InvariantCulture)} €";
        }

        protected override void OnSaveInstanceState(Bundle outState)
        {
            var existingExtras = this.Intent.Extras ?? new Bundle();
            existingExtras.PutString("ModelJson", JsonConvert.SerializeObject(this.MealMenuItemModel));
            existingExtras.PutInt("Quantity", this.Quantity);
            this.Intent.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
        }

        private void DisposeSubscriptions()
        {
            clickObservable?.Dispose();
            removeQuantityObservable?.Dispose();
            addQuantityObservable?.Dispose();
            this.Image?.SetImageDrawable(null);
            try
            {
                ImageService.Instance.CancelWorkForView(this.Image);
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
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
    }
}