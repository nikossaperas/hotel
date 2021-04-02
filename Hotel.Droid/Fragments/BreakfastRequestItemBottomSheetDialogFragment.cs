using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using Google.Android.Material.BottomSheet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Text;
using System.Threading;
using Framework.Common;

namespace Hotel.Droid.Fragments
{
	public class BreakfastRequestItemBottomSheetDialogFragment : BottomSheetDialogFragment
	{
		private Button CloseButton { get; set; }
		private AppCompatImageView ItemImageView { get; set; }
		private AppCompatImageView RemoveImageView { get; set; }
		private AppCompatImageView AddImageView { get; set; }
		private IDisposable CloseClickObservable { get; set; }
		private string CategoryItem {get;set;}

		public BreakfastRequestItemBottomSheetDialogFragment(string categoryItem)
		{
			this.CategoryItem = categoryItem;
		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.dialog_fragment_breakfast_request_item, container, false);
		}

		private void Init()
		{
			this.CloseButton = this.View.FindViewById<Button>(Resource.Id.dialog_fragment_breakfast_request_close_button);
			this.ItemImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.dialog_fragment_breakfast_request_item_image_view);
			this.RemoveImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.dialog_fragment_breakfast_request_item_details_image_view_remove);
			this.AddImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.dialog_fragment_breakfast_request_item_details_image_view_add);

			if (this.CloseButton == null || this.ItemImageView == null || this.RemoveImageView == null || this.AddImageView == null)
				return;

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
					DisposeSubscriptions();
					this.Dismiss();
				});
		}

		private void DisposeSubscriptions()
		{
			this.CloseClickObservable?.Dispose();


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