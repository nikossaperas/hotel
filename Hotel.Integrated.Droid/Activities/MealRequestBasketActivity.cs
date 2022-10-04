using System;
using System.Linq;
using System.Net.Http;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Firebase.Database;
using Framework.Common;
using Framework.Models;
using Google.Android.Material.Snackbar;
using Hotel.Integrated.Droid.Adapters;
using Hotel.Integrated.Droid.CustomViews;
using Hotel.Integrated.Droid.Factories;
using Hotel.Integrated.Droid.Helpers;
using Java.Util;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
using Observable = System.Reactive.Linq.Observable;
using Framework.Helpers;
using Hotel.Integrated.Droid.Services;
using Xamarin.Essentials;
using Object = Java.Lang.Object;
using Hotel.Integrated.Droid.Interfaces;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
    [Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class MealRequestBasketActivity : AbstractActivity
    {
        private IDisposable basketSubscription;
        private RecyclerView orderItemsRecycler;
        private TextView orderTotalTextView;
        private ProgressBar orderSubmitProgressBar;
        private MealRequest MealRequest;
        private RadioButton HaveOnRoomRadioButton;
        private Button orderSubmitButton;
        private ClickRegulator orderSubmitClickRegulator;

        //private FirebaseMealRequestsPostTask firebaseMealRequestTask;
        private DatabaseReference FirebaseStatusDatabaseReference;
        private IValueEventListener FirebaseStatusChangeEventListener;

        private Subject<MealRequest> MealRequestSubject;
        private IObservable<MealRequest> MealRequestObservable;
        private IDisposable MealRequestSubscription;
        private TextView MealRequestNotes;

        private int MealRequestNoPartnerResponseElapsedTime = default(int);
        private CustomAlertDialog MealRequestDialog;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_meal_request_basket);

            if (this.SupportActionBar == null)
                return;

            this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
            this.SupportActionBar.SetDisplayShowHomeEnabled(true);

            this.SupportActionBar.SetDisplayShowCustomEnabled(true);
            this.SupportActionBar.SetDisplayShowTitleEnabled(false);

            View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
            TextView titleBarTextView = titleBarView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);

            if (titleBarView == null || titleBarTextView == null)
                return;

            titleBarTextView.Text = GetString(Resource.String.MealOrder);
            this.SupportActionBar.CustomView = titleBarView;
        }

        private void Init()
        {
            if (ServicesProvider.MealRequestBasket.GetBasketItems().Count == 0)
            {
                Finish();
            }

            this.orderItemsRecycler = FindViewById<RecyclerView>(Resource.Id.meal_request_basket_recyclerView);
            this.orderTotalTextView = FindViewById<TextView>(Resource.Id.meal_request_basket_total_textview);
            this.orderSubmitProgressBar = FindViewById<ProgressBar>(Resource.Id.meal_request_basket_submit_request_progress);
            this.HaveOnRoomRadioButton = FindViewById<RadioButton>(Resource.Id.meal_request_basket_room_checkbox);
            this.MealRequestNotes = FindViewById<TextView>(Resource.Id.meal_request_basket_notes_edit_text);
            this.ParentView = FindViewById<RelativeLayout>(Resource.Id.meal_request_basket_relative_content);
            this.orderTotalTextView = FindViewById<TextView>(Resource.Id.meal_request_basket_total_textview);
            this.orderSubmitButton = FindViewById<Button>(Resource.Id.meal_request_basket_submit_meal_request_button);

            if (this.orderItemsRecycler == null || this.orderTotalTextView == null ||
                this.orderSubmitProgressBar == null || this.HaveOnRoomRadioButton == null ||
                this.MealRequestNotes == null || this.ParentView == null ||
                this.orderTotalTextView == null || this.orderSubmitButton == null)
                return;

            if (this.orderItemsRecycler.GetLayoutManager() == null)
                this.orderItemsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

            this.orderItemsRecycler.SaveEnabled = true;
            this.orderItemsRecycler.NestedScrollingEnabled = false;
            this.orderItemsRecycler.SetAdapter(new MealRequestBasketAdapter(ServicesProvider.MealRequestBasket.GetBasketItems()));
            this.orderItemsRecycler.GetAdapter().NotifyDataSetChanged();

            this.orderTotalTextView.Text = $"Total  {ServicesProvider.MealRequestBasket.GetBasketTotal()} €";

            this.orderSubmitProgressBar.Visibility = ViewStates.Gone;

            this.MealRequest = null;

            BindSubscriptions();
            InitFlow();
        }

        private void InitFlow()
        {
            if (ServicesProvider.MealRequestBasket.IsMealRequestCompleted)
            {
                Finish();
                return;
            }
        }

        private void UpdateBasketView()
        {
            if (ServicesProvider.MealRequestBasket.GetBasketCount() == 0)
            {
                Finish();
            }
            else
            {
                this.orderItemsRecycler.SetAdapter(new MealRequestBasketAdapter(ServicesProvider.MealRequestBasket.GetBasketItems()));
                this.orderItemsRecycler.GetAdapter().NotifyDataSetChanged();

                this.orderTotalTextView.Text = $"Total  {ServicesProvider.MealRequestBasket.GetBasketTotal()} €";
            }
        }

        private void BindSubscriptions()
        {
            this.orderSubmitClickRegulator = new ClickRegulator();

            this.orderSubmitButton.Click += OrderSubmitButton_Click;

            this.basketSubscription?.Dispose();
            this.basketSubscription = ServicesProvider.MealRequestBasket.Notifications.Subscribe(onNext: (obj) =>
            {
                UpdateBasketView();
            });
        }

        private async void OrderSubmitButton_Click(object sender, EventArgs e)
        {
            if (this.orderSubmitClickRegulator.GetAndSet(nameof(OrderSubmitButton_Click)))
                return;

            await SubmitMealOrder();
        }

        private void DisposeSubscriptions()
        {
            this.orderSubmitClickRegulator?.Dispose();
            this.orderSubmitClickRegulator = null;

            this.orderSubmitButton.Click -= OrderSubmitButton_Click;

            this.basketSubscription?.Dispose();
            this.orderItemsRecycler?.SetLayoutManager(null);         

            MealRequestDialog?.Dismiss();
            MealRequestDialog = null;

            //Destroy the adapter so that is forcely recreated
            (this.orderItemsRecycler?.GetAdapter() as IHotelAdapter)?.Destroy();
            this.orderItemsRecycler?.GetAdapter()?.Dispose();
            this.orderItemsRecycler?.SetAdapter(null);

            DisposeMealRequestSubscriptions();
            DisposeFirebaseSubscriptions();
        }

        public void DisposeMealRequestSubscriptions()
        {
            this.MealRequestSubject?.Dispose();
            this.MealRequestSubject = null;

            this.MealRequestObservable = null;

            this.MealRequestSubscription?.Dispose();
            this.MealRequestSubscription = null;
        }

        public void DisposeFirebaseSubscriptions()
        {
            if (FirebaseStatusChangeEventListener != null)
            {
                FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);
            }
            FirebaseStatusChangeEventListener = null;
        }

        private async Task SubmitMealOrder()
        {
            this.orderSubmitProgressBar.Visibility = ViewStates.Visible;

            await Task.Run(async () =>
            {
                Tuple<MealMenu, string> result = await GetMealMenu();
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    HandleMealMenuSubmitWithLatestMealMenuModel(result.Item1, result.Item2);
                });
            });
        }

        public void HandleMealMenuSubmitWithLatestMealMenuModel(MealMenu latestMenu, string message)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            if (latestMenu != null && message == null)
            {
                ServicesProvider.MealRequestBasket.SetMenuModel(latestMenu.ToMealMenuItemFlatModels(), latestMenu.Version);
                ServicesProvider.MealRequestBasket.UpdateBasketItemsFromLatestMenu();
                if (ServicesProvider.MealRequestBasket.GetBasketItems().All(item => item.IsAvailable))
                {
                    RequestMeal();
                }
                else
                {
                    this.orderSubmitClickRegulator.Reset(nameof(OrderSubmitButton_Click));

                    DisposeSubscriptions();
                    Init();
                    UIHelper.ShowSnackBar(this, GetString(Resource.String.MealRequestItemsNotAvailable), Snackbar.LengthLong);
                }
            }
            else
            {
                this.orderSubmitClickRegulator.Reset(nameof(OrderSubmitButton_Click));

                this.orderSubmitProgressBar.Visibility = ViewStates.Gone;
                UIHelper.ShowSnackBar(this, GetString(Resource.String.general_error_message), Snackbar.LengthLong);
            }
        }

        private void RequestMeal()
        {
            this.MealRequest = MealRequestModelsFactory.NewMealRequest(HotelApplication.Instance.InstallationId,
                                                                       this.MealRequestNotes.Text,
                                                                       this.HaveOnRoomRadioButton.Checked,
                                                                       ServicesProvider.MealRequestBasket.GetBasketItems(),
                                                                       ServicesProvider.MealRequestBasket.GetBasketTotal());

            Task.Run(async () => {
                string key = await FirebaseMealRequestsPost(this.MealRequest);
                await MainThread.InvokeOnMainThreadAsync(() => {
                    HandleFirebaseMealRequestResponse(key);
                });
            });
            
        }

        public void HandleFirebaseMealRequestResponse(string key)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            if (this.MealRequest != null)
            {
                this.MealRequest.Key = key;
            }
            else
            {
                this.orderSubmitClickRegulator.Reset(nameof(OrderSubmitButton_Click));
                UIHelper.ShowSnackBar(this, GetString(Resource.String.general_error), Snackbar.LengthShort);
                return;
            }

            //Send Notification for the Meal Request to Partner
            Task.Run(async () =>
            {
                await PostMealRequestNotification(key);
            });

            CreateMealRequestSubscription();

            //Subscribe to Firebase to listen for updates on the Meal Request
            //Any update comes push it to the local subject!
            if (FirebaseStatusChangeEventListener != null)
                FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);

            FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.Meal)).Child(key).Child("Status");

            FirebaseStatusChangeEventListener = new FirebaseMealRequestStatusChangeListener(this, key);
            FirebaseStatusDatabaseReference.AddValueEventListener(FirebaseStatusChangeEventListener);
        }

        private void CreateMealRequestSubscription()
        {
            DisposeMealRequestSubscriptions();

            this.MealRequestSubject = new Subject<MealRequest>();

            Func<Exception, IObservable<MealRequest>> timeoutExceptionHandler = (ex) =>
            {
                if (ex is TimeoutException)
                {
                    this.MealRequestNoPartnerResponseElapsedTime += 15;
                    int minutes = (TimeSpan.FromSeconds(this.MealRequestNoPartnerResponseElapsedTime)).Minutes;

                    bool keepWaiting = minutes < 3;

                    Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                    {
                        string minutesString = string.Empty;

                        if (minutes >= 1)
                        {
                            minutesString = minutes.ToString();
                            if (this.MealRequestNoPartnerResponseElapsedTime % 60 == 30)
                            {
                                minutesString += ".5";
                            }
                            else if ((this.MealRequestNoPartnerResponseElapsedTime - 15) > 0 && (this.MealRequestNoPartnerResponseElapsedTime - 15) % 60 == 30)
                            {
                                minutesString += ".5";
                            }
                        }

                        if (keepWaiting)
                        {
                            string replacementMessage = !string.IsNullOrEmpty(minutesString) ? $"{minutesString} minute(s)" : $"{this.MealRequestNoPartnerResponseElapsedTime} seconds";

                            string message = "{0} " + GetString(Resource.String.MealRequestCancelOption);

                            if (this.MealRequestDialog == null)
                            {
                                this.MealRequestDialog = new CustomAlertDialog(this, String.Format(message, "15 seconds"), cancelAnimation: false);
                                this.MealRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.Cancel), new MealAlertDialogListener(this, Enums.MealRequestStatus.UserCanceled));
                                this.MealRequestDialog.SetCancelable(false);
                                this.MealRequestDialog.Show();
                            }
                            else
                            {
                                if (this.MealRequestDialog.IsShowing)
                                {
                                    this.MealRequestDialog.SetMessageAndAnimation(string.Format(message, replacementMessage), cancelAnimation: false);
                                }
                                else
                                {
                                    this.MealRequestDialog.SetMessageAndAnimation(string.Format(message, "15 seconds"), cancelAnimation: false);
                                    this.MealRequestDialog.Show();
                                }
                            }
                        }
                        //After 3 minutes do not let the user wait any more - prom cancel dialog
                        else
                        {
                            if (this.MealRequestDialog == null)
                            {
                                this.MealRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
                            }

                            this.MealRequestDialog.SetMessageAndResetAnimation(GetString(Resource.String.MealRequestStuffNotAvailable));

                            Button positiveButton = this.MealRequestDialog.GetButton((int)DialogButtonType.Positive);
                            this.MealRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new MealAlertDialogListener(this, Enums.MealRequestStatus.UserCanceled));
                            if (positiveButton != null)
                            {
                                positiveButton.Text = GetString(Resource.String.OK);
                            }

                            this.MealRequestDialog.SetCancelable(false);
                            this.MealRequestDialog.Show();
                        }
                    });

                    if (keepWaiting)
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
                .Catch(timeoutExceptionHandler);

            this.MealRequestSubscription = this.MealRequestObservable.
                ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (response) =>
                {
                    //Hide any timeout pop ups 
                    if (this.MealRequestDialog == null)
                    {
                        this.MealRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
                    }

                    if (response.Status == Enums.MealRequestStatus.Received)
                    {

                    }
                    else if (response.Status == Enums.MealRequestStatus.Accepted)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeMealRequestSubscriptions();

                        this.MealRequestDialog.SetMessageAndAnimation(GetString(Resource.String.MealRequestAccepted), cancelAnimation: true);
                        Button positiveButton = this.MealRequestDialog.GetButton((int)DialogButtonType.Positive);
                        this.MealRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new MealAlertDialogListener(this, Enums.MealRequestStatus.Accepted));
                        if (positiveButton != null)
                        {
                            positiveButton.Text = GetString(Resource.String.OK);
                        }
                        this.MealRequestDialog.Show();
                    }
                    else if (response.Status == Enums.MealRequestStatus.Declined)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeMealRequestSubscriptions();

                        this.MealRequestDialog.SetMessageAndAnimation(GetString(Resource.String.MealRequestDeclined), cancelAnimation: true);
                        this.MealRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new MealAlertDialogListener(this, Enums.MealRequestStatus.Declined));
                        Button positiveButton = this.MealRequestDialog.GetButton((int)DialogButtonType.Positive);
                        if (positiveButton != null)
                        {
                            positiveButton.Text = GetString(Resource.String.OK);
                        }
                        this.MealRequestDialog.Show();
                    }
                });
        }

        public void HandleMealRequestDialogSelection(Enums.MealRequestStatus action)
        {
            //Pressed Ok! when the stuff accepted the request
            if (action == Enums.MealRequestStatus.Accepted)
            {
                Intent paymentMethodSelectionActivityIntent = new Intent(Application.Context, typeof(PaymentMethodSelectionActivity));
                paymentMethodSelectionActivityIntent.PutExtra("RequestKey", this.MealRequest.Key);
                paymentMethodSelectionActivityIntent.PutExtra("RequestType", Enums.PaymentType.MealRequest);
                paymentMethodSelectionActivityIntent.PutExtra("ClosePaymentAfterResponse", false.ToString());

                StartActivity(paymentMethodSelectionActivityIntent);
            }
            else if (action == Enums.MealRequestStatus.UserCanceled)
            {
                //Pressed Cancel - do not wait any more and cancel the request
                DisposeFirebaseSubscriptions();

                //Update the status of the meal request to canceled
                if (!string.IsNullOrEmpty(this.MealRequest?.Key))
                {
                    UpdateServiceStatus(this.MealRequest.Key, Enums.MealRequestStatus.UserCanceled);
                }

                this.MealRequestNoPartnerResponseElapsedTime = default(int);

                DisposeMealRequestSubscriptions();

                this.orderSubmitProgressBar.Visibility = ViewStates.Gone;
            }
            else if (action == Enums.MealRequestStatus.Declined)
            {
                //The stuff denied the request
                this.orderSubmitProgressBar.Visibility = ViewStates.Gone;
            }

            this.orderSubmitClickRegulator.Reset(nameof(OrderSubmitButton_Click));

            this.MealRequestDialog?.Dismiss();
            this.MealRequestDialog = null;
        }

        private void HandleMealRequestStatusChange(string status, string key)
        {
            MealRequest mealRequestModel = MealRequestModelsFactory.FromFirebaseObject(status, key);

            MealRequest.Status = mealRequestModel.Status;

            if (mealRequestModel.Status == Enums.MealRequestStatus.Received)
            {

            }
            else
            {
                this.orderSubmitProgressBar.Visibility = ViewStates.Gone;
                this.MealRequestSubject.OnNext(mealRequestModel);
            }
        }

        protected override void OnStop()
        {
            CancelCurrentMealRequest();
            DisposeSubscriptions();
            base.OnStop();
        }

        protected override void OnResume()
        {
            Init();
            base.OnResume();
        }

        protected override void OnSaveInstanceState(Bundle outState)
        {
            Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
            this.Intent?.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
        }

        private void CancelCurrentMealRequest()
        {
            if (string.IsNullOrEmpty(this.MealRequest?.Key))
                return;

            if (this.MealRequest.Status == Enums.MealRequestStatus.Received)
            {
                //Update the status of the service request to canceled			
                UpdateServiceStatus(this.MealRequest.Key, Enums.MealRequestStatus.UserCanceled);
            }
        }

        private void UpdateServiceStatus(string serviceKey, Enums.MealRequestStatus newStatus)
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

                        string url = Urls.GetMealRequestStatusUpdateUrl(serviceKey, ((int)newStatus).ToString());

                        await httpClient.GetAsync(url);
                    }
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private async Task<Tuple<MealMenu, string>> GetMealMenu()
        {
            MealMenu mealMenuModel = null;
            string message = null;

            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetMealMenuUrl());
                mealMenuModel = JsonConvert.DeserializeObject<MealMenu>(resultsResponse.Content.ReadAsStringAsync().Result);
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

            return new Tuple<MealMenu, string>(mealMenuModel, message);
        }

        private async Task PostMealRequestNotification(string key)
        {
            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
                string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);
                await httpClient.GetAsync(Urls.GetSendMealRequestNotificationToPartnerUrl(key));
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

        private async Task<string> FirebaseMealRequestsPost(MealRequest mealRequestModel)
        {
            string newMealRequestKey;

            try
            {
                DatabaseReference databaseReference = ServicesProvider.FirebaseClient.Instance.GetReference("MealRequests").Push();

                HashMap haspMapModel = MealRequestModelsFactory.MealRequestToHashMap(mealRequestModel);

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

                return newMealRequestKey;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
                return null;
            }
        }   

        private class FirebaseMealRequestStatusChangeListener : Java.Lang.Object, IValueEventListener
        {
            private WeakReference<MealRequestBasketActivity> weakActivity;
            private string key;

            public FirebaseMealRequestStatusChangeListener(MealRequestBasketActivity activity, string key)
            {
                this.weakActivity = new WeakReference<MealRequestBasketActivity>(activity);
                this.key = key;
            }

            public void OnCancelled(DatabaseError error)
            {

            }

            public void OnDataChange(DataSnapshot snapshot)
            {
                this.weakActivity.TryGetTarget(out MealRequestBasketActivity activity);
                activity?.HandleMealRequestStatusChange(snapshot.Value.ToString(), this.key);
            }
        }

        private class MealAlertDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
        {
            private WeakReference<MealRequestBasketActivity> weakActivity;
            private Enums.MealRequestStatus action;

            public MealAlertDialogListener(MealRequestBasketActivity activity, Enums.MealRequestStatus action)
            {
                this.weakActivity = new WeakReference<MealRequestBasketActivity>(activity);
                this.action = action;
            }

            public void OnClick(IDialogInterface dialog, int which)
            {
                this.weakActivity.TryGetTarget(out MealRequestBasketActivity activity);
                activity?.HandleMealRequestDialogSelection(this.action);
            }
        }
    }
}