using System;
using System.Collections.Generic;
using System.Linq;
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
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
using TTGSnackBar;
using UIKit;
using Xamarin.Essentials;

namespace Hotel.iOS
{
    public partial class SunbedRequestViewController : AbstractViewController
    {
        private int CurrentTodayTomorrowIndex;
        private ClickRegulator SubmitSunbedRequestClickRegulator { get; set; }
        private List<SunbedRequest> ExistingSunbedRequests { get; set; }
        private IDisposable SunbedRequestsSubscription { get; set; }
        private DatabaseQuery FirebaseGetSunbedRequestsQuery { get; set; }
        private DatabaseQuery FirebaseSunbedRequestsQuery { get; set; }
        private nuint? FirebaseSunbedRequestsReferenceChildAddedObserver { get; set; }
        private nuint? FirebaseSunbedRequestsReferenceChildRemovedObserver { get; set; }
        private nuint? FirebaseSunbedRequestsReferenceChildUpdatedObserver { get; set; }
        private CustomAlertViewController ServiceRequestDialog { get; set; }

        public SunbedRequestViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        private void Initialize()
        {
            this.PoolOuterUIView.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.PoolOuterUIView.Layer.BorderWidth = 1f;

            this.PoolInnerUIView.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.PoolInnerUIView.Layer.BorderWidth = 1f;

            this.SunbedAButton.Layer.CornerRadius = 4;
            this.SunbedAButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedAButton.Layer.BorderWidth = 0.5f;

            this.SunbedBButton.Layer.CornerRadius = 4;
            this.SunbedBButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedBButton.Layer.BorderWidth = 0.5f;

            this.SunbedCButton.Layer.CornerRadius = 4;
            this.SunbedCButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedCButton.Layer.BorderWidth = 0.5f;

            this.SunbedDButton.Layer.CornerRadius = 4;
            this.SunbedDButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedDButton.Layer.BorderWidth = 0.5f;

            this.SunbedEButton.Layer.CornerRadius = 4;
            this.SunbedEButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedEButton.Layer.BorderWidth = 0.5f;

            this.SunbedFButton.Layer.CornerRadius = 4;
            this.SunbedFButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedFButton.Layer.BorderWidth = 0.5f;

            this.SunbedGButton.Layer.CornerRadius = 4;
            this.SunbedGButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedGButton.Layer.BorderWidth = 0.5f;

            this.SunbedHButton.Layer.CornerRadius = 4;
            this.SunbedHButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedHButton.Layer.BorderWidth = 0.5f;

            this.SunbedIButton.Layer.CornerRadius = 4;
            this.SunbedIButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedIButton.Layer.BorderWidth = 0.5f;

            this.SunbedJButton.Layer.CornerRadius = 4;
            this.SunbedJButton.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.SunbedJButton.Layer.BorderWidth = 0.5f;


            //Remove pading from textviews and add cyrcle background
            this.SunbedTextViewA.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewA.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewA.Layer.CornerRadius = 8;
            this.SunbedTextViewA.Layer.MasksToBounds = true;
            this.SunbedTextViewA.BackgroundColor = new UIColor(UIHelpers.GetCyrcleBackgroundColor());
            this.SunbedTextViewA.Tag = 0;

            this.SunbedTextViewB.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewB.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewB.Layer.CornerRadius = 8;
            this.SunbedTextViewB.Layer.MasksToBounds = true;
            this.SunbedTextViewB.BackgroundColor = new UIColor(UIHelpers.GetCyrcleBackgroundColor());
            this.SunbedTextViewB.Tag = 1;

            this.SunbedTextViewC.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewC.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewC.Layer.CornerRadius = 8;
            this.SunbedTextViewC.Layer.MasksToBounds = true;
            this.SunbedTextViewC.BackgroundColor = new UIColor(UIHelpers.GetCyrcleBackgroundColor());
            this.SunbedTextViewC.Tag = 2;

            this.SunbedTextViewD.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewD.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewD.Layer.CornerRadius = 8;
            this.SunbedTextViewD.Layer.MasksToBounds = true;
            this.SunbedTextViewD.BackgroundColor = new UIColor(UIHelpers.GetCyrcleBackgroundColor());
            this.SunbedTextViewD.Tag = 3;

            this.SunbedTextViewE.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewE.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewE.Layer.CornerRadius = 8;
            this.SunbedTextViewE.Layer.MasksToBounds = true;
            this.SunbedTextViewE.BackgroundColor = new UIColor(UIHelpers.GetCyrcleBackgroundColor());
            this.SunbedTextViewE.Tag = 4;

            this.SunbedTextViewF.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewF.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewF.Layer.CornerRadius = 8;
            this.SunbedTextViewF.Layer.MasksToBounds = true;
            this.SunbedTextViewF.Tag = 5;

            this.SunbedTextViewG.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewG.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewG.Layer.CornerRadius = 8;
            this.SunbedTextViewG.Layer.MasksToBounds = true;
            this.SunbedTextViewG.BackgroundColor = new UIColor(UIHelpers.GetCyrcleBackgroundColor());
            this.SunbedTextViewG.Tag = 6;

            this.SunbedTextViewH.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewH.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewH.Layer.CornerRadius = 8;
            this.SunbedTextViewH.Layer.MasksToBounds = true;
            this.SunbedTextViewH.BackgroundColor = new UIColor(UIHelpers.GetCyrcleBackgroundColor());
            this.SunbedTextViewH.Tag = 7;

            this.SunbedTextViewI.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewI.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewI.Layer.CornerRadius = 8;
            this.SunbedTextViewI.Layer.MasksToBounds = true;
            this.SunbedTextViewI.Tag = 8;

            this.SunbedTextViewJ.TextContainerInset = UIEdgeInsets.Zero;
            this.SunbedTextViewJ.TextContainer.LineFragmentPadding = 0;
            this.SunbedTextViewJ.Layer.CornerRadius = 8;
            this.SunbedTextViewJ.Layer.MasksToBounds = true;
            this.SunbedTextViewJ.BackgroundColor = new UIColor(UIHelpers.GetCyrcleBackgroundColor());
            this.SunbedTextViewJ.Tag = 9;

            this.SunbedRequestsTableView.SeparatorStyle = UITableViewCellSeparatorStyle.None;

            this.CurrentTodayTomorrowIndex = (int)iOSEnums.SunbedRequests.Today;
            this.SunbedRequestsMessageTextView.Hidden = true;
            this.SunbedRequestsActivityIndicator.Hidden = true;
            this.SunbedRequestSubmitActivityIndicator.Hidden = true;
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            this.Title = "Sunbed Request";
            this.NavigationController.NavigationBar.Hidden = false;

            BindSubscriptions();
            InitFlow();
        }

