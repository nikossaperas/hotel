using Hotel.iOS.Helpers;
using System;
using System.Linq; 
using System.Reactive.Linq; 
using UIKit;

namespace Hotel.iOS
{
    public partial class HomeMenuTableViewCell : AbstractTableViewCell
    {
        public HomeMenuTableViewCell (IntPtr handle) : base (handle)
        {


        }

        public override void LayoutSubviews()
        {
            base.LayoutSubviews();
        }

        public override void BindSubscriptions()
        {

            this.HomeMenuSegmentedControl.SelectedSegment = -1;
            this.HomeMenuSegmentedControl.ValueChanged += HomeMenuSegmentedControl_ValueChanged;
            
            base.BindSubscriptions();
        }

        private void HomeMenuSegmentedControl_ValueChanged(object sender, EventArgs e)
        {
            if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
                return;

            var homeUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(controller => controller.Title == iOSEnums.NavigationControllers.HomeUINavigationController.ToString());
            var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.HouseViewController.ToString());

            ((HouseViewController)targetViewController).House = (iOSEnums.Houses)((int)this.HomeMenuSegmentedControl.SelectedSegment);

            (homeUiNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
        }

        public override void DisposeSubscriptions()
        {
            this.HomeMenuSegmentedControl.ValueChanged -= HomeMenuSegmentedControl_ValueChanged;
            base.DisposeSubscriptions();
        }
    }
}