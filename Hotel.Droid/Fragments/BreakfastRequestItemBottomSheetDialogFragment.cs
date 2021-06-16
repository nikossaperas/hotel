using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using Google.Android.Material.BottomSheet;
using System;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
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
		private IDisposable CloseClickObservable { get; set; }
		private IDisposable AddClickObservable { get; set; }
		private IDisposable RemoveClickObservable { get; set; }
		private IDisposable AddtoBasketClickObservable { get; set; }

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
			this.CloseClickObservable?.Dispose();
			this.CloseClickObservable = Observable.FromEventPattern(
					handler => this.CloseButton.Click += handler,
					handler => this.CloseButton.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					this.Dismiss();
				});

			//Add Button
			this.AddClickObservable?.Dispose();
			this.AddClickObservable = Observable.FromEventPattern(
					handler => this.AddImageView.Click += handler,
					handler => this.AddImageView.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsNormalDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					int currentCount = int.Parse(this.ItemCountTextView.Text);
					this.AddToBasketButton.Text = this.GetString(Resource.String.AddToMyBreakfast);
					this.ItemCountTextView.Text = (++currentCount).ToString();
				});

			//Remove Button
			this.RemoveClickObservable?.Dispose();
			this.RemoveClickObservable = Observable.FromEventPattern(
					handler => this.RemoveImageView.Click += handler,
					handler => this.RemoveImageView.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsNormalDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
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
				});

			//Add to Bsasket Button
			this.AddtoBasketClickObservable?.Dispose();
			this.AddtoBasketClickObservable = Observable.FromEventPattern(
					handler => this.AddToBasketButton.Click += handler,
					handler => this.AddToBasketButton.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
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
				});
		}

		private void DisposeSubscriptions()
		{
			ImageService.Instance.CancelWorkForView(this.ItemImageView);
			this.ItemImageView.SetImageDrawable(null);
			this.CloseClickObservable?.Dispose();
			this.AddClickObservable?.Dispose();
			this.RemoveClickObservable?.Dispose();
			this.AddtoBasketClickObservable?.Dispose();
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