using System;
using Hotel.iOS.Helpers;
using UIKit;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using Hotel.iOS.Interfaces;
using Framework.Common;
using Microsoft.AppCenter.Analytics;
//using FFImageLoading;
using System.Threading.Tasks;

namespace Hotel.iOS
{
    public partial class ThingsToDoViewController : AbstractViewController, IDisposableViewController
    {    
        private UIButton MoveNextUIButton;
        private UIPageViewController PageViewController;
        private Dictionary<int,UIViewController> ThingsToDoItemsViewControllers { get; set; }

        public ThingsToDoViewController(IntPtr handle) : base(handle)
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

            if (this.IsMovingFromParentViewController)
            {
                this.ThingsToDoItemsViewControllers?.Clear();
                this.View.DisposeEx();
            }

            base.ViewWillDisappear(animated);
        }

        private void Initialize()
        {
            this.PageViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController("PageViewController") as UIPageViewController;
            //Setting the default background color to the page controller view
            this.PageViewController.View.BackgroundColor = UIColor.FromCGColor(new CoreGraphics.CGColor(255, 255, 245));
            this.PageViewController.DataSource = new PageViewControllerDataSource(this, Enum.GetValues(typeof(Enums.ThingsToDo)).Cast<Enums.ThingsToDo>().ToList());

            var startViewController = this.ViewControllerAtIndex(0) as ThingsToDoItemViewController;
            this.PageViewController.SetViewControllers(new UIViewController[] { startViewController }, UIPageViewControllerNavigationDirection.Forward, false, null);

            AddChildViewController(this.PageViewController);
            View.AddSubview(this.PageViewController.View);
            this.PageViewController.DidMoveToParentViewController(this);
        }

        public override void Activated()
        {
            BindSubscriptions();
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();
        }

        public override void BindSubscriptions()
        {
            CreateMoveNextUIButton();
            this.MoveNextUIButton.TouchUpInside += MoveNextUIButton_TouchUpInside;
            this.PageViewController.DidFinishAnimating += PageViewController_DidFinishAnimating;

            base.BindSubscriptions();
        }

        private void CreateMoveNextUIButton()
        {
            this.MoveNextUIButton = new UIButton()
            {
                Frame = new CoreGraphics.CGRect(0, 0, 44, 44)
            };
            this.MoveNextUIButton.SetImage(UIImage.FromBundle("RightArrow"), UIControlState.Normal);
            this.MoveNextUIButton.BackgroundColor = UIColor.Gray;
            this.MoveNextUIButton.Alpha = 0.75f;
            this.MoveNextUIButton.Layer.CornerRadius = 22;
            this.MoveNextUIButton.ContentMode = UIViewContentMode.ScaleAspectFit;
            this.MoveNextUIButton.TintColor = UIColor.White;
            this.MoveNextUIButton.ImageEdgeInsets = new UIEdgeInsets(6, 6, 6, 6);

            View.AddSubview(this.MoveNextUIButton);

            this.MoveNextUIButton.TranslatesAutoresizingMaskIntoConstraints = false;
            NSLayoutConstraint.Create(this.MoveNextUIButton, NSLayoutAttribute.Width, NSLayoutRelation.Equal, 1f, 44).Active = true;
            NSLayoutConstraint.Create(this.MoveNextUIButton, NSLayoutAttribute.Height, NSLayoutRelation.Equal, 1f, 44).Active = true;
            NSLayoutConstraint.Create(this.MoveNextUIButton, NSLayoutAttribute.Trailing, NSLayoutRelation.Equal, View, NSLayoutAttribute.Trailing, 1f, -11).Active = true;
            NSLayoutConstraint.Create(this.MoveNextUIButton, NSLayoutAttribute.Bottom, NSLayoutRelation.Equal, this.BottomLayoutGuide, NSLayoutAttribute.Top, 1f, -11).Active = true;

            View.BringSubviewToFront(this.MoveNextUIButton);
        }

        private void MoveNextUIButton_TouchUpInside(object sender, EventArgs e)
        {
            MoveToNextViewController();
        }

        private void PageViewController_DidFinishAnimating(object sender, UIPageViewFinishedAnimationEventArgs e)
        {
            var totalViewControllers = Enum.GetValues(typeof(Enums.ThingsToDo)).Cast<Enums.ThingsToDo>().ToList().Count;
            var currentIndex = GetCurrentIndex();
            if (currentIndex < (totalViewControllers - 1))
            {
                this.MoveNextUIButton.SetImage(UIImage.FromBundle("RightArrow"), UIControlState.Normal);
            }
            else if (currentIndex == (totalViewControllers - 1))
            {
                this.MoveNextUIButton.SetImage(UIImage.FromBundle("LeftArrow"), UIControlState.Normal);
            }
        }

