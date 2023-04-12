using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using Foundation;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Helpers;
using Hotel.iOS.Interfaces;
using Hotel.iOS.Listeners;
using Microsoft.AppCenter.Analytics;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
//using TTGSnackBar;
using UIKit;
using Xamarin.Essentials;
using Hotel.iOS.Factories;
using Firebase.Database;
using System.Reactive.Subjects;
using Hotel.iOS.Services;
using System.Net;

namespace Hotel.iOS
{
    public partial class BreakfastRequestBasketViewController : AbstractViewController, INotesViewCotroller
    {
        private CancellationTokenSource GetMenuCTS { get; set; }
        private IDisposable BasketSubscription { get; set; }
        private BreakfastRequest BreakfastRequest { get; set; }
        private NotesViewController NotesViewController { get; set; }
        private ClickRegulator SubmitButtonRequlator { get; set; }
        private int BreakfastRequestNoPartnerResponseEllapsedTime = default(int);
        private CustomAlertViewController BreakfastRequestDialog { get; set; }
        private DatabaseReference FirebaseStatusDatabaseReference { get; set; }
        public Subject<BreakfastRequest> ServiceRequestSubject { get; set; }
        private IObservable<BreakfastRequest> ServiceRequestObservable { get; set; }
        private IDisposable ServiceRequestSubscription { get; set; }
        private DatabaseReference FirebaseBreakfastMenuVersionReference { get; set; }
        private nuint? FirebaseBreakfastMenuVersionReferenceObserver { get; set; }

        public BreakfastRequestBasketViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        private void Initialize()
        {
            this.SubmitBreakfastRequestButton.Layer.CornerRadius = 4;
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            this.Title = "Breakfast Request";
            this.NavigationController.NavigationBar.Hidden = false;

            this.NotesTextField.Layer.BorderColor = UIHelpers.GetPrimaryLightColor();
            this.NotesTextField.Layer.CornerRadius = 4;
            this.NotesTextField.Layer.BorderWidth = 2f;

            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
            CancelBreakfastServiceRequest();
            DisposeSubscriptions();

            if (this.IsMovingFromParentViewController)
                this.View.DisposeEx();

            base.ViewWillDisappear(animated);
        }

        private void InitFlow()
        {
            if (ServicesProvider.BreakfastRequestBasket.GetBasketCount() == 0 || ServicesProvider.BreakfastRequestBasket.IsBreakfastRequestCompleted)
            {
                var currentViewController = UIHelpers.GetCurrentViewController();
                if (currentViewController is BreakfastRequestBasketViewController)
                    (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);

                return;
            }

            BreakfastRequestTableViewStartLoading();

            BreakfastRequestButtonStopLoading();

            CreateBreakfastMenuVersionSubscriptions();
        }

        private void CreateBreakfastMenuVersionSubscriptions()
        {
            if (this.FirebaseBreakfastMenuVersionReferenceObserver != null)
                this.FirebaseBreakfastMenuVersionReference?.RemoveObserver((nuint)FirebaseBreakfastMenuVersionReferenceObserver);

            this.FirebaseBreakfastMenuVersionReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Utils.GetBreakfastMenuVersionUrl());

            this.FirebaseBreakfastMenuVersionReferenceObserver = this.FirebaseBreakfastMenuVersionReference.ObserveEvent(DataEventType.Value, snapshot =>
            {
                string latestMenuVersion = snapshot.GetValue()?.ToString();
                HandleBreakfastMenuVersion(latestMenuVersion);
            });
        }

