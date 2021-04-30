using FFImageLoading;
using Framework.Common;
using Hotel.iOS.Models;
using System;
using UIKit;
using Framework.Helpers;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Microsoft.AppCenter.Crashes;

namespace Hotel.iOS
{
    public partial class EventUITableViewCell : UITableViewCell
    {
        private string ItemId { get; set; }

        public EventUITableViewCell (IntPtr handle) : base (handle)
        {
        }

        public void UpdateContent(Notification notification) 
        {
            this.ItemId = notification.Id.ToString();
            this.EventTitleUILabel.Text = notification.Title;

            Setimage(notification.ImageName, this.ItemId);
        }

        private void Setimage(string imageName, string id)
        {
            Task.Run(async () => {

                try
                {
                    FFImageLoading.Work.TaskParameter getImageTask = ImageService.Instance
                   .LoadUrl(Urls.GetEventsImageUrl(imageName))
                   .Retry(Constants.ImageRetryAttempts);

                    UIImage uiImage = await getImageTask.AsUIImageAsync();

                    if (this.ItemId != id)
                        return;

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (this.EventUIImageView == null)
                            return;

                        this.EventUIImageView.Image = uiImage;
                        this.EventUIImageView.ContentMode = UIViewContentMode.ScaleAspectFill;
                    });
                }
                catch(Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            });
        }
    }
}