        private int GetCurrentIndex()
        {
            var currentIndexEnum = (this.PageViewController.ViewControllers.LastOrDefault() as ThingsToDoItemViewController)?.ThingsToDoItem ?? Enums.ThingsToDo.Rizes;

            return (int)currentIndexEnum;
        }

        private void MoveToNextViewController()
        {
            var currentIndex = (int)GetCurrentIndex();

            var totalViewControllers = Enum.GetValues(typeof(Enums.ThingsToDo)).Cast<Enums.ThingsToDo>().ToList().Count;

            if (currentIndex < (totalViewControllers - 1))
            {
                var currentViewController = this.PageViewController.ViewControllers.FirstOrDefault(vc => (int)(vc as ThingsToDoItemViewController).ThingsToDoItem == currentIndex);

                if (currentViewController == null)
                    return;

                var next = this.PageViewController.DataSource.GetNextViewController(this.PageViewController, currentViewController);
                this.PageViewController.SetViewControllers(new UIViewController[] { next }, UIPageViewControllerNavigationDirection.Forward, true, null);

                if((next as ThingsToDoItemViewController)?.ThingsToDoItem == Enums.ThingsToDo.AroundMykonos)
                {
                    this.MoveNextUIButton.SetImage(UIImage.FromBundle("LeftArrow"), UIControlState.Normal);                   
                }
                else
                {
                    this.MoveNextUIButton.SetImage(UIImage.FromBundle("RightArrow"), UIControlState.Normal);
                }
            }
            else if(currentIndex == totalViewControllers - 1)
            {
                var startViewController = this.ViewControllerAtIndex(0) as ThingsToDoItemViewController;
                this.PageViewController.SetViewControllers(new UIViewController[] { startViewController }, UIPageViewControllerNavigationDirection.Forward, false, null);
                this.MoveNextUIButton.SetImage(UIImage.FromBundle("RightArrow"), UIControlState.Normal);
            }
        }

        public override void DisposeSubscriptions()
        {
            this.MoveNextUIButton.TouchUpInside -= MoveNextUIButton_TouchUpInside;
            this.PageViewController.DidFinishAnimating -= PageViewController_DidFinishAnimating;

            this.MoveNextUIButton?.RemoveFromSuperview();
            this.MoveNextUIButton?.Dispose();

            base.DisposeSubscriptions();
        }

        public UIViewController ViewControllerAtIndex(int index)
        {
            if (this.ThingsToDoItemsViewControllers == null)
                this.ThingsToDoItemsViewControllers = new Dictionary<int, UIViewController>();

            UIViewController viewControllerForIndex;
            if(this.ThingsToDoItemsViewControllers.TryGetValue(index,out viewControllerForIndex))
            {
                return viewControllerForIndex;
            }
            else
            {
                var thingsToDoItemViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController("ThingsToDoItemViewController") as ThingsToDoItemViewController;
                thingsToDoItemViewController.ThingsToDoItem = Enum.GetValues(typeof(Enums.ThingsToDo)).Cast<Enums.ThingsToDo>().ToList().ElementAt(index);

                this.ThingsToDoItemsViewControllers.TryAdd(index,thingsToDoItemViewController);

                return thingsToDoItemViewController;
            }
        }

        private class PageViewControllerDataSource : UIPageViewControllerDataSource
        {            
            private WeakReference<ThingsToDoViewController> WeakThingsToDoViewController { get; set; }
            private List<Enums.ThingsToDo> ThingsToDo { get; set; }

            public PageViewControllerDataSource(ThingsToDoViewController thingsToDoViewController, List<Enums.ThingsToDo> thingsToDo)
            {
                this.WeakThingsToDoViewController = new WeakReference<ThingsToDoViewController>(thingsToDoViewController);
                this.ThingsToDo = thingsToDo;
            }

            public override UIViewController GetPreviousViewController(UIPageViewController pageViewController, UIViewController referenceViewController)
            {
                var vc = referenceViewController as ThingsToDoItemViewController;
                var index = (int)vc.ThingsToDoItem;
                if (index == 0)
                {
                    return null;
                }
                else
                {
                    index--;
                    if (this.WeakThingsToDoViewController.TryGetTarget(out ThingsToDoViewController parentViewController))
                    {                       
                        return parentViewController.ViewControllerAtIndex(index);
                    }
                    return null;
                }
            }

            public override UIViewController GetNextViewController(UIPageViewController pageViewController, UIViewController referenceViewController)
            {
                var vc = referenceViewController as ThingsToDoItemViewController;
                var index = (int)vc.ThingsToDoItem;
                               
                if (index + 1 == this.ThingsToDo.Count)
                {
                    return null;
                }
                else
                {
                    index++;
                    if (this.WeakThingsToDoViewController.TryGetTarget(out ThingsToDoViewController parentViewController))
                    {                        
                        return parentViewController.ViewControllerAtIndex(index);
                    }
                    return null;
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(ThingsToDoViewController));
            base.Dispose(disposing);
        }
    }
}