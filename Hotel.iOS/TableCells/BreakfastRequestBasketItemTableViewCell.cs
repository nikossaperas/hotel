using System;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using FFImageLoading;
//using FFImageLoading.Transformations;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Helpers;
using Microsoft.AppCenter.Crashes;
using UIKit;
using Xamarin.Essentials;

namespace Hotel.iOS
{
    public partial class BreakfastRequestBasketItemTableViewCell : AbstractTableViewCell
    {
        private string ItemId { get; set; }
        private IDisposable RemoveItemClickObservable { get; set; }

        public BreakfastRequestBasketItemTableViewCell(IntPtr handle) : base(handle)
        {

        }

        public void MakeLayout()
        {
            //Make the Button round
            this.ItemImageView.Layer.CornerRadius = this.ItemImageView.Frame.Size.Height/2;
            this.ItemImageView.Layer.MasksToBounds = false;
            this.ItemImageView.ClipsToBounds = true;
        }

        public void UpdateContent(BreakfastMenuItemFlatModel item)
        {
            this.ItemId = item.Id;
            this.ItemQuantityLabel.Text = $"{item.Quantity} x";
            this.ItemTitleLabel.Text = item.Title;

            this.ItemRemoveButton.Tag = ServicesProvider.BreakfastRequestBasket.GetBasketItems().IndexOf(item);

            SetImage(item.Image, item.Id, item.IsAvailable);
        }

        private void SetImage(string imageName, string id, bool isAvailable)
        {
            Task.Run(async () =>
            {
                try
                {
                    FFImageLoading.Work.TaskParameter getImageTask = ImageService.Instance
                     .LoadUrl(Urls.GetBreakfastImageUrl(imageName))
                     .Retry(3);

                    if (!isAvailable)
                    {
                        //getImageTask.Transform(new GrayscaleTransformation());
                    }

                    UIImage uiImageOne = await getImageTask.AsUIImageAsync();

                    if (this.ItemId != id)
                        return;

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        this.ItemImageView.Image = uiImageOne;
                        this.ItemImageView.ContentMode = UIViewContentMode.ScaleAspectFill;
                    });
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            });
        }

        public override void BindSubscriptions()
        {
            this.RemoveItemClickObservable = RemoveItemClickObservable ?? Observable.FromEventPattern(
               handler => this.ItemRemoveButton.TouchUpInside += handler,
               handler => this.ItemRemoveButton.TouchUpInside -= handler)
           .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsNormalDuration)))
           .SelectMany(x => x.Take(1))
           .SubscribeOn(TaskPoolScheduler.Default)
           .ObserveOn(SynchronizationContext.Current)
           .Subscribe(onNext: (obj) =>
           {
               int? index = (int?)(obj.Sender as UIButton)?.Tag;

               if (index != null && ServicesProvider.BreakfastRequestBasket.GetBasketItems().ElementAtOrDefault((int)index) is BreakfastMenuItemFlatModel itemToRemove)
               {
                   ServicesProvider.BreakfastRequestBasket.RemoveItemFromBasket(itemToRemove.Id);
               }
           });
        }

        public override void DisposeSubscriptions()
        {
            this.RemoveItemClickObservable?.Dispose();
            this.RemoveItemClickObservable = null;
        }       
    }
}
