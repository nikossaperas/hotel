//using FFImageLoading;
using Framework.Common;
using Hotel.iOS.Models;
using System;
using UIKit;
using Framework.Helpers;
using System.Threading.Tasks;
using Microsoft.AppCenter.Crashes;
using Framework.Models;
using Microsoft.Maui.ApplicationModel;
using Hotel.iOS.Services;

namespace Hotel.iOS
{
    public partial class EventUITableViewCell : UITableViewCell
    {
        private string ItemId { get; set; }

        public EventUITableViewCell(IntPtr handle) : base(handle)
        {
        }

        public void UpdateContent(EventItem eventItem)
        {
            this.ItemId = eventItem.Id.ToString();
            this.EventTitleUILabel.Text = eventItem.Title;

            Setimage(eventItem.ImageName, this.ItemId);
        }

        private void Setimage(string imageName, string id)
        {
            try
            {
                // FFImageLoading.Work.TaskParameter getImageTask = ImageService.Instance
                //.LoadUrl(Urls.GetEventsImageUrl(imageName))
                //.Retry(Constants.ImageRetryAttempts);
                //UIImage uiImage = null; //await getImageTask.AsUIImageAsync();

                ImageCaching.Nuke.ImagePipeline.Shared.LoadImageWithUrl(NSUrl.FromString(Urls.GetEventsImageUrl(imageName)), (image, somestring) =>
                {
                    if (this.ItemId != id)
                        return;

                    if (this.EventUIImageView == null)
                        return;

                    this.EventUIImageView.Image = image;
                    this.EventUIImageView.ContentMode = UIViewContentMode.ScaleAspectFill;
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }
    }
}