using CoreGraphics;
using FFImageLoading;
using Framework.Common;
using Hotel.iOS.Helpers;
using System;
using UIKit;
using Framework.Models;
using Framework.Helpers;

namespace Hotel.iOS
{
    public partial class InfoItemUITableViewCell : UITableViewCell
    {
        private bool CardViewMade { get; set; }

        public InfoItemUITableViewCell (IntPtr handle) : base (handle)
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

        public void UpdateContent(InformationItem infoItem)
        {
            this.InfoItemTitleUILabel.Text = infoItem.Title;
            this.InfoItemContentUILabel.Text = infoItem.Text;
            this.MoreLinkUITextView.AttributedText = UIHelpers.GetHTMLHyperLinkAttributedText("More", infoItem.MoreUrl);
            
            ImageService.Instance.LoadUrl(Urls.GetInfoItemImageUrl(infoItem.ImageName))
                 .LoadingPlaceholder("Loading", FFImageLoading.Work.ImageSource.ApplicationBundle)
                 .Retry(Constants.ImageRetryAttempts)
                 .FadeAnimation(true)
                 .Into(this.InfoItemUIImageView);
        }       
    }
}