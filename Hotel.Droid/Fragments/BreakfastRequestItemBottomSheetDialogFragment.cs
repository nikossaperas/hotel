using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using Google.Android.Material.BottomSheet;
using System;
using System.Linq;
using System.Reactive.Linq;
using Framework.Common;
using Hotel.Droid.Services;
using System.Threading.Tasks;
using FFImageLoading;
using Microsoft.AppCenter.Crashes;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.Helpers;

namespace Hotel.Droid.Fragments
{
	public class BreakfastRequestItemBottomSheetDialogFragment : BottomSheetDialogFragment
	{
		private ImageButton CloseButton { get; set; }
		private AppCompatImageView ItemImageView { get; set; }
		private AppCompatImageView RemoveImageView { get; set; }
		private AppCompatImageView AddImageView { get; set; }
		private TextView ItemCountTextView { get; set; }
		private TextView ItemTitleTextView { get; set; }
		private Button AddToBasketButton { get; set; }

		private string ItemId { get; set; }

		public BreakfastRequestItemBottomSheetDialogFragment(string itemId)
		{
			this.ItemId = itemId;
		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.dialog_fragment_breakfast_request_item, container, false);
		}

		private void Init()
		{
			this.CloseButton = this.View.FindViewById<ImageButton>(Resource.Id.dialog_fragment_breakfast_request_close_button);
			this.ItemImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.dialog_fragment_breakfast_request_item_image_view);
			this.RemoveImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.dialog_fragment_breakfast_request_item_details_image_view_remove);
			this.AddImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.dialog_fragment_breakfast_request_item_details_image_view_add);
			this.ItemCountTextView = this.View.FindViewById<TextView>(Resource.Id.dialog_fragment_breakfast_request_item_count);
			this.AddToBasketButton = this.View.FindViewById<Button>(Resource.Id.dialog_fragment_breakfast_request_add_to_basket_button);
			this.ItemTitleTextView = this.View.FindViewById<TextView>(Resource.Id.dialog_fragment_breakfast_request_item_title);

			if (this.CloseButton == null || this.ItemImageView == null || this.RemoveImageView == null ||
				this.AddImageView == null || this.ItemCountTextView == null || this.AddToBasketButton == null ||
				this.ItemTitleTextView == null)
				return;

			//Make dialog transparent
			(this.View?.Parent as View)?.SetBackgroundColor(Android.Graphics.Color.Transparent);

			int itemCount = ServicesProvider.BreakfastRequestBasket.GetBasketItems().FirstOrDefault(i => i.Id == this.ItemId)?.Quantity ?? 0;
			this.ItemCountTextView.Text = itemCount == 0 ? "1" : itemCount.ToString();

			BreakfastMenuItemFlatModel item = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu().FirstOrDefault(i => i.Id == this.ItemId);

			if (item == null)
				this.Dismiss();

			this.ItemTitleTextView.Text = item.Title;

			SetImage(item.Image);

			BindSubscriptions();
		}

		private void SetImage(string imageName)
		{
			if (string.IsNullOrEmpty(imageName))
				return;

			Task.Run(async () =>
			{
				try
				{
					var imagePixelsWidth = DroidUtils.GetPixelsFromDP(this.ItemImageView.Context, 132);
					var imagePixelsHeight = imagePixelsWidth;

					await ImageService.Instance
						.LoadUrl(Urls.GetBreakfastImageUrl(imageName, imagePixelsWidth, imagePixelsHeight))
						.DownSample(imagePixelsWidth, imagePixelsHeight)
						.Retry(Constants.ImageRetryAttempts)
						.FadeAnimation(true)
						.IntoAsync(this.ItemImageView);
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}
			});
		}

		private void BindSubscriptions()
		{
			//Close Button
			this.CloseButton.Click += CloseButton_Click;
			//Add Button			
			this.AddImageView.Click += AddImageView_Click;
			//Remove Button
			this.RemoveImageView.Click += RemoveImageView_Click;
			//Add to Bsasket Button
			this.AddToBasketButton.Click += AddToBasketButton_Click;
		}

		private void AddToBasketButton_Click(object sender, EventArgs e)
		{
			int newItemQuantity = int.Parse(this.ItemCountTextView.Text);

			if (newItemQuantity == 0)
			{
				ServicesProvider.BreakfastRequestBasket.RemoveItemFromBasket(this.ItemId);
			}
			else
			{
				BreakfastMenuItemFlatModel item = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu().FirstOrDefault(i => i.Id == this.ItemId)?.GetCopy();
				item.Quantity = newItemQuantity;
				ServicesProvider.BreakfastRequestBasket.SetItemToBasket(item);
			}

			this.Dismiss();
		}

		private void RemoveImageView_Click(object sender, EventArgs e)
		{
			int currentCount = int.Parse(this.ItemCountTextView.Text);
			int newCount = currentCount - 1;
			if (newCount < 0)
			{ }
			else if (newCount == 0)
			{
				this.ItemCountTextView.Text = newCount.ToString();
				this.AddToBasketButton.Text = this.GetString(Resource.String.RemoveFromMyBreakfast);
			}
			else
			{
				this.ItemCountTextView.Text = (--currentCount).ToString();
			}
		}

		private void AddImageView_Click(object sender, EventArgs e)
		{
			int currentCount = int.Parse(this.ItemCountTextView.Text);
			this.AddToBasketButton.Text = this.GetString(Resource.String.AddToMyBreakfast);
			this.ItemCountTextView.Text = (++currentCount).ToString();
		}

		private void CloseButton_Click(object sender, EventArgs e)
		{
			this.Dismiss();
		}

		private void DisposeSubscriptions()
		{
			ImageService.Instance.CancelWorkForView(this.ItemImageView);
			this.ItemImageView.SetImageDrawable(null);

			this.CloseButton.Click -= CloseButton_Click;
			this.AddImageView.Click -= AddImageView_Click;
			this.RemoveImageView.Click -= RemoveImageView_Click;
			this.AddToBasketButton.Click -= AddToBasketButton_Click;
		}

		public override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}
	}
}