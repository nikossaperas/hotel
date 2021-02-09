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
        private IDisposable _thingsToDoClickObservable;
        private IDisposable _mapClickObservable;
        private IDisposable _eventsClickObservable;
        private IDisposable _informationClickObservable;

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
            this._thingsToDoClickObservable?.Dispose();
            this._thingsToDoClickObservable = GetButtonClickObservable(this.ThingsToDoButton, iOSEnums.Controllers.ThingsToDoViewController);

            this._mapClickObservable?.Dispose();
            this._mapClickObservable = GetButtonClickObservable(this.MapUIButton, iOSEnums.Controllers.MapViewController);

            this._eventsClickObservable?.Dispose();
            this._eventsClickObservable = GetButtonClickObservable(this.EventsUIButton, iOSEnums.Controllers.EventsViewController);

            this._informationClickObservable?.Dispose();
            this._informationClickObservable = GetButtonClickObservable(this.InformationUIButton,iOSEnums.Controllers.InformationViewController);
        }

        private IDisposable GetButtonClickObservable(UIButton button,iOSEnums.Controllers targetController)
        {
	       return Observable.FromEventPattern(
			        handler => button.TouchUpInside += handler,
			        handler => button.TouchUpInside -= handler)
		        .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
		        .SelectMany(x => x.Take(1))
		        .SubscribeOn(TaskPoolScheduler.Default)
		        .ObserveOn(SynchronizationContext.Current)
		        .Subscribe(onNext: (obj) =>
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

		        });
		}

        private void DisposeSubscriptions()
        {
            this._thingsToDoClickObservable?.Dispose();
            this._thingsToDoClickObservable = null;

            this._mapClickObservable?.Dispose();
            this._mapClickObservable = null;

            this._eventsClickObservable?.Dispose();
            this._eventsClickObservable = null;

            this._informationClickObservable?.Dispose();
            this._informationClickObservable = null;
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