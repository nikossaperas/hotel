using System.Drawing;
using FFImageLoading;
using Framework.Common;
using Hotel.iOS.Helpers;
using UIKit;

namespace Hotel.iOS.CustomViews
{
    public class ParallaxHeader : UIScrollView
    {
        public UIImageView ImageView;

        public ParallaxHeader(UIImage image, RectangleF frame) : base(frame)
        {
            this.ImageView = new UIImageView(new RectangleF(0, 0, frame.Width, frame.Height))
            {
                AutoresizingMask = UIViewAutoresizing.FlexibleHeight,
                ContentMode = UIViewContentMode.ScaleAspectFill,
                ClipsToBounds = true,
            };

            if (image != null)
                this.ImageView.Image = image;

        }

        public void Initialize(string imageName = null)
        {
            this.AutosizesSubviews = true;
            this.AddSubview(this.ImageView);

            if (!string.IsNullOrEmpty(imageName))
            {
                ImageService.Instance.LoadUrl(UIHelpers.GetThingsToDoItemsImage(imageName))
                .LoadingPlaceholder("Loading", FFImageLoading.Work.ImageSource.ApplicationBundle)
                .DownSampleInDip(width: (int)UIScreen.MainScreen.Bounds.Size.Width)
                .Retry(Constants.ImageRetryAttempts)
                .FadeAnimation(true)

                .Into(this.ImageView);
            }
        }
    }
}
