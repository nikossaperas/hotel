using System;
using System.Threading.Tasks;
//using FFImageLoading;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Helpers;
using Hotel.iOS.Interfaces;
using Microsoft.AppCenter.Crashes;
using Microsoft.Maui.ApplicationModel;
using UIKit;
using static Hotel.iOS.Helpers.NativeDisposer;

namespace Hotel.iOS
{
    public partial class BreakfastRequestCategoryItemsTableViewCell : AbstractTableViewCell, ISpecialDisposable
    {
        private UITapGestureRecognizer FirstItemGestureRecognizer { get; set; }
        private UITapGestureRecognizer SecondItemGestureRecognizer { get; set; }
        private IOnClickListener ClickListener { get; set; }
        private string FirstItemId { get; set; }
        private string SecondItemId { get; set; }

        public BreakfastRequestCategoryItemsTableViewCell(IntPtr handle) : base(handle)
        {

        }

        public void MakeLayout()
        {
            //Making the Buttons round
            this.FirstImageView.Layer.CornerRadius = this.FirstImageView.Frame.Size.Height / 2;
            this.FirstImageView.Layer.MasksToBounds = false;
            this.FirstImageView.ClipsToBounds = true;
            this.SecondImageView.Layer.CornerRadius = this.SecondImageView.Frame.Size.Height / 2;
            this.SecondImageView.Layer.MasksToBounds = false;
            this.SecondImageView.ClipsToBounds = true;
        }

