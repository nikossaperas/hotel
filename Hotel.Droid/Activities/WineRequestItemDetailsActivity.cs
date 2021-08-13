using System;
using Android.OS;
using Android.Views;
using Android.Widget;
using Android.App;
using Android.Content.PM;
using Framework.Models;
using Hotel.Droid.Helpers;
using Hotel.Droid.Services;
using Framework.Helpers;
using Framework.Common;
using Xamarin.Essentials;
using System.Threading.Tasks;
using AndroidX.AppCompat.Widget;
using Google.Android.Material.FloatingActionButton;
using System.Linq;
using AndroidX.Core.Content;
using FFImageLoading;
using Android.Content;
using AndroidX.ConstraintLayout.Widget;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class WineRequestItemDetailsActivity : AbstractActivity
	{
		private string ProductId;
		private BarProduct BarProduct { get; set; }
		private AppCompatImageView ProductImageView { get; set; }
		private TextView ProductTitleTextView { get; set; }
		private TextView ProductDescriptionTextView { get; set; }
		private TextView ProductPriceTextView { get; set; }
		private AppCompatImageView AddQuantityImageView { get; set; }
		private AppCompatImageView RemoveQuantityImageView { get; set; }
		private TextView QuantityTextView { get; set; }
		private Button OKButton { get; set; }
		private ConstraintLayout BarBasketConstraintLayout { get; set; }
		private FloatingActionButton BasketButton { get; set; }
		private TextView BasketCountBadge { get; set; }
		private AlertDialog dialog;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_wine_request_item_details);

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

			this.ProductImageView = this.FindViewById<AppCompatImageView>(Resource.Id.activity_wine_request_item_details_imageview);
			this.ProductTitleTextView = this.FindViewById<TextView>(Resource.Id.activity_wine_request_item_details_title_textview);
			this.ProductDescriptionTextView = this.FindViewById<TextView>(Resource.Id.activity_wine_request_item_details_description_textview);
			this.ProductPriceTextView = this.FindViewById<TextView>(Resource.Id.activity_wine_request_item_details_price_textview);
			this.AddQuantityImageView = this.FindViewById<AppCompatImageView>(Resource.Id.activity_wine_request_item_details_add_image_view);
			this.QuantityTextView = this.FindViewById<TextView>(Resource.Id.activity_wine_request_item_details_quantity_textview);
			this.RemoveQuantityImageView = this.FindViewById<AppCompatImageView>(Resource.Id.activity_wine_request_item_details_remove_image_view);
			this.OKButton = this.FindViewById<Button>(Resource.Id.activity_wine_request_item_details_OK_button);
			this.BasketButton = this.FindViewById<FloatingActionButton>(Resource.Id.activity_wine_request_item_details_go_to_basket_fab);
			this.BasketCountBadge = this.FindViewById<TextView>(Resource.Id.activity_wine_request_item_details_fab_badge);
			this.BarBasketConstraintLayout = this.FindViewById<ConstraintLayout>(Resource.Id.activity_wine_request_item_details_fab_constraint);

			if (this.ProductImageView == null || this.ProductTitleTextView == null ||
			   this.ProductDescriptionTextView == null || this.ProductPriceTextView == null ||
			   this.AddQuantityImageView == null || this.QuantityTextView == null ||
			   this.RemoveQuantityImageView == null || this.OKButton == null || this.BasketButton == null || this.BasketCountBadge == null)
				return;

			this.ProductId = this.Intent?.GetStringExtra("BarProductId");
			if (string.IsNullOrEmpty(this.ProductId))
				Finish();

			this.BasketButton.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(),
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
			this.AddQuantityImageView.Click += AddQuantityImageView_Click;
			this.RemoveQuantityImageView.Click += RemoveQuantityImageView_Click;
			this.OKButton.Click += OKButton_Click;
			this.BasketButton.Click += BasketButton_Click;
		}

		private void BasketButton_Click(object sender, EventArgs e)
		{
			Intent wineRequestBasketActivity = new Intent(this, typeof(WineRequestBasketActivity));
			this.StartActivity(wineRequestBasketActivity);
		}

		private async void OKButton_Click(object sender, EventArgs e)
		{
			if (await IsVerifiedUser())
			{
				var barBasketProduct = new BarBasketProduct(this.BarProduct);
				barBasketProduct.Quantity = int.Parse(this.QuantityTextView.Text);
				ServicesProvider.WineRequestBasket.AddItemToBasket(barBasketProduct);
				Finish();
			}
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
					await Task.Run(action: async () =>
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
									this.dialog = UIHelper.GetAlert(this, "Wine Request", GetString(Resource.String.general_error));
									this.dialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), (IDialogInterfaceOnClickListener)null);
									this.dialog.SetCancelable(false);									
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

		private void RemoveQuantityImageView_Click(object sender, EventArgs e)
		{
			var newQuantity = int.Parse(this.QuantityTextView.Text) - 1;
			if (newQuantity <= 0)
				Finish();
			else
				this.QuantityTextView.Text = newQuantity.ToString();
		}

		private void AddQuantityImageView_Click(object sender, EventArgs e)
		{
			var newQuantity = int.Parse(this.QuantityTextView.Text) + 1;
			this.QuantityTextView.Text = newQuantity.ToString();
		}

		private void InitFlow()
		{
			if (ServicesProvider.WineRequestBasket.IsWineRequestCompleted)
				Finish();

			this.BarProduct = ServicesProvider.WineRequestBasket.GetMenuModel()?.ProductCategories?.SelectMany(c => c.Products)?.FirstOrDefault(p => p.Id == this.ProductId);

			if (this.BarProduct == null)
				Finish();

			var basketItems = ServicesProvider.WineRequestBasket.GetBasketCount();
			if (basketItems == default)
				this.BasketButton.Visibility = ViewStates.Gone;
			else
			{
				this.BasketButton.Visibility = ViewStates.Visible;
				this.BasketCountBadge.Text = basketItems.ToString();
			}

			this.ProductTitleTextView.Text = this.BarProduct.Title;
			this.ProductDescriptionTextView.Text = string.Empty;
			this.ProductPriceTextView.Text = $"{this.BarProduct.Price} €";

			int itemQuantity = ServicesProvider.WineRequestBasket.GetBasketItemQuantity(this.ProductId);
			this.QuantityTextView.Text = itemQuantity == default ? "1" : itemQuantity.ToString();

			var imagePixelsWidth = (int)(Resources.DisplayMetrics.WidthPixels * 0.4);
			var imagePixelsHeight = 0;

			if (!ServicesProvider.ImageKeysHolder.IsImageInCache($"{this.BarProduct.Image}_{imagePixelsWidth}_{imagePixelsHeight}", Enums.ImageType.BarProduct.ToString()))
				this.ProductImageView.SetImageDrawable(ContextCompat.GetDrawable(this.ProductImageView.Context, Resource.Drawable.wine_image_loading));
			else
				this.ProductImageView.SetImageDrawable(null);

			Task.Run(async () =>
			{
				var drawable = await ImageService.Instance
					 .LoadUrl(Urls.GetBarProductImageUrl(this.BarProduct.Image, imagePixelsWidth, imagePixelsHeight))
					 .DownSample(width: imagePixelsWidth)
					 .Retry(Constants.ImageRetryAttempts)
					 .AsBitmapDrawableAsync();

				if (drawable != null)
					ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.BarProduct.ToString(), $"{this.BarProduct.Image}_{imagePixelsWidth}_{imagePixelsHeight}");

				MainThread.BeginInvokeOnMainThread(() =>
				{
					if (!UIHelper.IsActivityVisible(this))
						return;

					this.ProductImageView.SetImageDrawable(drawable);
				});

			});

			ShowBasket();
		}

		private void ShowBasket()
		{
			if (ServicesProvider.WineRequestBasket.GetBasketCount() > 0)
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

		public void DisposeSubscriptions()
		{
			this.AddQuantityImageView.Click -= AddQuantityImageView_Click;
			this.RemoveQuantityImageView.Click -= RemoveQuantityImageView_Click;
			this.OKButton.Click -= OKButton_Click;
			this.BasketButton.Click -= BasketButton_Click;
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
			existingExtras.PutString("BarProductId", this.ProductId);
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
	}
}