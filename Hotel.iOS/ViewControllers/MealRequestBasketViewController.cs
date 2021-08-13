using Firebase.Database;
using Foundation;
using Hotel.iOS.Helpers;
using Hotel.iOS.Interfaces;
using System.Collections.Generic;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading;
using System.Threading.Tasks;
using TTGSnackBar;
using UIKit;
using Xamarin.Essentials;
using Framework.Common;
using Framework.Models;
using Hotel.iOS.Factories;
using Framework.Helpers;
using Hotel.iOS.Listeners;
using Microsoft.AppCenter.Analytics;
using Hotel.iOS.Services;

namespace Hotel.iOS
{
    public partial class MealRequestBasketViewController : AbstractViewController, INotesViewCotroller
    {
        private IDisposable BasketSubscription;
        private NotesViewController NotesViewController;
        private ClickRegulator SubmitMealRequestClickRegulator;
        private CancellationTokenSource GetMenuCTS;
        private MealMenu MealMenuModel;
        private MealRequest MealRequest;
        private bool HaveMealOnRoom;

        private Subject<MealRequest> MealRequestSubject { get; set; }
        private IObservable<MealRequest> MealRequestObservable { get; set; }
        private IDisposable MealRequestSubscription { get; set; }

        private DatabaseReference FirebaseStatusDatabaseReference { get; set; }

        private int MealRequestNoPartnerResponseEllapsedTime = default(int);
        private CustomAlertViewController MealRequestDialog { get; set; }

        public MealRequestBasketViewController(IntPtr handle) : base(handle)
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

            this.NavigationController.NavigationBar.Hidden = false;
            this.Title = "Meal Request Order";

            MealRequestButtonStopLoading();
            UpdateBasketView();           
            BindSubscriptions();
        }

        public override void ViewWillDisappear(bool animated)
        {
            CancelMealServiceRequest();
            DisposeSubscriptions();

            if (this.IsMovingFromParentViewController)
                this.View.DisposeEx();

            base.ViewWillDisappear(animated);
        }

        private void Initialize()
        { 
            this.MealRequestBasketItemsUITableView.AllowsSelection = false;
        }

        private void UpdateBasketView()
        {
            if (ServicesProvider.MealRequestBasket.GetBasketUniqueCount() == 0)
            {
                this.MealRequest = null;
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
                return;
            }

            var itemsHight = ServicesProvider.MealRequestBasket.GetBasketUniqueCount() * UIHelpers.GetBasketItemCellHeight();

            var notesHeight = 0.0f;
            ServicesProvider.MealRequestBasket.GetBasketItems().ForEach(item =>
            {

                if (!string.IsNullOrEmpty(item.Notes))
                {
                    var totalLines = item.Notes.Split('#', StringSplitOptions.RemoveEmptyEntries).ToList().Count();
                    notesHeight = (float)UIHelpers.GetHeightForLabel() * totalLines;
                }

            });

            this.MealRequestBasketItemsTableHeigthConstraint.Constant = itemsHight + notesHeight + UIHelpers.GetBasketHeaderCellHeight() + UIHelpers.GetBasketFooterCellHeight();

            this.MealRequestBasketItemsUITableView.Source = new MealRequestBasketItemsTableViewSource(this);
            this.MealRequestBasketItemsUITableView.ReloadData();
        }

        public override void BindSubscriptions()
        {
            this.BasketSubscription = this.BasketSubscription ?? ServicesProvider.MealRequestBasket.GetObservable()
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (obj) =>
                {
                    UpdateBasketView();
                });

            this.SubmitMealRequestClickRegulator = new ClickRegulator();

            this.MealRequestBasketUIButton.TouchUpInside += MealRequestBasketUIButton_TouchUpInside;
            this.MealRequestBasketNotesUITextField.ShouldBeginEditing += NotesTextFieldBeginEditing;

