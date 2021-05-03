using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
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
using Hotel.Droid.Helpers;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;
using Framework.Helpers;
using Hotel.Droid.Services;

namespace Hotel.Droid.Activities
{
	[Activity(Label = "@string/app_name", ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class MealRequestItemDetailsActivity : AbstractActivity
	{
		private MealMenuItemFlatModel mealMenuItemModel;
		private IDisposable clickObservable;
		private IDisposable removeQuantityObservable;
		private IDisposable addQuantityObservable;
		private AppCompatImageView itemDetailsImageView;
		private TextView subTotalTextView;
		private TextView totalTextView;
		private TextView titleTextView;
		private TextView descriptionTextView;
		private TextView notAvailableTextView;
		private AppCompatImageView removeQuantityButton;
		private AppCompatImageView addQuantityButton;
		private Button basketButton;
		private TextInputEditText notesEditText;
		private int quantity;
		private AlertDialog dialog;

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

			int dimensionWidth = (new DisplayMetrics()).WidthPixels;
			int dimensionHeight = DroidUtils.GetPixelsFromDP(this, 200);

			_ = Task.Run(async () =>
			{
				try
				{
					await ImageService.Instance
						.LoadUrl(Urls.GetMealImageUrl(this.mealMenuItemModel.Image, dimensionWidth, dimensionHeight))
						.Success(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.MealRequest.ToString(), this.mealMenuItemModel.Image); })
						.Retry(3)
						.CacheKey(this.mealMenuItemModel.Image)
						.FadeAnimation(true)
						.IntoAsync(this.itemDetailsImageView);
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}
			});

			this.titleTextView = FindViewById<TextView>(Resource.Id.meal_request_item_details_title_text_view);
			this.descriptionTextView = FindViewById<TextView>(Resource.Id.meal_request_item_details_description_text_view);
			this.subTotalTextView = FindViewById<TextView>(Resource.Id.meal_request_item_details_sub_total_text_view);
			this.totalTextView = FindViewById<TextView>(Resource.Id.meal_request_item_details_total_text_view);
			this.notesEditText = FindViewById<TextInputEditText>(Resource.Id.meal_request_item_details_notes_edit_text);
			this.notAvailableTextView = FindViewById<TextView>(Resource.Id.meal_request_item_details_not_available_text_view);
			this.removeQuantityButton = FindViewById<AppCompatImageView>(Resource.Id.meal_request_item_details_image_view_remove);
			this.addQuantityButton = FindViewById<AppCompatImageView>(Resource.Id.meal_request_item_details_image_view_add);
			this.basketButton = FindViewById<Button>(Resource.Id.meal_request_item_details_add_to_basket_button);

			if (this.titleTextView == null || this.descriptionTextView == null ||
				this.subTotalTextView == null || this.totalTextView == null ||
				this.notesEditText == null || this.notAvailableTextView == null ||
				this.removeQuantityButton == null || this.addQuantityButton == null ||
				this.basketButton == null)
				return;

			this.titleTextView.Text = this.mealMenuItemModel.Title;
			this.descriptionTextView.Text = this.mealMenuItemModel.LongDescription;

			this.quantity = this.Intent?.GetIntExtra("Quantity", 1) ?? 1;
			this.mealMenuItemModel.Quantity = this.quantity;

			EvaluateTotals();

			if (this.mealMenuItemModel.IsAvailable)
			{
				this.notAvailableTextView.Visibility = ViewStates.Gone;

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

				clickObservable?.Dispose();
				clickObservable = Observable.FromEventPattern(
						handler => basketButton.Click += handler,
						handler => basketButton.Click -= handler)
					.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
					.SelectMany(x => x.Take(1))
					.Select(x => Observable.FromAsync(async () =>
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
				this.notAvailableTextView.Visibility = ViewStates.Visible;
				this.basketButton.Enabled = false;
			}

			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
				titleBarTextView.Text = GetString(Resource.String.MealMenu);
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
				if (this.dialog != null && this.dialog.IsShowing)
				{

				}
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
			else if (await ServicesProvider.Account.IsCurrentDateOutsizeReservationDates())
			{
				if (this.dialog != null && this.dialog.IsShowing)
				{

				}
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
					await Task.Factory.StartNew(action: async () =>
					{
						await ServicesProvider.FirebaseClient.Authorize();

						if (this.Application is HotelApplication hotelApplication &&
							(hotelApplication.IsAppInBackground || !(hotelApplication.GetCurrentActivity() is MealRequestItemDetailsActivity)))
						{
							return;
						}

						MainThread.BeginInvokeOnMainThread(() =>
						{
							if (ServicesProvider.FirebaseClient.User == null)
							{
								if (this.dialog != null && this.dialog.IsShowing)
								{

								}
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
			clickObservable?.Dispose();
			removeQuantityObservable?.Dispose();
			addQuantityObservable?.Dispose();
			this.itemDetailsImageView?.SetImageDrawable(null);
			try
			{
				ImageService.Instance.CancelWorkForView(this.itemDetailsImageView);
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