        public override void BindSubscriptions()
        {
            this.SubmitSunbedRequestClickRegulator = new ClickRegulator();

            this.SunbedAButton.TouchUpInside += SunbedAButton_TouchUpInside;
            this.SunbedBButton.TouchUpInside += SunbedBButton_TouchUpInside;
            this.SunbedCButton.TouchUpInside += SunbedCButton_TouchUpInside;
            this.SunbedDButton.TouchUpInside += SunbedDButton_TouchUpInside;
            this.SunbedEButton.TouchUpInside += SunbedEButton_TouchUpInside;
            this.SunbedFButton.TouchUpInside += SunbedFButton_TouchUpInside;
            this.SunbedGButton.TouchUpInside += SunbedGButton_TouchUpInside;
            this.SunbedHButton.TouchUpInside += SunbedHButton_TouchUpInside;
            this.SunbedIButton.TouchUpInside += SunbedIButton_TouchUpInside;
            this.SunbedJButton.TouchUpInside += SunbedJButton_TouchUpInside;

            this.TimeIntervalSegmentedControl.ValueChanged += TimeIntervalSegmentedControl_ValueChanged;

            this.SunbedRequestSubmitButton.TouchUpInside += SunbedRequestSubmitButton_TouchUpInside;

            this.SunbedRequestsSubscription?.Dispose();
            this.SunbedRequestsSubscription = ServicesProvider.SunbedRequestBasket.Notifications.Subscribe(onNext: (obj) =>
            {
                if (obj == null)
                {
                    //Show Snackbar!
                    TTGSnackbar messageSnackBar = new TTGSnackbar($"Maximum daily sunbed reservations is {Constants.MaxSunbedReservationsPerDay}.")
                    {
                        Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSeconds),
                        BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    };
                    messageSnackBar.Show();                                  
                }
            });

