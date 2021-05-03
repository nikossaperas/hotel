using System;
using UIKit;
using System.Linq;
using System.Collections.Generic;
using Hotel.iOS.Helpers;
using System.Reactive.Linq;
using Hotel.iOS.Interfaces;

namespace Hotel.iOS
{
    public partial class AccountViewController : AbstractViewController
    {
        private UIPageViewController PageViewController;
        private int CurrentControllerIndex;
        private IAccountViewController VerifyReservationViewController;
        private IAccountViewController RequestedSevicesViewController;

        public AccountViewController(IntPtr handle) : base(handle)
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

            this.NavigationController.NavigationBar.Hidden = true;

            BindSubscriptions();
        }

        public override void ViewWillDisappear(bool animated)
        {
            DisposeSubscriptions();
            base.ViewWillDisappear(animated);
        }

        public override void Activated()
        {
            BindSubscriptions();

            foreach (var viewController in this.PageViewController?.ViewControllers)
            {
                if (viewController is IDisposableViewController disposableViewController)
                {
                    disposableViewController.Activated();
                }
            }
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();

            foreach (var viewController in this.PageViewController?.ViewControllers)
            {
                if (viewController is IDisposableViewController disposableViewController)
                {
                    disposableViewController.DeActivated();
                }
            }
        }

        public override void BindSubscriptions()
        {
            this.ReservationUISegmentedControl.ValueChanged += ReservationUISegmentedControl_ValueChanged;
            this.PageViewController.DidFinishAnimating += PageViewController_DidFinishAnimating;

            base.BindSubscriptions();
        }

        private void ReservationUISegmentedControl_ValueChanged(object sender, EventArgs e)
        {
            int newIndex = this.CurrentControllerIndex;

            if (this.CurrentControllerIndex == (int)iOSEnums.Account.VerifyReservation)
            {
                newIndex = (int)iOSEnums.Account.RequestedServices;
            }
            else if (this.CurrentControllerIndex == (int)iOSEnums.Account.RequestedServices)
            {
                newIndex = (int)iOSEnums.Account.VerifyReservation;
            }

            if (this.CurrentControllerIndex == (int)iOSEnums.Account.VerifyReservation)
            {
                var next = ViewControllerAtIndex((int)iOSEnums.Account.RequestedServices);
                //show Requested Services
                this.PageViewController.SetViewControllers(new UIViewController[] { next }, UIPageViewControllerNavigationDirection.Forward, true, null);
                this.CurrentControllerIndex = (int)iOSEnums.Account.RequestedServices;
            }
            else if (this.CurrentControllerIndex == (int)iOSEnums.Account.RequestedServices)
            {
                var previous = ViewControllerAtIndex((int)iOSEnums.Account.VerifyReservation);
                //show Verify Reservation
                this.PageViewController.SetViewControllers(new UIViewController[] { previous }, UIPageViewControllerNavigationDirection.Reverse, true, null);
                this.CurrentControllerIndex = (int)iOSEnums.Account.VerifyReservation;
            }
        }

        public override void DisposeSubscriptions()
        {
            this.ReservationUISegmentedControl.ValueChanged -= ReservationUISegmentedControl_ValueChanged;
            this.PageViewController.DidFinishAnimating -= PageViewController_DidFinishAnimating;

            base.DisposeSubscriptions();
        }

        private void Initialize()
        {
            this.PageViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController("PageViewController") as UIPageViewController;
            //Setting the default background color to the page controller view
            this.PageViewController.View.BackgroundColor = UIColor.FromCGColor(new CoreGraphics.CGColor(255, 255, 245));
            this.PageViewController.DataSource = new AccountPageViewControllerDataSource(this, Enum.GetValues(typeof(iOSEnums.Account)).Cast<iOSEnums.Account>().ToList());

            this.CurrentControllerIndex = (int)iOSEnums.Account.VerifyReservation;
            this.ReservationUISegmentedControl.SelectedSegment = this.CurrentControllerIndex;
            var startViewController = this.ViewControllerAtIndex(this.CurrentControllerIndex);
            this.PageViewController.SetViewControllers(new UIViewController[] { startViewController }, UIPageViewControllerNavigationDirection.Forward, false, null);

            AddChildViewController(this.PageViewController);
            this.PageViewConotrllerWrapper.AddSubview(this.PageViewController.View);

            this.PageViewController.View.TranslatesAutoresizingMaskIntoConstraints = false;
            NSLayoutConstraint.Create(this.PageViewController.View, NSLayoutAttribute.Width, NSLayoutRelation.Equal, this.PageViewConotrllerWrapper, NSLayoutAttribute.Width, 1f, 0).Active = true;
            NSLayoutConstraint.Create(this.PageViewController.View, NSLayoutAttribute.Height, NSLayoutRelation.Equal, this.PageViewConotrllerWrapper, NSLayoutAttribute.Height, 1f, 0).Active = true;

            this.PageViewController.DidMoveToParentViewController(this);
        }

