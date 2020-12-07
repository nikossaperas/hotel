using Framework.Common;
using Hotel.iOS.Helpers;
using System;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using UIKit;

namespace Hotel.iOS
{
    public partial class HomeMenuTableViewCell : AbstractTableViewCell
    {
        private IDisposable _goToHouseClickObservable;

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

            this._goToHouseClickObservable = this._goToHouseClickObservable ?? Observable.FromEventPattern(
                  handler => this.HomeMenuSegmentedControl.ValueChanged += handler,
                  handler => this.HomeMenuSegmentedControl.ValueChanged -= handler)
              .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
              .SelectMany(x => x.Take(1))
              .SubscribeOn(TaskPoolScheduler.Default)
              .ObserveOn(SynchronizationContext.Current)
              .Subscribe(onNext: (obj) =>
              {
                  if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
                      return;
                                  
                  var homeUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(controller => controller.Title == iOSEnums.NavigationControllers.HomeUINavigationController.ToString());
                  var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.HouseViewController.ToString());

                  ((HouseViewController)targetViewController).House = (iOSEnums.Houses)((int)this.HomeMenuSegmentedControl.SelectedSegment);

                  (homeUiNavigationController as UINavigationController)?.PushViewController(targetViewController, true);

              });

            base.BindSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            this._goToHouseClickObservable?.Dispose();
            this._goToHouseClickObservable = null;
            base.DisposeSubscriptions();
        }
    }
}