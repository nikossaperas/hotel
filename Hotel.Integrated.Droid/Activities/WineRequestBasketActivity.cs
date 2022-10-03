using System;
using Android.OS;
using Android.Views;
using Android.Widget;
using Android.App;
using Android.Content.PM;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Droid.Adapters;
using Hotel.Droid.Helpers;
using Hotel.Droid.Services;
using Hotel.Droid.Interfaces;
using Framework.Helpers;
using Newtonsoft.Json;
using Framework.Common;
using Xamarin.Essentials;
using Google.Android.Material.Snackbar;
using System.Threading.Tasks;
using System.Net.Http;
using Microsoft.AppCenter.Crashes;
using System.Linq;
using Hotel.Droid.Factories;
using Firebase.Database;
using System.Reactive.Subjects;
using Hotel.Droid.CustomViews;
using Android.Content;
using System.Threading;
using System.Reactive.Linq;
using Observable = System.Reactive.Linq.Observable;
using Java.Util;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Droid.Activities
{
    [Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class WineRequestBasketActivity : AbstractActivity
    {
        private TextView OrderTotalTextView { get; set; }
        private Button SendBarRequestButton { get; set; }
        private ProgressBar OrderSubmitProgressBar { get; set; }
        private RecyclerView WineRequestRecycler { get; set; }
        private IDisposable BasketSubscription;
        private ClickRegulator OrderSubmitClickRegulator;
        private WineRequest WineRequest;

        private DatabaseReference FirebaseStatusDatabaseReference;
        private IValueEventListener FirebaseStatusChangeEventListener;

        private Subject<WineRequest> WineRequestSubject;
        private IObservable<WineRequest> WineRequestObservable;
        private IDisposable WineRequestSubscription;

        private int WineRequestNoPartnerResponseElapsedTime = default(int);

        private CustomAlertDialog WineRequestDialog;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_wine_request_basket);

            if (this.SupportActionBar == null)
                return;

            this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
            this.SupportActionBar.SetDisplayShowHomeEnabled(true);

            this.SupportActionBar.SetDisplayShowCustomEnabled(true);
            this.SupportActionBar.SetDisplayShowTitleEnabled(false);

            View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
            if (titleBarView != null)
                this.SupportActionBar.CustomView = titleBarView;
        }

        public void Init()
        {
            TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
            if (titleBarTextView != null)
                titleBarTextView.Text = GetString(Resource.String.WineRequest);

            this.OrderTotalTextView = this.FindViewById<TextView>(Resource.Id.activity_wine_request_basket_total_textview);
            this.SendBarRequestButton = this.FindViewById<Button>(Resource.Id.activity_wine_request_basket_submit_bar_request_button);
            this.OrderSubmitProgressBar = this.FindViewById<ProgressBar>(Resource.Id.activity_wine_request_basket_submit_request_progress);
            this.WineRequestRecycler = this.FindViewById<RecyclerView>(Resource.Id.activity_wine_request_basket_recyclerView);

            if (this.OrderTotalTextView == null || this.SendBarRequestButton == null ||
                this.OrderSubmitProgressBar == null || this.WineRequestRecycler == null)
                return;

            if (this.WineRequestRecycler.GetLayoutManager() == null)
                this.WineRequestRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

            this.WineRequestRecycler.SaveEnabled = true;
            this.WineRequestRecycler.NestedScrollingEnabled = false;

            this.OrderSubmitProgressBar.Visibility = ViewStates.Gone;

            BindSubscriptions();
            InitFlow();
        }

        private void BindSubscriptions()
        {
            this.OrderSubmitClickRegulator = new ClickRegulator();

            this.SendBarRequestButton.Click += OrderSubmitButton_Click;

            this.BasketSubscription?.Dispose();
            this.BasketSubscription = ServicesProvider.WineRequestBasket.Notifications.Subscribe(onNext: (obj) =>
            {
                UpdateBasketView();
            });
        }

        private void UpdateBasketView()
        {
            if (ServicesProvider.WineRequestBasket.GetBasketCount() == 0)
            {
                Finish();
            }
            else
            {
                this.WineRequestRecycler.SetAdapter(new WineRequestBasketAdapter(ServicesProvider.WineRequestBasket.GetBasketItems().Select(b => b.Clone()).ToList()));
                this.WineRequestRecycler.GetAdapter().NotifyDataSetChanged();

                this.OrderTotalTextView.Text = $"Total {Utils.MoneyDecimalToString(ServicesProvider.WineRequestBasket.GetBasketTotal())} €";
            }
        }

        private void OrderSubmitButton_Click(object sender, EventArgs e)
        {
            if (this.OrderSubmitClickRegulator.GetAndSet(nameof(OrderSubmitButton_Click)))
                return;

            SubmitWineOrder();
        }

        private void SubmitWineOrder()
        {
            this.OrderSubmitProgressBar.Visibility = ViewStates.Visible;
            Task.Run(async () =>
            {
                await GetWineMenu();
            });
        }

        private void InitFlow()
        {
            if (ServicesProvider.WineRequestBasket.IsWineRequestCompleted)
            {
                Finish();
                return;
            }

            var basketCount = ServicesProvider.WineRequestBasket.GetBasketCount();
            if (basketCount == 0)
                Finish();

            this.WineRequestRecycler.SetAdapter(new WineRequestBasketAdapter(ServicesProvider.WineRequestBasket.GetBasketItems().Select(b => b.Clone()).ToList()));
            this.WineRequestRecycler.GetAdapter().NotifyDataSetChanged();

            this.OrderTotalTextView.Text = $"Total {Utils.MoneyDecimalToString(ServicesProvider.WineRequestBasket.GetBasketTotal())} €";
        }

        public void DisposeSubscriptions()
        {
            this.OrderSubmitClickRegulator?.Dispose();
            this.OrderSubmitClickRegulator = null;

            this.SendBarRequestButton.Click -= OrderSubmitButton_Click;

            this.BasketSubscription?.Dispose();
            this.WineRequestRecycler?.SetLayoutManager(null);

            WineRequestDialog?.Dismiss();
            WineRequestDialog = null;

            //Destroy the adapter so that is forcely recreated
            (this.WineRequestRecycler?.GetAdapter() as IHotelAdapter)?.Destroy();
            this.WineRequestRecycler?.GetAdapter()?.Dispose();
            this.WineRequestRecycler?.SetAdapter(null);

            DisposeWineRequestSubscriptions();
            DisposeFirebaseSubscriptions();
        }

        public void DisposeWineRequestSubscriptions()
        {
            this.WineRequestSubject?.Dispose();
            this.WineRequestSubject = null;

            this.WineRequestObservable = null;

            this.WineRequestSubscription?.Dispose();
            this.WineRequestSubscription = null;
        }

        public void DisposeFirebaseSubscriptions()
        {
            if (FirebaseStatusChangeEventListener != null)
            {
                FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);
            }
            FirebaseStatusChangeEventListener = null;
        }

        protected override void OnStop()
        {
            CancelCurrentWineRequest();
            DisposeSubscriptions();
            base.OnStop();
        }

        protected override void OnResume()
        {
            Init();
            base.OnResume();
        }

        private void RequestBarProducts()
        {
            this.WineRequest = WineRequestModelsFactory.NewWineRequest(HotelApplication.Instance.InstallationId,
                                                                       ServicesProvider.WineRequestBasket.GetBasketItems(),
                                                                       Utils.MoneyDecimalToString(ServicesProvider.WineRequestBasket.GetBasketTotal()));
            Task.Run(async () =>
            {
                await FirebaseWineRequestsPostTask(this.WineRequest);
            });
        }

        public void HandleWineOrderSubmitWithLatestBarProductsMenu(BarProducts latestMenu, string message)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            if (latestMenu != null && message == null)
            {
                ServicesProvider.WineRequestBasket.SetMenuModel(latestMenu);
                ServicesProvider.WineRequestBasket.UpdateBasketItemsFromLatestMenu();
                if (ServicesProvider.WineRequestBasket.GetBasketItems().All(item => item.IsAvailable))
                {
                    RequestBarProducts();
                }
                else
                {
                    this.OrderSubmitClickRegulator.Reset(nameof(OrderSubmitButton_Click));

                    DisposeSubscriptions();
                    Init();
                    UIHelper.ShowSnackBar(this, GetString(Resource.String.WineRequestItemsNotAvailable), Snackbar.LengthLong);
                }
            }
            else
            {
                this.OrderSubmitClickRegulator.Reset(nameof(OrderSubmitButton_Click));

                this.OrderSubmitProgressBar.Visibility = ViewStates.Gone;
                UIHelper.ShowSnackBar(this, GetString(Resource.String.general_error_message), Snackbar.LengthLong);
            }
        }

        public void HandleFirebaseWineRequestResponse(string key)
        {
            if (this.WineRequest != null)
            {
                this.WineRequest.Key = key;
            }
            else
            {
                this.OrderSubmitClickRegulator.Reset(nameof(OrderSubmitButton_Click));
                UIHelper.ShowSnackBar(this, GetString(Resource.String.general_error), Snackbar.LengthShort);
                return;
            }

            //Send Notification for the Wine Request to Partner
            _ = Task.Run(async () => {
                await PostWineRequestNotification(this.WineRequest.Key);
            });

            CreateWineRequestSubscription();

            //Subscribe to Firebase to listen for updates on the Wine Request
            //Any update comes push it to the local subject!
            if (this.FirebaseStatusChangeEventListener != null)
                FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);

            FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.Wine)).Child(key).Child("Status");

            FirebaseStatusChangeEventListener = new FirebaseWineRequestStatusChangeListener(this, key);
            FirebaseStatusDatabaseReference.AddValueEventListener(FirebaseStatusChangeEventListener);
        }

        public void HandleWineRequestDialogSelection(Enums.WineRequestStatus action)
        {
            //Pressed Ok! when the stuff accepted the request
            if (action == Enums.WineRequestStatus.Accepted)
            {
                Intent paymentMethodSelectionActivityIntent = new Intent(Application.Context, typeof(PaymentMethodSelectionActivity));
                paymentMethodSelectionActivityIntent.PutExtra("RequestKey", this.WineRequest.Key);
                paymentMethodSelectionActivityIntent.PutExtra("RequestType", Enums.PaymentType.WineRequest);
                paymentMethodSelectionActivityIntent.PutExtra("ClosePaymentAfterResponse", false.ToString());

                StartActivity(paymentMethodSelectionActivityIntent);
            }
            else if (action == Enums.WineRequestStatus.UserCanceled)
            {
                //Pressed Cancel - do not wait any more and cancel the request
                DisposeFirebaseSubscriptions();

                //Update the status of the wine request to canceled
                if (!string.IsNullOrEmpty(this.WineRequest?.Key))
                {
                    UpdateServiceStatus(this.WineRequest.Key, Enums.WineRequestStatus.UserCanceled);
                }

                this.WineRequestNoPartnerResponseElapsedTime = default(int);

                DisposeWineRequestSubscriptions();

                this.OrderSubmitProgressBar.Visibility = ViewStates.Gone;
            }
            else if (action == Enums.WineRequestStatus.Declined)
            {
                //The stuff denied the request
                this.OrderSubmitProgressBar.Visibility = ViewStates.Gone;
            }

            this.OrderSubmitClickRegulator.Reset(nameof(OrderSubmitButton_Click));

            this.WineRequestDialog?.Dismiss();
            this.WineRequestDialog = null;
        }

        private void UpdateServiceStatus(string serviceKey, Enums.WineRequestStatus newStatus)
        {
            try
            {
                Task.Run(async () =>
                {
                    using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
                    {
                        string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                        httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

                        string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
                        httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);

                        string url = Urls.GetWineRequestStatusUpdateUrl(serviceKey, ((int)newStatus).ToString());

                        await httpClient.GetAsync(url);
                    }
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private void CancelCurrentWineRequest()
        {
            if (string.IsNullOrEmpty(this.WineRequest?.Key))
                return;

            if (this.WineRequest.Status == Enums.WineRequestStatus.Received)
            {
                //Update the status of the service request to canceled			
                UpdateServiceStatus(this.WineRequest.Key, Enums.WineRequestStatus.UserCanceled);
            }
        }

        private void CreateWineRequestSubscription()
        {
            DisposeWineRequestSubscriptions();

            this.WineRequestSubject = new Subject<WineRequest>();

            Func<Exception, IObservable<WineRequest>> timeoutExceptionHandler = (ex) =>
            {
                if (ex is TimeoutException)
                {
                    this.WineRequestNoPartnerResponseElapsedTime += 15;
                    int minutes = (TimeSpan.FromSeconds(this.WineRequestNoPartnerResponseElapsedTime)).Minutes;

                    bool keepWaiting = minutes < 3;

                    Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                    {
                        string minutesString = string.Empty;

                        if (minutes >= 1)
                        {
                            minutesString = minutes.ToString();
                            if (this.WineRequestNoPartnerResponseElapsedTime % 60 == 30)
                            {
                                minutesString += ".5";
                            }
                            else if ((this.WineRequestNoPartnerResponseElapsedTime - 15) > 0 && (this.WineRequestNoPartnerResponseElapsedTime - 15) % 60 == 30)
                            {
                                minutesString += ".5";
                            }
                        }

                        if (keepWaiting)
                        {
                            string replacementMessage = !string.IsNullOrEmpty(minutesString) ? $"{minutesString} minute(s)" : $"{this.WineRequestNoPartnerResponseElapsedTime} seconds";

                            string message = "{0} " + GetString(Resource.String.MealRequestCancelOption);

                            if (this.WineRequestDialog == null)
                            {
                                this.WineRequestDialog = new CustomAlertDialog(this, String.Format(message, "15 seconds"), cancelAnimation: false);
                                this.WineRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.Cancel), new WineAlertDialogListener(this, Enums.WineRequestStatus.UserCanceled));
                                this.WineRequestDialog.SetCancelable(false);
                                this.WineRequestDialog.Show();
                            }
                            else
                            {
                                if (this.WineRequestDialog.IsShowing)
                                {
                                    this.WineRequestDialog.SetMessageAndAnimation(string.Format(message, replacementMessage), cancelAnimation: false);
                                }
                                else
                                {
                                    this.WineRequestDialog.SetMessageAndAnimation(string.Format(message, "15 seconds"), cancelAnimation: false);
                                    this.WineRequestDialog.Show();
                                }
                            }
                        }
                        //After 3 minutes do not let the user wait any more - prom cancel dialog
                        else
                        {
                            if (this.WineRequestDialog == null)
                            {
                                this.WineRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
                            }

                            this.WineRequestDialog.SetMessageAndResetAnimation(GetString(Resource.String.WineRequestStuffNotAvailable));

                            Button positiveButton = this.WineRequestDialog.GetButton((int)DialogButtonType.Positive);
                            this.WineRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new WineAlertDialogListener(this, Enums.WineRequestStatus.UserCanceled));
                            if (positiveButton != null)
                            {
                                positiveButton.Text = GetString(Resource.String.OK);
                            }

                            this.WineRequestDialog.SetCancelable(false);
                            this.WineRequestDialog.Show();
                        }
                    });

                    if (keepWaiting)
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
                .Catch(timeoutExceptionHandler);

            this.WineRequestSubscription = this.WineRequestObservable.
                ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (response) =>
                {
                    //Hide any timeout pop ups 
                    if (this.WineRequestDialog == null)
                    {
                        this.WineRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
                    }

                    if (response.Status == Enums.WineRequestStatus.Received)
                    {

                    }
                    else if (response.Status == Enums.WineRequestStatus.Accepted)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeWineRequestSubscriptions();

                        this.WineRequestDialog.SetMessageAndAnimation(GetString(Resource.String.MealRequestAccepted), cancelAnimation: true);
                        Button positiveButton = this.WineRequestDialog.GetButton((int)DialogButtonType.Positive);
                        this.WineRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new WineAlertDialogListener(this, Enums.WineRequestStatus.Accepted));
                        if (positiveButton != null)
                        {
                            positiveButton.Text = GetString(Resource.String.OK);
                        }
                        this.WineRequestDialog.Show();
                    }
                    else if (response.Status == Enums.WineRequestStatus.Declined)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeWineRequestSubscriptions();

                        this.WineRequestDialog.SetMessageAndAnimation(GetString(Resource.String.MealRequestDeclined), cancelAnimation: true);
                        this.WineRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new WineAlertDialogListener(this, Enums.WineRequestStatus.Declined));
                        Button positiveButton = this.WineRequestDialog.GetButton((int)DialogButtonType.Positive);
                        if (positiveButton != null)
                        {
                            positiveButton.Text = GetString(Resource.String.OK);
                        }
                        this.WineRequestDialog.Show();
                    }
                });
        }

        private void HandleWineRequestStatusChange(string status, string key)
        {
            WineRequest wineRequestModel = WineRequestModelsFactory.FromFirebaseObject(status, key);

            WineRequest.Status = wineRequestModel.Status;

            if (wineRequestModel.Status == Enums.WineRequestStatus.Received)
            {

            }
            else
            {
                this.OrderSubmitProgressBar.Visibility = ViewStates.Gone;
                this.WineRequestSubject.OnNext(wineRequestModel);
            }
        }

        private async Task GetWineMenu()
        {
            BarProducts barProducts = null;
            string message = null;

            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
                HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetBarProductsUrl());
                barProducts = JsonConvert.DeserializeObject<BarProducts>(resultsResponse.Content.ReadAsStringAsync().Result);
            }
            catch (Exception ex)
            {
                //No internet connection
                if (ex.InnerException is Java.Net.UnknownHostException)
                {
                    message = this.GetString(Resource.String.no_internet_error);
                }
                //Any other error
                else
                {
                    message = this.GetString(Resource.String.general_error);
                }
            }
            finally
            {
                httpClient?.Dispose();
            }

            MainThread.BeginInvokeOnMainThread(() =>
            {
                HandleWineOrderSubmitWithLatestBarProductsMenu(barProducts, message);
            });
        }

        private async Task PostWineRequestNotification(string key)
        {
            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
                string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);
                await httpClient.GetAsync(Urls.GetSendWineRequestNotificationToPartnerUrl(key));
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
            finally
            {
                httpClient?.Dispose();
            }
        }

        private async Task FirebaseWineRequestsPostTask(WineRequest wineRequestModel)
        {
            string newMealRequestKey = null;

            try
            {
                DatabaseReference databaseReference = ServicesProvider.FirebaseClient.Instance.GetReference("WineRequests").Push();

                HashMap haspMapModel = WineRequestModelsFactory.WineRequestToHashMap(wineRequestModel);

                string reservationCode = null;
                string email = string.Empty;
                string roomNumber = string.Empty;

                reservationCode = await SecureStorage.GetAsync("ReservationCode");
                email = await SecureStorage.GetAsync("Email");
                roomNumber = await SecureStorage.GetAsync("RoomNumber");

                haspMapModel.Put("RoomNumber", roomNumber);
                haspMapModel.Put("ReservationCode", reservationCode);

                databaseReference.SetValue(haspMapModel);
                newMealRequestKey = databaseReference.Key;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }

            MainThread.BeginInvokeOnMainThread(() =>
            {
                HandleFirebaseWineRequestResponse(newMealRequestKey);
            });
        }

        private class FirebaseWineRequestStatusChangeListener : Java.Lang.Object, IValueEventListener
        {
            private WeakReference<WineRequestBasketActivity> weakActivity;
            private string key;

            public FirebaseWineRequestStatusChangeListener(WineRequestBasketActivity activity, string key)
            {
                this.weakActivity = new WeakReference<WineRequestBasketActivity>(activity);
                this.key = key;
            }

            public void OnCancelled(DatabaseError error)
            {

            }

            public void OnDataChange(DataSnapshot snapshot)
            {
                this.weakActivity.TryGetTarget(out WineRequestBasketActivity activity);
                activity?.HandleWineRequestStatusChange(snapshot.Value.ToString(), this.key);
            }
        }

        private class WineAlertDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
        {
            private WeakReference<WineRequestBasketActivity> weakActivity;
            private Enums.WineRequestStatus action;

            public WineAlertDialogListener(WineRequestBasketActivity activity, Enums.WineRequestStatus action)
            {
                this.weakActivity = new WeakReference<WineRequestBasketActivity>(activity);
                this.action = action;
            }

            public void OnClick(IDialogInterface dialog, int which)
            {
                this.weakActivity.TryGetTarget(out WineRequestBasketActivity activity);
                activity?.HandleWineRequestDialogSelection(this.action);
            }
        }
    }
}