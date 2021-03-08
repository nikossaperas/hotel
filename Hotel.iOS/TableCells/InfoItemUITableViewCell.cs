using CoreGraphics;
using FFImageLoading;
using Framework.Common;
using Hotel.iOS.Helpers;
using System;
using UIKit;
using Framework.Models;
using Framework.Helpers;
using System.Reactive.Linq;
using System.Threading;
using System.Reactive.Concurrency;
using Xamarin.Essentials;

namespace Hotel.iOS
{
    public partial class InfoItemUITableViewCell : AbstractTableViewCell
    {
        private bool CardViewMade { get; set; }
        private InformationItem InfoItem { get; set; }
        private IDisposable ShareClickObservable;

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
            this.ShareClickObservable = this.ShareClickObservable ?? Observable.FromEventPattern(
                    handler => this.ShareUIButton.TouchUpInside += handler,
                    handler => this.ShareUIButton.TouchUpInside -= handler)
               .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
               .SelectMany(x => x.Take(1))
               .Select(x => Observable.FromAsync(async () =>
               {
                   await Share.RequestAsync(new ShareTextRequest
                   {
                       Uri = this.InfoItem.MoreUrl,
                       Title = this.InfoItem.Title
                   });
               }))
               .Concat()
               .SubscribeOn(TaskPoolScheduler.Default)
               .ObserveOn(SynchronizationContext.Current)
               .Subscribe();

            base.BindSubscriptions();
        }

        public void UpdateContent(InformationItem infoItem)
        {
            this.InfoItem = infoItem;

            this.InfoItemTitleUILabel.Text = this.InfoItem.Title;
            this.InfoItemContentUILabel.Text = this.InfoItem.Text;
            this.MoreLinkUITextView.AttributedText = UIHelpers.GetHTMLHyperLinkAttributedText("More", this.InfoItem.MoreUrl);

            ImageService.Instance.LoadUrl(Urls.GetInfoItemImageUrl(this.InfoItem.ImageName))
                 .LoadingPlaceholder("Loading", FFImageLoading.Work.ImageSource.ApplicationBundle)
                 .Retry(Constants.ImageRetryAttempts)
                 .FadeAnimation(true)
                 .Into(this.InfoItemUIImageView);
        }

        public override void DisposeSubscriptions()
        {
            this.InfoItem = null;
            this.ShareClickObservable?.Dispose();
            base.DisposeSubscriptions();
        }
    }
}