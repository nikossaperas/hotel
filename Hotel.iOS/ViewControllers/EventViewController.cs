using Hotel.iOS.Models;
using System;
using FFImageLoading;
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

		private void Initialize()
		{
			if(EventId!=null)
            {
				Task.Run(async () =>
				{
					this.GetEventsCTS = new CancellationTokenSource();
					var jsonResult = await Helpers.iOSUtils.GetJson(Urls.GetEventsUrl(), this.GetEventsCTS.Token, null);

					try
					{
						if (string.IsNullOrWhiteSpace(jsonResult))
							return;

						this.Events = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Notification>>(jsonResult);

						InvokeOnMainThread(() =>
						{
							this.Event = this.Events.FirstOrDefault(e=>e.Id.ToString() == this.EventId);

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

						InvokeOnMainThread(() =>
						{							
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
			this.EventDescriptionUILabel.Text = Event.Text;

			ImageService.Instance.LoadUrl(Urls.GetEventsImageUrl(Event.ImageName))
				.LoadingPlaceholder("Loading", FFImageLoading.Work.ImageSource.ApplicationBundle)
				.Retry(Constants.ImageRetryAttempts)
				.FadeAnimation(true)
				.Into(this.EventUIImageView);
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
				backButton.SetTitleTextAttributes(new UITextAttributes { TextColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27, 49, 71)) }, UIControlState.Normal);
				backButton.TintColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27, 49, 71));

				this.NavigationController.NavigationBar.TopItem.BackBarButtonItem = backButton;				
			}

			BindSubscriptions();
		}

		public override void Activated()
		{
			BindSubscriptions();
			base.Activated();
		}

		public override void DeActivated()
		{
			DisposeSubscriptions();
			base.DeActivated();
		}

		public override void ViewDidDisappear(bool animated)
		{
			base.ViewDidDisappear(animated);
			DisposeSubscriptions();
		}

		public override void BindSubscriptions()
		{
			base.BindSubscriptions();
		}

		public override void DisposeSubscriptions()
		{
			base.DisposeSubscriptions();
		}
	}
}