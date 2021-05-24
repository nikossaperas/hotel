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
        private string ItemId { get; set; }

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

            //Vertiacally align text View's inner "More" text
            //var deadSpace = MoreLinkUITextView.Bounds.Size.Height - MoreLinkUITextView.ContentSize.Height;
            //var inset = (float)Math.Max(0, deadSpace / 2.0);
            //MoreLinkUITextView.ContentInset = new UIEdgeInsets(inset, MoreLinkUITextView.ContentInset.Left, inset, MoreLinkUITextView.ContentInset.Right);

            this.InfoItemUIImageView.ContentMode = UIViewContentMode.ScaleAspectFill;

            this.CardViewMade = true;
        }

        public override void BindSubscriptions()
        {
            this.ShareUIButton.TouchUpInside += ShareUIButton_TouchUpInside;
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
            this.ItemId = infoItem.Id.ToString();

            this.InfoItemTitleUILabel.Text = this.InfoItem.Title;
            this.InfoItemContentUILabel.Text = this.InfoItem.Text;
            this.MoreLinkUITextView.AttributedText = UIHelpers.GetHTMLHyperLinkAttributedText("More", this.InfoItem.MoreUrl);

            SetImage(this.InfoItem.ImageName,this.InfoItem.Id.ToString());
        }

        private void SetImage(string imageName,string id)
        {
            Task.Run(async () => {

                try
                {
                    FFImageLoading.Work.TaskParameter getImageTask = ImageService.Instance
                   .LoadUrl(Urls.GetInfoItemImageUrl(imageName))
                   .Retry(Constants.ImageRetryAttempts);

                    UIImage uiImage = await getImageTask.AsUIImageAsync();

                    if (this.ItemId != id)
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
            base.DisposeSubscriptions();
        }
    }
}