        private void PageViewController_DidFinishAnimating(object sender, UIPageViewFinishedAnimationEventArgs e)
        {
            if (e.Completed)
            {
                var currentController = this.PageViewController.ViewControllers?.FirstOrDefault();

                if (currentController == null)
                    return;

                if (currentController is VerifyReservationViewController)
                {
                    this.CurrentControllerIndex = (int)iOSEnums.Account.VerifyReservation;
                }
                else if (currentController is RequestedSevicesViewController)
                {
                    this.CurrentControllerIndex = (int)iOSEnums.Account.RequestedServices;
                }

                var selectedSegment = this.ReservationUISegmentedControl.SelectedSegment;
                if ((int)selectedSegment != CurrentControllerIndex)
                {
                    this.ReservationUISegmentedControl.SelectedSegment = CurrentControllerIndex;
                }
            }
        }

        public UIViewController GetCurrentController()
        {
            var controllers = this.PageViewController?.ViewControllers;

            if (controllers == null)
                return null;

            return this.PageViewController.ViewControllers?.FirstOrDefault();
        }

        public UIViewController ViewControllerAtIndex(int index)
        {
            if (index == (int)iOSEnums.Account.VerifyReservation)
            {
                if (this.VerifyReservationViewController == null)
                {
                    this.VerifyReservationViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.VerifyReservationViewController.ToString()) as IAccountViewController;
                }
                this.VerifyReservationViewController.AccountItem = Enum.GetValues(typeof(iOSEnums.Account)).Cast<iOSEnums.Account>().ToList().ElementAt(index);
                return this.VerifyReservationViewController as UIViewController;
            }
            else
            {
                if (this.RequestedSevicesViewController == null)
                {
                    this.RequestedSevicesViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.RequestedSevicesViewController.ToString()) as IAccountViewController;
                }

                this.RequestedSevicesViewController.AccountItem = Enum.GetValues(typeof(iOSEnums.Account)).Cast<iOSEnums.Account>().ToList().ElementAt(index);
                return this.RequestedSevicesViewController as UIViewController;
            }
        }

        private class AccountPageViewControllerDataSource : UIPageViewControllerDataSource
        {
            private WeakReference<AccountViewController> WeakAccountViewController { get; set; }
            private List<iOSEnums.Account> AcountItems { get; set; }

            public AccountPageViewControllerDataSource(AccountViewController accountViewController, List<iOSEnums.Account> acountItems)
            {
                this.WeakAccountViewController = new WeakReference<AccountViewController>(accountViewController);
                this.AcountItems = acountItems;
            }

            public override UIViewController GetPreviousViewController(UIPageViewController pageViewController, UIViewController referenceViewController)
            {
                var vc = referenceViewController as IAccountViewController;
                var index = (int)vc.AccountItem;
                if (index == 0)
                {
                    return null;
                }
                else
                {
                    index--;
                    if (this.WeakAccountViewController.TryGetTarget(out AccountViewController parentViewController))
                    {
                        return parentViewController.ViewControllerAtIndex(index);
                    }
                    return null;
                }
            }

            public override UIViewController GetNextViewController(UIPageViewController pageViewController, UIViewController referenceViewController)
            {
                var vc = referenceViewController as IAccountViewController;
                var index = (int)vc.AccountItem;

                if (index + 1 == this.AcountItems.Count)
                {
                    return null;
                }
                else
                {
                    index++;
                    if (this.WeakAccountViewController.TryGetTarget(out AccountViewController parentViewController))
                    {
                        return parentViewController.ViewControllerAtIndex(index);
                    }
                    return null;
                }
            }
        }
    }
}