        public void UpdateContent(BreakfastMenuItemFlatModel firstCategoryItem, BreakfastMenuItemFlatModel secondCategoryItem)
        {
            if (firstCategoryItem != null)
            {
                this.FirstItemId = firstCategoryItem.Id;
                this.FirstLabel.Text = firstCategoryItem.Title;
                this.FirstLabel.TextColor = firstCategoryItem.IsAvailable ? UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f)) : UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(190f, 204f, 219f));
                this.FirstImageView.Image = null;
                SetImageOne(firstCategoryItem.Image, firstCategoryItem.Id, firstCategoryItem.IsAvailable);
            }
            else
            {
                this.FirstItemId = null;
                this.FirstLabel.Text = string.Empty;
                this.FirstImageView.Image = null;
            }

            if (secondCategoryItem != null)
            {
                this.SecondItemId = secondCategoryItem.Id;
                this.SecondLabel.Text = secondCategoryItem.Title;
                this.SecondLabel.TextColor = secondCategoryItem.IsAvailable ? UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f)) : UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(190f, 204f, 219f)); ;
                this.SecondImageView.Image = null;
                SetImageTwo(secondCategoryItem.Image, secondCategoryItem.Id, secondCategoryItem.IsAvailable);
            }
            else
            {
                this.SecondItemId = null;
                this.SecondLabel.Text = string.Empty;
                this.SecondImageView.Image = null;
            }
        }

        private void SetImageOne(string imageName, string id, bool isAvailable)
        {
            int heightPixelsSize = UIHelpers.GetPixelsFromPoints(UIHelpers.GetBreakfastImageHeight());

            try
            {
                if (string.IsNullOrEmpty(imageName))
                    return;

                //FFImageLoading.Work.TaskParameter getImageTask = ImageService.Instance
                // .LoadUrl(Urls.GetBreakfastImageUrl(imageName, 0, heightPixelsSize))
                // .DownSample(0, heightPixelsSize)
                // .Retry(Constants.ImageRetryAttempts);

                ImageCaching.Nuke.ImagePipeline.Shared.LoadImageWithUrl(NSUrl.FromString(Urls.GetBreakfastImageUrl(imageName, 0, heightPixelsSize)), (image, somestring) =>
                {
                    if (!isAvailable)
                    {
                        Task.Run(() =>
                        {
                            image = image.Grayscale();
                            MainThread.BeginInvokeOnMainThread(() =>
                            {
                                if (this.FirstItemId != id)
                                    return;

                                if (!this.FirstImageView.IsDisposedOrNull())
                                {
                                    this.FirstImageView.Image = image;
                                    this.FirstImageView.ContentMode = UIViewContentMode.ScaleAspectFill;
                                }
                            });
                        });
                    }
                    else
                    {
                        if (this.FirstItemId != id)
                            return;

                        if (!this.FirstImageView.IsDisposedOrNull())
                        {
                            this.FirstImageView.Image = image;
                            this.FirstImageView.ContentMode = UIViewContentMode.ScaleAspectFill;
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }

        }

        private void SetImageTwo(string imageName, string id, bool isAvailable)
        {
            int heightPixelsSize = UIHelpers.GetPixelsFromPoints(UIHelpers.GetBreakfastImageHeight());

            try
            {
                if (string.IsNullOrEmpty(imageName))
                    return;

                //FFImageLoading.Work.TaskParameter getImageTask = ImageService.Instance
                //     .LoadUrl(Urls.GetBreakfastImageUrl(imageName, 0, heightPixelsSize))
                //     .DownSample(0, heightPixelsSize)
                //     .Retry(Constants.ImageRetryAttempts);

                ImageCaching.Nuke.ImagePipeline.Shared.LoadImageWithUrl(NSUrl.FromString(Urls.GetBreakfastImageUrl(imageName, 0, heightPixelsSize)), (image, somestring) =>
                {
                    if (!isAvailable)
                    {
                        Task.Run(() =>
                        {
                            image = image.Grayscale();
                            MainThread.BeginInvokeOnMainThread(() =>
                            {
                                if (this.SecondItemId != id)
                                    return;

                                if (!this.SecondImageView.IsDisposedOrNull())
                                {
                                    this.SecondImageView.Image = image;
                                    this.SecondImageView.ContentMode = UIViewContentMode.ScaleAspectFill;
                                }
                            });

                        });
                    }
                    else
                    {
                        if (this.SecondItemId != id)
                            return;

                        if (!this.SecondImageView.IsDisposedOrNull())
                        {
                            this.SecondImageView.Image = image;
                            this.SecondImageView.ContentMode = UIViewContentMode.ScaleAspectFill;
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public void SetClickListener(IOnClickListener clickListener)
        {
            this.ClickListener = this.ClickListener ?? clickListener;
        }

        public override void BindSubscriptions()
        {
            this.FirstItemGestureRecognizer = new UITapGestureRecognizer(() =>
            {
                this.ClickListener?.OnClick(this.FirstItemId);
            });
            this.FirstStackView.AddGestureRecognizer(this.FirstItemGestureRecognizer);


            this.SecondItemGestureRecognizer = new UITapGestureRecognizer(() =>
            {
                this.ClickListener?.OnClick(this.SecondItemId);
            });
            this.SecondStackView.AddGestureRecognizer(this.SecondItemGestureRecognizer);

            base.BindSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            if (this.FirstItemGestureRecognizer != null)
                this.FirstStackView?.RemoveGestureRecognizer(this.FirstItemGestureRecognizer);

            if (this.SecondItemGestureRecognizer != null)
                this.SecondStackView?.RemoveGestureRecognizer(this.SecondItemGestureRecognizer);

            this.FirstImageView.Image = null;
            this.SecondImageView.Image = null;

            //ImageService.Instance.CancelWorkForView(this.FirstImageView);
            //ImageService.Instance.CancelWorkForView(this.SecondImageView);

            this.ClickListener = null;
            base.DisposeSubscriptions();
        }

        public void SpecialDispose()
        {
            FirstLabel?.Dispose();
            FirstLabel = null;

            FirstImageView?.Dispose();
            FirstImageView = null;

            FirstStackView?.Dispose();
            FirstStackView = null;

            SecondLabel?.Dispose();
            SecondLabel = null;

            SecondImageView?.Dispose();
            SecondImageView = null;

            SecondStackView?.Dispose();
            SecondStackView = null;
        }
    }
}
