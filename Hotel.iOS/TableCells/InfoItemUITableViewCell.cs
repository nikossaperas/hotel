using CoreGraphics;
using FFImageLoading;
using Framework.Common;
using Hotel.iOS.Helpers;
using System;
using UIKit;
using Framework.Models;
using Framework.Helpers;
using Xamarin.Essentials;
using System.Threading.Tasks;
using Microsoft.AppCenter.Crashes;
using IdGen;
using Hotel.iOS.Services;

namespace Hotel.iOS
{
    public partial class InfoItemUITableViewCell : AbstractTableViewCell
    {
        private bool CardViewMade { get; set; }
        private InformationItem InfoItem { get; set; }
        private UITapGestureRecognizer MoreLinkGestureRecognizer;
        private int? CellHeightinPixels { get; set; }

        public InfoItemUITableViewCell(IntPtr handle) : base(handle)
        {
        }

        public void MakeCardView()
        {
            if (this.CardViewMade)
                return;

            CardUIView.Layer.CornerRadius = 20.0f;
            CardUIView.Layer.ShadowColor = UIColor.Gray.CGColor;
            CardUIView.Layer.ShadowOffset = new CGSize(width: 0.0, height: 0.0);
            CardUIView.Layer.ShadowRadius = 12.0f;
            CardUIView.Layer.ShadowOpacity = 0.7f;

            CardViewContentUIView.Layer.CornerRadius = 20.0f;
            CardViewContentUIView.Layer.MasksToBounds = true;

            this.InfoItemUIImageView.ContentMode = UIViewContentMode.ScaleAspectFill;

            this.CardViewMade = true;
        }

        public override void BindSubscriptions()
        {
            this.ShareUIButton.TouchUpInside += ShareUIButton_TouchUpInside;

            if (!string.IsNullOrEmpty(this.InfoItem?.MoreUrl) && this.InfoItem.MoreUrl.StartsWith("+30"))
            {
                this.MoreLinkGestureRecognizer = new UITapGestureRecognizer(() =>
                {
                    UIApplication.SharedApplication.OpenUrl(Foundation.NSUrl.FromString($"telprompt://{this.InfoItem.MoreUrl}"));
                });

                this.MoreLinkUITextView.AddGestureRecognizer(this.MoreLinkGestureRecognizer);
            }

            base.BindSubscriptions();
        }

        private async void ShareUIButton_TouchUpInside(object sender, EventArgs e)
        {
            await Share.RequestAsync(new ShareTextRequest
            {
                Uri = this.InfoItem.MoreUrl,
                Title = this.InfoItem.Title
            });
        }

        public void UpdateContent(InformationItem infoItem)
        {
            this.InfoItem = infoItem;

            this.InfoItemTitleUILabel.Text = this.InfoItem.Title;
            this.InfoItemContentUILabel.Text = this.InfoItem.Text;

            if (string.IsNullOrEmpty(this.InfoItem.MoreUrl))
                this.MoreLinkUITextView.Hidden = true;
            else if (this.InfoItem.MoreUrl.StartsWith("+30"))
            {
                this.MoreLinkUITextView.Hidden = false;
                this.MoreLinkUITextView.Text = "More";
            }
            else
            {
                this.MoreLinkUITextView.Hidden = false;
                this.MoreLinkUITextView.AttributedText = UIHelpers.GetHTMLHyperLinkAttributedText("More", this.InfoItem.MoreUrl);
            }

            if (CellHeightinPixels == null)
                CellHeightinPixels = UIHelpers.GetPixelsFromPoints((int)this.InfoItemUIImageView.Frame.Size.Height);

            this.InfoItemUIImageView.Image = null;
            SetLoadingImage();
            SetImage(this.InfoItem.ImageName, this.InfoItem.Id);
        }

        private void SetLoadingImage()
        {
            try
            {
                int height = UIHelpers.GetStandardImageHalfHeightPixels();

                //If the image is in cache do not add the Loading Image
                if (ServicesProvider.ImageKeysHolder.IsImageInCache(this.InfoItem.ImageName, Enums.ImageType.Info.ToString()))
                    return;

                if (!ServicesProvider.ImageKeysHolder.IsImageInCache($"ImageLoading_{default(int)}_{height}", Enums.ImageType.Common.ToString()))
                {
                    UIHelpers.PreloadRequiredImage("ImageLoading", default(int), height);
                    return;
                }
                else
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (this.InfoItemUILoadingImageView == null)
                            return;

                       // ImageService.Instance
                       //.LoadUrl(Urls.GetGifImageUrl("ImageLoading", default(int), height))
                       //.CacheKey($"ImageLoading_{default(int)}_{height}")
                       //.DownSample(default(int), height)
                       //.Retry(Constants.ImageRetryAttempts).Into(this.InfoItemUILoadingImageView);

                    });
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private void SetImage(string imageName, int id)
        {
            Task.Run(async () =>
            {
                try
                {
                    int infoItemId = id;

                    FFImageLoading.Work.TaskParameter getImageTask = ImageService.Instance
                   .LoadUrl(Urls.GetInfoItemImageUrl(imageName))
                   .DownSample(0, (int)CellHeightinPixels)
                   .Retry(Constants.ImageRetryAttempts)
                   .Success(() => {
                       Task.Run(() => {
                           ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.Info.ToString(), this.InfoItem.ImageName);
                       });
                   });

                    UIImage uiImage = null; //await getImageTask.AsUIImageAsync();

                    if (this.InfoItem == null || this.InfoItem.Id != infoItemId)
                        return;

                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        if (this.InfoItemUIImageView == null)
                            return;

                        this.InfoItemUIImageView.Image = uiImage;

                    });

                    //await MainThread.InvokeOnMainThreadAsync(() =>
                    //{
                    //    if (this.InfoItemUILoadingImageView == null)
                    //        return;

                    //    this.InfoItemUILoadingImageView.Image = null;

                    //});
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            });
        }

        public override void DisposeSubscriptions()
        {
            this.ShareUIButton.TouchUpInside -= ShareUIButton_TouchUpInside;
            if (this.MoreLinkGestureRecognizer != null)
                this.MoreLinkUITextView.RemoveGestureRecognizer(this.MoreLinkGestureRecognizer);

            this.InfoItem = null;
            this.MoreLinkGestureRecognizer = null;

            base.DisposeSubscriptions();
        }
    }
}