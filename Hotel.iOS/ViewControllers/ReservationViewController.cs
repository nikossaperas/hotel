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
    public partial class ReservationViewController : AbstractViewController
    {
        private IDisposable _selectControllerClickObservable;
        private UIPageViewController PageViewController;
        private int CurrentControllerIndex; 

        public ReservationViewController(IntPtr handle) : base(handle)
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
                  var selectedIndex = (int)this.ReservationUISegmentedControl.SelectedSegment;

                  if (selectedIndex == -1)
                      return;

                  var newIndex = selectedIndex == (int)Enums.Account.VerifyReservation ?
                  (int)Enums.Account.RequestedServices : (int)Enums.Account.VerifyReservation;

                  if (newIndex == (int)Enums.Account.VerifyReservation)
                  {
                      var next = ViewControllerAtIndex((int)Enums.Account.RequestedServices);
                      //show Requested Services
                      this.PageViewController.SetViewControllers(new UIViewController[] { next }, UIPageViewControllerNavigationDirection.Forward, true, null);
                      this.CurrentControllerIndex = (int)Enums.Account.RequestedServices;
                  }
                  else if(newIndex == (int)Enums.Account.RequestedServices)
                  {
                      var previous = ViewControllerAtIndex((int)Enums.Account.VerifyReservation);
                      //show Verify Reservation
                      this.PageViewController.SetViewControllers(new UIViewController[] { previous }, UIPageViewControllerNavigationDirection.Reverse, true, null);
                      this.CurrentControllerIndex = (int)Enums.Account.VerifyReservation;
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
            this.PageViewController = UIStoryboard.FromName(Enums.Storyboards.Main.ToString(), null).InstantiateViewController("PageViewController") as UIPageViewController;
            //Setting the default background color to the page controller view
            this.PageViewController.View.BackgroundColor = UIColor.FromCGColor(new CoreGraphics.CGColor(255, 255, 245));
            this.PageViewController.DataSource = new AccountPageViewControllerDataSource(this, Enum.GetValues(typeof(Enums.Account)).Cast<Enums.Account>().ToList());

            this.CurrentControllerIndex = 0;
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

                if (currentController is AccountViewController)
                {
                    this.CurrentControllerIndex = (int)Enums.Account.VerifyReservation;
                }
                else if (currentController is RequestedSevicesViewController)
                {
                    this.CurrentControllerIndex = (int)Enums.Account.RequestedServices;
                }                       

                var selectedSegment = this.ReservationUISegmentedControl.SelectedSegment;
                if((int)selectedSegment != CurrentControllerIndex)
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
            if (index == (int)Enums.Account.VerifyReservation)
            {
                var accountViewController = UIStoryboard.FromName(Enums.Storyboards.Main.ToString(), null).InstantiateViewController(Enums.Controllers.AccountViewController.ToString()) as IAccountViewController;
                accountViewController.AccountItem = Enum.GetValues(typeof(Enums.Account)).Cast<Enums.Account>().ToList().ElementAt(index);
                return accountViewController as UIViewController;
            }
            else
            {
                var requestedServicesViewController = UIStoryboard.FromName(Enums.Storyboards.Main.ToString(), null).InstantiateViewController(Enums.Controllers.RequestedSevicesViewController.ToString()) as IAccountViewController;
                requestedServicesViewController.AccountItem = Enum.GetValues(typeof(Enums.Account)).Cast<Enums.Account>().ToList().ElementAt(index);
                return requestedServicesViewController as UIViewController;
            }
        }

        private class AccountPageViewControllerDataSource : UIPageViewControllerDataSource
        {
            private WeakReference<ReservationViewController> WeakReservationViewController { get; set; }
            private List<Enums.Account> AcountItems { get; set; }

            public AccountPageViewControllerDataSource(ReservationViewController reservationViewController, List<Enums.Account> acountItems)
            {
                this.WeakReservationViewController = new WeakReference<ReservationViewController>(reservationViewController);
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
                    if (this.WeakReservationViewController.TryGetTarget(out ReservationViewController parentViewController))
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
                    if (this.WeakReservationViewController.TryGetTarget(out ReservationViewController parentViewController))
                    {
                        return parentViewController.ViewControllerAtIndex(index);
                    }
                    return null;
                }
            }
        }
    }
}