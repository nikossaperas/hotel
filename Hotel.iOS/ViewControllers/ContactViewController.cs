using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Framework.Common;
using Hotel.iOS.Helpers;
using UIKit;

namespace Hotel.iOS
{
    public partial class ContactViewController : AbstractViewController
    {
        private IDisposable _phoneClickObservable;
        private IDisposable _mailClickObservable;

        public ContactViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        private void Initialize()
        {
            this.Title = "Contact";
        }

        public override void Activated()
        {
            BindSubscriptions();
            base.Activated();
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();
            base.DeActivated();
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);
            this.NavigationController.NavigationBar.Hidden = false;
            if (this.NavigationController.NavigationBar.TopItem != null)
            {
                this.NavigationController.NavigationBar.TopItem.Title = "Home";
            }

            BindSubscriptions();
        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            this._phoneClickObservable?.Dispose();
            this._phoneClickObservable = null;

            this._mailClickObservable?.Dispose();
            this._mailClickObservable = null;

            base.DisposeSubscriptions();
        }

        public override void BindSubscriptions()
        {
            this._phoneClickObservable = this._phoneClickObservable ?? Observable.FromEventPattern(
              handler => this.PhoneUIButton.TouchUpInside += handler,
              handler => this.PhoneUIButton.TouchUpInside -= handler)
          .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
          .SelectMany(x => x.Take(1))
          .SubscribeOn(TaskPoolScheduler.Default)
          .ObserveOn(SynchronizationContext.Current)
          .Subscribe(onNext: (obj) =>
          {
              UIApplication.SharedApplication.OpenUrl(Foundation.NSUrl.FromString("telprompt://6942487224"));
          });


            this._mailClickObservable = this._mailClickObservable ?? Observable.FromEventPattern(
             handler => this.MailUIButton.TouchUpInside += handler,
             handler => this.MailUIButton.TouchUpInside -= handler)
         .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
         .SelectMany(x => x.Take(1))
         .SubscribeOn(TaskPoolScheduler.Default)
         .ObserveOn(SynchronizationContext.Current)
         .Subscribe(onNext: (obj) =>
         {
             UIApplication.SharedApplication.OpenUrl(Foundation.NSUrl.FromString("mailto:ilianthoshouses@gmail.com"));
         });


            base.BindSubscriptions();
        }
    }
}