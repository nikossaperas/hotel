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
        public UILabel Label;

        public ParallaxHeader(UIImage image, RectangleF frame,string title = "") : base(frame)
        {
            this.ImageView = new UIImageView(new RectangleF(0, 0, frame.Width, frame.Height))
            {
                AutoresizingMask = UIViewAutoresizing.FlexibleHeight,
                ContentMode = UIViewContentMode.ScaleAspectFill,
                ClipsToBounds = true,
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
                this.Label.Frame = new RectangleF(0, 0, (float)this.Label.Frame.Width + 11 , (float)this.Label.Frame.Height + 11);                
                this.Label.Center = new CoreGraphics.CGPoint(frame.Width/2, frame.Height - (((float)this.Label.Frame.Height)));
            }            

            if (image != null)
                this.ImageView.Image = image;

        }

        public void Initialize(string imageName = null)
        {
            this.AutosizesSubviews = true;

            if (this.Label != null)
            {
                this.ImageView.AddSubview(this.Label);
                this.ImageView.BringSubviewToFront(this.Label);
            }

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
