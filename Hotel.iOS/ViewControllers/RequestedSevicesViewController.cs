using System;
using Hotel.iOS.Helpers;
using System.Threading.Tasks;
using Firebase.Database;
using System.Collections.Generic;
using Foundation;
using Xamarin.Essentials;
using System.Collections.Concurrent;
using System.Linq;
using UIKit;
using Hotel.iOS.Interfaces;
using Framework.Common;
using Framework.Models;
using Framework.Interfaces;
using Hotel.iOS.Factories;
using Hotel.iOS.Services;

namespace Hotel.iOS
{
    public partial class RequestedSevicesViewController : UIViewController, IAccountViewController
    {
        public iOSEnums.Account AccountItem { get; set; }
        private ConcurrentDictionary<Type, List<IRequestModel>> RequestedServicesByTypeDictionary;
        private ConcurrentDictionary<Type, DatabaseQuery> QueriesTypeDictionary;
        private List<IRequestModel> RequestedServices;
        private MealRequestDetailsViewController MealRequestDetailsViewController;
        private TransferRequestDetailsViewController TransferRequestDetailsViewController;
        private BreakfastRequestDetailsViewController BreakfastRequestDetailsViewController;
        private WineRequestDetailsViewController WineRequestDetailsViewController;

        public RequestedSevicesViewController(IntPtr handle) : base(handle)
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
            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
            DisposeSubscriptions();
            base.ViewWillDisappear(animated);            
        }

        private void Initialize()
        {
          
        }

