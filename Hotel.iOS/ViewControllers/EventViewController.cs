using Hotel.iOS.Models;
using System;
//using FFImageLoading;
using Hotel.iOS.Helpers;
using System.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using Microsoft.AppCenter.Crashes;
using System.Linq;
using UIKit;
using Framework.Common;
using Framework.Helpers;
using Hotel.iOS.Services;
using Microsoft.AppCenter.Analytics;
using Microsoft.Maui.ApplicationModel;

namespace Hotel.iOS
{
    public partial class EventViewController : AbstractViewController
    {
        public Notification Event { get; set; }
        public string EventId { get; set; }
        private CancellationTokenSource GetEventsCTS { get; set; }
        public List<Notification> Events { get; set; }

        public EventViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            this.Title = "Event";
            this.NavigationController.NavigationBar.Hidden = false;
            if (this.NavigationController.NavigationBar.TopItem != null)
            {
                var backBatButtonTitle = !string.IsNullOrEmpty(this.EventId) ? "Back" : "Events";

                UIBarButtonItem backButton = new UIBarButtonItem(backBatButtonTitle, UIBarButtonItemStyle.Bordered, null, null);
                backButton.SetTitleTextAttributes(new UIStringAttributes { StrokeColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor()) }, UIControlState.Normal);
                backButton.TintColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor());

                this.NavigationController.NavigationBar.TopItem.BackBarButtonItem = backButton;
            }

            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
            DisposeSubscriptions();

            if (this.IsMovingFromParentViewController)
                this.View.DisposeEx();

            base.ViewWillDisappear(animated);
        }

        private void Initialize()
        {

        }

        private void InitFlow()
        {
            if (this.EventId != null)
            {
                Task.Run(async () =>
                {
                    try
                    {
                        //Get events from Cache if not in there make the web request
                        string eventsJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.Events.ToString());
                        if (!string.IsNullOrEmpty(eventsJsonString))
                        {
                            this.Events = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Notification>>(eventsJsonString);
                            this.Event = this.Events.FirstOrDefault(e => e.Id == int.Parse(this.EventId));

                            if (this.Event != null)
                            {
                                SetContent();
                                return;
                            }
                        }

                        this.GetEventsCTS = new CancellationTokenSource();
                        eventsJsonString  = await iOSUtils.GetJson(Urls.GetEventsUrl(), this.GetEventsCTS.Token, null);

                        if (string.IsNullOrWhiteSpace(eventsJsonString))
                        { return; }
                        else
                        {
                            ServicesProvider.Cache.Set(Enums.CacheItem.Events.ToString(), eventsJsonString, iOSUtils.GetTimespanUntilStaticContentExpiration());
                        }

                        this.Events = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Notification>>(eventsJsonString);
                        this.Event = this.Events.FirstOrDefault(e => e.Id.ToString() == this.EventId);

                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            if (!UIHelpers.IsViewControllerVisible(this))
                                return;

                            if (this.Event != null)
                            {
                                SetContent();
                            }
                            else
                            {
                                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
                            }
                        });
                    }
                    catch (Exception ex)
                    {
                        Crashes.TrackError(ex);

                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            if (!UIHelpers.IsViewControllerVisible(this))
                                return;

                            ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
                        });
                    }
                });
            }
            else
            {
                SetContent();
            }
        }

        private void SetContent()
        {
            if (this.Event == null)
                return;

            this.EventDescriptionUILabel.Text = Event.Text;

            //ImageService.Instance.LoadUrl(Urls.GetEventsImageUrl(Event.ImageName))
            //    .LoadingPlaceholder("Loading", FFImageLoading.Work.ImageSource.ApplicationBundle)
            //    .Retry(Constants.ImageRetryAttempts)
            //    .FadeAnimation(true)
            //    .Into(this.EventUIImageView);

            ImageCaching.Nuke.ImagePipeline.Shared.LoadImageWithUrl(NSUrl.FromString(Urls.GetEventsImageUrl(Event.ImageName)), (image, somestring) =>
            {
                this.EventUIImageView.Image = image;
            });
        }

        public override void Activated()
        {
            BindSubscriptions();
            InitFlow();
            base.Activated();
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();
            base.DeActivated();
        }

        public override void BindSubscriptions()
        {
            base.BindSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            this.GetEventsCTS?.Cancel(true);
            this.GetEventsCTS = null;
            base.DisposeSubscriptions();
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(EventViewController));            
            base.Dispose(disposing);
        }
    }
}