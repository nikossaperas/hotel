using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading;
using System.Threading.Tasks;
using Firebase.Database;
using Foundation;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Factories;
using Hotel.iOS.Helpers;
using Hotel.iOS.Interfaces;
using Hotel.iOS.Services;
using Microsoft.AppCenter.Analytics;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
using TTGSnackBar;
using UIKit;
using Xamarin.Essentials;
using static Hotel.iOS.Helpers.NativeDisposer;

namespace Hotel.iOS
{
    public partial class WineRequestBasketViewController : AbstractViewController
    {
        private CancellationTokenSource GetMenuCTS { get; set; }
        private ClickRegulator OrderSubmitClickRegulator;
        private IDisposable BasketSubscription;
        private WineRequest WineRequest;

        private Subject<WineRequest> WineRequestSubject { get; set; }
        private IObservable<WineRequest> WineRequestObservable { get; set; }
        private IDisposable WineRequestSubscription { get; set; }
        private DatabaseReference FirebaseStatusDatabaseReference { get; set; }

        private int WineRequestNoPartnerResponseEllapsedTime = default(int);
        private CustomAlertViewController WineRequestDialog { get; set; }

        public WineRequestBasketViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        private void Initialize()
        {
            this.OrderItemsTableView.AllowsSelection = false;
            this.SendOrderButton.Layer.CornerRadius = 4;
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            this.Title = "Wine Request";
            this.NavigationController.NavigationBar.Hidden = false;

            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
            CancelWineServiceRequest();
            DisposeSubscriptions();

            if (this.IsMovingFromParentViewController)
                this.View.DisposeEx();

            base.ViewWillDisappear(animated);
        }

        public override void Activated()
        {
            BindSubscriptions();
            InitFlow();

            base.Activated();
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();
            CancelWineServiceRequestOnBackground();            
            base.DeActivated();
        }

        private void InitFlow()
        {
            if (ServicesProvider.WineRequestBasket.IsWineRequestCompleted)
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);

            var basketCount = ServicesProvider.WineRequestBasket.GetBasketCount();
            if (basketCount == 0)
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);

            this.SendOrderActivityIndicator.Hidden = true;

            this.OrderItemsTableView.Source = new WineRequestBasketItemsTableViewSource();
            this.OrderItemsTableView.ReloadData();