        private void InitFlow()
        {
            this.RequestedServiceItemsUILabel.Hidden = true;

            this.RequestedServicesUITableView.Hidden = true;
            this.RequestedServicesUITableView.Source = null;
            this.RequestedServicesUITableView.ReloadData();

            if (RequestedServicesByTypeDictionary == null)
            {
                RequestedServicesByTypeDictionary = new ConcurrentDictionary<Type, List<IRequestModel>>();
            }
            else
            {
                RequestedServicesByTypeDictionary.Clear();
            }

            if (QueriesTypeDictionary == null)
            {
                QueriesTypeDictionary = new ConcurrentDictionary<Type, DatabaseQuery>();
            }
            else
            {
                QueriesTypeDictionary.Clear();
            }


            Task.Run(async () =>
            {
                var validReservation = await ServicesProvider.Account.ValidReservation();
                if (!validReservation)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        this.RequestedServiceItemsUILabel.Hidden = false;
                        this.RequestedServiceItemsUILabel.Text = iOSConstants.PleaseVerifyYourReservationFirst;
                        this.RequestedServicesUITableView.Hidden = true;
                        this.RequestedServicesUIActivityIndicator.Hidden = true;
                        this.RequestedServicesUIActivityIndicator.StopAnimating();
                    });
                }
                else
                {
                    //Get the requested services from firebase!
                    if (ServicesProvider.FirebaseClient.Instance == null)
                    {
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
                        });
                    }
                    else
                    {
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            this.RequestedServicesUIActivityIndicator.Hidden = false;
                            this.RequestedServicesUIActivityIndicator.StartAnimating();
                        });

                        if (ServicesProvider.FirebaseClient.User == null)
                        {
                            await ServicesProvider.FirebaseClient.Authorize();
                        }

                        if (ServicesProvider.FirebaseClient.User == null)
                        {
                            MainThread.BeginInvokeOnMainThread(() =>
                            {
                                ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
                            });
                        }

                        var reservationCode = await SecureStorage.GetAsync("ReservationCode");

                        //Hotel Services	
                        CheckForRequestedServices<SunbedRequest>(reservationCode);
                        CheckForRequestedServices<HotelShopRequest>(reservationCode);
                        CheckForRequestedServices<EarlyCheckInRequest>(reservationCode);
                        CheckForRequestedServices<LateCheckOutRequest>(reservationCode);
                        CheckForRequestedServices<BaggageRequest>(reservationCode);
                        CheckForRequestedServices<TransferRequest>(reservationCode);

                        //Room Services  
                        CheckForRequestedServices<ACOnDemandRequest>(reservationCode);
                        CheckForRequestedServices<WineRequest>(reservationCode);
                        CheckForRequestedServices<BreakfastRequest>(reservationCode);
                        CheckForRequestedServices<DoNotDisturbRequest>(reservationCode);
                        CheckForRequestedServices<MealRequest>(reservationCode);
                        CheckForRequestedServices<AmenitiesRequest>(reservationCode);
                    }
                }
            });
        }

        private void HandleRequestedServices<T>(List<IRequestModel> serviceModels) where T : IRequestModel
        {
            if (RequestedServicesByTypeDictionary.Keys.Count == Enum.GetNames(typeof(Enums.RoomServices)).Length + Enum.GetNames(typeof(Enums.HotelServices)).Length)
            {
                this.RequestedServices = new List<IRequestModel>();
                foreach (var key in RequestedServicesByTypeDictionary.Keys)
                {
                    RequestedServicesByTypeDictionary.TryGetValue(key, out var requestedServicesByTypeList);

                    if (requestedServicesByTypeList == null || !requestedServicesByTypeList.Any())
                        continue;

                    this.RequestedServices.AddRange(requestedServicesByTypeList);
                }

                this.RequestedServicesUIActivityIndicator.Hidden = true;
                this.RequestedServicesUIActivityIndicator.StopAnimating();

                if (this.RequestedServices.Any())
                {
                    this.RequestedServices = this.RequestedServices.OrderByDescending(x => iOSUtils.GetDateFromUnixTimeMilliseconds(x.RequestTime)).ToList();

                    this.RequestedServiceItemsUILabel.Hidden = true;
                    this.RequestedServiceItemsUILabel.Text = string.Empty;
                    this.RequestedServicesUITableView.Hidden = false;
                    this.RequestedServicesUITableView.Source = new RequestedServiceItemsTableViewSource(this, this.RequestedServices);
                    this.RequestedServicesUITableView.ReloadData();
                }
                else
                {
                    this.RequestedServiceItemsUILabel.Hidden = false;
                    this.RequestedServiceItemsUILabel.Text = iOSConstants.ZeroRequestedServices;
                    this.RequestedServicesUITableView.Hidden = true;
                }
            }
        }

        private void CheckForRequestedServices<T>(string reservationCode) where T : IRequestModel
        {
            QueriesTypeDictionary.TryGetValue(typeof(T), out var databaseQuery);

            if (databaseQuery != null)
            {
                databaseQuery.RemoveAllObservers();
                databaseQuery.Dispose();
                databaseQuery = null;
            }

            QueriesTypeDictionary.TryRemove(typeof(T), out _);

            string serviceRequestUrl = Framework.Helpers.Utils.GetServiceRequestUrl<T>();

            DatabaseQuery newDatabaseQuery =
                ServicesProvider.FirebaseClient.Instance
                    .GetReferenceFromUrl(serviceRequestUrl)
                    .GetQueryOrderedByChild("ReservationCode").GetQueryEqualToValue(new NSString(reservationCode));

            QueriesTypeDictionary.TryAdd(typeof(T), newDatabaseQuery);

            newDatabaseQuery.ObserveSingleEvent(DataEventType.Value, (snapshot) =>
            {
                List<IRequestModel> requestedServicesForType = new List<IRequestModel>();

                if (snapshot != null && snapshot.HasChildren)
                {
                    requestedServicesForType.AddRange(GetRequestedServicesModel<T>(snapshot));
                }

                RequestedServicesByTypeDictionary.TryAdd(typeof(T), requestedServicesForType);

                QueriesTypeDictionary.TryGetValue(typeof(T), out var query);
                if (query != null)
                {
                    query.RemoveAllObservers();
                    query = null;
                }
                QueriesTypeDictionary.TryRemove(typeof(T), out _);

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    HandleRequestedServices<T>(requestedServicesForType);
                });
            });
        }

        private List<IRequestModel> GetRequestedServicesModel<T>(DataSnapshot snapShot) where T : IRequestModel
        {
            var serviceRequestModels = new List<IRequestModel>();

            if (snapShot == null)
                return serviceRequestModels;

            if (typeof(T) == typeof(TransferRequest))
            {
                serviceRequestModels.AddRange(TransferRequestModelsFactory.FromFirebaseObjects(snapShot));
            }
            else if (typeof(T) == typeof(MealRequest))
            {
                serviceRequestModels.AddRange(MealRequestModelsFactory.FromFirebaseObjects(snapShot));
            }
            else if (typeof(T) == typeof(SunbedRequest))
            {
                serviceRequestModels.AddRange(SunbedRequestModelsFactory.FromFirebaseObjects(snapShot));
            }
            else if (typeof(T) == typeof(HotelShopRequest))
            {
                var basicServiceRequests = BasicServiceRequestModelsFactory.FromFirebaseObjects(snapShot);

                List<HotelShopRequest> typedBasicServiceRequests = basicServiceRequests.Select(r => new HotelShopRequest(r)).ToList();

                serviceRequestModels.AddRange(typedBasicServiceRequests);
            }
            else if (typeof(T) == typeof(EarlyCheckInRequest))
            {
                var basicServiceRequests = BasicServiceRequestModelsFactory.FromFirebaseObjects(snapShot);

                List<EarlyCheckInRequest> typedBasicServiceRequests = basicServiceRequests.Select(r => new EarlyCheckInRequest(r)).ToList();

                serviceRequestModels.AddRange(typedBasicServiceRequests);
            }
            else if (typeof(T) == typeof(LateCheckOutRequest))
            {
                var basicServiceRequests = BasicServiceRequestModelsFactory.FromFirebaseObjects(snapShot);

                List<LateCheckOutRequest> typedBasicServiceRequests = basicServiceRequests.Select(r => new LateCheckOutRequest(r)).ToList();

                serviceRequestModels.AddRange(typedBasicServiceRequests);
            }          
            else if (typeof(T) == typeof(BaggageRequest))
            {
                var basicServiceRequests = BasicServiceRequestModelsFactory.FromFirebaseObjects(snapShot);

                List<BaggageRequest> typedBasicServiceRequests = basicServiceRequests.Select(r => new BaggageRequest(r)).ToList();

                serviceRequestModels.AddRange(typedBasicServiceRequests);
            }
            else if (typeof(T) == typeof(ACOnDemandRequest))
            {
                var basicServiceRequests = BasicServiceRequestModelsFactory.FromFirebaseObjects(snapShot);

                List<ACOnDemandRequest> typedBasicServiceRequests = basicServiceRequests.Select(r => new ACOnDemandRequest(r)).ToList();

                serviceRequestModels.AddRange(typedBasicServiceRequests);
            }
            else if (typeof(T) == typeof(WineRequest))
            { 
                serviceRequestModels.AddRange(WineRequestModelsFactory.FromFirebaseObjects(snapShot));
            }
            else if (typeof(T) == typeof(BreakfastRequest))
            {
                serviceRequestModels.AddRange(BreakfastRequestModelFactory.FromFirebaseObjects(snapShot));
            }
            else if (typeof(T) == typeof(DoNotDisturbRequest))
            {
                var basicServiceRequests = BasicServiceRequestModelsFactory.FromFirebaseObjects(snapShot);

                List<DoNotDisturbRequest> typedBasicServiceRequests = basicServiceRequests.Select(r => new DoNotDisturbRequest(r)).ToList();

                serviceRequestModels.AddRange(typedBasicServiceRequests);
            }
            else if (typeof(T) == typeof(AmenitiesRequest))
            {
                var basicServiceRequests = BasicServiceRequestModelsFactory.FromFirebaseObjects(snapShot);

                List<AmenitiesRequest> typedBasicServiceRequests = basicServiceRequests.Select(r => new AmenitiesRequest(r)).ToList();

                serviceRequestModels.AddRange(typedBasicServiceRequests);
            }

            return serviceRequestModels;
        }

        public void Activated()
        {
            BindSubscriptions();
            InitFlow();           
        }

        public void DeActivated()
        {
            DisposeSubscriptions();
        }

        public void BindSubscriptions()
        {
            
        }

        public void DisposeSubscriptions()
        {
            var keys = QueriesTypeDictionary?.Keys;

            if (keys == null || !keys.Any())
                return;

            foreach (var key in keys)
            {
                QueriesTypeDictionary.TryGetValue(key, out DatabaseQuery databaseQuery);

                databaseQuery?.RemoveAllObservers();
                databaseQuery?.Dispose();
            }

            QueriesTypeDictionary?.Clear();
            RequestedServicesByTypeDictionary?.Clear();            
        }

        public void HandleRequestSelected(int itemIndex,int buttonSelectionIndex)
        {
            var selectedItem = this.RequestedServices?.ElementAtOrDefault(itemIndex);
            if (selectedItem is MealRequest mealRequestSelectedItem)
            {
                this.MealRequestDetailsViewController = MealRequestDetailsViewController.Create();
                this.MealRequestDetailsViewController.Set(mealRequestSelectedItem, new DetailsDismissedListener(this));
                this.MealRequestDetailsViewController.Show();
            }
            else if (selectedItem is TransferRequest transferRequestSelectedItem)
            {
                if(buttonSelectionIndex == (int)RequestedServicesUITableViewCell.RequestedServicesUIButtonsIndex.ViewButton)
                {
                    this.TransferRequestDetailsViewController = TransferRequestDetailsViewController.Create();
                    this.TransferRequestDetailsViewController.Set(transferRequestSelectedItem, new DetailsDismissedListener(this));
                    this.TransferRequestDetailsViewController.Show();
                }
                else if (buttonSelectionIndex == (int)RequestedServicesUITableViewCell.RequestedServicesUIButtonsIndex.InProgressButton)
                {
                    GoToTransferInProgressViewController(transferRequestSelectedItem.Key);
                }
            }
            else if (selectedItem is BreakfastRequest breakfastRequestSelectedItem)
            {
                this.BreakfastRequestDetailsViewController = BreakfastRequestDetailsViewController.Create();
                this.BreakfastRequestDetailsViewController.Set(breakfastRequestSelectedItem, new DetailsDismissedListener(this));
                this.BreakfastRequestDetailsViewController.Show();
            }
            else if(selectedItem is WineRequest wineRequestSelectedItem)
            {
                this.WineRequestDetailsViewController = WineRequestDetailsViewController.Create();
                this.WineRequestDetailsViewController.Set(wineRequestSelectedItem, new DetailsDismissedListener(this));
                this.WineRequestDetailsViewController.Show();
            }
        }

        private void GoToTransferInProgressViewController(string requestKey)
        {
            //goto TransferInProgressViewController
            if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
                return;

            var accountUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(controller => controller.Title == iOSEnums.NavigationControllers.AccountUINavigationController.ToString());
            var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.TransferInProgressViewController.ToString());

            if (!(targetViewController is TransferInProgressViewController transferInProgressViewController))
                return;

            transferInProgressViewController.CurrentTransferRequestKey = requestKey;

            (accountUiNavigationController as UINavigationController)?.PushViewController(transferInProgressViewController, true);
        }

        public void DetailsControllerDismissed()
        {
            this.MealRequestDetailsViewController = null;
            this.TransferRequestDetailsViewController = null;
            this.BreakfastRequestDetailsViewController = null;
            this.WineRequestDetailsViewController = null;
        }

        public void SelectRow(int rowIndex,int buttonSelectionIndex)
        {
            this.RequestedServicesUITableView.Tag = (nint)buttonSelectionIndex;

            (this.RequestedServicesUITableView.Source as RequestedServiceItemsTableViewSource)?.RowSelected(this.RequestedServicesUITableView, NSIndexPath.FromRowSection((nint)rowIndex, 1));
        }

        private class RequestedServiceItemsTableViewSource : UITableViewSource
        {
            private WeakReference<RequestedSevicesViewController> WeakRequestedSevicesViewController;
            private List<IRequestModel> RequestedServiceItems { get; set; }

            public RequestedServiceItemsTableViewSource(RequestedSevicesViewController requestedSevicesViewController, List<IRequestModel> requestedServiceItems)
            {
                this.WeakRequestedSevicesViewController = new WeakReference<RequestedSevicesViewController>(requestedSevicesViewController);
                this.RequestedServiceItems = requestedServiceItems;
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
                var tableCell = tableView.DequeueReusableCell("RequestedServicesUITableViewCell");
                var requestedServiceItem = RequestedServiceItems?.ElementAtOrDefault(indexPath.Row);

                if (tableCell is RequestedServicesUITableViewCell requestedServicesUITableViewCell && requestedServiceItem != null)
                {
                    requestedServicesUITableViewCell.MakeCardView();

                    requestedServicesUITableViewCell.UpdateContent(requestedServiceItem);
                }

                tableCell.Tag = indexPath.Row;
                return tableCell;
            }

            public override nint RowsInSection(UITableView tableview, nint section)
            {
                return RequestedServiceItems?.Count ?? 0;
            }

            public override void RowSelected(UITableView tableView, NSIndexPath indexPath)
            {
                this.WeakRequestedSevicesViewController.TryGetTarget(out RequestedSevicesViewController requestedSevicesViewController);
                requestedSevicesViewController?.HandleRequestSelected(indexPath.Row,(int)tableView.Tag);

                tableView.DeselectRow(indexPath, false);
            }
        }

        private class DetailsDismissedListener : IOnDismissedListener
        {
            private WeakReference<RequestedSevicesViewController> WeakRequestedSevicesViewController;

            public DetailsDismissedListener(RequestedSevicesViewController requestedSevicesViewController)
            {
                this.WeakRequestedSevicesViewController = new WeakReference<RequestedSevicesViewController>(requestedSevicesViewController);
            }

            public void OnDismissed()
            {
                this.WeakRequestedSevicesViewController.TryGetTarget(out RequestedSevicesViewController requestedSevicesViewController);
                requestedSevicesViewController?.DetailsControllerDismissed();
            }
        }
    }
}