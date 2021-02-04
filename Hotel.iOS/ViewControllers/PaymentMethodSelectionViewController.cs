using Firebase.Database;
using Foundation;
using Framework.Common;
using Framework.Models;
using Hotel.iOS.Factories;
using Hotel.iOS.Helpers;
using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using TTGSnackBar;
using UIKit;

namespace Hotel.iOS
{
    public partial class PaymentMethodSelectionViewController : AbstractViewController
    {
        public string RequestKey;
        public string RequestType;
        private IDisposable _chargeTheRoomClickObservable;
        private IDisposable _creditCardClickObservable;
        private DatabaseQuery _firebaseGetItemQuery;
        private bool _scheduled;
        private TTGSnackbar MessageSnackbar;

        public PaymentMethodSelectionViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        private void Initialize()
        {
            this.Title = "Payment Method Selection";
        }

        public override void Activated()
        {
            InitPaymentMethodSelectionFlow();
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
                this.NavigationController.NavigationBar.TopItem.Title = "Back";
            }

            InitPaymentMethodSelectionFlow();
            BindSubscriptions();            
        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            this._chargeTheRoomClickObservable?.Dispose();
            this._chargeTheRoomClickObservable = null;

            this._creditCardClickObservable?.Dispose();
            this._creditCardClickObservable = null;

            _firebaseGetItemQuery?.RemoveAllObservers();
            _firebaseGetItemQuery = null;

            base.DisposeSubscriptions();
        }

        public override void BindSubscriptions()
        {
           this._chargeTheRoomClickObservable = this._chargeTheRoomClickObservable ?? Observable.FromEventPattern(
              handler => this.ChargeTheRoomButton.TouchUpInside += handler,
              handler => this.ChargeTheRoomButton.TouchUpInside -= handler)
          .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
          .SelectMany(x => x.Take(1))
          .SubscribeOn(TaskPoolScheduler.Default)
          .ObserveOn(SynchronizationContext.Current)
          .Subscribe(onNext: (obj) =>
          {
              //TODO:Move on from here
              this.CreditCardButton.Enabled = false;              
          });
        }

        private void InitPaymentMethodSelectionFlow()
        {
            this.ChargeTheRoomButton.Enabled = false;
            this.CreditCardButton.Enabled = false;
            //TODO:Stop the progress loader

            this._firebaseGetItemQuery?.RemoveAllObservers();
                        
            switch (this.RequestType)
            {
                case nameof(TransferRequest):
                    {
                        string databaseUrl = Framework.Helpers.Utils.GetServiceRequestUrl<TransferRequest>();

                        this._firebaseGetItemQuery = this._firebaseGetItemQuery ??
                             ServicesProvider.FirebaseClient.Instance
                             .GetReferenceFromUrl(databaseUrl).GetQueryOrderedByKey().GetQueryEqualToValue(new NSString(this.RequestKey)).GetQueryLimitedToFirst(1);

                        this._firebaseGetItemQuery.ObserveSingleEvent(DataEventType.Value, (snapshot) =>
                        {
                            if (snapshot != null && snapshot.HasChildren)
                            {
                                TransferRequest transferRequest = TransferRequestModelsFactory.FromSnapshot(snapshot);
                                HandleTransferRequestItemResponse(transferRequest);
                            }
                            
                        });
                        break;
                    }
                case nameof(MealRequest):
                    {
                        string databaseUrl = Framework.Helpers.Utils.GetServiceRequestUrl<MealRequest>();
                        this._firebaseGetItemQuery = this._firebaseGetItemQuery ??
                             ServicesProvider.FirebaseClient.Instance
                             .GetReferenceFromUrl(databaseUrl).GetQueryOrderedByKey().GetQueryEqualToValue(new NSString(this.RequestKey)).GetQueryLimitedToFirst(1);

                        this._firebaseGetItemQuery.ObserveSingleEvent(DataEventType.Value, (snapshot) =>
                        {                            
                            if (snapshot != null && snapshot.HasChildren)
                            {
                                MealRequest mealRequest = MealRequestModelsFactory.FromSnapshot(snapshot);
                                HandleMealRequestItemResponse(mealRequest);
                            }
                        });

                        break;
                    }
                default:
                    {
                        break;
                    }
            }
        }

        private void HandleTransferRequestItemResponse(TransferRequest transferRequest)
        {
            this._scheduled = !string.IsNullOrEmpty(transferRequest.ScheduleTime);

            if (transferRequest.Status == Enums.TransferRequestStatus.Paid)
            {
                this.CreditCardButton.Enabled = false;
                this.ChargeTheRoomButton.Enabled = false;
                this.ChargeTheRoomActivityIndicator.StopAnimating();

                InvokeOnMainThread(() =>
                {                    
                    this.MessageSnackbar = new TTGSnackbar("Request Charged")
                    {
                        Duration = Timeout.InfiniteTimeSpan,
                        BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    };
                                   this.MessageSnackbar.ActionText = "OK";
                    this.MessageSnackbar.ActionTextColor = UIColor.White;
                    this.MessageSnackbar.ActionBlock = (t) => { t.Dismiss(); };

                    this.MessageSnackbar.Show();
                });                
            }
            else
            {
                this.CreditCardButton.Enabled = true;
                this.ChargeTheRoomButton.Enabled = true;
                this.ChargeTheRoomActivityIndicator.StopAnimating();
            }
        }

        private void HandleMealRequestItemResponse(MealRequest mealRequest)
        {
            if (mealRequest.Status == Enums.MealRequestStatus.Paid)
            {
                this.CreditCardButton.Enabled = false;
                this.ChargeTheRoomButton.Enabled = false;
                this.ChargeTheRoomActivityIndicator.StopAnimating();

                InvokeOnMainThread(() =>
                {
                    this.MessageSnackbar = new TTGSnackbar("Request Charged")
                    {
                        Duration = Timeout.InfiniteTimeSpan,
                        BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    };
                    this.MessageSnackbar.ActionText = "OK";
                    this.MessageSnackbar.ActionTextColor = UIColor.White;
                    this.MessageSnackbar.ActionBlock = (t) => { t.Dismiss(); };

                    this.MessageSnackbar.Show();
                });
            }
            else
            {
                this.CreditCardButton.Enabled = true;
                this.ChargeTheRoomButton.Enabled = true;
                this.ChargeTheRoomActivityIndicator.StopAnimating();
            }
        }        
    }
}