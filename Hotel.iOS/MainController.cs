using System;
using UIKit;
using System.Linq;
using Hotel.iOS.Helpers;

namespace Hotel.iOS
{
	public partial class MainController : UITabBarController
	{
		public int PreviousIndex { get; set; }

		private UITabBarSelection TabBarSelectionDelegate { get; set; }

		public MainController(IntPtr handle) : base(handle)
		{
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

		public override void ItemSelected(UITabBar tabBar, UITabBarItem item)
		{
			//Dissmiss any Alert Dialog that might be visible on tab selection
            UIViewController currentNavigationController = UIHelpers.GetCurrentNavigationController();
            UIViewController presentedViewcontroller = currentNavigationController?.PresentedViewController;
			 
			if(presentedViewcontroller is CustomAlertViewController customAlertViewController)
				customAlertViewController.DismissViewController(false, null);

			if (item.Title == iOSEnums.TabItems.Mykonos.ToString())
			{
				if (!(UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.MykonosPopoverMenuViewController.ToString()) is MykonosPopoverMenuViewController mykonosPopoverMenuViewController))
					return;

				mykonosPopoverMenuViewController.ModalPresentationStyle = UIModalPresentationStyle.Popover;
				//Set this Height equal to (44 * number of buttons) + margins and Width equal to ScreenWidth * 0.5				
				var popoverHeight = (44 * 4) + (11 * 5); //results in 231 as set in the layout 
				mykonosPopoverMenuViewController.PreferredContentSize = new CoreGraphics.CGSize(UIHelpers.GetScreenWidth() * 0.5, popoverHeight);
				var mykonosTabBarButton = this.TabBar.Subviews.ToList().Last();

				mykonosPopoverMenuViewController.PopoverPresentationController.Delegate = new PopoverViewDelegate();
				mykonosPopoverMenuViewController.PopoverPresentationController.SourceView = mykonosTabBarButton;
				mykonosPopoverMenuViewController.PopoverPresentationController.SourceRect = mykonosTabBarButton.Bounds;
				mykonosPopoverMenuViewController.PopoverPresentationController.PermittedArrowDirections = UIPopoverArrowDirection.Down;

				PresentModalViewController(mykonosPopoverMenuViewController, true);
			}
			else
			{
				if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
					return;

				UINavigationController selectedNavigationController = null;

				if (item.Title == iOSEnums.TabItems.Home.ToString())
				{
					var homeUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(controller => controller.Title == iOSEnums.NavigationControllers.HomeUINavigationController.ToString());
					selectedNavigationController = homeUiNavigationController as UINavigationController;
				}
				else if (item.Title == iOSEnums.TabItems.Services.ToString())
				{
					var servicesUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(controller => controller.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString());
					selectedNavigationController = servicesUiNavigationController as UINavigationController;
				}
				else if (item.Title == iOSEnums.TabItems.Account.ToString())
				{
					var reservationUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(controller => controller.Title == iOSEnums.NavigationControllers.AccountUINavigationController.ToString());
					selectedNavigationController = reservationUiNavigationController as UINavigationController;
				}
				selectedNavigationController?.PopToRootViewController(animated: false);
				this.PreviousIndex = tabBar.Items.ToList().IndexOf(item);
			}
		}

		private void BindSubscriptions()
		{
			this.TabBarSelectionDelegate = delegate (UITabBarController controller, UIViewController viewController)
			{
				if (viewController.Title == this.ViewControllers.Last().Title)
				{
					this.SelectedIndex = this.PreviousIndex;
					return false;
				}

				return true;
			};

			this.ShouldSelectViewController += this.TabBarSelectionDelegate;
		}

		private void DisposeSubscriptions()
		{
			if (this.TabBarSelectionDelegate != null)
			{
				//https://www.jetbrains.com/help/resharper/2016.2/DelegateSubtraction.html
				this.ShouldSelectViewController -= this.TabBarSelectionDelegate;
			}
			this.TabBarSelectionDelegate = null;
		}

		private class PopoverViewDelegate : UIPopoverPresentationControllerDelegate
		{
			public override UIModalPresentationStyle GetAdaptivePresentationStyle(UIPresentationController controller, UITraitCollection traitCollection)
			{
				return UIModalPresentationStyle.None;
			}
		}
	}
}
