using FFImageLoading;
using Framework.Common;
using Hotel.iOS.Helpers;
using Hotel.iOS.Models;
using System;
using UIKit;
using Framework.Helpers;

namespace Hotel.iOS
{
    public partial class EventUITableViewCell : UITableViewCell
    {
        public EventUITableViewCell (IntPtr handle) : base (handle)
        {
        }

        public void UpdateContent(Notification notification) 
        {
            this.EventTitleUILabel.Text = notification.Title;
            ImageService.Instance.LoadUrl(Urls.GetEventsImageUrl(notification.ImageName))
                   .LoadingPlaceholder("Loading", FFImageLoading.Work.ImageSource.ApplicationBundle)
                   .Retry(Constants.ImageRetryAttempts)
                   .FadeAnimation(true)
                   .Into(this.EventUIImageView);
        }
    }
}