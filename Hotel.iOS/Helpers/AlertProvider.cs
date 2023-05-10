using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading;
using Framework.Common;
using Hotel.iOS.Interfaces;
using Microsoft.Maui.ApplicationModel;
using UIKit;

namespace Hotel.iOS.Helpers
{
    public class AlertProvider: IAlertProvider        
    {
        private UIAlertController GenericAlertController { get; set; }
        private IOnClickListener ButtonClickListener { get; set; }
        private Subject<object> TimerSubject { get; set; }
        private IDisposable TimerSubscription { get; set; }
        private IObservable<object> TimerObservable { get; set; }

        public AlertProvider()
        {

        }

        public void Show(string message, IOnClickListener buttonClickListener = null)
        {
            this.GenericAlertController = UIAlertController.Create(Constants.HotelName, message, UIAlertControllerStyle.Alert);
            this.ButtonClickListener = buttonClickListener;
            this.GenericAlertController.AddAction(UIAlertAction.Create("OK", UIAlertActionStyle.Default, (action) =>
            {
                this.ButtonClickListener?.OnClick();

                Dismiss();                
            }));

            UIApplication.SharedApplication.KeyWindow.RootViewController.PresentViewController(this.GenericAlertController, true, null);           
        }

        public void ShowAndAutoDismiss(string message,IOnClickListener buttonClickListener=null)
        {
            this.GenericAlertController = UIAlertController.Create(Constants.HotelName, message, UIAlertControllerStyle.Alert);
            this.ButtonClickListener = buttonClickListener;
            this.GenericAlertController.AddAction(UIAlertAction.Create("OK",UIAlertActionStyle.Default, (action) =>
            {
                this.ButtonClickListener?.OnClick();

                Dismiss();

            }));

            UIApplication.SharedApplication.KeyWindow.RootViewController.PresentViewController(this.GenericAlertController,true,null);

            this.TimerSubject = new Subject<object>();

            Func<Exception, IObservable<object>> myExceptionHandler = (ex) =>
            {
                if(ex is TimeoutException)
                {
                    MainThread.BeginInvokeOnMainThread(() => {
                        if (!this.GenericAlertController?.IsBeingDismissed ?? false)
                            this.GenericAlertController?.DismissViewController(animated: true, completionHandler: null);

                    });                    
                }
                return Observable.Empty<object>();
            };

            this.TimerObservable = this.TimerSubject.AsObservable()           
            .Timeout(TimeSpan.FromSeconds(Constants.AlertShowDurationSecondsShort))
            .Catch(myExceptionHandler);

           this.TimerSubscription = this.TimerObservable
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext:(obj)=> {

                });
        }

        public void Dismiss()
        {
            this.TimerSubscription?.Dispose();
            this.TimerSubject?.Dispose();            
            this.TimerObservable = null;

            if (!this.GenericAlertController?.IsBeingDismissed ?? false)
	            this.GenericAlertController?.DismissViewController(animated: true, completionHandler: null);

            this.GenericAlertController = null;

            this.ButtonClickListener = null;
        }
    }
}