            base.BindSubscriptions();
        }

        private async void MealRequestBasketUIButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.SubmitMealRequestClickRegulator.GetAndSet(nameof(MealRequestBasketUIButton_TouchUpInside)))
                return;

            await SubmitMealRequestButtonClick();
        }

        private async Task SubmitMealRequestButtonClick()
        {
            MealRequestButtonStartLoading();

            if (!await ServicesProvider.Account.ValidReservation())
            {
                InvokeOnMainThread(() =>
                {
                    this.SubmitMealRequestClickRegulator?.Reset(nameof(MealRequestBasketUIButton_TouchUpInside));
                    MealRequestButtonStopLoading();                   
                });
            }
            else if (await ServicesProvider.Account.IsCurrentDateOutsizeReservationDates())
            {
                InvokeOnMainThread(() =>
                {
                    this.SubmitMealRequestClickRegulator?.Reset(nameof(MealRequestBasketUIButton_TouchUpInside));
                    MealRequestButtonStopLoading();
                    ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.ExpiredReservation);
                });
            }
            else
            {
                if (!await ValidOrder())
                {
                    this.SubmitMealRequestClickRegulator?.Reset(nameof(MealRequestBasketUIButton_TouchUpInside));
                    MealRequestButtonStopLoading();
                    return;
                }                    

                if (ServicesProvider.FirebaseClient.User == null)
                {
                    await Task.Run(async () => {await ServicesProvider.FirebaseClient.Authorize();});

                    if (!UIHelpers.IsViewControllerVisible(this))
                       return;
                    
                    if (ServicesProvider.FirebaseClient.User == null)
                    {
                        InvokeOnMainThread(() =>
                        {
                            this.SubmitMealRequestClickRegulator?.Reset(nameof(MealRequestBasketUIButton_TouchUpInside));
                            MealRequestButtonStopLoading();
                            ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
                        });
                    }
                    else
                    {
                        InvokeOnMainThread(async () =>
                        {                            
                            await RequestMeal();
                        });
                    }
                }
                else
                {
                    InvokeOnMainThread(async () =>
                    {                        
                        await RequestMeal();
                    });
                }
            }
        }

        private async Task<bool> ValidOrder()
        {
            this.GetMenuCTS = new CancellationTokenSource();
            var jsonResult = await iOSUtils.GetJson(Urls.GetMealMenuUrl(), this.GetMenuCTS.Token, null);

            try
            {
                this.MealMenuModel = JsonConvert.DeserializeObject<MealMenu>(jsonResult);
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }

            if (this.MealMenuModel == null)
            {
                InvokeOnMainThread(() =>
                {
                    ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
                });
                return false;
            }
            else
            {
                ServicesProvider.MealRequestBasket.SetMenuModel(this.MealMenuModel.ToMealMenuItemFlatModels(), this.MealMenuModel.Version);
                ServicesProvider.MealRequestBasket.UpdateBasketItemsFromLatestMenu();

                if (ServicesProvider.MealRequestBasket.GetBasketItems().All(item => item.IsAvailable))
                {
                    return true;
                }
                else
                {
                    InvokeOnMainThread(() =>
                    {
                        TTGSnackbar messageSnackBar = new TTGSnackbar("Some items in your order are not available")
                        {
                            Duration = TimeSpan.FromSeconds(4),
                            BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                        };
                        messageSnackBar.Show();
                    });

                    return false;
                }
            }
        }

        private void MealRequestButtonStartLoading()
        {
            this.MealRequestBasketUIButton.Enabled = false;

            this.SubmitMealRequestUIActivityIndicator.Hidden = false;
            this.SubmitMealRequestUIActivityIndicator.StartAnimating();
        }

        private void MealRequestButtonStopLoading()
        {
            this.MealRequestBasketUIButton.Enabled = true;

            this.SubmitMealRequestUIActivityIndicator.Hidden = true;
            this.SubmitMealRequestUIActivityIndicator.StopAnimating();
        }

        private async Task RequestMeal()
        {
            var appCenterInstallId = (UIApplication.SharedApplication.Delegate as AppDelegate)?.InstallationId;

            var reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
            var roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();
            var email = (await SecureStorage.GetAsync("Email")).ToString();
            var userIdentifier = Common.GetUserIdentifier(roomNumber, email);

            this.MealRequest = MealRequestModelsFactory.NewMealRequest(appCenterInstallId,
                                                                       reservationCode,
                                                                       userIdentifier,
                                                                       this.MealRequestBasketNotesUITextField.Text,
                                                                       this.HaveMealOnRoom,
                                                                       roomNumber,
                                                                       ServicesProvider.MealRequestBasket.GetBasketItems(),
                                                                       ServicesProvider.MealRequestBasket.GetBasketTotal());

            try
            {
                var databaseReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Utils.GetServiceRequestUrl<MealRequest>());

                var childReference = databaseReference.GetChildByAutoId();

                childReference.SetValue(MealRequestModelsFactory.ToMutableDictionary(this.MealRequest));

                if (!UIHelpers.IsViewControllerVisible(this))
                    return;

                this.MealRequest.Key = childReference.Key;

                HandleFirebaseMealRequestResponse();
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);

                this.SubmitMealRequestClickRegulator?.Reset(nameof(MealRequestBasketUIButton_TouchUpInside));
                MealRequestButtonStopLoading();
                ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
            }
        }

        private void HandleFirebaseMealRequestResponse()
        {
            Task.Run(async () =>
            {
                await SendNotificationToMealRequestPartner(this.MealRequest.Key);
            });

            CreateMealRequestSubscription();

            this.FirebaseStatusDatabaseReference?.RemoveAllObservers();

            this.FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Utils.GetServiceRequestUrl<MealRequest>()).GetChild(this.MealRequest.Key).GetChild("Status");

            this.FirebaseStatusDatabaseReference.ObserveEvent(DataEventType.Value, snapshot =>
            {
                var mealRequestModel = MealRequestModelsFactory.FromStatusAndKey((snapshot.GetValue()).ToString(), this.MealRequest.Key);

                if (mealRequestModel.Status == Enums.MealRequestStatus.Received)
                {

                }
                else
                {
                    MealRequestButtonStopLoading();
                    this.MealRequestSubject?.OnNext(mealRequestModel);
                }
            });
        }

        private void CreateMealRequestSubscription()
        {
            DisposeMealRequestSubscriptions();

            this.MealRequestSubject = new Subject<MealRequest>();

            Func<Exception, IObservable<MealRequest>> myExceptionHandler = (ex) =>
            {
                if (ex is TimeoutException)
                {
                    this.MealRequestNoPartnerResponseEllapsedTime += 15;
                    var minutes = (TimeSpan.FromSeconds(this.MealRequestNoPartnerResponseEllapsedTime)).Minutes;
                    var keepwaiting = minutes < 3;

                    InvokeOnMainThread(() =>
                    {
                        var minutesString = string.Empty;

                        if (minutes >= 1)
                        {
                            minutesString = minutes.ToString();
                            if (this.MealRequestNoPartnerResponseEllapsedTime % 60 == 30)
                            {
                                minutesString += ".5";
                            }
                            else if ((this.MealRequestNoPartnerResponseEllapsedTime - 15) > 0 && (this.MealRequestNoPartnerResponseEllapsedTime - 15) % 60 == 30)
                            {
                                minutesString += ".5";
                            }
                        }

                        if (keepwaiting)
                        {
                            var replacementmessage = !string.IsNullOrEmpty(minutesString) ? $"{minutesString} minute(s)" : $"{this.MealRequestNoPartnerResponseEllapsedTime} seconds";

                            var message = "{0} passed and the restaurant staff is not responding. You can wait a little longer or cancel you request.";

                            if (this.MealRequestDialog != null && UIHelpers.IsViewControllerVisible(this.MealRequestDialog))
                            {
                                this.MealRequestDialog.SetMessageAndAnimation(String.Format(message, replacementmessage), cancelAnimation: false);
                            }
                            else
                            {
                                this.MealRequestDialog?.DismissViewController(false, null);
                                this.MealRequestDialog = CustomAlertViewController.Create();
                                this.MealRequestDialog.Show(String.Format(message, "15 seconds"),
                                                                "Cancel", null, "transfer_request_loading",
                                                                new MealAlertDialogClickListener(this, Enums.MealRequestStatus.UserCanceled), false);
                            }
                        }
                        //After 3 minutes do not let the user wait any more - promt cancel dialog
                        else
                        {
                            var message = "Seems that the restaurant staff is not available at this time.Please try again later.";

                            if (this.MealRequestDialog != null && UIHelpers.IsViewControllerVisible(this.MealRequestDialog))
                            {
                                this.MealRequestDialog.SetMessageAndAnimation(message, cancelAnimation: true);
                                this.MealRequestDialog.SetPositiveButtonText("OK");
                            }
                            else
                            {
                                this.MealRequestDialog?.DismissViewController(false, null);
                                this.MealRequestDialog = CustomAlertViewController.Create();
                                this.MealRequestDialog.Show(message,
                                                                "Cancel", null, "transfer_request_loading",
                                                                new MealAlertDialogClickListener(this, Enums.MealRequestStatus.UserCanceled), false);
                            }
                        }

                    });

                    if (keepwaiting)
                    {
                        return this.MealRequestObservable;
                    }
                    else
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeMealRequestSubscriptions();

                        return Observable.Empty<MealRequest>();
                    }
                }
                else
                {
                    DisposeFirebaseSubscriptions();
                    DisposeMealRequestSubscriptions();

                    return Observable.Empty<MealRequest>();
                }
            };

            this.MealRequestObservable = this.MealRequestSubject.AsObservable()
            .Timeout(TimeSpan.FromSeconds(15))
            .Catch(myExceptionHandler);

            InvokeOnMainThread(() =>
            {
                this.MealRequestSubscription = this.MealRequestObservable.SubscribeOn(TaskPoolScheduler.Default).ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (response) =>
                {
                    //Hide any timeout pop ups 
                    this.MealRequestDialog = this.MealRequestDialog ?? CustomAlertViewController.Create();

                    if (response.Status == Enums.MealRequestStatus.Accepted)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeMealRequestSubscriptions();

                        var message = "Restaurant stuff Accepted your request!";

                        if (this.MealRequestDialog != null && UIHelpers.IsViewControllerVisible(this.MealRequestDialog))
                        {
                            this.MealRequestDialog.SetMessagePositiveButtonTextAnimationAndListener(message, "OK", true, new MealAlertDialogClickListener(this, response.Status));                           
                            this.MealRequestDialog.SetAnimationAndPlay("requested_service_accepted");
                            this.MealRequestDialog.SetNegativeButtonText(null);
                        }
                        else
                        {
                            this.MealRequestDialog?.DismissViewController(false, null);
                            this.MealRequestDialog = CustomAlertViewController.Create();
                            this.MealRequestDialog.Show(message, "OK!", string.Empty, "transfer_request_loading", new MealAlertDialogClickListener(this, response.Status), true);
                            this.MealRequestDialog.SetAnimationAndPlay("requested_service_accepted");
                        }
                    }
                    else if (response.Status == Enums.MealRequestStatus.Received)
                    {

                    }
                    else if (response.Status == Enums.MealRequestStatus.Declined)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeMealRequestSubscriptions();

                        var message = "Restaurant stuff Declined your request";

                        if (this.MealRequestDialog != null && UIHelpers.IsViewControllerVisible(this.MealRequestDialog))
                        {
                            this.MealRequestDialog.SetMessagePositiveButtonTextAnimationAndListener(message, "OK", true, new MealAlertDialogClickListener(this, response.Status));                            
                            this.MealRequestDialog.SetAnimationAndPlay("requested_service_declined");
                            this.MealRequestDialog.SetNegativeButtonText(null);
                        }
                        else
                        {
                            this.MealRequestDialog?.DismissViewController(false, null);
                            this.MealRequestDialog = CustomAlertViewController.Create();
                            this.MealRequestDialog.Show(message, "OK", string.Empty, "transfer_request_loading", new MealAlertDialogClickListener(this, response.Status), true);
                            this.MealRequestDialog.SetAnimationAndPlay("requested_service_declined");
                        }
                    }
                });
            });
        }

        public void HandleMealRequestDialogSelection(Enums.MealRequestStatus action)
        {
            switch (action)
            {
                case Enums.MealRequestStatus.Accepted:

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

                            paymentMethodSelectionViewController.RequestKey = this.MealRequest.Key;
                            paymentMethodSelectionViewController.RequestType = Enums.PaymentType.MealRequest.ToString();

                            (servicesUiNavigationController as UINavigationController)?.PushViewController(paymentMethodSelectionViewController, true);
                        });
                    });

                    break;
                case Enums.MealRequestStatus.UserCanceled:

                    this.SubmitMealRequestClickRegulator?.Reset(nameof(MealRequestBasketUIButton_TouchUpInside));

                    //Pressed Cancel - do not wait any more and cancel the request
                    DisposeFirebaseSubscriptions();

                    //Update the status of the meal request to canceled
                    CancelMealServiceRequest();

                    this.MealRequestNoPartnerResponseEllapsedTime = default(int);

                    DisposeMealRequestSubscriptions();

                    MealRequestButtonStopLoading();

                    break;
                case Enums.MealRequestStatus.Declined:
                    //The stuff denied the request
                    this.SubmitMealRequestClickRegulator?.Reset(nameof(MealRequestBasketUIButton_TouchUpInside));
                    break;
            }

            this.MealRequestDialog?.DismissViewController(false, null);
            this.MealRequestDialog = null;
        }

        private async Task SendNotificationToMealRequestPartner(string key)
        {
            try
            {
                var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                var firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();

                var headers = new Dictionary<string, string>();
                headers.Add("ServerAPIToken", serverAPIToken);
                headers.Add("FirebaseUserToken", firebaseUserToken);

                await iOSUtils.GetJson(Urls.GetSendMealRequestNotificationToPartnerUrl(key), CancellationToken.None,headers);
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private bool NotesTextFieldBeginEditing(object obj)
        {
            this.NotesViewController = NotesViewController.Create();
            this.NotesViewController.SetListener(new NotesOKClickListener(this), new NotesDismissedListener(this));
            this.NotesViewController.Show(this.MealRequestBasketNotesUITextField.Text);

            return false;
        }

        public override void DisposeSubscriptions()
        {
            //Dispose all click subscriptions on all cells!
            for (int s = 0; s < this.MealRequestBasketItemsUITableView.NumberOfSections(); s++)
            {
                var totalRows = this.MealRequestBasketItemsUITableView.NumberOfRowsInSection(s);
                for (int i = 0; i < totalRows; i++)
                {
                    try
                    {
                        IDisposableTableCell disposableTableCell = this.MealRequestBasketItemsUITableView.CellAt(NSIndexPath.FromRowSection(i, s)) as IDisposableTableCell;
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

            this.MealRequestBasketUIButton.TouchUpInside -= MealRequestBasketUIButton_TouchUpInside;
            this.MealRequestBasketNotesUITextField.ShouldBeginEditing -= NotesTextFieldBeginEditing;

            this.SubmitMealRequestClickRegulator?.Dispose();
            this.SubmitMealRequestClickRegulator = null;

            this.GetMenuCTS?.Cancel();
            this.GetMenuCTS = null;

            this.MealRequestDialog?.DismissViewController(false, null);

            DisposeFirebaseSubscriptions();

            DisposeMealRequestSubscriptions();

            base.DisposeSubscriptions();
        }

        public void DisposeFirebaseSubscriptions()
        {
            this.FirebaseStatusDatabaseReference?.RemoveAllObservers();
            this.FirebaseStatusDatabaseReference = null;
        }

        public void DisposeMealRequestSubscriptions()
        {
            this.MealRequestSubject?.Dispose();
            this.MealRequestSubject = null;

            this.MealRequestObservable = null;

            this.MealRequestSubscription?.Dispose();
            this.MealRequestSubscription = null;
        }

        public override void Activated()
        {
            MealRequestButtonStopLoading();
            BindSubscriptions();
            UpdateBasketView();
            base.Activated();
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();
            CancelMealServiceRequestOnBackground();
            base.DeActivated();
        }

        private void CancelMealServiceRequest()
        {
            if (this.MealRequest?.Key != null && this.MealRequest.Status == Enums.MealRequestStatus.Received)
            {
               UpdateMealServiceRequest(Enums.MealRequestStatus.UserCanceled);
            }
        }

        private void UpdateMealServiceRequest(Enums.MealRequestStatus newStatus)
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

                        string updateMealRequestStatusURL = Urls.GetMealRequestStatusUpdateUrl(this.MealRequest.Key, ((int)newStatus).ToString(), "NaN");

                        await Helpers.iOSUtils.GetJson(updateMealRequestStatusURL, CancellationToken.None, headers);
                    });

                   
                }));
               
            }
            catch(Exception ex)
            {
                Crashes.TrackError(ex);
            }                           
        }

        private void CancelMealServiceRequestOnBackground()
        {
            try
            {
                Task.Run(async () =>
                {
                    if (this.MealRequest?.Key != null && this.MealRequest.Status == Enums.MealRequestStatus.Received)
                    {
                        var iOSTaskId = UIApplication.SharedApplication.BeginBackgroundTask("CancelMealServiceRequest", ExpirationHandler);

                        string firebaseUserToken = string.Empty;
                        ServicesProvider.FirebaseClient.User.GetIdToken(new Firebase.Auth.AuthTokenHandler((token, error) => { firebaseUserToken = token; }));

                        var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                        var headers = new Dictionary<string, string>();
                        headers.Add("ServerAPIToken", serverAPIToken);
                        headers.Add("FirebaseUserToken", firebaseUserToken);

                        string updateMealRequestStatusURL = Urls.GetMealRequestStatusUpdateUrl(this.MealRequest.Key, ((int)Enums.MealRequestStatus.UserCanceled).ToString(), "NaN");

                        await Helpers.iOSUtils.GetJson(updateMealRequestStatusURL, CancellationToken.None, headers);


                        UIApplication.SharedApplication.EndBackgroundTask(iOSTaskId);
                    }                   
                });
            }
            catch(Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private void ExpirationHandler()
        {
            Analytics.TrackEvent("Canceling Meal Service Request on background expired");
        }

        public void SetNotesText(string text)
        {
            this.MealRequestBasketNotesUITextField.Text = text;
        }

        public void NotesControllerDismissed()
        {
            this.NotesViewController = null;
        }

        public void SetHaveOnRoom(string segementedControlIndex)
        {
            if (segementedControlIndex == "0")
            {
                this.HaveMealOnRoom = false;
            }
            else
            {
                this.HaveMealOnRoom = true;
            }
        }

        private class MealRequestBasketItemsTableViewSource : UITableViewSource
        {
            private WeakReference<MealRequestBasketViewController> WeakMealRequestBasketViewController;

            public MealRequestBasketItemsTableViewSource(MealRequestBasketViewController mealRequestBasketViewController)
            {
                this.WeakMealRequestBasketViewController = new WeakReference<MealRequestBasketViewController>(mealRequestBasketViewController);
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
                var basketCount = ServicesProvider.MealRequestBasket.GetBasketItems().Select(x => x.Id).Count();

                UITableViewCell tableCell;
                //Header Cell
                if (indexPath.Row == 0)
                {
                    tableCell = tableView.DequeueReusableCell("MealRequestBasketItemHeaderUITableViewCell");
                    if (tableCell is MealRequestBasketItemHeaderUITableViewCell menuItemHeaderUIRableViewcell)
                    {
                        this.WeakMealRequestBasketViewController.TryGetTarget(out MealRequestBasketViewController mealRequestBaksetViewController);
                        if (mealRequestBaksetViewController != null)
                        {
                            menuItemHeaderUIRableViewcell.SetListener(new MealRequestSegmentedControlClickListener(mealRequestBaksetViewController));
                        }
                    }
                }
                //Footer Cell
                else if (indexPath.Row == basketCount + 1)
                {
                    tableCell = tableView.DequeueReusableCell("MealRequestBasketItemFooterUITableViewCell");
                    if (tableCell is MealRequestBasketItemFooterUITableViewCell footerUITableViewCell)
                    {
                        footerUITableViewCell.UpdateContent();
                    }
                }
                //Basket Item Cell
                else
                {
                    tableCell = tableView.DequeueReusableCell("MealRequestBasketItemsUITableViewCell");
                    var item = ServicesProvider.MealRequestBasket.GetBasketItems().ElementAtOrDefault(indexPath.Row - 1);

                    if (tableCell is MealRequestBasketItemsUITableViewCell menuItemUITableViewCell && item != null)
                    {
                        menuItemUITableViewCell.UpdateContent(item);
                    }
                }

                return tableCell;
            }

            public override nint NumberOfSections(UITableView tableView)
            {
                return 1;
            }

            public override nint RowsInSection(UITableView tableView, nint section)
            {
                var basketCount = ServicesProvider.MealRequestBasket.GetBasketItems().Select(x => x.Id).Count();

                var tableHeaderCellItem = 1;

                var tableFooterCellItem = 1;

                return basketCount + tableHeaderCellItem + tableFooterCellItem;
            }

            public override nfloat GetHeightForRow(UITableView tableView, NSIndexPath indexPath)
            {
                var basketCount = ServicesProvider.MealRequestBasket.GetBasketUniqueCount();

                //HeaderHeight 
                if (indexPath.Row == 0)
                {
                    return UIHelpers.GetBasketHeaderCellHeight();
                }
                //Footer Height
                if (indexPath.Row == basketCount + 1)
                {
                    return UIHelpers.GetBasketFooterCellHeight();
                }
                //Cell Height
                else
                {
                    var item = ServicesProvider.MealRequestBasket.GetBasketItems().ElementAtOrDefault(indexPath.Row - 1);

                    var notesHeight = 0.0f;
                    if (!string.IsNullOrEmpty(item.Notes))
                    {
                        var totalLines = item.Notes.Split('#', StringSplitOptions.RemoveEmptyEntries).ToList().Count();
                        notesHeight = (float)UIHelpers.GetHeightForLabel() * totalLines;
                    }

                    return UIHelpers.GetBasketItemCellHeight() + notesHeight;
                }
            }
        }

        private class MealAlertDialogClickListener : IOnClickListener
        {
            private WeakReference<MealRequestBasketViewController> WeakMealRequestBasketViewController;
            private Enums.MealRequestStatus Action;

            public MealAlertDialogClickListener(MealRequestBasketViewController mealRequestBasketViewController, Enums.MealRequestStatus action)
            {
                this.WeakMealRequestBasketViewController = new WeakReference<MealRequestBasketViewController>(mealRequestBasketViewController);
                this.Action = action;
            }

            public void OnClick(object input)
            {
                this.WeakMealRequestBasketViewController.TryGetTarget(out MealRequestBasketViewController mealRequestBasketViewController);
                mealRequestBasketViewController?.HandleMealRequestDialogSelection(this.Action);
            }
        }

        private class MealRequestSegmentedControlClickListener : IOnClickListener
        {
            private WeakReference<MealRequestBasketViewController> WeakMealRequestBasketViewController;

            public MealRequestSegmentedControlClickListener(MealRequestBasketViewController mealRequestBasketViewController)
            {
                this.WeakMealRequestBasketViewController = new WeakReference<MealRequestBasketViewController>(mealRequestBasketViewController);
            }

            public void OnClick(object input)
            {
                this.WeakMealRequestBasketViewController.TryGetTarget(out MealRequestBasketViewController mealRequestBaksetViewController);
                if (mealRequestBaksetViewController != null && input != null)
                {
                    mealRequestBaksetViewController?.SetHaveOnRoom(input.ToString());
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(MealRequestBasketViewController));
            base.Dispose(disposing);
        }
    }
}