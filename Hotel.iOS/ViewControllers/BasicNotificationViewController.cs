using System;
using System.Threading.Tasks;
using Airbnb.Lottie;
using Foundation;
using Framework.Common;
using Hotel.iOS.Helpers;
using Hotel.iOS.Services;
using Microsoft.AppCenter.Crashes;
using UIKit;
using static Framework.Common.Enums;

namespace Hotel.iOS
{
	public partial class BasicNotificationViewController : AbstractViewController
	{
		public NotificationType NotificationType { get; set; }
		public string Message { get; set; }
		private LOTAnimationView AnimationView { get; set; }

		public BasicNotificationViewController (IntPtr handle) : base (handle)
		{

		}

		public override void ViewDidLoad()
		{
			UpdateView();

			base.ViewDidLoad();
		}

		private void UpdateView()
		{
			this.BasicNotificationTextView.Text = GetLabelText();

			string animationName = GetAnimation();
			if (string.IsNullOrEmpty(animationName))
				return;
			
			this.AnimationView = LOTAnimationView.AnimationNamed(animationName);
			this.AnimationView.ContentMode = UIViewContentMode.ScaleAspectFit;
			this.AnimationView.LoopAnimation = false;			
			//this.AnimationView.RepeatCount = 2;
			this.AnimationView.AnimationSpeed = 1;

			this.BasicNotificationWrapperView.AddSubview(this.AnimationView);

			this.AnimationView.TranslatesAutoresizingMaskIntoConstraints = false;
			NSLayoutConstraint.Create(this.AnimationView, NSLayoutAttribute.Width, NSLayoutRelation.Equal, this.BasicNotificationWrapperView, NSLayoutAttribute.Width, 1f, 0).Active = true;
			NSLayoutConstraint.Create(this.AnimationView, NSLayoutAttribute.Height, NSLayoutRelation.Equal, this.BasicNotificationWrapperView, NSLayoutAttribute.Width, 1f, 0).Active = true;
			NSLayoutConstraint.Create(this.AnimationView, NSLayoutAttribute.CenterX, NSLayoutRelation.Equal, this.BasicNotificationWrapperView, NSLayoutAttribute.CenterX, 1f, 0).Active = true;
			NSLayoutConstraint.Create(this.AnimationView, NSLayoutAttribute.CenterY, NSLayoutRelation.Equal, this.BasicNotificationWrapperView, NSLayoutAttribute.CenterY, 1f, 0).Active = true;


			if (!this.AnimationView.IsAnimationPlaying)
			{
				this.AnimationView.AnimationProgress = 0;
				this.AnimationView.Play();
			}
		}

		private string GetLabelText()
        {
			switch (this.NotificationType)
			{
				case NotificationType.Welcome:
					{
						return string.Format(iOSConstants.WelcomeNotificationText, Constants.HotelName);
					}
				case NotificationType.Goodbye:
					{
						return string.Format(iOSConstants.GoodbyeNotificationText, Constants.HotelName);
					}
				case NotificationType.DidYouKnow:
                    {
						return iOSConstants.DidYouKnowNotificationText;
					}
				case NotificationType.ECheckIn:
					{
						return iOSConstants.ECheckInDocuments;
					}
				case NotificationType.ComplaintReply:
                    {
						return this.Message;
                    }
				case NotificationType.SwimmingPoolInfo:
					{
						return iOSConstants.SwimmingPoolInfoText;
					}
			}

			return string.Empty;
		}

		private string GetAnimation()
        {
			switch (this.NotificationType)
			{
				case NotificationType.Welcome:
					{
						return "welcome_notification";
					}
				case NotificationType.Goodbye:
					{
						return "goodbye_notification";
					}
				case NotificationType.DidYouKnow:
                    {
						return "did_you_know_notification";
					}
				case Enums.NotificationType.ECheckIn:
					{
						return "requested_service_accepted";
					}
				case Enums.NotificationType.ComplaintReply:
					{
						return "requested_service_accepted";
					}
                case Enums.NotificationType.SwimmingPoolInfo:
                    {
                        return "swimming_pool_info_notification";
                    }
            }

			return string.Empty;
		}

		private string GetTitle()
        {
			switch (this.NotificationType)
			{
				case NotificationType.Welcome:
					{
						return "Welcome!";
					}
				case NotificationType.Goodbye:
					{
						return "Goodbye!";						
					}
				case NotificationType.DidYouKnow:
                    {
						return "Did You Know?";
                    }
				case Enums.NotificationType.ECheckIn:
					{
						return "E-CheckIn Documents";
					}
				case Enums.NotificationType.ComplaintReply:
					{
						return "About your Complaint";
					}
                case Enums.NotificationType.SwimmingPoolInfo:
                    {
                        return "Swimming Pool Information";
                    }
            }
			return string.Empty;
		}

		private void InitFlow()
        {
			AfterNotificationOperation();
		}

		private void AfterNotificationOperation()
		{
			try
			{
				switch (this.NotificationType)
				{
					case Enums.NotificationType.ECheckIn:
						{
							Task.Run(async () => {
								await ServicesProvider.ECheckInService.CompleteECheckIn();
							});
							return;
						}
				}
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		public override void ViewWillAppear(bool animated)
		{
			this.Title = GetTitle();
			this.NavigationController.NavigationBar.Hidden = false;
			if (this.NavigationController.NavigationBar.TopItem != null)
			{
				this.NavigationController.NavigationBar.TopItem.Title = "Back";
			}

			BindSubscriptions();
			InitFlow();

			base.ViewWillAppear(animated);
		}

		public override void ViewDidAppear(bool animated)
		{
			//Scroll text to top
			this.BasicNotificationTextView.ScrollRangeToVisible(new NSRange(0, 0));
			base.ViewDidAppear(animated);
		}

		public override void Activated()
		{
			UpdateView();
			BindSubscriptions();
			InitFlow();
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
