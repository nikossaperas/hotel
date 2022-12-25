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

namespace Hotel.iOS
{
    public partial class InfoItemUITableViewCell : AbstractTableViewCell
    {
        private bool CardViewMade { get; set; }
        private InformationItem InfoItem { get; set; }
        private UITapGestureRecognizer MoreLinkGestureRecognizer;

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

            SetImage(this.InfoItem.ImageName, this.InfoItem.Id);
        }

        private void SetImage(string imageName, int id)
        {
            int heightinPixels = UIHelpers.GetPixelsFromPoints((int)this.InfoItemUIImageView.Frame.Size.Height);

            Task.Run(async () =>
            {

                try
                {

                    FFImageLoading.Work.TaskParameter getImageTask = ImageService.Instance
                   .LoadUrl(Urls.GetInfoItemImageUrl(imageName))
                   .DownSample(0, heightinPixels)
                   .Retry(Constants.ImageRetryAttempts);

                    UIImage uiImage = await getImageTask.AsUIImageAsync();

                    if (this.InfoItem == null || this.InfoItem.Id != id)
                        return;

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (this.InfoItemUIImageView == null)
                            return;

                        this.InfoItemUIImageView.Image = uiImage;

                    });
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            });
        }

        public override void DisposeSubscriptions()
        {
            this.InfoItem = null;
            this.ShareUIButton.TouchUpInside -= ShareUIButton_TouchUpInside;
            if (this.MoreLinkGestureRecognizer != null)
                this.MoreLinkUITextView.RemoveGestureRecognizer(this.MoreLinkGestureRecognizer);

            this.InfoItemUIImageView.Image = null;

            base.DisposeSubscriptions();
        }
    }
}