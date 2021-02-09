using System;
using UIKit;
using System.Linq;
using System.Collections.Generic;
using Hotel.iOS.Helpers;
using System.Reactive.Linq;
using System.Reactive.Concurrency;
using System.Threading;
using Hotel.iOS.Interfaces;

namespace Hotel.iOS
{
    public partial class AccountViewController : AbstractViewController
    {
        private IDisposable _selectControllerClickObservable;
        private UIPageViewController PageViewController;
        private int CurrentControllerIndex;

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

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        public override void BindSubscriptions()
        {
            this._selectControllerClickObservable = this._selectControllerClickObservable ?? Observable.FromEventPattern(
                  handler => this.ReservationUISegmentedControl.ValueChanged += handler,
                  handler => this.ReservationUISegmentedControl.ValueChanged -= handler)
              .SubscribeOn(TaskPoolScheduler.Default)
              .ObserveOn(SynchronizationContext.Current)
              .Subscribe(onNext: (obj) =>
              {
                  int newIndex = this.CurrentControllerIndex;

                  if (this.CurrentControllerIndex == (int)iOSEnums.Account.VerifyReservation)
                  {
                      newIndex = (int)iOSEnums.Account.RequestedServices;
                  }                      
                  else if(this.CurrentControllerIndex == (int)iOSEnums.Account.RequestedServices)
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
              });

            this.PageViewController.DidFinishAnimating += PageViewController_DidFinishAnimating;

            base.BindSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            _selectControllerClickObservable?.Dispose();
            _selectControllerClickObservable = null;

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
                var accountViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.VerifyReservationViewController.ToString()) as IAccountViewController;
                accountViewController.AccountItem = Enum.GetValues(typeof(iOSEnums.Account)).Cast<iOSEnums.Account>().ToList().ElementAt(index);
                return accountViewController as UIViewController;
            }
            else
            {
                var requestedServicesViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.RequestedSevicesViewController.ToString()) as IAccountViewController;
                requestedServicesViewController.AccountItem = Enum.GetValues(typeof(iOSEnums.Account)).Cast<iOSEnums.Account>().ToList().ElementAt(index);
                return requestedServicesViewController as UIViewController;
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