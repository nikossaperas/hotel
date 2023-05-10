using System;
using System.Linq;
using System.Reactive.Linq;
using System.Threading.Tasks;
//using FFImageLoading;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Helpers;
using Hotel.iOS.Services;
using Microsoft.AppCenter.Crashes;
using Microsoft.Maui.ApplicationModel;
using UIKit;
using static Hotel.iOS.Helpers.NativeDisposer;

namespace Hotel.iOS
{
    public partial class BreakfastRequestBasketItemTableViewCell : AbstractTableViewCell, ISpecialDisposable
    {
        private string ItemId { get; set; }
        private ClickRegulator RemoveButtonClickRegulator { get; set; }

        public BreakfastRequestBasketItemTableViewCell(IntPtr handle) : base(handle)
        {

        }

        public void MakeLayout()
        {
            //Make the Button round
            this.ItemImageView.Layer.CornerRadius = this.ItemImageView.Frame.Size.Height / 2;
            this.ItemImageView.Layer.MasksToBounds = false;
            this.ItemImageView.ClipsToBounds = true;
        }

        public void UpdateContent(BreakfastMenuItemFlatModel item)
        {
            this.ItemId = item.Id;
            this.ItemQuantityLabel.Text = $"{item.Quantity} x";
            this.ItemTitleLabel.Text = item.Title;

            if (!item.IsAvailable)
            {
                this.ItemTitleLabel.TextColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(190f, 204f, 219f));
                this.ItemRemoveButton.SetTitle("Remove (Unavailable)", UIControlState.Normal);
            }
            else
            {
                this.ItemTitleLabel.TextColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f));
                this.ItemRemoveButton.SetTitle("Remove", UIControlState.Normal);
            }

            this.ItemRemoveButton.Tag = ServicesProvider.BreakfastRequestBasket.GetBasketItems().FindIndex(i => i.Id == item.Id);

            SetImage(item.Image, item.Id, item.IsAvailable);
        }

        private void SetImage(string imageName, string id, bool isAvailable)
        {
            int heightPixelsSize = UIHelpers.GetPixelsFromPoints(UIHelpers.GetBreakfastImageHeight());

            try
            {
                //FFImageLoading.Work.TaskParameter getImageTask = ImageService.Instance
                // .LoadUrl(Urls.GetBreakfastImageUrl(imageName, 0, heightPixelsSize))
                // .DownSample(0, heightPixelsSize)
                // .Retry(Constants.ImageRetryAttempts);

                ImageCaching.Nuke.ImagePipeline.Shared.LoadImageWithUrl(NSUrl.FromString(Urls.GetBreakfastImageUrl(imageName, 0, heightPixelsSize)), (image, somestring) =>
                {
                    if (this.ItemId != id)
                        return;

                    if (this.ItemImageView == null)
                        return;

                    if (!isAvailable)
                    {
                        Task.Run(() =>
                        {
                            image = image.Grayscale();
                            MainThread.BeginInvokeOnMainThread(() =>
                            {
                                this.ItemImageView.Image = image;
                                this.ItemImageView.ContentMode = UIViewContentMode.ScaleAspectFill;
                            });
                        });
                    }
                    else
                    {
                        this.ItemImageView.Image = image;
                        this.ItemImageView.ContentMode = UIViewContentMode.ScaleAspectFill;
                    }
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public override void BindSubscriptions()
        {
            this.RemoveButtonClickRegulator = new ClickRegulator();

            this.ItemRemoveButton.TouchUpInside += ItemRemoveButton_TouchUpInside;
        }

        private void ItemRemoveButton_TouchUpInside(object sender, EventArgs e)
        {
            try
            {
                if (this.RemoveButtonClickRegulator.GetAndSet(nameof(ItemRemoveButton_TouchUpInside)))
                    return;

                int? index = (int?)(sender as UIButton)?.Tag;

                if (index != null && ServicesProvider.BreakfastRequestBasket.GetBasketItems().ElementAtOrDefault((int)index) is BreakfastMenuItemFlatModel itemToRemove)
                {
                    ServicesProvider.BreakfastRequestBasket.RemoveItemFromBasket(itemToRemove.Id);
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
            finally
            {
                this.RemoveButtonClickRegulator?.Reset(nameof(ItemRemoveButton_TouchUpInside));
            }
        }

        public override void DisposeSubscriptions()
        {
            this.ItemRemoveButton.TouchUpInside -= ItemRemoveButton_TouchUpInside;
        }

        public void SpecialDispose()
        {
            this.ItemRemoveButton?.Dispose();
            this.ItemRemoveButton = null;

            this.ItemImageView?.Dispose();
            this.ItemImageView = null;

            this.ItemQuantityLabel?.Dispose();
            this.ItemQuantityLabel = null;

            this.ItemTitleLabel?.Dispose();
            this.ItemTitleLabel = null;
        }
    }
}
