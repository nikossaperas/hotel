using System;
using Airbnb.Lottie;
using Framework.Common;
using Framework.Models;
using Hotel.iOS.Helpers;
using UIKit;

namespace Hotel.iOS
{
	public partial class ServiceRequestNotificationViewController : AbstractViewController
	{
		public string NotificationMessage { get; set; }
		public string NotificationData { get; set; }
		public string NotificationId { get; set; }

		private string requestedServiceKey;
		private string requestedServiceType;
		private string requestedServiceStatusString;

		private LOTAnimationView AnimationView { get; set; }

		public ServiceRequestNotificationViewController(IntPtr handle) : base(handle)
		{
		}

		public override void ViewDidLoad()
		{
			UpdateView();

			base.ViewDidLoad();
		}

		private void UpdateView()
		{
			if (!string.IsNullOrEmpty(this.NotificationData))
			{
				string[] dataItems = this.NotificationData.Split("$", StringSplitOptions.RemoveEmptyEntries);

				if (dataItems.Length < 3)
				{
					(UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
					return;
				}

				this.requestedServiceKey = dataItems[0];
				this.requestedServiceType = dataItems[1];
				this.requestedServiceStatusString = dataItems[2];
			}
			else
			{
				(UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
				return;
			}

			this.ServiceRequestnotificationUILabel.Text = $"Your {GetServiceRequestText()} has been {this.requestedServiceStatusString.ToLower()}." + GetServiceRequestAdditionalText();


			string animationName = null;

			if (this.requestedServiceStatusString.ToLower() == Enums.BasicServiceRequestsStatus.Accepted.ToString().ToLower())
				animationName = "requested_service_accepted";
			else if (this.requestedServiceStatusString.ToLower() == Enums.BasicServiceRequestsStatus.Declined.ToString().ToLower())
				animationName = "requested_service_declined";

			if (string.IsNullOrEmpty(animationName))
				return;

			this.AnimationView = LOTAnimationView.AnimationNamed(animationName);
			this.AnimationView.ContentMode = UIViewContentMode.ScaleAspectFill;
			this.AnimationView.LoopAnimation = false;
			//this.AnimationView.RepeatCount = 2;
			this.AnimationView.AnimationSpeed = 1;

			this.ServiceRequestNotificationImageUIView.AddSubview(this.AnimationView);

			this.AnimationView.TranslatesAutoresizingMaskIntoConstraints = false;
			NSLayoutConstraint.Create(this.AnimationView, NSLayoutAttribute.Width, NSLayoutRelation.Equal, this.ServiceRequestNotificationImageUIView, NSLayoutAttribute.Width, 1f, 0).Active = true;
			NSLayoutConstraint.Create(this.AnimationView, NSLayoutAttribute.Height, NSLayoutRelation.Equal, this.ServiceRequestNotificationImageUIView, NSLayoutAttribute.Width, 1f, 0).Active = true;
			NSLayoutConstraint.Create(this.AnimationView, NSLayoutAttribute.CenterX, NSLayoutRelation.Equal, this.ServiceRequestNotificationImageUIView, NSLayoutAttribute.CenterX, 1f, 0).Active = true;
			NSLayoutConstraint.Create(this.AnimationView, NSLayoutAttribute.CenterY, NSLayoutRelation.Equal, this.ServiceRequestNotificationImageUIView, NSLayoutAttribute.CenterY, 1f, 0).Active = true;


			if (!this.AnimationView.IsAnimationPlaying)
			{
				this.AnimationView.AnimationProgress = 0;
				this.AnimationView.Play();
			}
		}

		public string GetServiceRequestText()
		{

			switch (this.requestedServiceType)
			{
				case nameof(AmenitiesRequest):
					{
						return "amenities request";
					}
				case nameof(DoNotDisturbRequest):
					{
						return "do not disturb request";
					}
				case nameof(EarlyCheckInRequest):
					{

						return "early check in request";
					}
				case nameof(LateCheckOutRequest):
					{
						return "late check out request";

					}
				case nameof(BaggageRequest):
					{
						return "baggage request";
					}
				case nameof(BreakfastRequest):
					{
						return "breakfast request";
					}
				default:
					{
						return "request";
					}
			}
		}

		public string GetServiceRequestAdditionalText()
        {
            switch (this.requestedServiceType)
            {
                case nameof(AmenitiesRequest):
                    {
                        return string.Empty;
                    }
                case nameof(DoNotDisturbRequest):
                    {
                        return string.Empty;
                    }
                case nameof(EarlyCheckInRequest):
                    {

                        return "However,please contact the hotel reception since we might be able to fulfill your request.";
                    }
                case nameof(LateCheckOutRequest):
                    {
                        return "However,please contact the hotel reception since we might be able to fulfill your request.";

                    }
                case nameof(BaggageRequest):
                    {
                        return string.Empty;
                    }
                case nameof(BreakfastRequest):
                    {
                        return string.Empty;
                    }
                default:
                    {
                        return "request";
                    }
            }
        }

		public override void ViewWillAppear(bool animated)
		{
			this.Title = "Requested Service Notification";
			this.NavigationController.NavigationBar.Hidden = false;
			if (this.NavigationController.NavigationBar.TopItem != null)
			{
				this.NavigationController.NavigationBar.TopItem.Title = "Back";
			}

			BindSubscriptions();

			base.ViewWillAppear(animated);
		}

		public override void Activated()
		{
			UpdateView();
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
			this.AnimationView?.Stop();
			this.AnimationView?.RemoveFromSuperview();
			this.AnimationView = null;
			base.DisposeSubscriptions();
		}
	}
}