            _ = Task.Run(async () =>
            {
                if (!await ServicesProvider.Account.ValidReservation() || await ServicesProvider.Account.IsCurrentDateOutsizeReservationDates())
                    return;

                if (ServicesProvider.FirebaseClient.User == null)
                {
                    await ServicesProvider.FirebaseClient.Authorize();

                    MainThread.BeginInvokeOnMainThread(() => {
                        if (!UIHelpers.IsViewControllerVisible(this))
                            return;
                    });                   
                }

                ServicesProvider.SunbedRequestBasket.SetTomorrowSelected(false);

                if (ServicesProvider.FirebaseClient.User == null)
                    return;

                //Create SunbedRequests Firebase Listener
                FirebaseGetSunbedRequestsQuery?.RemoveAllObservers();

                if(this.FirebaseGetSunbedRequestsQuery == null)
                {
                    string todayUnixTime = iOSUtils.GetTodayUnixTimeMilliseconds().ToString();
                    string tommorrowUnixTime = iOSUtils.GetTomorrowUnixTimeMilliseconds().ToString();
                    this.FirebaseGetSunbedRequestsQuery = ServicesProvider.FirebaseClient.Instance
                    .GetReferenceFromUrl(Utils.GetServiceRequestUrl<SunbedRequest>()).GetQueryOrderedByChild("Day").GetQueryStartingAtValue(new NSString(todayUnixTime)).GetQueryEndingAtValue(new NSString(tommorrowUnixTime));
                }

                this.FirebaseGetSunbedRequestsQuery.ObserveSingleEvent(DataEventType.Value, (snapshot) =>
                {
                    if (snapshot == null)
                    {
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            HandleExistingSunbedRequests(new List<SunbedRequest>());
                        });                       
                    }
                    else
                    {
                        List<SunbedRequest> existingSunbedRequests = SunbedRequestModelsFactory.FromFirebaseObjects(snapshot);

                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            HandleExistingSunbedRequests(existingSunbedRequests);
                        });                           
                    }
                });
            });
        }

        private async void SunbedRequestSubmitButton_TouchUpInside(object sender, EventArgs e)
        {
            await SubmitSunbedRequest();
        }

        private void HandleExistingSunbedRequests(List<SunbedRequest> existingSunbedRequests)
        {
            this.ExistingSunbedRequests = existingSunbedRequests;

            this.SunbedRequestsTableView.Hidden = false;
            this.SunbedRequestsActivityIndicator.Hidden = true;

            DisplaySunbedRequests();
            CreateSunbedRequestsListener();
        }

        private void TimeIntervalSegmentedControl_ValueChanged(object sender, EventArgs e)
        {
            int selecedIndex = (int)(sender as UISegmentedControl)?.SelectedSegment;

            if (this.CurrentTodayTomorrowIndex == selecedIndex)
                return;

            if (this.SubmitSunbedRequestClickRegulator.GetAndSet(nameof(SunbedRequestViewController), preventOtherClicks: true))
                return;

            
            if (this.ExistingSunbedRequests == null)
            {
                this.SubmitSunbedRequestClickRegulator.Reset(nameof(SunbedRequestViewController));
                return;
            }            

            ServicesProvider.SunbedRequestBasket.SetTomorrowSelected(selecedIndex == (int)iOSEnums.SunbedRequests.Tomorrow);
            DisplaySunbedRequests();
            this.SubmitSunbedRequestClickRegulator.Reset(nameof(SunbedRequestViewController));
        }

        private void DisplaySunbedRequests()
        {
            if (this.CurrentTodayTomorrowIndex == (int)iOSEnums.SunbedRequests.Today)
            {
                List<SunbedRequest> existingSundebRequestsForToday = this.ExistingSunbedRequests.Where(request => request.Day == iOSUtils.GetTodayUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();

                ColorizeSunbedNumbers(existingSundebRequestsForToday);

                this.SunbedRequestsTableView.Source = new SunbedRequestBasketTableViewSource(existingSundebRequestsForToday);
                this.SunbedRequestsTableView.ReloadData();
            }
            else if (this.CurrentTodayTomorrowIndex == (int)iOSEnums.SunbedRequests.Tomorrow)
            {
                List<SunbedRequest> existingSundebRequestsForTomorrow = this.ExistingSunbedRequests.Where(request => request.Day == iOSUtils.GetTomorrowUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();

                ColorizeSunbedNumbers(existingSundebRequestsForTomorrow);

                this.SunbedRequestsTableView.Source = new SunbedRequestBasketTableViewSource(existingSundebRequestsForTomorrow);
                this.SunbedRequestsTableView.ReloadData();
            }
        }

        private void CreateSunbedRequestsListener()
        {
            if (this.FirebaseSunbedRequestsReferenceChildAddedObserver != null)
                this.FirebaseSunbedRequestsQuery?.RemoveObserver((nuint)this.FirebaseSunbedRequestsReferenceChildAddedObserver);

            if (this.FirebaseSunbedRequestsReferenceChildUpdatedObserver != null)
                this.FirebaseSunbedRequestsQuery?.RemoveObserver((nuint)this.FirebaseSunbedRequestsReferenceChildUpdatedObserver);

            if (this.FirebaseSunbedRequestsReferenceChildRemovedObserver != null)
                this.FirebaseSunbedRequestsQuery?.RemoveObserver((nuint)this.FirebaseSunbedRequestsReferenceChildRemovedObserver);

            if (this.FirebaseSunbedRequestsQuery == null)
            {
                string todayUnixTime = iOSUtils.GetTodayUnixTimeMilliseconds().ToString();
                string tommorrowUnixTime = iOSUtils.GetTomorrowUnixTimeMilliseconds().ToString();

                this.FirebaseSunbedRequestsQuery = ServicesProvider.FirebaseClient.Instance
                    .GetReferenceFromUrl(Utils.GetServiceRequestUrl<SunbedRequest>()).GetQueryOrderedByChild("Day").GetQueryStartingAtValue(new NSString(todayUnixTime)).GetQueryEndingAtValue(new NSString(tommorrowUnixTime));
            }

            this.FirebaseSunbedRequestsReferenceChildAddedObserver = this.FirebaseSunbedRequestsQuery?.ObserveEvent(DataEventType.ChildAdded, snapshot=>
            {
                SunbedRequest newSunbedRequest = SunbedRequestModelsFactory.FromSnapshot(snapshot);
                HandleSunbedRequestAdded(newSunbedRequest);
            });

            this.FirebaseSunbedRequestsReferenceChildAddedObserver = this.FirebaseSunbedRequestsQuery?.ObserveEvent(DataEventType.ChildChanged, snapshot =>
            {
                SunbedRequest updatedSunbedRequest = SunbedRequestModelsFactory.FromSnapshot(snapshot);
                HandleSunbedRequestUpdated(updatedSunbedRequest);
            });

            this.FirebaseSunbedRequestsReferenceChildAddedObserver = this.FirebaseSunbedRequestsQuery?.ObserveEvent(DataEventType.ChildRemoved, snapshot =>
            {
                SunbedRequest removedSunbedRequest = SunbedRequestModelsFactory.FromSnapshot(snapshot);
                HandleSunbedRequestRemoved(removedSunbedRequest);
            });
        }

        private void HandleSunbedRequestAdded(SunbedRequest sunbedRequest)
        {
            if (this.ExistingSunbedRequests.Any(r => r.Id == sunbedRequest.Id))
                return;

            this.ExistingSunbedRequests.Add(sunbedRequest);

            List<SunbedRequest> updateExistingSundebRequests;
            if (this.CurrentTodayTomorrowIndex == (int)iOSEnums.SunbedRequests.Today)
                updateExistingSundebRequests = this.ExistingSunbedRequests.Where(request => request.Day == iOSUtils.GetTodayUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();
            else
                updateExistingSundebRequests = this.ExistingSunbedRequests.Where(request => request.Day == iOSUtils.GetTomorrowUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();

            (this.SunbedRequestsTableView.Source as SunbedRequestBasketTableViewSource)?.SetModel(updateExistingSundebRequests);
            ColorizeSunbedNumbers(this.ExistingSunbedRequests);
            this.SunbedRequestsTableView.ReloadData();
        }

        private void HandleSunbedRequestUpdated(SunbedRequest sunbedRequest)
        {
            SunbedRequest itemtoRemove = this.ExistingSunbedRequests.FirstOrDefault(r => r.Id == sunbedRequest.Id);
            if (itemtoRemove == null)
                return;

            this.ExistingSunbedRequests.Remove(itemtoRemove);
            this.ExistingSunbedRequests.Add(sunbedRequest);

            List<SunbedRequest> updateExistingSundebRequests;
            if (this.CurrentTodayTomorrowIndex == (int)iOSEnums.SunbedRequests.Today)
                updateExistingSundebRequests = this.ExistingSunbedRequests.Where(request => request.Day == iOSUtils.GetTodayUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();
            else
                updateExistingSundebRequests = this.ExistingSunbedRequests.Where(request => request.Day == iOSUtils.GetTomorrowUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();

            (this.SunbedRequestsTableView.Source as SunbedRequestBasketTableViewSource)?.SetModel(updateExistingSundebRequests);
            ColorizeSunbedNumbers(this.ExistingSunbedRequests);
            this.SunbedRequestsTableView.ReloadData();
        }

        private void HandleSunbedRequestRemoved(SunbedRequest sunbedRequest)
        {
            SunbedRequest itemtoRemove = this.ExistingSunbedRequests.FirstOrDefault(r => r.Id == sunbedRequest.Id);
            if (itemtoRemove == null)
                return;

            this.ExistingSunbedRequests.Remove(itemtoRemove);

            List<SunbedRequest> updateExistingSundebRequests;
            if (this.CurrentTodayTomorrowIndex == (int)iOSEnums.SunbedRequests.Today)
                updateExistingSundebRequests = this.ExistingSunbedRequests.Where(request => request.Day == iOSUtils.GetTodayUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();
            else
                updateExistingSundebRequests = this.ExistingSunbedRequests.Where(request => request.Day == iOSUtils.GetTomorrowUnixTimeMilliseconds().ToString()).Select(r => r.Clone()).ToList();

            (this.SunbedRequestsTableView.Source as SunbedRequestBasketTableViewSource)?.SetModel(updateExistingSundebRequests);
            ColorizeSunbedNumbers(this.ExistingSunbedRequests);
            this.SunbedRequestsTableView.ReloadData();
        }

        private void ColorizeSunbedNumbers(List<SunbedRequest> existingSundebRequests)
        {
            string hotelConfigurationModelJson = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
            if (string.IsNullOrEmpty(hotelConfigurationModelJson))
                return;

            HotelConfiguration hotelConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationModelJson);
            List<UITextView> allSunbedTextViews = new List<UITextView> { this.SunbedTextViewA, this.SunbedTextViewB, this.SunbedTextViewC, this.SunbedTextViewD, this.SunbedTextViewE, this.SunbedTextViewF, this.SunbedTextViewG, this.SunbedTextViewH, this.SunbedTextViewI, this.SunbedTextViewJ };

            for (int sunbedIndex = 0; sunbedIndex < hotelConfiguration.SunbedsConfiguration.Sunbeds.Count; sunbedIndex++)
            {
                string sunbedNumber = Utils.GetSunbedNumber(sunbedIndex);
                UITextView sunbedTextView = allSunbedTextViews.FirstOrDefault(stv => stv.Tag != null && stv.Tag.ToString() == sunbedNumber) as UITextView;
                SunbedConfiguration sunbedConfiguration = hotelConfiguration.SunbedsConfiguration.Sunbeds.FirstOrDefault(s => s.Number == sunbedNumber);

                if (sunbedTextView != null && sunbedConfiguration != null)
                {
                    //Non Reservable
                    if (!sunbedConfiguration.IsReservable)
                    {
                        sunbedTextView.TextColor = new UIColor(UIHelpers.GetPrimaryLightColor());
                    }
                    else
                    {
                        //Reservable but reservations exists for this sunded 
                        long day = this.CurrentTodayTomorrowIndex == (int)iOSEnums.SunbedRequests.Today ? iOSUtils.GetTodayUnixTimeMilliseconds() : iOSUtils.GetTomorrowUnixTimeMilliseconds();
                        IEnumerable<SunbedRequest> existingSunbedRequestsForSunbed = existingSundebRequests.Where(sr => sr.SunbedNumber == sunbedNumber && sr.Day == day.ToString());
                        if (existingSunbedRequestsForSunbed.Any())
                        {
                            //No TimeIntervals available
                            int timeIntervalsCount = hotelConfiguration.SunbedsConfiguration.SunbedRequestTimeIntervals.Count;
                            if (existingSunbedRequestsForSunbed.Count() == timeIntervalsCount)
                            {
                                sunbedTextView.TextColor = new UIColor(UIHelpers.GetPrimaryRedColor());
                            }
                            //Time intervals available
                            else
                            {
                                sunbedTextView.TextColor = new UIColor(UIHelpers.GetPrimaryDarkColor());
                            }
                        }
                        //Reservable and no reservations exists for this sunded 
                        else
                        {
                            sunbedTextView.TextColor = new UIColor(UIHelpers.GetPrimaryDarkColor());
                        }
                    }
                }
            }

            allSunbedTextViews.Clear();
        }

        public override void DisposeSubscriptions()
        {
            this.SubmitSunbedRequestClickRegulator?.Dispose();
            this.SubmitSunbedRequestClickRegulator = null;

            this.SunbedAButton.TouchUpInside -= SunbedAButton_TouchUpInside;
            this.SunbedBButton.TouchUpInside -= SunbedBButton_TouchUpInside;
            this.SunbedCButton.TouchUpInside -= SunbedCButton_TouchUpInside;
            this.SunbedDButton.TouchUpInside -= SunbedDButton_TouchUpInside;
            this.SunbedEButton.TouchUpInside -= SunbedEButton_TouchUpInside;
            this.SunbedFButton.TouchUpInside -= SunbedFButton_TouchUpInside;
            this.SunbedGButton.TouchUpInside -= SunbedGButton_TouchUpInside;
            this.SunbedHButton.TouchUpInside -= SunbedHButton_TouchUpInside;
            this.SunbedIButton.TouchUpInside -= SunbedIButton_TouchUpInside;
            this.SunbedJButton.TouchUpInside -= SunbedJButton_TouchUpInside;

            this.TimeIntervalSegmentedControl.ValueChanged -= TimeIntervalSegmentedControl_ValueChanged;

            this.SunbedRequestSubmitButton.TouchUpInside -= SunbedRequestSubmitButton_TouchUpInside;

            this.SunbedRequestsSubscription?.Dispose();

            this.FirebaseGetSunbedRequestsQuery?.RemoveAllObservers();
            this.FirebaseGetSunbedRequestsQuery = null;

            this.FirebaseSunbedRequestsQuery?.RemoveAllObservers();

            this.FirebaseSunbedRequestsReferenceChildAddedObserver = null;
            this.FirebaseSunbedRequestsReferenceChildUpdatedObserver = null;
            this.FirebaseSunbedRequestsReferenceChildRemovedObserver = null;

            this.ServiceRequestDialog?.DismissViewController(false, null);
        }

        private void InitFlow()
        {
            MainThread.BeginInvokeOnMainThread(async () => {

                if (!await ServicesProvider.Account.ValidReservation())
                {
                    this.SunbedRequestsMessageTextView.Text = iOSConstants.PleaseVerifyYourReservationFirst;
                    this.SunbedRequestsMessageTextView.Hidden = false;

                    this.SunbedRequestsTableView.Hidden = true;
                    this.SunbedRequestsActivityIndicator.Hidden = true;

                }
                else if (await ServicesProvider.Account.IsCurrentDateOutsizeReservationDates())
                {
                    this.SunbedRequestsMessageTextView.Text = iOSConstants.ExpiredReservation;
                    this.SunbedRequestsMessageTextView.Hidden = false;

                    this.SunbedRequestsTableView.Hidden = true;
                    this.SunbedRequestsActivityIndicator.Hidden = true;
                }
                else
                {
                    this.SunbedRequestsMessageTextView.Hidden = true;
                    this.SunbedRequestsTableView.Hidden = true;
                    this.SunbedRequestsActivityIndicator.Hidden = false;
                    this.SunbedRequestsActivityIndicator.StartAnimating();

                    this.CurrentTodayTomorrowIndex = (int)iOSEnums.SunbedRequests.Today;
                    this.TimeIntervalSegmentedControl.SelectedSegment = (int)iOSEnums.SunbedRequests.Today;
                }
            });
        }

        public override void ViewWillDisappear(bool animated)
        {
            base.ViewWillDisappear(animated);
            DisposeSubscriptions();

            if (this.IsMovingFromParentViewController)
                this.View.DisposeEx();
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
            base.DeActivated();
        }

        private void SunbedAButton_TouchUpInside(object sender, EventArgs e)
        {
            SunbedButtonClicked("A");
        }

        private void SunbedBButton_TouchUpInside(object sender, EventArgs e)
        {
            SunbedButtonClicked("B");
        }

        private void SunbedCButton_TouchUpInside(object sender, EventArgs e)
        {
            SunbedButtonClicked("C");
        }

        private void SunbedDButton_TouchUpInside(object sender, EventArgs e)
        {
            SunbedButtonClicked("D");
        }

        private void SunbedEButton_TouchUpInside(object sender, EventArgs e)
        {
            SunbedButtonClicked("E");
        }

        private void SunbedFButton_TouchUpInside(object sender, EventArgs e)
        {
            SunbedButtonClicked("F");
        }

        private void SunbedGButton_TouchUpInside(object sender, EventArgs e)
        {
            SunbedButtonClicked("G");
        }

        private void SunbedHButton_TouchUpInside(object sender, EventArgs e)
        {
            SunbedButtonClicked("H");
        }

        private void SunbedIButton_TouchUpInside(object sender, EventArgs e)
        {
            SunbedButtonClicked("I");
        }

        private void SunbedJButton_TouchUpInside(object sender, EventArgs e)
        {
            SunbedButtonClicked("J");
        }

        private async Task<bool> IsVerifiedUser()
        {
            if (!await ServicesProvider.Account.ValidReservation())
            {
                ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.PleaseVerifyYourReservationFirst);
                return false;
            }
            else if(await ServicesProvider.Account.IsCurrentDateOutsizeReservationDates())
            {
                ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.ExpiredReservation);
                return false;
            }
            else
            {
                bool result = false;
                if (ServicesProvider.FirebaseClient.User == null)
                {
                    await Task.Run(action: async () =>
                    {
                        await ServicesProvider.FirebaseClient.Authorize();

                        if (!UIHelpers.IsViewControllerVisible(this))
                            return;

                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            if (ServicesProvider.FirebaseClient.User == null)
                            {
                                ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
                                result = false;
                            }
                            else
                            {
                                result = true;
                            }
                        });
                    });
                }
                else
                {
                    result = true;
                }

                return result;
            }
        }

        public void HandleServiceRequestDialogSelection()
        {
            this.ServiceRequestDialog?.DismissViewController(false, null);
        }

        private void SunbedButtonClicked(string sunbedNumber)
        {           
            int rowPosition = Utils.GetSunbexIndex(sunbedNumber);
            this.SunbedRequestsTableView.ScrollToRow(NSIndexPath.FromRowSection(rowPosition,0),UITableViewScrollPosition.Top,true);
        }             

        private async Task SubmitSunbedRequest()
        {
            bool isVerifiedUser = await IsVerifiedUser();
            if (!isVerifiedUser)
                return;

            if (ServicesProvider.SunbedRequestBasket.GetSunbedRequestsCount() == 0)
                return;

            if (this.SubmitSunbedRequestClickRegulator.GetAndSet(nameof(SunbedRequestViewController), preventOtherClicks: true))
                return;

            this.SunbedRequestSubmitActivityIndicator.Hidden = false;
            this.SunbedRequestSubmitActivityIndicator.StartAnimating();

            _ = Task.Run(async () =>
            {
                string appCenterInstallId = (UIApplication.SharedApplication.Delegate as AppDelegate)?.InstallationId;
                string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
                string roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();
                string email = (await SecureStorage.GetAsync("Email")).ToString();
                string userIdentifier = Utils.GetUserIdentifier(roomNumber, email);

                List<SunbedRequest> sunbedRequests = new List<SunbedRequest>();
                foreach (SunbedRequest sunbedRequest in ServicesProvider.SunbedRequestBasket.GetSunbedRequests())
                {
                    sunbedRequests.Add(SunbedRequestModelsFactory.NewSunbedRequest(appCenterInstallId, reservationCode, int.Parse(roomNumber), userIdentifier, sunbedRequest.SunbedNumber, sunbedRequest.TimeInterval, sunbedRequest.Day));
                }

                try
                {
                    SubmitSunbedRequestResult submitSunbedRequestResult = null;

                    Dictionary<string, string> headers = new Dictionary<string, string>();
                    string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                    headers.Add("ServerAPIToken", serverAPIToken);

                    string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
                    headers.Add("FirebaseUserToken", firebaseUserToken);

                    string breakfastRequestResultJsonString = await iOSUtils.PostJson(Urls.GetPostSunbedRequestsUrl(), JsonConvert.SerializeObject(sunbedRequests.ToArray()), CancellationToken.None, headers);

                    if (!string.IsNullOrEmpty(breakfastRequestResultJsonString))
                    {                       
                       submitSunbedRequestResult = JsonConvert.DeserializeObject<SubmitSunbedRequestResult>(breakfastRequestResultJsonString);
                    }

                    if (submitSunbedRequestResult != null && submitSunbedRequestResult.Success)
                    {
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            this.SunbedRequestSubmitActivityIndicator.Hidden = true;
                            this.SunbedRequestSubmitActivityIndicator.StopAnimating();
                                                       
                            this.ServiceRequestDialog = this.ServiceRequestDialog ?? CustomAlertViewController.Create();

                            string message = sunbedRequests.Select(sr => sr.SunbedNumber).Distinct().Count() > 1 ? $"You reserved sunbeds {string.Join(',', sunbedRequests.Select(sr => sr.SunbedNumber).Distinct())}." : $"You reserved sunbed {sunbedRequests.Select(sr => sr.SunbedNumber).FirstOrDefault()}.";

                            if (this.ServiceRequestDialog != null && UIHelpers.IsViewControllerVisible(this.ServiceRequestDialog))
                            {
                                this.ServiceRequestDialog.SetMessagePositiveButtonTextAnimationAndListener(message, "OK", true, new ServiceAlertDialogClickListener(this));
                                this.ServiceRequestDialog.SetAnimationAndPlay("requested_service_accepted");
                                this.ServiceRequestDialog.SetNegativeButtonText(null);                                
                            }
                            else
                            {
                                this.ServiceRequestDialog?.DismissViewController(false, null);
                                this.ServiceRequestDialog = CustomAlertViewController.Create();
                                this.ServiceRequestDialog.Show(message, "OK", string.Empty, "requested_service_accepted", new ServiceAlertDialogClickListener(this), true);
                                this.ServiceRequestDialog.SetAnimationAndPlay("requested_service_accepted");
                            }                           
                        });
                    }
                    else
                    {
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            this.SunbedRequestSubmitActivityIndicator.Hidden = true;
                            this.SunbedRequestSubmitActivityIndicator.StopAnimating();
                            //Show Snack Bar
                            ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
                        });
                    }
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
                finally
                {
                    this.SubmitSunbedRequestClickRegulator.Reset(nameof(SubmitSunbedRequest));
                }
            });

        }

        private class ServiceAlertDialogClickListener : IOnClickListener
        {
            private WeakReference<SunbedRequestViewController> WeakSunbedRequestViewController;
            public ServiceAlertDialogClickListener(SunbedRequestViewController sunbedRequestViewController)
            {
                this.WeakSunbedRequestViewController = new WeakReference<SunbedRequestViewController>(sunbedRequestViewController);
            }

            public void OnClick(object input = null)
            {
               if(this.WeakSunbedRequestViewController.TryGetTarget(out SunbedRequestViewController sunbedRequestViewController))
               {
                    sunbedRequestViewController?.HandleServiceRequestDialogSelection();
                }
            }
        }

        private class SunbedRequestBasketTableViewSource : UITableViewSource
        {
            private List<SunbedRequest> ExistingSunbedRequests;
            private SunbedsConfiguration SunbedsConfiguration;

            public SunbedRequestBasketTableViewSource(List<SunbedRequest> existingSunbedRequests)
            {
                this.ExistingSunbedRequests = existingSunbedRequests;

                string hotelConfigurationModelJson = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());

                if (string.IsNullOrEmpty(hotelConfigurationModelJson))
                    return;

                HotelConfiguration hotelConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationModelJson);
                this.SunbedsConfiguration = hotelConfiguration.SunbedsConfiguration;
            }

            public void SetModel(List<SunbedRequest> existingSunbedRequests)
            {
                this.ExistingSunbedRequests = existingSunbedRequests;
            }

            public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
            {
                UITableViewCell tableCell = null;

                string sunbedNumber = Utils.GetSunbedNumber(indexPath.Row);
                               
                SunbedConfiguration currentSunbedConfiguration = this.SunbedsConfiguration.Sunbeds.FirstOrDefault(s => s.Number == sunbedNumber);
                if (currentSunbedConfiguration.IsReservable)
                {
                    tableCell = tableView.DequeueReusableCell("SunbedRequestsTableViewCell");
                    tableCell.SelectionStyle = UITableViewCellSelectionStyle.None;

                    if (tableCell is SunbedRequestsTableViewCell sunbedRequestsTableViewCell)
                    {
                        sunbedRequestsTableViewCell.MakeLayout();
                        sunbedRequestsTableViewCell.GetSunbedNumberTextView().Text = sunbedNumber;
                        ColorizeSunbedNumber(sunbedRequestsTableViewCell.GetSunbedNumberTextView(), sunbedNumber, true);
                                                
                        IEnumerable<SunbedRequest> existingSunbedRequestsForSunbedNumber = this.ExistingSunbedRequests.Where(sr => sr.SunbedNumber == sunbedNumber);

                        //Time Interval Image View based on existing Sunbed Reservations 
                        string currentRoomNumber = Task.Run(async () => await SecureStorage.GetAsync("RoomNumber")).GetAwaiter().GetResult();

                        //Zero Timeinterval Image View
                        SunbedRequest existingSunbedRequestForZeroTimeInterval = existingSunbedRequestsForSunbedNumber.FirstOrDefault(sr => sr.TimeInterval == Enums.SunbedRequestTimeInterval.Zero);
                        if (existingSunbedRequestForZeroTimeInterval != null)
                        {
                            //Check if the reservation RoomNumber is the current roomNumber					
                            if (!string.IsNullOrEmpty(currentRoomNumber) && existingSunbedRequestForZeroTimeInterval.RoomNumber == int.Parse(currentRoomNumber))
                            {
                                sunbedRequestsTableViewCell.GetTimeIntervalZeroButton().Tag = (int)Enums.SunbedReservationStatus.ReservedFromCurrentRoom;
                                sunbedRequestsTableViewCell.GetTimeIntervalZeroButton().SetImage(UIImage.FromBundle("Account"), UIControlState.Normal); //sunbedReserved by Current Room
                                sunbedRequestsTableViewCell.GetTimeIntervalZeroButton().TintColor = new UIColor(UIHelpers.GetPrimaryDarkColor());
                            }
                            else
                            {
                                sunbedRequestsTableViewCell.GetTimeIntervalZeroButton().Tag = (int)Enums.SunbedReservationStatus.NotReservable;
                                sunbedRequestsTableViewCell.GetTimeIntervalZeroButton().SetImage(UIImage.FromBundle("Reserved"), UIControlState.Normal); //sunbedReserved by Other Room
                                sunbedRequestsTableViewCell.GetTimeIntervalZeroButton().TintColor = new UIColor(UIHelpers.GetPrimaryDarkColor());
                            }
                        }
                        else
                        {
                            //check that the time has not passed
                            TimeSpan currentTime = iOSUtils.GetCurrentLocalDateTime().TimeOfDay;
                            TimeSpan sundebEndingTime = new TimeSpan((Enums.SunbedRequestTimeInterval.Zero.GetAttribute<Enums.TimeIntervalMetaData>() as Enums.TimeIntervalMetaData).EndingTime, 0, 0);
                            bool todaySelected = !ServicesProvider.SunbedRequestBasket.GetTomorrowSelected();

                            if (todaySelected && currentTime > sundebEndingTime)
                            {
                                sunbedRequestsTableViewCell.GetTimeIntervalZeroButton().Tag = (int)Enums.SunbedReservationStatus.PassedTime;
                                sunbedRequestsTableViewCell.GetTimeIntervalZeroButton().SetImage(null,UIControlState.Normal);
                            }
                            else
                            {
                                //Check If it is already present on basket 
                                var existsInBasket = ServicesProvider.SunbedRequestBasket.GetSunbedRequests().FirstOrDefault(r => r.SunbedNumber == sunbedNumber && r.TimeInterval == Enums.SunbedRequestTimeInterval.Zero);
                                if (existsInBasket != null)
                                {
                                    sunbedRequestsTableViewCell.GetTimeIntervalZeroButton().Tag = (int)Enums.SunbedReservationStatus.Selected;
                                    sunbedRequestsTableViewCell.GetTimeIntervalZeroButton().SetImage(UIImage.FromBundle("Select"), UIControlState.Normal);//sunbedSelected
                                    sunbedRequestsTableViewCell.GetTimeIntervalZeroButton().TintColor = new UIColor(UIHelpers.GetPrimaryDarkColor());
                                }
                                else
                                {
                                    sunbedRequestsTableViewCell.GetTimeIntervalZeroButton().Tag = (int)Enums.SunbedReservationStatus.Reservable;
                                    sunbedRequestsTableViewCell.GetTimeIntervalZeroButton().SetImage(UIImage.FromBundle("Select"), UIControlState.Normal);//sunbedNotReserved
                                    sunbedRequestsTableViewCell.GetTimeIntervalZeroButton().TintColor = new UIColor(UIHelpers.GetPrimaryLightColor());
                                }
                            }
                        }

                        //One Timeinterval Image View
                        SunbedRequest existingSunbedRequestForOneTimeInterval = existingSunbedRequestsForSunbedNumber.FirstOrDefault(sr => sr.TimeInterval == Enums.SunbedRequestTimeInterval.One);
                        if (existingSunbedRequestForOneTimeInterval != null)
                        {
                            //Check if the reservation RoomNumber is the current roomNumber					
                            if (!string.IsNullOrEmpty(currentRoomNumber) && existingSunbedRequestForOneTimeInterval.RoomNumber == int.Parse(currentRoomNumber))
                            {
                                sunbedRequestsTableViewCell.GetTimeIntervalOneButton().Tag = (int)Enums.SunbedReservationStatus.ReservedFromCurrentRoom;
                                sunbedRequestsTableViewCell.GetTimeIntervalOneButton().SetImage(UIImage.FromBundle("Account"), UIControlState.Normal); //sunbedReserved by Current Room
                                sunbedRequestsTableViewCell.GetTimeIntervalOneButton().TintColor = new UIColor(UIHelpers.GetPrimaryDarkColor());
                            }
                            else
                            {
                                sunbedRequestsTableViewCell.GetTimeIntervalOneButton().Tag = (int)Enums.SunbedReservationStatus.NotReservable;
                                sunbedRequestsTableViewCell.GetTimeIntervalOneButton().SetImage(UIImage.FromBundle("Reserved"), UIControlState.Normal); //sunbedReserved by Other Room
                                sunbedRequestsTableViewCell.GetTimeIntervalOneButton().TintColor = new UIColor(UIHelpers.GetPrimaryDarkColor());
                            }
                        }
                        else
                        {
                            //check that the time has not passed
                            TimeSpan currentTime = iOSUtils.GetCurrentLocalDateTime().TimeOfDay;
                            TimeSpan sundebEndingTime = new TimeSpan((Enums.SunbedRequestTimeInterval.One.GetAttribute<Enums.TimeIntervalMetaData>() as Enums.TimeIntervalMetaData).EndingTime, 0, 0);
                            bool todaySelected = !ServicesProvider.SunbedRequestBasket.GetTomorrowSelected();

                            if (todaySelected && currentTime > sundebEndingTime)
                            {
                                sunbedRequestsTableViewCell.GetTimeIntervalOneButton().Tag = (int)Enums.SunbedReservationStatus.PassedTime;
                                sunbedRequestsTableViewCell.GetTimeIntervalOneButton().SetImage(null, UIControlState.Normal);
                            }
                            else
                            {
                                //Check If it is already present on basket 
                                var existsInBasket = ServicesProvider.SunbedRequestBasket.GetSunbedRequests().FirstOrDefault(r => r.SunbedNumber == sunbedNumber && r.TimeInterval == Enums.SunbedRequestTimeInterval.One);
                                if (existsInBasket != null)
                                {
                                    sunbedRequestsTableViewCell.GetTimeIntervalOneButton().Tag = (int)Enums.SunbedReservationStatus.Selected;
                                    sunbedRequestsTableViewCell.GetTimeIntervalOneButton().SetImage(UIImage.FromBundle("Select"), UIControlState.Normal);//sunbedSelected
                                    sunbedRequestsTableViewCell.GetTimeIntervalOneButton().TintColor = new UIColor(UIHelpers.GetPrimaryDarkColor());
                                }
                                else
                                {
                                    sunbedRequestsTableViewCell.GetTimeIntervalOneButton().Tag = (int)Enums.SunbedReservationStatus.Reservable;
                                    sunbedRequestsTableViewCell.GetTimeIntervalOneButton().SetImage(UIImage.FromBundle("Select"), UIControlState.Normal);//sunbedNotReserved
                                    sunbedRequestsTableViewCell.GetTimeIntervalOneButton().TintColor = new UIColor(UIHelpers.GetPrimaryLightColor());
                                }
                            }
                        }

                        //Two Timeinterval Image View
                        SunbedRequest existingSunbedRequestForTwoTimeInterval = existingSunbedRequestsForSunbedNumber.FirstOrDefault(sr => sr.TimeInterval == Enums.SunbedRequestTimeInterval.Two);
                        if (existingSunbedRequestForTwoTimeInterval != null)
                        {
                            //Check if the reservation RoomNumber is the current roomNumber					
                            if (!string.IsNullOrEmpty(currentRoomNumber) && existingSunbedRequestForOneTimeInterval.RoomNumber == int.Parse(currentRoomNumber))
                            {
                                sunbedRequestsTableViewCell.GetTimeIntervalTwoButton().Tag = (int)Enums.SunbedReservationStatus.ReservedFromCurrentRoom;
                                sunbedRequestsTableViewCell.GetTimeIntervalTwoButton().SetImage(UIImage.FromBundle("Account"), UIControlState.Normal); //sunbedReserved by Current Room
                                sunbedRequestsTableViewCell.GetTimeIntervalTwoButton().TintColor = new UIColor(UIHelpers.GetPrimaryDarkColor());
                            }
                            else
                            {
                                sunbedRequestsTableViewCell.GetTimeIntervalTwoButton().Tag = (int)Enums.SunbedReservationStatus.NotReservable;
                                sunbedRequestsTableViewCell.GetTimeIntervalTwoButton().SetImage(UIImage.FromBundle("Reserved"), UIControlState.Normal); //sunbedReserved by Other Room
                                sunbedRequestsTableViewCell.GetTimeIntervalTwoButton().TintColor = new UIColor(UIHelpers.GetPrimaryDarkColor());
                            }
                        }
                        else
                        {
                            //check that the time has not passed
                            TimeSpan currentTime = iOSUtils.GetCurrentLocalDateTime().TimeOfDay;
                            TimeSpan sundebEndingTime = new TimeSpan((Enums.SunbedRequestTimeInterval.Two.GetAttribute<Enums.TimeIntervalMetaData>() as Enums.TimeIntervalMetaData).EndingTime, 0, 0);
                            bool todaySelected = !ServicesProvider.SunbedRequestBasket.GetTomorrowSelected();

                            if (todaySelected && currentTime > sundebEndingTime)
                            {
                                sunbedRequestsTableViewCell.GetTimeIntervalTwoButton().Tag = (int)Enums.SunbedReservationStatus.PassedTime;
                                sunbedRequestsTableViewCell.GetTimeIntervalTwoButton().SetImage(null, UIControlState.Normal);
                            }
                            else
                            {
                                //Check If it is already present on basket 
                                var existsInBasket = ServicesProvider.SunbedRequestBasket.GetSunbedRequests().FirstOrDefault(r => r.SunbedNumber == sunbedNumber && r.TimeInterval == Enums.SunbedRequestTimeInterval.Two);
                                if (existsInBasket != null)
                                {
                                    sunbedRequestsTableViewCell.GetTimeIntervalTwoButton().Tag = (int)Enums.SunbedReservationStatus.Selected;
                                    sunbedRequestsTableViewCell.GetTimeIntervalTwoButton().SetImage(UIImage.FromBundle("Select"), UIControlState.Normal);//sunbedSelected
                                    sunbedRequestsTableViewCell.GetTimeIntervalTwoButton().TintColor = new UIColor(UIHelpers.GetPrimaryDarkColor());
                                }
                                else
                                {
                                    sunbedRequestsTableViewCell.GetTimeIntervalTwoButton().Tag = (int)Enums.SunbedReservationStatus.Reservable;
                                    sunbedRequestsTableViewCell.GetTimeIntervalTwoButton().SetImage(UIImage.FromBundle("Select"), UIControlState.Normal);//sunbedNotReserved
                                    sunbedRequestsTableViewCell.GetTimeIntervalTwoButton().TintColor = new UIColor(UIHelpers.GetPrimaryLightColor());
                                }
                            }
                        }

                        //Three Timeinterval Image View
                        SunbedRequest existingSunbedRequestForThreeTimeInterval = existingSunbedRequestsForSunbedNumber.FirstOrDefault(sr => sr.TimeInterval == Enums.SunbedRequestTimeInterval.Three);
                        if (existingSunbedRequestForThreeTimeInterval != null)
                        {
                            //Check if the reservation RoomNumber is the current roomNumber					
                            if (!string.IsNullOrEmpty(currentRoomNumber) && existingSunbedRequestForOneTimeInterval.RoomNumber == int.Parse(currentRoomNumber))
                            {
                                sunbedRequestsTableViewCell.GetTimeIntervalThreeButton().Tag = (int)Enums.SunbedReservationStatus.ReservedFromCurrentRoom;
                                sunbedRequestsTableViewCell.GetTimeIntervalThreeButton().SetImage(UIImage.FromBundle("Account"), UIControlState.Normal); //sunbedReserved by Current Room
                                sunbedRequestsTableViewCell.GetTimeIntervalThreeButton().TintColor = new UIColor(UIHelpers.GetPrimaryDarkColor());
                            }
                            else
                            {
                                sunbedRequestsTableViewCell.GetTimeIntervalThreeButton().Tag = (int)Enums.SunbedReservationStatus.NotReservable;
                                sunbedRequestsTableViewCell.GetTimeIntervalThreeButton().SetImage(UIImage.FromBundle("Reserved"), UIControlState.Normal); //sunbedReserved by Other Room
                                sunbedRequestsTableViewCell.GetTimeIntervalThreeButton().TintColor = new UIColor(UIHelpers.GetPrimaryDarkColor());
                            }
                        }
                        else
                        {
                            //check that the time has not passed
                            TimeSpan currentTime = iOSUtils.GetCurrentLocalDateTime().TimeOfDay;
                            TimeSpan sundebEndingTime = new TimeSpan((Enums.SunbedRequestTimeInterval.Three.GetAttribute<Enums.TimeIntervalMetaData>() as Enums.TimeIntervalMetaData).EndingTime, 0, 0);
                            bool todaySelected = !ServicesProvider.SunbedRequestBasket.GetTomorrowSelected();

                            if (todaySelected && currentTime > sundebEndingTime)
                            {
                                sunbedRequestsTableViewCell.GetTimeIntervalThreeButton().Tag = (int)Enums.SunbedReservationStatus.PassedTime;
                                sunbedRequestsTableViewCell.GetTimeIntervalThreeButton().SetImage(null, UIControlState.Normal);
                            }
                            else
                            {
                                //Check If it is already present on basket 
                                var existsInBasket = ServicesProvider.SunbedRequestBasket.GetSunbedRequests().FirstOrDefault(r => r.SunbedNumber == sunbedNumber && r.TimeInterval == Enums.SunbedRequestTimeInterval.Three);
                                if (existsInBasket != null)
                                {
                                    sunbedRequestsTableViewCell.GetTimeIntervalThreeButton().Tag = (int)Enums.SunbedReservationStatus.Selected;
                                    sunbedRequestsTableViewCell.GetTimeIntervalThreeButton().SetImage(UIImage.FromBundle("Select"), UIControlState.Normal);//sunbedSelected
                                    sunbedRequestsTableViewCell.GetTimeIntervalThreeButton().TintColor = new UIColor(UIHelpers.GetPrimaryDarkColor());
                                }
                                else
                                {
                                    sunbedRequestsTableViewCell.GetTimeIntervalThreeButton().Tag = (int)Enums.SunbedReservationStatus.Reservable;
                                    sunbedRequestsTableViewCell.GetTimeIntervalThreeButton().SetImage(UIImage.FromBundle("Select"), UIControlState.Normal);//sunbedNotReserved
                                    sunbedRequestsTableViewCell.GetTimeIntervalThreeButton().TintColor = new UIColor(UIHelpers.GetPrimaryLightColor());
                                }
                            }
                        }

                        sunbedRequestsTableViewCell.BindSubscriptions();
                    }
                }
                else
                {
                    tableCell = tableView.DequeueReusableCell("SunbedRequestsNonReservableTableViewCell");

                    if(tableCell is SunbedRequestsNonReservableTableViewCell sunbedRequestsNonReservableTableViewCell)
                    {
                        sunbedRequestsNonReservableTableViewCell.MakeLayout();
                        sunbedRequestsNonReservableTableViewCell.GetSunbedNumberTextView().Text = sunbedNumber;
                        ColorizeSunbedNumber(sunbedRequestsNonReservableTableViewCell.GetSunbedNumberTextView(),sunbedNumber,false);
                    }

                }              

                return tableCell;
            }

            private void ColorizeSunbedNumber(UITextView sunbedTextView, string sunbedNumber, bool reservable)
            {
                if (reservable)
                {
                    //Reservable but reservations exists for this sunded 
                    IEnumerable<SunbedRequest> existingSunbedRequestsForSunded = this.ExistingSunbedRequests.Where(sr => sr.SunbedNumber == sunbedNumber);
                    if (existingSunbedRequestsForSunded.Any())
                    {
                        //No TimeIntervals available
                        int timeIntervalsCount = Enum.GetNames(typeof(Enums.SunbedRequestTimeInterval)).Length;
                        if (existingSunbedRequestsForSunded.Count() == timeIntervalsCount)
                        {
                            sunbedTextView.TextColor = new UIColor(UIHelpers.GetPrimaryRedColor());
                        }
                        //Time intervals available
                        else
                        {
                            sunbedTextView.TextColor = new UIColor(UIHelpers.GetPrimaryDarkColor());                            
                        }
                    }
                    //Reservable and no reservations exists for this sunded 
                    else
                    {
                        sunbedTextView.TextColor = new UIColor(UIHelpers.GetPrimaryDarkColor());
                    }
                }
                else
                {
                    sunbedTextView.TextColor = new UIColor(UIHelpers.GetPrimaryLightColor());
                }
            }

            public override void CellDisplayingEnded(UITableView tableView, UITableViewCell cell, NSIndexPath indexPath)
            {
                if (cell is SunbedRequestsTableViewCell sunbedRequestItemTableViewCell)
                {
                    sunbedRequestItemTableViewCell?.DisposeSubscriptions();
                }
            }

            public override nint RowsInSection(UITableView tableview, nint section)
            {
                return this.SunbedsConfiguration.Sunbeds.Count;
            }

            public override nint NumberOfSections(UITableView tableView)
            {
                return 1;
            }
        }
    }
}
