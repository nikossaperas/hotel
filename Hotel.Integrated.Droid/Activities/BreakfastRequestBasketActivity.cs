using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Graphics;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.Core.App;
using AndroidX.RecyclerView.Widget;
using Firebase.Database;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Google.Android.Material.Snackbar;
using Google.Android.Material.TextField;
using Hotel.Integrated.Droid.Adapters;
using Hotel.Integrated.Droid.CustomViews;
using Hotel.Integrated.Droid.Factories;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Interfaces;
using Hotel.Integrated.Droid.Listeners;
using Hotel.Integrated.Droid.Services;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Net.Http;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
    [Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class BreakfastRequestBasketActivity : AbstractActivity, IBreakfastHandler
    {
        private RecyclerView BreakfastItemsRecycler { get; set; }
        private ProgressBar BreakfastSubmitProgressBar { get; set; }
        private TextInputEditText NotesEditText { get; set; }
        private BreakfastRequest BreakfastRequest { get; set; }
        private Button BreakfastSubmitButton { get; set; }     
        private ClickRegulator SubmitButtonRegulator { get; set; }
        private ProgressBar BreakfastMenuProgressBar { get; set; }
        private Snackbar MessageSnackBar { get; set; }
        private IDisposable BasketSubscription { get; set; }
        private DatabaseReference FirebaseBreakfastRequestStatusDatabaseReference { get; set; }
        private IValueEventListener FirebaseBreakfastRequestStatusChangeEventListener { get; set; }
        private Subject<BreakfastRequest> BreakfastRequestSubject { get; set; }
        private IObservable<BreakfastRequest> BreakfastRequestObservable { get; set; }
        private IDisposable BreakfastRequestSubscription { get; set; }

        private CustomAlertDialog BreakfastRequestDialog;

        private int BreakfastRequestNoPartnerResponseElapsedTime = default(int);
        private IValueEventListener FirebaseBreakfastVersionChildEventListener { get; set; }
        private Query FirebaseBreakfastVersionQuery { get; set; }

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_breakfast_request_basket);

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
                titleBarTextView.Text = GetString(Resource.String.BreakfastRequest);

            this.ParentView = this.FindViewById<RelativeLayout>(Resource.Id.breakfast_request_basket_relative_layout);

            this.BreakfastItemsRecycler = this.FindViewById<RecyclerView>(Resource.Id.breakfast_request_basket_recyclerView);
            this.BreakfastSubmitButton = this.FindViewById<Button>(Resource.Id.breakfast_request_basket_submit_breakfast_request_button);
            this.BreakfastSubmitProgressBar = this.FindViewById<ProgressBar>(Resource.Id.breakfast_request_basket_submit_request_progress);
            this.BreakfastMenuProgressBar = this.FindViewById<ProgressBar>(Resource.Id.breakfast_request_basket_menu_progress);
            this.NotesEditText = this.FindViewById<TextInputEditText>(Resource.Id.breakfast_request_basket_notes_edit_text);

            if (this.BreakfastItemsRecycler == null || this.BreakfastSubmitButton == null || this.BreakfastSubmitProgressBar == null)
            {
                return;
            }

            if (this.BreakfastItemsRecycler.GetLayoutManager() == null)
                this.BreakfastItemsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

            if (this.BreakfastItemsRecycler.ItemDecorationCount == 0)
            {
                MarginItemDecoration itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
                this.BreakfastItemsRecycler.AddItemDecoration(itemDecoration);
            }

            this.BreakfastItemsRecycler.SaveEnabled = true;
            this.BreakfastItemsRecycler.NestedScrollingEnabled = false;

            BindSubscriptions();
            InitFlow();
        }

        private void InitFlow()
        {
            if (ServicesProvider.BreakfastRequestBasket.GetBasketItems().Count == 0 || ServicesProvider.BreakfastRequestBasket.IsBreakfastRequestCompleted)
                this.Finish();

            BreakfastGetMenuStartLoading();
        }

        private void BindSubscriptions()
        {
            this.SubmitButtonRegulator = new ClickRegulator();
            this.BreakfastSubmitButton.Click += BreakfastSubmitButton_Click;

            this.BasketSubscription?.Dispose();
            this.BasketSubscription = ServicesProvider.BreakfastRequestBasket.Notifications.Subscribe(onNext: (obj) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                 {
                     UpdateBasketView();
                 });
            });

            //Create Breakfast Menu Firebase Listener
            if (this.FirebaseBreakfastVersionChildEventListener != null)
                this.FirebaseBreakfastVersionQuery?.RemoveEventListener(this.FirebaseBreakfastVersionChildEventListener);

            if (this.FirebaseBreakfastVersionQuery == null)
                this.FirebaseBreakfastVersionQuery = ServicesProvider.FirebaseClient.Instance.GetReference("BreakfastMenu/Version");

            this.FirebaseBreakfastVersionChildEventListener = new BreakfastMenuVersionListener(this);
            this.FirebaseBreakfastVersionQuery.AddValueEventListener(this.FirebaseBreakfastVersionChildEventListener);
        }

        private void BreakfastSubmitButton_Click(object sender, EventArgs e)
        {
            if (this.SubmitButtonRegulator.GetAndSet(nameof(BreakfastSubmitButton_Click)))
                return;

            //Check that all items are available
            var breakfastBasketItems = ServicesProvider.BreakfastRequestBasket.GetBasketItems();
            if (breakfastBasketItems.All(i => i.IsAvailable))
            {
                SubmitBreakfastRequest();
            }
            else
            {
                UIHelper.ShowSnackBar(this, this.GetString(Resource.String.BreakfastItemsUnavailable), Snackbar.LengthShort);
                this.BreakfastRequestNoPartnerResponseElapsedTime = default(int);
                this.SubmitButtonRegulator.Reset(nameof(BreakfastSubmitButton_Click));
            }
        }

        private void UpdateBasketView()
        {
            if (ServicesProvider.BreakfastRequestBasket.GetBasketCount() == 0)
            {
                this.Finish();
                return;
            }

            (this.BreakfastItemsRecycler.GetAdapter() as BreakfastRequestBasketAdapter)?.SetModel(ServicesProvider.BreakfastRequestBasket.GetBasketItems().Select(i => i.GetCopy()).ToList());
            this.BreakfastItemsRecycler?.GetAdapter()?.NotifyDataSetChanged();
        }

        protected override void OnStop()
        {
            CancelBreakfastServiceRequest();
            DisposeSubscriptions();
            base.OnStop();
        }

        protected override void OnResume()
        {
            Init();
            base.OnResume();
        }

        public void HandleBreakfastMenuVersion(string version)
        {
            //Make an Async call to get the model from the server
            Task.Run(async () =>
            {
                Tuple<BreakfastMenu, string> result = await GetBreakfastMenu();
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    HandleBreakfastMenuModel(result.Item1, result.Item2);
                });
            });
        }

        public void HandleBreakfastMenuModel(BreakfastMenu menu, string message)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            BreakfastGetMenuStopLoading();

            if (menu != null && string.IsNullOrEmpty(message))
            {
                ServicesProvider.BreakfastRequestBasket.SetMenuModel(menu.ToBreakfastMenuItemFlatModels(), menu.Version);

                ServicesProvider.BreakfastRequestBasket.UpdateBasketItemsFromLatestMenu();

                this.BreakfastItemsRecycler.SetAdapter(new BreakfastRequestBasketAdapter(ServicesProvider.BreakfastRequestBasket.GetBasketItems()));
                this.BreakfastItemsRecycler?.GetAdapter()?.NotifyDataSetChanged();
            }
            else
            {
                this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, !string.IsNullOrEmpty(message) ? message : this.GetString(Resource.String.general_error), Snackbar.LengthIndefinite);
                this.MessageSnackBar.Show();
            }
        }

        private void SubmitBreakfastRequest()
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                BreakfastRequestButtonStartLoading();
            });

            string notes = this.NotesEditText.Text;

            Task.Run(async () =>
            {
                string appCenterInstallId = HotelApplication.Instance.InstallationId;
                string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
                string roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();

                this.BreakfastRequest = BreakfastRequestModelFactory.NewBreakfastRequest(appCenterInstallId, reservationCode, roomNumber, notes, ServicesProvider.BreakfastRequestBasket.GetBasketItems());

                string breakfastRequestKey = null;
                bool refreshMenu = false;
                bool isRealTime = false;
                bool successResult = false;
                try
                {
                    using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
                    {
                        string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                        httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

                        string jsonContent = JsonConvert.SerializeObject(this.BreakfastRequest);
                        StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                        HttpResponseMessage breakfastRequestResultsResponse = await httpClient.PostAsync(Urls.GetPostBreakfastRequestUrl(), content);

                        if (breakfastRequestResultsResponse.IsSuccessStatusCode)
                        {
                            string breakfastRequestResultJsonString = breakfastRequestResultsResponse.Content.ReadAsStringAsync().Result;
                            SubmitBreakfastRequestResult submitBreakfastRequestResult = (JsonConvert.DeserializeObject<SubmitBreakfastRequestResult>(breakfastRequestResultJsonString));
                            breakfastRequestKey = submitBreakfastRequestResult?.Key;
                            refreshMenu = submitBreakfastRequestResult?.MenuChanged ?? false;
                            successResult = true;
                        }

                        //Check the Cache first for the Hotelconfiguration object - if not exists make the web request and store it
                        string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
                        if (string.IsNullOrEmpty(hotelConfigurationJsonString))
                        {
                            HttpResponseMessage hotelConfigurationResultResponse = await httpClient.GetAsync(Urls.GetHotelConfiguration());
                            if (hotelConfigurationResultResponse.IsSuccessStatusCode)
                            {
                                hotelConfigurationJsonString = await hotelConfigurationResultResponse.Content.ReadAsStringAsync();
                                ServicesProvider.Cache.Set(Enums.CacheItem.HotelConfiguration.ToString(), hotelConfigurationJsonString, TimeSpan.FromDays(360));
                            }
                        }

                        if (!string.IsNullOrEmpty(hotelConfigurationJsonString))
                        {
                            HotelConfiguration servicesConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString);
                            servicesConfiguration.ServicesConfiguration.TryGetValue(Enums.RoomServices.Breakfast.ToString(), out bool isRelaTimeValue);
                            isRealTime = isRelaTimeValue;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }

                HandleServiceRequestResponse(successResult, isRealTime, breakfastRequestKey, refreshMenu);
            });
        }

        private void HandleServiceRequestResponse(bool isSuccess, bool isRealTime, string breakfastRequestKey, bool refreshMenu)
        {
            if (!isSuccess || string.IsNullOrEmpty(breakfastRequestKey))
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    BreakfastRequestButtonStopLoading();
                    UIHelper.ShowSnackBar(this, this.GetString(Resource.String.general_error_message), Snackbar.LengthShort);
                    this.BreakfastRequestNoPartnerResponseElapsedTime = default(int);
                    this.SubmitButtonRegulator.Reset(nameof(BreakfastSubmitButton_Click));
                });
            }
            else
            {
                if (!string.IsNullOrEmpty(breakfastRequestKey))
                {
                    this.BreakfastRequest.Key = breakfastRequestKey;
                    this.BreakfastRequest.Status = isRealTime ? Enums.BasicServiceRequestsStatus.Received : Enums.BasicServiceRequestsStatus.Keep;

                    if (isRealTime)
                    {
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            CreateServiceRequestSubscription();
                        });

                        //Subscribe to Firebase to listen for updates on the Service Request
                        //Any update comes push it to the local subject!
                        if (this.FirebaseBreakfastRequestStatusChangeEventListener != null)
                            this.FirebaseBreakfastRequestStatusDatabaseReference?.RemoveEventListener(this.FirebaseBreakfastRequestStatusChangeEventListener);

                        this.FirebaseBreakfastRequestStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.Breakfast)).Child(breakfastRequestKey).Child("Status");

                        this.FirebaseBreakfastRequestStatusChangeEventListener = new FirebaseBreakfastRequestStatusChangeListener(this, breakfastRequestKey);
                        this.FirebaseBreakfastRequestStatusDatabaseReference.AddValueEventListener(this.FirebaseBreakfastRequestStatusChangeEventListener);
                    }
                    else
                    {
                        string message = $"{this.GetString(Resource.String.general_thank_you_message)} \n{Constants.HotelName} {this.GetString(Resource.String.WillBeNotifiedForYourKeepRequest)}";

                        bool arePushNotificationsEnabled = NotificationManagerCompat.From(this).AreNotificationsEnabled();
                        if (arePushNotificationsEnabled)
                        {
                            MainThread.BeginInvokeOnMainThread(() =>
                            {
                                BreakfastRequestButtonStopLoading();
                                UIHelper.ShowAlert(this, message);
                            });
                        }
                        else
                        {
                            message += "\n\n" + string.Format(this.GetString(Resource.String.EnablePushNotifications), Constants.HotelName);

                            MainThread.BeginInvokeOnMainThread(() =>
                            {
                                BreakfastRequestButtonStopLoading();
                                AlertDialog alertDialog = UIHelper.GetAlert(this, Constants.HotelName, message);

                                AlertDialogListener alertDialogListener = new AlertDialogListener(alertDialog);
                                alertDialogListener.SetAfterDismissAction(() =>
                                {
                                    //navigate to the notification setting page to remind the user to check the option
                                    GoToNotificationSettings(HotelApplication.Context);
                                });

                                alertDialog?.SetButton((int)DialogButtonType.Positive, "OK", alertDialogListener);
                                alertDialog?.Show();
                            });
                        }
                    }
                }
                else
                {
                    if (refreshMenu)
                    {
                        DisposeSubscriptions();
                        Init();

                        BreakfastRequestButtonStopLoading();
                        this.SubmitButtonRegulator.Reset(nameof(BreakfastSubmitButton_Click));

                        UIHelper.ShowSnackBar(this, this.GetString(Resource.String.BreakfastSubmitReviewBasket), Snackbar.LengthShort);
                    }
                }
            }
        }

        private void BreakfastRequestButtonStopLoading()
        {
            this.BreakfastSubmitProgressBar.Visibility = ViewStates.Gone;
        }

        private void BreakfastRequestButtonStartLoading()
        {
            this.BreakfastSubmitProgressBar.Visibility = ViewStates.Visible;
        }

        private void BreakfastGetMenuStopLoading()
        {
            this.BreakfastMenuProgressBar.Visibility = ViewStates.Gone;
        }

        private void BreakfastGetMenuStartLoading()
        {
            this.BreakfastMenuProgressBar.Visibility = ViewStates.Visible;
        }

        public void GoToNotificationSettings(Context context)
        {
            String packageName = context.PackageName;

            try
            {
                Intent intent = new Intent();
                if (Build.VERSION.SdkInt > BuildVersionCodes.O)
                {
                    intent.SetAction(Android.Provider.Settings.ActionAppNotificationSettings);
                    intent.PutExtra(Android.Provider.Settings.ExtraAppPackage, packageName);
                    intent.AddFlags(ActivityFlags.NewTask);
                }
                else if (Build.VERSION.SdkInt == BuildVersionCodes.O)
                {
                    intent.SetAction(Android.Provider.Settings.ActionAppNotificationSettings);
                    intent.PutExtra("android.provider.extra.APP_PACKAGE", packageName);
                }
                else if (Build.VERSION.SdkInt >= BuildVersionCodes.Lollipop)
                {
                    intent.SetAction("android.settings.APP_NOTIFICATION_SETTINGS");
                    intent.PutExtra("app_package", packageName);
                    intent.PutExtra("app_uid", context.ApplicationInfo.Uid);
                }
                else
                {
                    return;
                }

                StartActivity(intent);
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private void CreateServiceRequestSubscription()
        {
            DisposeServiceRequestSubscriptions();

            this.BreakfastRequestSubject = new Subject<BreakfastRequest>();

            Func<Exception, IObservable<BreakfastRequest>> timeoutExceptionHandler = (ex) =>
            {
                if (ex is TimeoutException)
                {
                    this.BreakfastRequestNoPartnerResponseElapsedTime += 15;
                    int minutes = (TimeSpan.FromSeconds(this.BreakfastRequestNoPartnerResponseElapsedTime)).Minutes;

                    bool keepWaiting = minutes < 3;

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        string minutesString = string.Empty;

                        if (minutes >= 1)
                        {
                            minutesString = minutes.ToString();
                            if (this.BreakfastRequestNoPartnerResponseElapsedTime % 60 == 30)
                            {
                                minutesString += ".5";
                            }
                            else if ((this.BreakfastRequestNoPartnerResponseElapsedTime - 15) > 0 && (this.BreakfastRequestNoPartnerResponseElapsedTime - 15) % 60 == 30)
                            {
                                minutesString += ".5";
                            }
                        }

                        if (keepWaiting)
                        {
                            string replacementMessage = !string.IsNullOrEmpty(minutesString) ? $"{minutesString} minute(s)" : $"{this.BreakfastRequestNoPartnerResponseElapsedTime} seconds";

                            string message = "\n{0} " + GetString(Resource.String.BasicServiceRequestCancelOption);

                            if (this.BreakfastRequestDialog == null)
                            {
                                this.BreakfastRequestDialog = new CustomAlertDialog(this, string.Format(message, "15 seconds"), cancelAnimation: false);
                                this.BreakfastRequestDialog.SetButton((int)DialogButtonType.Negative, GetString(Resource.String.Keep), new BreakfastRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Keep));
                                this.BreakfastRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.Discard), new BreakfastRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.UserCanceled));
                                this.BreakfastRequestDialog.SetCancelable(false);
                                this.BreakfastRequestDialog.Show();
                            }
                            else
                            {
                                if (this.BreakfastRequestDialog.IsShowing)
                                {
                                    this.BreakfastRequestDialog.SetMessageAndAnimation(string.Format(message, replacementMessage), cancelAnimation: false);
                                }
                                else
                                {
                                    this.BreakfastRequestDialog.SetMessageAndAnimation(string.Format(message, "15 seconds"), cancelAnimation: false);
                                    this.BreakfastRequestDialog.Show();
                                }
                            }
                        }
                        //After 3 minutes do not let the user wait any more - promt cancel dialog
                        else
                        {
                            if (this.BreakfastRequestDialog == null)
                            {
                                this.BreakfastRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
                                this.BreakfastRequestDialog.SetButton((int)DialogButtonType.Negative, GetString(Resource.String.Keep), new BreakfastRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Keep));
                                this.BreakfastRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.Discard), new BreakfastRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.UserCanceled));
                                this.BreakfastRequestDialog.SetCancelable(false);
                            }

                            this.BreakfastRequestDialog.SetMessageAndResetAnimation(GetString(Resource.String.BasicServiceStuffNotAvailable));

                            this.BreakfastRequestDialog.Show();
                        }
                    });

                    if (keepWaiting)
                    {
                        return this.BreakfastRequestObservable;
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

            this.BreakfastRequestObservable = this.BreakfastRequestSubject.AsObservable()
                .Timeout(TimeSpan.FromSeconds(15))
                .Catch(timeoutExceptionHandler);

            this.BreakfastRequestSubscription = this.BreakfastRequestObservable.
                ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (response) =>
                {
                    //Hide any timeout pop ups 
                    if (this.BreakfastRequestDialog == null)
                    {
                        this.BreakfastRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
                    }

                    if (response.Status == Enums.BasicServiceRequestsStatus.Accepted)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeServiceRequestSubscriptions();

                        this.BreakfastRequestDialog.SetMessageAndAnimation("Hotel stuff accepted your request!", cancelAnimation: true);
                        Button negativeButton = this.BreakfastRequestDialog.GetButton((int)DialogButtonType.Negative);
                        if (negativeButton != null)
                            negativeButton.Visibility = ViewStates.Gone;

                        Button positiveButton = this.BreakfastRequestDialog.GetButton((int)DialogButtonType.Positive);
                        this.BreakfastRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new BreakfastRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Accepted));
                        if (positiveButton != null)
                            positiveButton.Text = GetString(Resource.String.OK);

                        this.BreakfastRequestDialog.SetAnimationAndPlay("requested_service_accepted.json");

                        this.BreakfastRequestDialog.Show();
                    }
                    else if (response.Status == Enums.BasicServiceRequestsStatus.Received)
                    {

                    }
                    else if (response.Status == Enums.BasicServiceRequestsStatus.Declined)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeServiceRequestSubscriptions();

                        this.BreakfastRequestDialog.SetMessageAndAnimation("Hotel stuff declined your request", cancelAnimation: true);

                        Button negativeButton = this.BreakfastRequestDialog.GetButton((int)DialogButtonType.Negative);
                        if (negativeButton != null)
                            negativeButton.Visibility = ViewStates.Gone;

                        Button positiveButton = this.BreakfastRequestDialog.GetButton((int)DialogButtonType.Positive);
                        this.BreakfastRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new BreakfastRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Declined));
                        if (positiveButton != null)
                            positiveButton.Text = GetString(Resource.String.OK);

                        this.BreakfastRequestDialog.SetAnimationAndPlay("requested_service_declined.json");

                        this.BreakfastRequestDialog.Show();
                    }
                });
        }

        public void HandleServiceRequestStatusChange(string status, string key)
        {
            BreakfastRequest serviceModel = BreakfastRequestModelFactory.FromStatusAndKey(status, key);

            this.BreakfastRequest.Status = serviceModel.Status;
            this.BreakfastRequest.Key = serviceModel.Key;

            if (this.BreakfastRequest.Status == Enums.BasicServiceRequestsStatus.Received || this.BreakfastRequest.Status == Enums.BasicServiceRequestsStatus.SystemCanceled)
            {

            }
            else
            {
                BreakfastRequestButtonStopLoading();
                this.BreakfastRequestSubject?.OnNext(serviceModel);
            }
        }

        public void HandleBreakfastRequestDialogSelection(Enums.BasicServiceRequestsStatus action)
        {
            //Pressed Ok! when the stuff accepted the request
            if (action == Enums.BasicServiceRequestsStatus.Accepted)
            {
                ServicesProvider.BreakfastRequestBasket.ClearBasket();
                ServicesProvider.BreakfastRequestBasket.CompleteBreakfastRequest();
                this.Finish();
            }
            else if (action == Enums.BasicServiceRequestsStatus.Keep)
            {
                //Pressed Cancel - do not wait any more and set the Status of the request to Keep
                DisposeFirebaseSubscriptions();

                //Show the loader                
                BreakfastRequestButtonStartLoading();
                //Update the status of the service request to Keep
                Task.Run(async () =>
                {
                    bool success = await UpdateServiceStatusAsync(this.BreakfastRequest?.Key, Enums.BasicServiceRequestsStatus.Keep);
                    if (success)
                    {
                        if (this.BreakfastRequest != null)
                            this.BreakfastRequest.Status = Enums.BasicServiceRequestsStatus.Keep;

                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            if (!UIHelper.IsActivityVisible(this))
                                return;

                            BreakfastRequestButtonStopLoading();

                            //Show Snack Bar
                            string message = $"{Constants.HotelName} {this.GetString(Resource.String.WillBeNotifiedForYourKeepRequest)}";
                            this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, message, Snackbar.LengthIndefinite);
                            this.MessageSnackBar.SetAction(GetString(Resource.String.OK), new MessageDialogListener(this));
                            this.MessageSnackBar.SetActionTextColor(Color.White);
                            this.MessageSnackBar.Show();
                        });
                    }
                    else
                    {
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            if (!UIHelper.IsActivityVisible(this))
                                return;

                            this.SubmitButtonRegulator?.Reset(nameof(BreakfastSubmitButton_Click));

                            BreakfastRequestButtonStopLoading();
                        });
                    }
                });

                this.BreakfastRequestNoPartnerResponseElapsedTime = default(int);
                DisposeServiceRequestSubscriptions();
            }
            else if (action == Enums.BasicServiceRequestsStatus.UserCanceled)
            {
                //Pressed Cancel - do not wait any more and cancel the request
                DisposeFirebaseSubscriptions();

                //Update the status of the service request to canceled
                UpdateServiceStatus(this.BreakfastRequest?.Key, Enums.BasicServiceRequestsStatus.UserCanceled);

                this.BreakfastRequestNoPartnerResponseElapsedTime = default(int);

                DisposeServiceRequestSubscriptions();

                BreakfastRequestButtonStopLoading();

                this.SubmitButtonRegulator.Reset(nameof(BreakfastSubmitButton_Click));
            }
            else if (action == Enums.BasicServiceRequestsStatus.Declined)
            {
                //The stuff denied the request
                this.SubmitButtonRegulator.Reset(nameof(BreakfastSubmitButton_Click));
                BreakfastRequestButtonStopLoading();
            }

            this.BreakfastRequestDialog?.Dismiss();
            this.BreakfastRequestDialog = null;
        }

        private async Task<bool> UpdateServiceStatusAsync(string serviceKey, Enums.BasicServiceRequestsStatus newStatus)
        {
            if (string.IsNullOrEmpty(serviceKey))
                return false;

            try
            {
                using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
                {
                    string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                    httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

                    string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
                    httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);

                    string url = Urls.GetBreakfastRequestStatusUpdateUrl(serviceKey, ((int)newStatus).ToString());

                    HttpResponseMessage response = await httpClient.GetAsync(url);

                    return response.IsSuccessStatusCode;
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
                return false;
            }
        }

        private void CancelBreakfastServiceRequest()
        {
            if (string.IsNullOrEmpty(this.BreakfastRequest?.Key))
                return;

            string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
            if (string.IsNullOrEmpty(hotelConfigurationJsonString))
                return;

            HotelConfiguration servicesConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString);
            servicesConfiguration.ServicesConfiguration.TryGetValue(Enums.RoomServices.Breakfast.ToString(), out bool isRelaTimeValue);
            bool isRealTime = isRelaTimeValue;

            //Non Real Time Requests are not canceled
            if (!isRealTime)
                return;

            Enums.BasicServiceRequestsStatus cancellableStatus = Enums.BasicServiceRequestsStatus.Received;

            if (this.BreakfastRequest.Status == cancellableStatus)
            {
                //Update the status of the service request to canceled
                UpdateServiceStatus(this.BreakfastRequest.Key, Enums.BasicServiceRequestsStatus.UserCanceled);
            }
        }

        private void UpdateServiceStatus(string serviceKey, Enums.BasicServiceRequestsStatus newStatus)
        {
            if (string.IsNullOrEmpty(serviceKey))
                return;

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

                        string url = Urls.GetBreakfastRequestStatusUpdateUrl(serviceKey, ((int)newStatus).ToString());

                        await httpClient.GetAsync(url);
                    }
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private void DisposeServiceRequestSubscriptions()
        {
            this.BreakfastRequestSubject?.Dispose();
            this.BreakfastRequestSubject = null;

            this.BreakfastRequestObservable = null;

            this.BreakfastRequestSubscription?.Dispose();
            this.BreakfastRequestSubscription = null;
        }

        public void DisposeFirebaseSubscriptions()
        {
            if (FirebaseBreakfastRequestStatusChangeEventListener != null)
                FirebaseBreakfastRequestStatusDatabaseReference?.RemoveEventListener(FirebaseBreakfastRequestStatusChangeEventListener);

            FirebaseBreakfastRequestStatusChangeEventListener = null;
        }

        public void DisposeSubscriptions()
        {
            this.SubmitButtonRegulator?.Dispose();
            this.SubmitButtonRegulator = null;

            if (FirebaseBreakfastVersionChildEventListener != null)
                FirebaseBreakfastVersionQuery?.RemoveEventListener(FirebaseBreakfastVersionChildEventListener);

            FirebaseBreakfastVersionChildEventListener = null;
            FirebaseBreakfastVersionQuery = null;

            this.BreakfastSubmitButton.Click -= BreakfastSubmitButton_Click;

            this.BasketSubscription?.Dispose();
            this.BasketSubscription = null;

            this.MessageSnackBar?.Dismiss();
            this.MessageSnackBar = null;

            this.BreakfastRequestDialog?.Dismiss();
            this.BreakfastRequestDialog = null;

            //Destroy the adapter so that is forcely recreated
            (this.BreakfastItemsRecycler?.GetAdapter() as IHotelAdapter)?.Destroy();
            this.BreakfastItemsRecycler?.GetAdapter()?.Dispose();
            this.BreakfastItemsRecycler?.SetAdapter(null);

            DisposeServiceRequestSubscriptions();
            DisposeFirebaseSubscriptions();
        }

        public void HandleMessageDialogSelection()
        {
            this.MessageSnackBar?.Dismiss();
            this.MessageSnackBar = null;
            ServicesProvider.BreakfastRequestBasket.ClearBasket();
            ServicesProvider.BreakfastRequestBasket.CompleteBreakfastRequest();
            this.Finish();
        }

        private async Task<Tuple<BreakfastMenu, string>> GetBreakfastMenu()
        {
            BreakfastMenu breakfastMenuModel = null;
            string message = null;

            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                HttpResponseMessage resultsresponse = await httpClient.GetAsync(Urls.GetBreakfastMenuUrl());

                string menuJsonString = resultsresponse.Content.ReadAsStringAsync().Result;

                ServicesProvider.Cache.Set(Enums.CacheItem.BreakfastMenu.ToString(), menuJsonString, TimeSpan.FromDays(360));

                breakfastMenuModel = JsonConvert.DeserializeObject<BreakfastMenu>(menuJsonString);
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);

                //No internet connection
                if (ex.InnerException is Java.Net.UnknownHostException)
                {
                    message = HotelApplication.Instance?.BaseContext?.GetString(Resource.String.no_internet_error);
                }
                //Any other error
                else
                {
                    message = HotelApplication.Instance?.BaseContext?.GetString(Resource.String.general_error);
                }
            }
            finally
            {
                httpClient?.Dispose();
            }

            return new Tuple<BreakfastMenu, string>(breakfastMenuModel, message);
        }

        private class FirebaseBreakfastRequestStatusChangeListener : Java.Lang.Object, IValueEventListener
        {
            private WeakReference<BreakfastRequestBasketActivity> weakActivity;
            private string key;

            public FirebaseBreakfastRequestStatusChangeListener(BreakfastRequestBasketActivity activity, string key)
            {
                this.weakActivity = new WeakReference<BreakfastRequestBasketActivity>(activity);
                this.key = key;
            }

            public void OnCancelled(DatabaseError error)
            {

            }

            public void OnDataChange(DataSnapshot snapshot)
            {
                this.weakActivity.TryGetTarget(out BreakfastRequestBasketActivity activity);
                activity?.HandleServiceRequestStatusChange(snapshot.Value.ToString(), this.key);
            }
        }

        private class BreakfastRequestAlertDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
        {
            private WeakReference<BreakfastRequestBasketActivity> weakActivity;
            private Enums.BasicServiceRequestsStatus action;

            public BreakfastRequestAlertDialogListener(BreakfastRequestBasketActivity activity, Enums.BasicServiceRequestsStatus action)
            {
                this.weakActivity = new WeakReference<BreakfastRequestBasketActivity>(activity);
                this.action = action;
            }

            public void OnClick(IDialogInterface dialog, int which)
            {
                this.weakActivity.TryGetTarget(out BreakfastRequestBasketActivity activity);
                activity?.HandleBreakfastRequestDialogSelection(this.action);
            }
        }

        private class MessageDialogListener : Java.Lang.Object, View.IOnClickListener
        {
            private WeakReference<BreakfastRequestBasketActivity> weakActivity;

            public MessageDialogListener(BreakfastRequestBasketActivity activity)
            {
                this.weakActivity = new WeakReference<BreakfastRequestBasketActivity>(activity);
            }

            public void OnClick(View v)
            {
                this.weakActivity.TryGetTarget(out BreakfastRequestBasketActivity activity);
                activity?.HandleMessageDialogSelection();
            }
        }
    }
}