        public void HandleBreakfastMenuVersion(string newVersion)
        {
            //Make an async call to get the breakfast menu model from the server
            Task.Run(async () =>
            {
                this.GetMenuCTS = new CancellationTokenSource();
                string menuJsonString = await iOSUtils.GetJson(Urls.GetBreakfastMenuUrl(), this.GetMenuCTS.Token, null);
                if (!string.IsNullOrEmpty(menuJsonString))
                {
                    ServicesProvider.Cache.Set(Enums.CacheItem.BreakfastMenu.ToString(), menuJsonString, TimeSpan.FromDays(365));

                    BreakfastMenu breakfastMenuModel = JsonConvert.DeserializeObject<BreakfastMenu>(menuJsonString);

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        HandleBreakfstMenuModel(breakfastMenuModel, null);
                    });
                }
                else
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        HandleBreakfstMenuModel(null, iOSConstants.GeneralErrorMessage);
                    });
                }
            });
        }

        public void HandleBreakfstMenuModel(BreakfastMenu menu, string message)
        {
            BreakfastRequestTableViewStopLoading();

            if (menu != null)
            {
                ServicesProvider.BreakfastRequestBasket.SetMenuModel(menu.ToBreakfastMenuItemFlatModels(), menu.Version);
                ServicesProvider.BreakfastRequestBasket.UpdateBasketItemsFromLatestMenu();

                this.BreakfastRequestBasketTableView.Source = new BreakfastRequestBasketTableViewSource();
                this.BreakfastRequestBasketTableView.ReloadData();

                this.SubmitButtonRequlator.Reset(nameof(SubmitBreakfastRequestButton_TouchUpInside));
            }
            else
            {
                //Show Snackbar!
                //TTGSnackbar messageSnackBar = new TTGSnackbar(!string.IsNullOrEmpty(message) ? message : iOSConstants.GeneralErrorMessage)
                //{
                //    Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSecondsShort),
                //    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                //};
                //messageSnackBar.Show();
            }
        }

        public override void BindSubscriptions()
        {
            this.BasketSubscription?.Dispose();
            this.BasketSubscription = ServicesProvider.BreakfastRequestBasket.Notifications
            .Subscribe(onNext:
                 (obj) =>
                 {
                     MainThread.BeginInvokeOnMainThread(() =>
                     {
                         UpdateBasketView();
                     });
                 });

            this.NotesTextField.ShouldBeginEditing += NotesTextFieldBeginEditing;

            this.SubmitButtonRequlator = new ClickRegulator();
            this.SubmitButtonRequlator.GetAndSet(nameof(SubmitBreakfastRequestButton_TouchUpInside));
            this.SubmitBreakfastRequestButton.TouchUpInside += SubmitBreakfastRequestButton_TouchUpInside;
        }

        private void SubmitBreakfastRequestButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.SubmitButtonRequlator.GetAndSet(nameof(SubmitBreakfastRequestButton_TouchUpInside)))
                return;

            try
            {
                BreakfastRequestButtonStartLoading();

                string notes = this.NotesTextField.Text;

                _ = Task.Run(async () =>
                {
                    //Check that all items are available
                    var breakfastBasketItems = ServicesProvider.BreakfastRequestBasket.GetBasketItems();
                    if (breakfastBasketItems.All(i => i.IsAvailable))
                    {
                        await RequestBreakfast(notes);
                    }
                    else
                    {
                        MainThread.BeginInvokeOnMainThread(() =>
                        {

                            BreakfastRequestButtonStopLoading();

                            //TTGSnackbar messageSnackBar = new TTGSnackbar(iOSConstants.BreakfastItemsUnavailable)
                            //{
                            //    Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSecondsShort),
                            //    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                            //};
                            //messageSnackBar.Show();

                        });

                        this.BreakfastRequestNoPartnerResponseEllapsedTime = default(int);
                        this.SubmitButtonRequlator.Reset(nameof(SubmitBreakfastRequestButton_TouchUpInside));
                    }
                });
            }
            catch (Exception ex)
            {
                BreakfastRequestButtonStopLoading();
                Crashes.TrackError(ex);
            }
        }

        private async Task RequestBreakfast(string notes)
        {
            try
            {
                //Post the Breakfast Menu request
                string appCenterInstallId = (UIApplication.SharedApplication.Delegate as AppDelegate)?.InstallationId;
                string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
                string roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();

                this.BreakfastRequest = BreakfastRequestModelFactory.NewBreakfastRequest(appCenterInstallId, reservationCode, roomNumber, notes, ServicesProvider.BreakfastRequestBasket.GetBasketItems());

                string breakfastRequestKey = null;
                bool refreshMenu = false;
                bool isRealTime = false;
                bool successResult = false;

                string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                Dictionary<string, string> headers = new Dictionary<string, string>();
                headers.Add("ServerAPIToken", serverAPIToken);

                string breakfastRequestResultJsonString = await iOSUtils.PostJson(Urls.GetPostBreakfastRequestUrl(), JsonConvert.SerializeObject(this.BreakfastRequest), CancellationToken.None, headers);
                SubmitBreakfastRequestResult submitBreakfastRequestResult = (JsonConvert.DeserializeObject<SubmitBreakfastRequestResult>(breakfastRequestResultJsonString));
                breakfastRequestKey = submitBreakfastRequestResult?.Key;
                refreshMenu = submitBreakfastRequestResult?.MenuChanged ?? false;
                successResult = true;

                //Check the Cache first for the Hotelconfiguration object - if not exists make the web request and store it
                string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
                if (string.IsNullOrEmpty(hotelConfigurationJsonString))
                {
                    Tuple<bool, string, HttpStatusCode?> isRealTimeResult = await iOSUtils.GetJsonAsync(Urls.GetHotelConfiguration(), CancellationToken.None, headers);

                    bool requestSuccess = isRealTimeResult.Item1;
                    hotelConfigurationJsonString = isRealTimeResult.Item2;

                    if (requestSuccess)
                    {
                        ServicesProvider.Cache.Set(Enums.CacheItem.HotelConfiguration.ToString(), hotelConfigurationJsonString, TimeSpan.FromDays(365));
                    }
                }

                if (!string.IsNullOrEmpty(hotelConfigurationJsonString))
                {
                    HotelConfiguration servicesConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString);
                    servicesConfiguration.ServicesConfiguration.TryGetValue(Enums.RoomServices.Breakfast.ToString(), out bool isRelaTimeValue);
                    isRealTime = isRelaTimeValue;
                }

                BeginInvokeOnMainThread(() =>
                {

                    if (!UIHelpers.IsViewControllerVisible(this))
                        return;

                    HandleServiceRequestResponse(successResult, isRealTime, breakfastRequestKey, refreshMenu);
                });

            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private void HandleServiceRequestResponse(bool isSuccess, bool isRealTime, string breakfastRequestKey, bool refreshMenu)
        {
            if (!isSuccess || string.IsNullOrEmpty(breakfastRequestKey))
            {
                BreakfastRequestButtonStopLoading();
                this.BreakfastRequestNoPartnerResponseEllapsedTime = default(int);
                this.SubmitButtonRequlator?.Reset(nameof(SubmitBreakfastRequestButton_TouchUpInside));

                //TTGSnackbar messageSnackBar = new TTGSnackbar(iOSConstants.GeneralErrorMessage)
                //{
                //    Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSecondsShort),
                //    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                //};
                //messageSnackBar.Show();
            }
            else
            {
                if (this.BreakfastRequest != null && !string.IsNullOrEmpty(breakfastRequestKey))
                {
                    this.BreakfastRequest.Key = breakfastRequestKey;
                    this.BreakfastRequest.Status = isRealTime ? Enums.BasicServiceRequestsStatus.Received : Enums.BasicServiceRequestsStatus.Keep;

                    CreateServiceRequestSubscription();

                    //Subscribe to Firebase to listen for updates on the Service Request
                    this.FirebaseStatusDatabaseReference?.RemoveAllObservers();

                    this.FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Utils.GetServiceRequestUrl<BreakfastRequest>()).GetChild(this.BreakfastRequest.Key).GetChild("Status");

                    this.FirebaseStatusDatabaseReference.ObserveEvent(DataEventType.Value, snapshot =>
                    {
                        BreakfastRequest breakfastRequest = BreakfastRequestModelFactory.FromStatusAndKey((snapshot.GetValue()).ToString(), this.BreakfastRequest.Key);

                        this.BreakfastRequest.Status = breakfastRequest.Status;

                        if (BreakfastRequest.Status == Enums.BasicServiceRequestsStatus.Received)
                        {

                        }
                        else if (BreakfastRequest.Status == Enums.BasicServiceRequestsStatus.SystemCanceled)
                        {

                        }
                        else
                        {
                            Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                            {
                                BreakfastRequestButtonStopLoading();
                            });

                            this.ServiceRequestSubject?.OnNext(this.BreakfastRequest);
                        }
                    });

                }
                else
                {
                    if (refreshMenu)
                    {
                        BreakfastRequestButtonStopLoading();

                        InitFlow();

                        //TTGSnackbar messageSnackBar = new TTGSnackbar(iOSConstants.BreakfastSubmitReviewBasket)
                        //{
                        //    Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSecondsShort),
                        //    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                        //};
                        //messageSnackBar.Show();
                    }
                }
            }
        }

        private void BreakfastRequestButtonStopLoading()
        {
            this.SubmitBreakfastRequestActivityIndicator.Hidden = true;
            this.SubmitBreakfastRequestActivityIndicator.StopAnimating();
        }

        private void BreakfastRequestButtonStartLoading()
        {
            this.SubmitBreakfastRequestActivityIndicator.Hidden = false;
            this.SubmitBreakfastRequestActivityIndicator.StartAnimating();
        }

        private void BreakfastRequestTableViewStartLoading()
        {
            this.BreakfastRequestBasketTableViewLoadingActivityIndicator.Hidden = false;
            this.BreakfastRequestBasketTableViewLoadingActivityIndicator.StartAnimating();
        }

        private void BreakfastRequestTableViewStopLoading()
        {
            this.BreakfastRequestBasketTableViewLoadingActivityIndicator.Hidden = true;
            this.BreakfastRequestBasketTableViewLoadingActivityIndicator.StopAnimating();
        }

        private void CreateServiceRequestSubscription()
        {
            DisposeServiceRequestSubscriptions();

            this.ServiceRequestSubject = new Subject<BreakfastRequest>();

            Func<Exception, IObservable<BreakfastRequest>> myExceptionHandler = (ex) =>
            {
                if (ex is TimeoutException)
                {
                    this.BreakfastRequestNoPartnerResponseEllapsedTime += 15;

                    var minutes = (TimeSpan.FromSeconds(this.BreakfastRequestNoPartnerResponseEllapsedTime)).Minutes;
                    var keepwaiting = minutes < 3;

                    Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                    {
                        var minutesString = string.Empty;

                        if (minutes >= 1)
                        {
                            minutesString = minutes.ToString();
                            if (this.BreakfastRequestNoPartnerResponseEllapsedTime % 60 == 30)
                            {
                                minutesString += ".5";
                            }
                            else if ((this.BreakfastRequestNoPartnerResponseEllapsedTime - 15) > 0 && (this.BreakfastRequestNoPartnerResponseEllapsedTime - 15) % 60 == 30)
                            {
                                minutesString += ".5";
                            }
                        }

                        if (keepwaiting)
                        {
                            var replacementmessage = !string.IsNullOrEmpty(minutesString) ? $"{minutesString} minute(s)" : $"{this.BreakfastRequestNoPartnerResponseEllapsedTime} seconds";

                            var message = "{0} passed and the hotel staff is not responding. \n We can keep your request and notify you upon response or discard it.";

                            if (this.BreakfastRequestDialog != null && UIHelpers.IsViewControllerVisible(this.BreakfastRequestDialog))
                            {
                                this.BreakfastRequestDialog.SetMessageAndAnimation(String.Format(message, replacementmessage), cancelAnimation: false);
                            }
                            else
                            {
                                this.BreakfastRequestDialog?.DismissViewController(false, null);
                                this.BreakfastRequestDialog = CustomAlertViewController.Create();
                                this.BreakfastRequestDialog.Show(String.Format(message, "15 seconds"),
                                                                "DISCARD", "KEEP", "transfer_request_loading",
                                                                new BreakfastRequestAlertDialogClickListener(this, null), false);
                            }
                        }
                        //After 3 minutes do not let the user wait any more - promt cancel dialog
                        else
                        {
                            var message = "Seems that the hotel staff is not available at the moment. \n We can keep your request and notify you upon response or discard it.";

                            if (this.BreakfastRequestDialog != null && UIHelpers.IsViewControllerVisible(this.BreakfastRequestDialog))
                            {
                                this.BreakfastRequestDialog.SetMessageAndAnimation(message, cancelAnimation: true);
                            }
                            else
                            {
                                this.BreakfastRequestDialog?.DismissViewController(false, null);
                                this.BreakfastRequestDialog = CustomAlertViewController.Create();
                                this.BreakfastRequestDialog.Show(message,
                                                                "DISCARD", "KEEP", "transfer_request_loading",
                                                                new BreakfastRequestAlertDialogClickListener(this, null), false);
                            }
                        }

                    });

                    if (keepwaiting)
                    {
                        return this.ServiceRequestObservable;
                    }
                    else
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeServiceRequestSubscriptions();

                        return Observable.Empty<BreakfastRequest>();
                    }
                }
                else
                {
                    DisposeFirebaseSubscriptions();
                    DisposeServiceRequestSubscriptions();

                    return Observable.Empty<BreakfastRequest>();
                }
            };

            this.ServiceRequestObservable = this.ServiceRequestSubject.AsObservable()
            .Timeout(TimeSpan.FromSeconds(15))
            .Catch(myExceptionHandler);

            Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
            {
                this.ServiceRequestSubscription = this.ServiceRequestObservable.SubscribeOn(TaskPoolScheduler.Default).ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (response) =>
                {
                    //Hide any timeout pop ups 
                    this.BreakfastRequestDialog = this.BreakfastRequestDialog ?? CustomAlertViewController.Create();

                    if (response.Status == Enums.BasicServiceRequestsStatus.Accepted)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeServiceRequestSubscriptions();

                        ServicesProvider.BreakfastRequestBasket.ClearBasket();
                        ServicesProvider.BreakfastRequestBasket.CompleteBreakfastRequest();

                        var message = "Hotel stuff Accepted your request!";

                        if (this.BreakfastRequestDialog != null && UIHelpers.IsViewControllerVisible(this.BreakfastRequestDialog))
                        {
                            this.BreakfastRequestDialog.SetMessagePositiveButtonTextAnimationAndListener(message, "OK", true, new BreakfastRequestAlertDialogClickListener(this, response.Status));
                            this.BreakfastRequestDialog.SetAnimationAndPlay("requested_service_accepted");
                            this.BreakfastRequestDialog.SetNegativeButtonText(null);
                        }
                        else
                        {
                            this.BreakfastRequestDialog?.DismissViewController(false, null);
                            this.BreakfastRequestDialog = CustomAlertViewController.Create();
                            this.BreakfastRequestDialog.Show(message, "OK!", string.Empty, "requested_service_accepted", new BreakfastRequestAlertDialogClickListener(this, response.Status), true);
                            this.BreakfastRequestDialog.SetAnimationAndPlay("requested_service_accepted");
                        }
                    }
                    else if (response.Status == Enums.BasicServiceRequestsStatus.Received)
                    {

                    }
                    else if (response.Status == Enums.BasicServiceRequestsStatus.SystemCanceled)
                    {

                    }
                    else if (response.Status == Enums.BasicServiceRequestsStatus.Declined)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeServiceRequestSubscriptions();

                        var message = "Hotel stuff Declined your request";

                        if (this.BreakfastRequestDialog != null && UIHelpers.IsViewControllerVisible(this.BreakfastRequestDialog))
                        {
                            this.BreakfastRequestDialog.SetMessagePositiveButtonTextAnimationAndListener(message, "OK", true, new BreakfastRequestAlertDialogClickListener(this, response.Status));
                            this.BreakfastRequestDialog.SetAnimationAndPlay("requested_service_declined");
                            this.BreakfastRequestDialog.SetNegativeButtonText(null);
                        }
                        else
                        {
                            this.BreakfastRequestDialog?.DismissViewController(false, null);
                            this.BreakfastRequestDialog = CustomAlertViewController.Create();
                            this.BreakfastRequestDialog.Show(message, "OK", string.Empty, "requested_service_declined", new BreakfastRequestAlertDialogClickListener(this, response.Status), true);
                            this.BreakfastRequestDialog.SetAnimationAndPlay("requested_service_declined");
                        }
                    }
                });
            });

        }

        public void HandleServiceRequestDialogSelection(Enums.BasicServiceRequestsStatus action)
        {
            switch (action)
            {
                case Enums.BasicServiceRequestsStatus.Accepted:
                    {
                        InitFlow();
                        break;
                    }
                case Enums.BasicServiceRequestsStatus.UserCanceled:

                    //Pressed Cancel - do not wait any more and cancel the request
                    DisposeFirebaseSubscriptions();

                    //Update the status of the service request to canceled
                    UpdateBreakfastServiceRequestStatus(Enums.BasicServiceRequestsStatus.UserCanceled);

                    this.BreakfastRequestNoPartnerResponseEllapsedTime = default(int);

                    DisposeServiceRequestSubscriptions();

                    BreakfastRequestButtonStopLoading();

                    this.SubmitButtonRequlator.Reset(nameof(SubmitBreakfastRequestButton_TouchUpInside));

                    break;
                case Enums.BasicServiceRequestsStatus.Keep:

                    //Pressed Keep
                    DisposeFirebaseSubscriptions();

                    //Show the loader
                    BreakfastRequestButtonStartLoading();

                    //Update the status of the service request to Keep
                    Task.Run(async () =>
                    {
                        bool result = await UpdateBreakfastServiceRequestStatusAsync(Enums.BasicServiceRequestsStatus.Keep);
                        if (result)
                        {
                            if (this.BreakfastRequest != null)
                                this.BreakfastRequest.Status = Enums.BasicServiceRequestsStatus.Keep;

                            Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                            {
                                if (!UIHelpers.IsViewControllerVisible(this))
                                    return;

                                BreakfastRequestButtonStopLoading();

                                //TTGSnackbar messageSnackbar = new TTGSnackbar($"{Constants.HotelName} will notify you about your request.")
                                //{
                                //    Duration = TimeSpan.FromDays(365),
                                //    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                                //};
                                //messageSnackbar.ActionText = "OK";
                                //messageSnackbar.ActionTextColor = UIColor.White;
                                //messageSnackbar.ActionBlock = (snackBar) =>
                                //{
                                //    ServicesProvider.BreakfastRequestBasket.CompleteBreakfastRequest();
                                //    snackBar.Dismiss();
                                //    InitFlow();
                                //};
                                //messageSnackbar.Show();
                            });
                        }
                        else
                        {
                            this.SubmitButtonRequlator?.Reset(nameof(SubmitBreakfastRequestButton_TouchUpInside));

                            Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                            {
                                BreakfastRequestButtonStopLoading();
                            });
                        }
                    });

                    this.BreakfastRequestNoPartnerResponseEllapsedTime = default(int);

                    DisposeServiceRequestSubscriptions();

                    break;
                case Enums.BasicServiceRequestsStatus.Declined:
                    //The stuff denied the request
                    this.SubmitButtonRequlator.Reset(nameof(SubmitBreakfastRequestButton_TouchUpInside));
                    BreakfastRequestButtonStopLoading();
                    break;
            }

            this.BreakfastRequestDialog?.DismissViewController(false, null);
            this.BreakfastRequestDialog = null;
        }

        private void UpdateBasketView()
        {
            if (ServicesProvider.BreakfastRequestBasket.GetBasketCount() == 0)
            {
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
                return;
            }

            this.BreakfastRequestBasketTableView?.ReloadData();
        }

        public override void DisposeSubscriptions()
        {
            this.BreakfastRequest = null;

            //Dispose all click subscriptions on all cells!
            if (this.BreakfastRequestBasketTableView == null)
                return;

            for (int s = 0; s < this.BreakfastRequestBasketTableView.NumberOfSections(); s++)
            {
                var totalRows = this.BreakfastRequestBasketTableView.NumberOfRowsInSection(s);
                for (int i = 0; i < totalRows; i++)
                {
                    try
                    {
                        IDisposableTableCell disposableTableCell = this.BreakfastRequestBasketTableView.CellAt(NSIndexPath.FromRowSection(i, 0)) as IDisposableTableCell;
                        disposableTableCell?.DisposeSubscriptions();
                    }
                    catch (Exception ex)
                    {
                        Crashes.TrackError(ex);
                    }
                }
            }

            this.BasketSubscription?.Dispose();
            this.BasketSubscription = null;

            this.GetMenuCTS?.Dispose();
            this.GetMenuCTS = null;

            this.NotesTextField.ShouldBeginEditing -= NotesTextFieldBeginEditing;
            this.SubmitBreakfastRequestButton.TouchUpInside -= SubmitBreakfastRequestButton_TouchUpInside;

            //Menu Version Change Listener Subscription
            if (this.FirebaseBreakfastMenuVersionReferenceObserver != null)
                this.FirebaseBreakfastMenuVersionReference?.RemoveObserver((nuint)FirebaseBreakfastMenuVersionReferenceObserver);

            this.FirebaseBreakfastMenuVersionReferenceObserver = null;
            this.FirebaseBreakfastMenuVersionReference = null;

            this.SubmitButtonRequlator = null;

            if (this.NotesViewController != null)
                this.NotesViewController.DismissViewController(false, null);

            this.NotesViewController = null;

            this.BreakfastRequestDialog?.DismissViewController(false, null);
            this.BreakfastRequestDialog = null;

            BreakfastRequestButtonStopLoading();

            DisposeFirebaseSubscriptions();

            DisposeServiceRequestSubscriptions();

            base.DisposeSubscriptions();
        }

        public void DisposeServiceRequestSubscriptions()
        {
            this.ServiceRequestSubscription?.Dispose();
            this.ServiceRequestSubscription = null;

            this.ServiceRequestSubject?.Dispose();
            this.ServiceRequestSubject = null;

            this.ServiceRequestObservable = null;
        }

        public void DisposeFirebaseSubscriptions()
        {
            this.FirebaseStatusDatabaseReference?.RemoveAllObservers();
            this.FirebaseStatusDatabaseReference = null;
        }

        public override void Activated()
        {
            BindSubscriptions();
            InitFlow();
            base.Activated();
        }

        public override void DeActivated()
        {
            CancelBreakfastServiceRequestOnBackground();
            DisposeSubscriptions();
            base.DeActivated();
        }

        private void CancelBreakfastServiceRequest()
        {
            if (this.BreakfastRequest?.Key == null)
                return;

            string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
            if (string.IsNullOrEmpty(hotelConfigurationJsonString))
                return;

            HotelConfiguration servicesConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString);
            servicesConfiguration.ServicesConfiguration.TryGetValue(Enums.RoomServices.Breakfast.ToString(), out bool isRealTimeValue);
            bool isRealTime = isRealTimeValue;

            //Non Real Time Requests are not canceled
            if (!isRealTime)
                return;

            Enums.BasicServiceRequestsStatus cancellableStatus = Enums.BasicServiceRequestsStatus.Received;

            if (this.BreakfastRequest.Status == cancellableStatus)
            {
                UpdateBreakfastServiceRequestStatus(Enums.BasicServiceRequestsStatus.UserCanceled, this.BreakfastRequest?.Key);
            }
        }

        private void UpdateBreakfastServiceRequestStatus(Enums.BasicServiceRequestsStatus newStatus, string key = null)
        {
            try
            {
                ServicesProvider.FirebaseClient.User.GetIdToken(new Firebase.Auth.AuthTokenHandler((token, error) =>
                {

                    Task.Run(async () =>
                    {
                        string updateStatusForKey = !string.IsNullOrEmpty(key) ? key : this.BreakfastRequest?.Key;

                        if (updateStatusForKey != null)
                        {
                            var firebaseUserToken = token;
                            var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                            var headers = new Dictionary<string, string>();
                            headers.Add("ServerAPIToken", serverAPIToken);
                            headers.Add("FirebaseUserToken", firebaseUserToken);

                            string updateMealRequestStatusURL = Urls.GetBreakfastRequestStatusUpdateUrl(updateStatusForKey, ((int)newStatus).ToString(), "NaN");

                            await iOSUtils.GetJson(updateMealRequestStatusURL, CancellationToken.None, headers);
                        }
                    });
                }));
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private async Task<bool> UpdateBreakfastServiceRequestStatusAsync(Enums.BasicServiceRequestsStatus newStatus)
        {
            try
            {
                string updateBasicServiceStatusURL = Urls.GetBreakfastRequestStatusUpdateUrl(this.BreakfastRequest.Key, ((int)newStatus).ToString(), "NaN");

                string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
                string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                var headers = new Dictionary<string, string>();
                headers.Add("ServerAPIToken", serverAPIToken);
                headers.Add("FirebaseUserToken", firebaseUserToken);

                bool response = await iOSUtils.GetAsync(updateBasicServiceStatusURL, CancellationToken.None, headers);

                return response;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
                return false;
            }
        }

        private void CancelBreakfastServiceRequestOnBackground()
        {
            try
            {
                if (this.BreakfastRequest?.Key == null)
                    return;

                //Keep the key in a local variable because DisposeSubscriptions will kill the BreakfastRequest object
                string key = this.BreakfastRequest?.Key;

                Task.Run(async () =>
                {
                    string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
                    if (string.IsNullOrEmpty(hotelConfigurationJsonString))
                        return;

                    HotelConfiguration servicesConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString);
                    servicesConfiguration.ServicesConfiguration.TryGetValue(Enums.RoomServices.Breakfast.ToString(), out bool isRealTimeValue);
                    bool isRealTime = isRealTimeValue;

                    //Non Real Time Requests are not canceled
                    if (!isRealTime)
                        return;

                    Enums.BasicServiceRequestsStatus cancellableStatus = Enums.BasicServiceRequestsStatus.Received;

                    if (this.BreakfastRequest.Status == cancellableStatus)
                    {
                        nint iOSTaskId = default;
                        iOSTaskId = UIApplication.SharedApplication.BeginBackgroundTask("CancelBreakfastServiceRequest", expirationHandler: () =>
                        {
                            Analytics.TrackEvent("Canceling Breakfast Service Request on background expired");
                            UIApplication.SharedApplication.EndBackgroundTask(iOSTaskId);
                        });

                        string firebaseUserToken = string.Empty;
                        ServicesProvider.FirebaseClient.User.GetIdToken(new Firebase.Auth.AuthTokenHandler((token, error) => { firebaseUserToken = token; }));

                        var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                        var headers = new Dictionary<string, string>();
                        headers.Add("ServerAPIToken", serverAPIToken);
                        headers.Add("FirebaseUserToken", firebaseUserToken);

                        string updateBreakfastRequestStatusURL = Urls.GetBreakfastRequestStatusUpdateUrl(key, ((int)Enums.BasicServiceRequestsStatus.UserCanceled).ToString(), "NaN");

                        await iOSUtils.GetJson(updateBreakfastRequestStatusURL, CancellationToken.None, headers);

                        UIApplication.SharedApplication.EndBackgroundTask(iOSTaskId);
                    }
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public void SetNotesText(string text)
        {
            this.NotesTextField.Text = text;
        }

        public void NotesControllerDismissed()
        {
            this.NotesViewController = null;
        }

        private bool NotesTextFieldBeginEditing(object obj)
        {
            this.NotesViewController = NotesViewController.Create();
            this.NotesViewController.SetListener(new NotesOKClickListener(this), new NotesDismissedListener(this));
            this.NotesViewController.Show(this.NotesTextField.Text);

            return false;
        }

        private class BreakfastRequestBasketTableViewSource : UITableViewSource
        {
            public BreakfastRequestBasketTableViewSource()
            {

            }

            public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
            {
                var tableCell = tableView.DequeueReusableCell("BreakfastRequestBasketItemTableViewCell");

                tableCell.SelectionStyle = UITableViewCellSelectionStyle.None;

                if (tableCell is BreakfastRequestBasketItemTableViewCell breakfastRequestBasketItemTableViewCell)
                {
                    BreakfastMenuItemFlatModel basketItem = ServicesProvider.BreakfastRequestBasket.GetBasketItems().ElementAtOrDefault(indexPath.Row)?.GetCopy();
                    if (basketItem != null)
                    {
                        breakfastRequestBasketItemTableViewCell.MakeLayout();
                        breakfastRequestBasketItemTableViewCell.UpdateContent(basketItem);
                        breakfastRequestBasketItemTableViewCell.BindSubscriptions();
                    }
                }

                return tableCell;
            }

            public override void CellDisplayingEnded(UITableView tableView, UITableViewCell cell, NSIndexPath indexPath)
            {
                if (cell is BreakfastRequestBasketItemTableViewCell breakfastRequestBasketItemTableViewCell)
                {
                    breakfastRequestBasketItemTableViewCell?.DisposeSubscriptions();
                }
            }

            public override nint RowsInSection(UITableView tableview, nint section)
            {
                return ServicesProvider.BreakfastRequestBasket.GetBasketItems().Count();
            }

            public override nint NumberOfSections(UITableView tableView)
            {
                return 1;
            }
        }

        private class BreakfastRequestAlertDialogClickListener : IOnClickListener
        {
            private WeakReference<BreakfastRequestBasketViewController> WeakServiceRequestBasketViewController;
            private Enums.BasicServiceRequestsStatus? Action;

            public BreakfastRequestAlertDialogClickListener(BreakfastRequestBasketViewController serviceRequestBasketViewController, Enums.BasicServiceRequestsStatus? action)
            {
                this.WeakServiceRequestBasketViewController = new WeakReference<BreakfastRequestBasketViewController>(serviceRequestBasketViewController);
                this.Action = action;
            }

            public void OnClick(object input)
            {
                this.WeakServiceRequestBasketViewController.TryGetTarget(out BreakfastRequestBasketViewController serviceRequestBasketViewController);

                if (this.Action != null)
                {
                    serviceRequestBasketViewController?.HandleServiceRequestDialogSelection((Enums.BasicServiceRequestsStatus)this.Action);
                }
                else
                {
                    string stringAction = input.ToString();
                    if (stringAction == "DISCARD")
                    {
                        serviceRequestBasketViewController?.HandleServiceRequestDialogSelection(Enums.BasicServiceRequestsStatus.UserCanceled);
                    }
                    else if (stringAction == "KEEP")
                    {
                        serviceRequestBasketViewController?.HandleServiceRequestDialogSelection(Enums.BasicServiceRequestsStatus.Keep);
                    }
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(BreakfastRequestBasketViewController));
            base.Dispose(disposing);
        }
    }
}
