using System;
using System.Drawing;
using System.Threading.Tasks;
using Framework.Common;
using Framework.Helpers;
using Hotel.iOS.Helpers;
using Hotel.iOS.Services;
using Microsoft.AppCenter.Crashes;
using Microsoft.Maui.ApplicationModel;
using UIKit;

namespace Hotel.iOS.CustomViews
{
    public class ParallaxHeader : UIScrollView
    {
        public UIImageView ImageView;
        public UIImageView LoadingImageView;
        public UILabel Label;
        private string ImageName;

        public ParallaxHeader(UIImage image, RectangleF frame, string title = "") : base(frame)
        {
            this.ImageView = new UIImageView(new RectangleF(0, 0, frame.Width, frame.Height))
            {
                AutoresizingMask = UIViewAutoresizing.FlexibleHeight,
                ContentMode = UIViewContentMode.ScaleAspectFill,
                ClipsToBounds = true,
                BackgroundColor = UIColor.Clear,
                TintColor = UIColor.Clear
            };

            if (!string.IsNullOrEmpty(title))
            {
                this.Label = new UILabel(new RectangleF(0, 0, 0, 0));
                this.Label.TextAlignment = UITextAlignment.Center;
                this.Label.Font = UIFont.SystemFontOfSize(17);
                this.Label.Text = title;
                this.Label.TextColor = UIColor.Black;
                this.Label.BackgroundColor = UIColor.White;
                this.Label.SizeToFit();
                this.Label.Layer.CornerRadius = 4;
                this.Label.Layer.MasksToBounds = true;
                this.Label.Frame = new RectangleF(0, 0, (float)this.Label.Frame.Width + 11, (float)this.Label.Frame.Height + 11);
                this.Label.Center = new CoreGraphics.CGPoint(frame.Width / 2, frame.Height - (((float)this.Label.Frame.Height)));
            }

            if (image != null)
                this.ImageView.Image = image;
            else
            {
                this.LoadingImageView = new UIImageView(new RectangleF(0, 0, frame.Width, frame.Height))
                {
                    AutoresizingMask = UIViewAutoresizing.FlexibleHeight,
                    ContentMode = UIViewContentMode.ScaleAspectFill,
                    ClipsToBounds = true,
                    BackgroundColor = UIColor.Clear,
                    TintColor = UIColor.Clear
                };
            }
        }

        public void Initialize(string imageName = null)
        {
            this.ImageName = imageName;
            this.AutosizesSubviews = true;

            if (this.Label != null)
            {
                this.ImageView.AddSubview(this.Label);
                this.ImageView.BringSubviewToFront(this.Label);
            }

            this.AddSubview(this.ImageView);

            if (this.LoadingImageView != null)
            {
                this.AddSubview(this.LoadingImageView);
                this.BringSubviewToFront(this.ImageView);
            }

            SetLoadingImage(imageName);
            SetImage(imageName);
        }

        private void SetLoadingImage(string imageName)
        {
            try
            {
                if (string.IsNullOrEmpty(imageName) || this.LoadingImageView == null)
                    return;

                int height = UIHelpers.GetStandardImageHalfHeightPixels();

                //If the image is in cache do not add the Loading Image
                if (ServicesProvider.ImageKeysHolder.IsImageInCache(imageName, Enums.ImageType.ThingsToDo.ToString()))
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
                        if (this.LoadingImageView == null)
                            return;

                        // ImageService.Instance
                        //.LoadUrl(Urls.GetGifImageUrl("ImageLoading", default(int), height))
                        //.CacheKey($"ImageLoading_{default(int)}_{height}")
                        //.DownSample(default(int), height)
                        //.Retry(Constants.ImageRetryAttempts)
                        //.Into(this.LoadingImageView);
                    });
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private void SetImage(string imageName)
        {
            try
            {
                int downSampleWidth = (int)UIScreen.MainScreen.Bounds.Size.Width;

                string thingsToDoImageName = imageName;

                if (string.IsNullOrEmpty(thingsToDoImageName) || this.ImageView == null)
                    return;

                //FFImageLoading.Work.TaskParameter getImageTask = ImageService.Instance.LoadUrl(UIHelpers.GetThingsToDoItemsImage(thingsToDoImageName))
                //.DownSampleInDip(width: downSampleWidth)
                //.Retry(Constants.ImageRetryAttempts)
                //.Success(() => {
                //    Task.Run(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.ThingsToDo.ToString(), thingsToDoImageName); });
                //});

                //UIImage uiImage = null;//await getImageTask.AsUIImageAsync();

                string imageUrl = UIHelpers.GetThingsToDoItemsImage(thingsToDoImageName);

                //https://settlecode.com/nuke-simple-and-efficient-way-to-download-and-display-images-in-your-app/
                ImageCaching.Nuke.ImagePipeline.Shared.LoadImageWithUrl(NSUrl.FromString(imageUrl), (image, somestring) =>
                {
                    if (image != null)
                        Task.Run(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.ThingsToDo.ToString(), thingsToDoImageName); });

                    if (this.ImageView == null || this.ImageName != thingsToDoImageName)
                        return;

                    this.ImageView.Image = image;
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }
    }
}
