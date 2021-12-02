using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using UIKit;
using System.Linq;
using Hotel.iOS.Helpers;
using Hotel.iOS.Interfaces;
using Framework.Common;

namespace Hotel.iOS
{
    public partial class MykonosPopoverMenuViewController : UIViewController, IDisposableViewController
    {
        
        public MykonosPopoverMenuViewController(IntPtr handle) : base(handle)
        {
        }

        public override void ViewDidLoad()
        {
            Initialize();
            base.ViewDidLoad();
        }

        private void Initialize()
        {
            //Move the image 6 points to the left - The left padding set in the layout is 11 points.
            this.ThingsToDoButton.ImageEdgeInsets = new UIEdgeInsets(top: 0, left: -6, bottom: 0, right: 0);
            this.EventsUIButton.ImageEdgeInsets = new UIEdgeInsets(top: 0, left: -6, bottom: 0, right: 0);
            this.MapUIButton.ImageEdgeInsets = new UIEdgeInsets(top: 0, left: -6, bottom: 0, right: 0);
            this.InformationUIButton.ImageEdgeInsets = new UIEdgeInsets(top: 0, left: -6, bottom: 0, right: 0);           
        }

        public override void ViewWillAppear(bool animated)
        {
	        BindSubscriptions();
			base.ViewWillAppear(animated);
		}

        public override void ViewDidDisappear(bool animated)
        {
	        DisposeSubscriptions();
			base.ViewDidDisappear(animated);
        }

        private void BindSubscriptions()
        {  
            this.ThingsToDoButton.TouchUpInside += ThingsToDoButton_TouchUpInside;

            this.MapUIButton.TouchUpInside += MapUIButton_TouchUpInside;

            this.EventsUIButton.TouchUpInside += EventsUIButton_TouchUpInside;

            this.InformationUIButton.TouchUpInside += InformationUIButton_TouchUpInside;
        }

        private void InformationUIButton_TouchUpInside(object sender, EventArgs e)
        {
            GoToTargetViewController(iOSEnums.Controllers.InformationViewController);
        }

        private void EventsUIButton_TouchUpInside(object sender, EventArgs e)
        {
            GoToTargetViewController(iOSEnums.Controllers.EventsViewController);
        }

        private void MapUIButton_TouchUpInside(object sender, EventArgs e)
        {
            GoToTargetViewController(iOSEnums.Controllers.MapViewController);
        }

        private void ThingsToDoButton_TouchUpInside(object sender, EventArgs e)
        {
            GoToTargetViewController(iOSEnums.Controllers.ThingsToDoViewController);
        }

        private void GoToTargetViewController(iOSEnums.Controllers targetController)
        {
            this.DismissViewController(false, null);

            if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
                return;

            var mykonosUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(controller => controller.Title == iOSEnums.NavigationControllers.MykonosUINavigationController.ToString());

            var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(targetController.ToString());

            (mykonosUiNavigationController as UINavigationController)?.SetViewControllers(new[] { targetViewController }, false);

            var mykonosTabBarIndex = mainController.TabBar.Items.ToList().FindIndex(i => i.Title == iOSConstants.Mykonos);

            mainController.PreviousIndex = mykonosTabBarIndex;
            mainController.SelectedIndex = mykonosTabBarIndex;
        }
         
        private void DisposeSubscriptions()
        {
            this.ThingsToDoButton.TouchUpInside -= ThingsToDoButton_TouchUpInside;
            this.MapUIButton.TouchUpInside -= MapUIButton_TouchUpInside;
            this.EventsUIButton.TouchUpInside -= EventsUIButton_TouchUpInside;
            this.InformationUIButton.TouchUpInside -= InformationUIButton_TouchUpInside;           
        }

        public void DeActivated()
        {
            DisposeSubscriptions();
        }

        public void Activated()
        {
            BindSubscriptions();
        }
    }
}