            this.OrderTotalLabel.Text = $"Total {Utils.MoneyDecimalToString(ServicesProvider.WineRequestBasket.GetBasketTotal())} €";
        }

        public override void BindSubscriptions()
        {
            this.OrderSubmitClickRegulator = new ClickRegulator();

            this.SendOrderButton.TouchUpInside += SendOrderButton_TouchUpInside;

            this.BasketSubscription?.Dispose();
            this.BasketSubscription = ServicesProvider.WineRequestBasket.Notifications.Subscribe(onNext: (obj) =>
            {
                UpdateBasketView();
            });

            base.BindSubscriptions();
        }

        private void SendOrderButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.OrderSubmitClickRegulator.GetAndSet(nameof(SendOrderButton_TouchUpInside)))
                return;

            SubmitWineOrder();
        }

        private void UpdateBasketView()
        {
            if (ServicesProvider.WineRequestBasket.GetBasketCount() == 0)
            {
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
            }
            else
            {
                this.OrderItemsTableView.ReloadData();
                this.OrderTotalLabel.Text = $"Total {Utils.MoneyDecimalToString(ServicesProvider.WineRequestBasket.GetBasketTotal())} €";
            }
        }

        private void SubmitWineOrder()
        {
            WineRequestButtonStartLoading();

            //Get the Wine Menu
            Task.Run(async () =>
            {
                this.GetMenuCTS = new CancellationTokenSource();
                string menuJsonString = await iOSUtils.GetJson(Urls.GetBarProductsUrl(), this.GetMenuCTS.Token, null);
                if (!string.IsNullOrEmpty(menuJsonString))
                {
                    BarProducts barMenuModel = JsonConvert.DeserializeObject<BarProducts>(menuJsonString);

                    MainThread.BeginInvokeOnMainThread(async () =>
                    {
                        await HandleWineOrderSubmitWithLatestBarProductsMenu(barMenuModel, null);
                    });
                }
                else
                {
                    MainThread.BeginInvokeOnMainThread(async () =>
                    {
                        await HandleWineOrderSubmitWithLatestBarProductsMenu(null, iOSConstants.GeneralErrorMessage);
                    });
                }
            });
        }

        public override void DisposeSubscriptions()
        {
            //Dispose all click subscriptions on all cells!
            for (int s = 0; s < this.OrderItemsTableView.NumberOfSections(); s++)
            {
                var totalRows = this.OrderItemsTableView.NumberOfRowsInSection(s);
                for (int i = 0; i < totalRows; i++)
                {
                    try
                    {
                        IDisposableTableCell disposableTableCell = this.OrderItemsTableView.CellAt(NSIndexPath.FromRowSection(i, s)) as IDisposableTableCell;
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

            this.SendOrderButton.TouchUpInside -= SendOrderButton_TouchUpInside;
            
            this.OrderSubmitClickRegulator?.Dispose();
            this.OrderSubmitClickRegulator = null;

            this.GetMenuCTS?.Dispose();
            this.GetMenuCTS = null;

            this.WineRequestDialog?.DismissViewController(false, null);

            DisposeFirebaseSubscriptions();
            DisposeWineRequestSubscriptions();

            base.DisposeSubscriptions();
        }

        private void DisposeFirebaseSubscriptions()
        {
            this.FirebaseStatusDatabaseReference?.RemoveAllObservers();
            this.FirebaseStatusDatabaseReference = null;
        }

        private void DisposeWineRequestSubscriptions()
        {
            this.WineRequestSubject?.Dispose();
            this.WineRequestSubject = null;

            this.WineRequestObservable = null;

            this.WineRequestSubscription?.Dispose();
            this.WineRequestSubscription = null;
        }

        private async Task HandleWineOrderSubmitWithLatestBarProductsMenu(BarProducts latestMenu, string message)
        {
            if (!UIHelpers.IsViewControllerVisible(this))
                return;

            if (latestMenu != null && message == null)
            {
                ServicesProvider.WineRequestBasket.SetMenuModel(latestMenu);
                ServicesProvider.WineRequestBasket.UpdateBasketItemsFromLatestMenu();
                if (ServicesProvider.WineRequestBasket.GetBasketItems().All(item => item.IsAvailable))
                {
                    await RequestBarProducts();
                }
                else
                {
                    this.OrderSubmitClickRegulator.Reset(nameof(SendOrderButton_TouchUpInside));

                    DisposeSubscriptions();
                    InitFlow();

                    TTGSnackbar messageSnackBar = new TTGSnackbar(!string.IsNullOrEmpty(message) ? message : iOSConstants.WineRequestItemsNotAvailable)
                    {
                        Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSeconds),
                        BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    };
                    messageSnackBar.Show();
                }
            }
            else
            {
                this.OrderSubmitClickRegulator.Reset(nameof(SendOrderButton_TouchUpInside));

                WineRequestButtonStopLoading();

                TTGSnackbar messageSnackBar = new TTGSnackbar(!string.IsNullOrEmpty(message) ? message : iOSConstants.GeneralErrorMessage)
                {
                    Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSeconds),
                    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                };
                messageSnackBar.Show();
            }
        }

        private async Task RequestBarProducts()
        {
            var appCenterInstallId = (UIApplication.SharedApplication.Delegate as AppDelegate)?.InstallationId;

            var reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
            var roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();
            var email = (await SecureStorage.GetAsync("Email")).ToString();
            var userIdentifier = Common.GetUserIdentifier(roomNumber, email);

            this.WineRequest = WineRequestModelsFactory.NewWineRequest(appCenterInstallId, reservationCode,userIdentifier,roomNumber,
                                                                       ServicesProvider.WineRequestBasket.GetBasketItems(),
                                                                       Utils.MoneyDecimalToString(ServicesProvider.WineRequestBasket.GetBasketTotal()));

            if (ServicesProvider.FirebaseClient.User == null)
            {
                await Task.Run(async () => { await ServicesProvider.FirebaseClient.Authorize(); });

                if (!UIHelpers.IsViewControllerVisible(this))
                    return;

                if (ServicesProvider.FirebaseClient.User == null)
                {
                    this.OrderSubmitClickRegulator.Reset(nameof(SendOrderButton_TouchUpInside));
                    WineRequestButtonStopLoading();
                    ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
                }
                else
                {
                    await MakeWineRequest();
                }
            }
            else
            {
                await MakeWineRequest();
            }
        }

        private void WineRequestButtonStopLoading()
        {
            this.SendOrderActivityIndicator.Hidden = true;
            this.SendOrderActivityIndicator.StopAnimating();
        }

        private void WineRequestButtonStartLoading()
        {
            this.SendOrderActivityIndicator.Hidden = false;
            this.SendOrderActivityIndicator.StartAnimating();
        }

        private async Task MakeWineRequest()
        {
            try
            {
                DatabaseReference childReference = null;

                await Task.Run(() => {

                    var databaseReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Utils.GetServiceRequestUrl<WineRequest>());

                    childReference = databaseReference.GetChildByAutoId();

                    childReference.SetValue(WineRequestModelsFactory.ToMutableDictionary(this.WineRequest));

                });

                HandleFirebaseWineRequestResponse(childReference?.Key);                          
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);

                this.OrderSubmitClickRegulator.Reset(nameof(SendOrderButton_TouchUpInside));
                WineRequestButtonStopLoading();
                ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);                             
            }
        }

        private void HandleFirebaseWineRequestResponse(string key)
        {
            if (!UIHelpers.IsViewControllerVisible(this))
                return;

            if (string.IsNullOrEmpty(key))
                return;

            if (this.WineRequest != null)
            {
                this.WineRequest.Key = key;
            }
            else
            {
                this.OrderSubmitClickRegulator.Reset(nameof(SendOrderButton_TouchUpInside));
                WineRequestButtonStopLoading();
                ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
                return;
            }

            //Send Notification for the Wine Request to Partner
            Task.Run(async () =>
            {
                await SendNotificationToWineRequestPartner(this.WineRequest.Key);
            });

            CreateWineRequestSubscription();

            //Subscribe to Firebase to listen for updates on the Wine Request
            this.FirebaseStatusDatabaseReference?.RemoveAllObservers();

            this.FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Utils.GetServiceRequestUrl<WineRequest>()).GetChild(this.WineRequest.Key).GetChild("Status");

            this.FirebaseStatusDatabaseReference.ObserveEvent(DataEventType.Value, snapshot =>
            {
                var wineRequestModel = WineRequestModelsFactory.FromStatusAndKey((snapshot.GetValue()).ToString(), this.WineRequest.Key);

                if (wineRequestModel.Status == Enums.WineRequestStatus.Received)
                {

                }
                else
                {
                    WineRequestButtonStopLoading();
                    this.WineRequestSubject?.OnNext(wineRequestModel);
                }
            });
        }

        public void HandleWineRequestDialogSelection(Enums.WineRequestStatus action)
        {
            switch (action)
            {
                case Enums.WineRequestStatus.Accepted:

                    Task.Run(async () =>
                    {
                        var currentFirebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
                        InvokeOnMainThread(() =>
                        {
                            //goto PaymentMethodSelectionViewController
                            if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
                                return;

                            var servicesUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(controller => controller.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString());
                            var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.PaymentMethodSelectionViewController.ToString());

                            if (!(targetViewController is PaymentMethodSelectionViewController paymentMethodSelectionViewController))
                                return;

                            paymentMethodSelectionViewController.RequestKey = this.WineRequest.Key;
                            paymentMethodSelectionViewController.RequestType = Enums.PaymentType.WineRequest.ToString();

                            (servicesUiNavigationController as UINavigationController)?.PushViewController(paymentMethodSelectionViewController, true);
                        });
                    });

                    break;
                case Enums.WineRequestStatus.UserCanceled:

                    this.OrderSubmitClickRegulator?.Reset(nameof(SendOrderButton_TouchUpInside));

                    //Pressed Cancel - do not wait any more and cancel the request
                    DisposeFirebaseSubscriptions();

                    //Update the status of the meal request to canceled
                    CancelWineServiceRequest();

                    this.WineRequestNoPartnerResponseEllapsedTime = default(int);

                    DisposeWineRequestSubscriptions();

                    WineRequestButtonStopLoading();

                    break;
                case Enums.WineRequestStatus.Declined:
                    //The stuff denied the request
                    this.OrderSubmitClickRegulator?.Reset(nameof(SendOrderButton_TouchUpInside));
                    break;
            }

            this.WineRequestDialog?.DismissViewController(false, null);
            this.WineRequestDialog = null;
        }

        private void CreateWineRequestSubscription()
        {
            DisposeWineRequestSubscriptions();

            this.WineRequestSubject = new Subject<WineRequest>();

            Func<Exception, IObservable<WineRequest>> myExceptionHandler = (ex) =>
            {
                if (ex is TimeoutException)
                {
                    this.WineRequestNoPartnerResponseEllapsedTime += 15;
                    var minutes = (TimeSpan.FromSeconds(this.WineRequestNoPartnerResponseEllapsedTime)).Minutes;
                    var keepwaiting = minutes < 3;

                    InvokeOnMainThread(() =>
                    {
                        var minutesString = string.Empty;

                        if (minutes >= 1)
                        {
                            minutesString = minutes.ToString();
                            if (this.WineRequestNoPartnerResponseEllapsedTime % 60 == 30)
                            {
                                minutesString += ".5";
                            }
                            else if ((this.WineRequestNoPartnerResponseEllapsedTime - 15) > 0 && (this.WineRequestNoPartnerResponseEllapsedTime - 15) % 60 == 30)
                            {
                                minutesString += ".5";
                            }
                        }

                        if (keepwaiting)
                        {
                            var replacementmessage = !string.IsNullOrEmpty(minutesString) ? $"{minutesString} minute(s)" : $"{this.WineRequestNoPartnerResponseEllapsedTime} seconds";

                            var message = "{0} passed and the bar staff is not responding. You can wait a little longer or cancel you request.";

                            if (this.WineRequestDialog != null && UIHelpers.IsViewControllerVisible(this.WineRequestDialog))
                            {
                                this.WineRequestDialog.SetMessageAndAnimation(String.Format(message, replacementmessage), cancelAnimation: false);
                            }
                            else
                            {
                                this.WineRequestDialog?.DismissViewController(false, null);
                                this.WineRequestDialog = CustomAlertViewController.Create();
                                this.WineRequestDialog.Show(String.Format(message, "15 seconds"),
                                                                "Cancel", null, "transfer_request_loading",
                                                                new WineAlertDialogClickListener(this, Enums.WineRequestStatus.UserCanceled), false);
                            }
                        }
                        //After 3 minutes do not let the user wait any more - promt cancel dialog
                        else
                        {
                            var message = "Seems that the bar staff is not available at this time.Please try again later.";

                            if (this.WineRequestDialog != null && UIHelpers.IsViewControllerVisible(this.WineRequestDialog))
                            {
                                this.WineRequestDialog.SetMessageAndAnimation(message, cancelAnimation: true);
                                this.WineRequestDialog.SetPositiveButtonText("OK");
                            }
                            else
                            {
                                this.WineRequestDialog?.DismissViewController(false, null);
                                this.WineRequestDialog = CustomAlertViewController.Create();
                                this.WineRequestDialog.Show(message,
                                                                "Cancel", null, "transfer_request_loading",
                                                                new WineAlertDialogClickListener(this, Enums.WineRequestStatus.UserCanceled), false);
                            }
                        }

                    });

                    if (keepwaiting)
                    {
                        return this.WineRequestObservable;
                    }
                    else
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeWineRequestSubscriptions();

                        return Observable.Empty<WineRequest>();
                    }
                }
                else
                {
                    DisposeFirebaseSubscriptions();
                    DisposeWineRequestSubscriptions();

                    return Observable.Empty<WineRequest>();
                }
            };

            this.WineRequestObservable = this.WineRequestSubject.AsObservable()
            .Timeout(TimeSpan.FromSeconds(15))
            .Catch(myExceptionHandler);

            InvokeOnMainThread(() =>
            {
                this.WineRequestSubscription = this.WineRequestObservable.SubscribeOn(TaskPoolScheduler.Default).ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (response) =>
                {
                    //Hide any timeout pop ups 
                    this.WineRequestDialog = this.WineRequestDialog ?? CustomAlertViewController.Create();

                    if (response.Status == Enums.WineRequestStatus.Accepted)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeWineRequestSubscriptions();

                        var message = "Bar stuff Accepted your request!";

                        if (this.WineRequestDialog != null && UIHelpers.IsViewControllerVisible(this.WineRequestDialog))
                        {
                            this.WineRequestDialog.SetMessagePositiveButtonTextAnimationAndListener(message, "OK", true, new WineAlertDialogClickListener(this, response.Status));
                            this.WineRequestDialog.SetAnimationAndPlay("requested_service_accepted");
                            this.WineRequestDialog.SetNegativeButtonText(null);
                        }
                        else
                        {
                            this.WineRequestDialog?.DismissViewController(false, null);
                            this.WineRequestDialog = CustomAlertViewController.Create();
                            this.WineRequestDialog.Show(message, "OK!", string.Empty, "transfer_request_loading", new WineAlertDialogClickListener(this, response.Status), true);
                            this.WineRequestDialog.SetAnimationAndPlay("requested_service_accepted");
                        }
                    }
                    else if (response.Status == Enums.WineRequestStatus.Received)
                    {

                    }
                    else if (response.Status == Enums.WineRequestStatus.Declined)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeWineRequestSubscriptions();

                        var message = "Bar stuff Declined your request";

                        if (this.WineRequestDialog != null && UIHelpers.IsViewControllerVisible(this.WineRequestDialog))
                        {
                            this.WineRequestDialog.SetMessagePositiveButtonTextAnimationAndListener(message, "OK", true, new WineAlertDialogClickListener(this, response.Status));
                            this.WineRequestDialog.SetAnimationAndPlay("requested_service_declined");
                            this.WineRequestDialog.SetNegativeButtonText(null);
                        }
                        else
                        {
                            this.WineRequestDialog?.DismissViewController(false, null);
                            this.WineRequestDialog = CustomAlertViewController.Create();
                            this.WineRequestDialog.Show(message, "OK", string.Empty, "transfer_request_loading", new WineAlertDialogClickListener(this, response.Status), true);
                            this.WineRequestDialog.SetAnimationAndPlay("requested_service_declined");
                        }
                    }
                });
            });
        }

        private async Task SendNotificationToWineRequestPartner(string key)
        {
            try
            {
                var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                var firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();

                var headers = new Dictionary<string, string>();
                headers.Add("ServerAPIToken", serverAPIToken);
                headers.Add("FirebaseUserToken", firebaseUserToken);

                await iOSUtils.GetJson(Urls.GetSendWineRequestNotificationToPartnerUrl(key), CancellationToken.None, headers);
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private void CancelWineServiceRequest()
        {
            if (this.WineRequest?.Key != null && this.WineRequest.Status == Enums.WineRequestStatus.Received)
            {
                UpdateWineServiceRequest(Enums.WineRequestStatus.UserCanceled);
            }
        }

        private void UpdateWineServiceRequest(Enums.WineRequestStatus newStatus)
        {
            try
            {
                ServicesProvider.FirebaseClient.User.GetIdToken(new Firebase.Auth.AuthTokenHandler((token, error) => {

                    Task.Run(async () =>
                    {
                        var firebaseUserToken = token;
                        var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                        var headers = new Dictionary<string, string>();
                        headers.Add("ServerAPIToken", serverAPIToken);
                        headers.Add("FirebaseUserToken", firebaseUserToken);

                        string updateWineRequestStatusURL = Urls.GetWineRequestStatusUpdateUrl(this.WineRequest.Key, ((int)newStatus).ToString(), "NaN");

                        await Helpers.iOSUtils.GetJson(updateWineRequestStatusURL, CancellationToken.None, headers);
                    });
                }));

            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private void CancelWineServiceRequestOnBackground()
        {
            try
            {
                Task.Run(async () =>
                {
                    if (this.WineRequest?.Key != null && this.WineRequest.Status == Enums.WineRequestStatus.Received)
                    {
                        var iOSTaskId = UIApplication.SharedApplication.BeginBackgroundTask("CancelWineServiceRequest", ExpirationHandler);

                        string firebaseUserToken = string.Empty;
                        ServicesProvider.FirebaseClient.User.GetIdToken(new Firebase.Auth.AuthTokenHandler((token, error) => { firebaseUserToken = token; }));

                        var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                        var headers = new Dictionary<string, string>();
                        headers.Add("ServerAPIToken", serverAPIToken);
                        headers.Add("FirebaseUserToken", firebaseUserToken);

                        string updateWineRequestStatusURL = Urls.GetWineRequestStatusUpdateUrl(this.WineRequest.Key, ((int)Enums.WineRequestStatus.UserCanceled).ToString(), "NaN");

                        await Helpers.iOSUtils.GetJson(updateWineRequestStatusURL, CancellationToken.None, headers);


                        UIApplication.SharedApplication.EndBackgroundTask(iOSTaskId);
                    }
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private void ExpirationHandler()
        {
            Analytics.TrackEvent("Canceling Wine Service Request on background expired");
        }

        private class WineRequestBasketItemsTableViewSource : UITableViewSource
        {
            public WineRequestBasketItemsTableViewSource()
            {

            }

            public override void WillDisplay(UITableView tableView, UITableViewCell cell, NSIndexPath indexPath)
            {
                if (cell is IDisposableTableCell bindableCell)
                {
                    bindableCell.BindSubscriptions();
                }
            }

            public override void CellDisplayingEnded(UITableView tableView, UITableViewCell cell, NSIndexPath indexPath)
            {
                if (cell is IDisposableTableCell bindableCell)
                {
                    bindableCell.DisposeSubscriptions();
                }
            }

            public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
            {
                UITableViewCell tableCell = tableView.DequeueReusableCell("WineRequestBasketOrderItemTableViewCell");
                var item = ServicesProvider.WineRequestBasket.GetBasketItems().ElementAtOrDefault(indexPath.Row);

                if (tableCell is WineRequestBasketOrderItemTableViewCell wineItemUITableViewCell && item != null)
                {
                    wineItemUITableViewCell.UpdateContent(item);
                    wineItemUITableViewCell.BindSubscriptions();
                }

                return tableCell;
            }

            public override nint NumberOfSections(UITableView tableView)
            {
                return 1;
            }

            public override nint RowsInSection(UITableView tableView, nint section)
            {
                var basketCount = ServicesProvider.WineRequestBasket.GetBasketItems().Select(x => x.Id).Count();

                return basketCount;
            }
        }

        private class WineAlertDialogClickListener : IOnClickListener
        {
            private WeakReference<WineRequestBasketViewController> WeakWineRequestBasketViewController;
            private Enums.WineRequestStatus Action;

            public WineAlertDialogClickListener(WineRequestBasketViewController wineRequestBasketViewController, Enums.WineRequestStatus action)
            {
                this.WeakWineRequestBasketViewController = new WeakReference<WineRequestBasketViewController>(wineRequestBasketViewController);
                this.Action = action;
            }

            public void OnClick(object input)
            {
                this.WeakWineRequestBasketViewController.TryGetTarget(out WineRequestBasketViewController wineRequestBasketViewController);
                wineRequestBasketViewController?.HandleWineRequestDialogSelection(this.Action);
            }
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(WineRequestBasketViewController));
            base.Dispose(disposing);
        }
    }
}
