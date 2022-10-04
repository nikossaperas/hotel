using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using Firebase.Database;
using Framework.Common;
using Framework.Helpers;
using Framework.Interfaces;
using Framework.Models;
using Google.Android.Material.Snackbar;
using Hotel.Integrated.Droid.Adapters;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Interfaces;
using Hotel.Integrated.Droid.Listeners;
using Hotel.Integrated.Droid.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Xamarin.Essentials;
using System.Threading;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
    [Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]

    public class PaymentsMonitorActivity : AbstractActivity, IFirebaseRequestEventListener
    {
        private AppCompatEditText RoomNumberEditText;
        private Button CheckButton;
        private ProgressBar CheckReservationsProgressBar;
        private ClickRegulator CheckClickRegulator;
        private RadioGroup MatchingReservationsRadioGroup;     
        private RecyclerView RequestedServicesRecycler;
        private ProgressBar GetServicesProgressBar;
        private ConcurrentDictionary<Type, List<IRequestModel>> requestedServicesByTypeDictionary;
        private ConcurrentDictionary<Type, Tuple<Query, IValueEventListener>> queriesListenersTypeDictionary;
        private CancellationTokenSource CheckCurrentReservationsForRoomNumberCTS;
        private CancellationTokenSource GetServicesForReservationCodeCTS;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_payments_monitor);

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

            titleBarTextView.Text = "Payments Monitor";
            this.SupportActionBar.CustomView = titleBarView;
        }

        public void Init()
        {
            if (requestedServicesByTypeDictionary == null)
            {
                requestedServicesByTypeDictionary = new ConcurrentDictionary<Type, List<IRequestModel>>();
            }
            else
            {
                requestedServicesByTypeDictionary.Clear();
            }

            if (queriesListenersTypeDictionary == null)
            {
                queriesListenersTypeDictionary = new ConcurrentDictionary<Type, Tuple<Query, IValueEventListener>>();
            }
            else
            {
                queriesListenersTypeDictionary.Clear();
            }


            this.ParentView = FindViewById<ConstraintLayout>(Resource.Id.activity_payments_monitor_constraint_layout);
            this.RoomNumberEditText = this.FindViewById<AppCompatEditText>(Resource.Id.edit_text_payments_monitor_room_number);
            this.CheckButton = this.FindViewById<Button>(Resource.Id.btn_payments_monitor_check_reservations);
            this.CheckReservationsProgressBar = this.FindViewById<ProgressBar>(Resource.Id.payments_monitor_check_reservations_progress);
            this.MatchingReservationsRadioGroup = this.FindViewById<RadioGroup>(Resource.Id.payments_monitor_matching_reservations_radio_group);
            this.RequestedServicesRecycler = this.FindViewById<RecyclerView>(Resource.Id.payments_monitor_get_reservations_recyclerView);
            this.GetServicesProgressBar = this.FindViewById<ProgressBar>(Resource.Id.payments_monitor_get_reservations_progress);

            if (this.ParentView == null || this.RoomNumberEditText == null
                || this.CheckButton == null || this.CheckReservationsProgressBar == null
                || this.MatchingReservationsRadioGroup == null || this.RequestedServicesRecycler == null
                || this.GetServicesProgressBar == null)
                return;

            if (this.RequestedServicesRecycler.GetAdapter() == null)
                this.RequestedServicesRecycler.SetAdapter(new RequestedServicesAdapter(new List<IRequestModel>()));

            this.RequestedServicesRecycler.GetAdapter().NotifyDataSetChanged();

            BindSubscriptions();
            InitFlow();
        }

        private void InitFlow()
        {
            this.RoomNumberEditText.Text = String.Empty;
            ResetServicesResults();
        }

        private void BindSubscriptions()
        {
            this.CheckClickRegulator = new ClickRegulator();
            this.CheckButton.Click += CheckButton_Click;

            this.MatchingReservationsRadioGroup.SetOnCheckedChangeListener(null);
            this.MatchingReservationsRadioGroup.SetOnCheckedChangeListener(new MatchingReservationCheckChangedListener(this));
        }

        private async void CheckButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.RoomNumberEditText.Text))
                return;

            if (this.CheckClickRegulator.GetAndSet(nameof(CheckButton_Click)))
                return;

            ResetServicesResults();

            this.CheckReservationsProgressBar.Visibility = ViewStates.Visible;

            await Task.Run(async () =>
            {
                this.CheckCurrentReservationsForRoomNumberCTS = new CancellationTokenSource();
                Tuple<List<Reservation>, string> result = await CheckReservationsForRoomNumber(this.RoomNumberEditText.Text,this.CheckCurrentReservationsForRoomNumberCTS);
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    HandleCheckCurrentReservationsForRoomNumber(result.Item1, result.Item2);
                });
            });
        }

        public void HandleCheckCurrentReservationsForRoomNumber(List<Reservation> reservations, string message)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            this.CheckClickRegulator.Reset(nameof(CheckButton_Click));
            this.CheckReservationsProgressBar.Visibility = ViewStates.Gone;

            if (reservations != null && message == null)
            {
                if (reservations.Any())
                {
                    SetMatchingReservations(reservations);
                    if (reservations.Count() > 1)
                        UIHelper.ShowSnackBar(this, "Please Select Reservation", Snackbar.LengthShort);
                }
                else
                {
                    UIHelper.ShowSnackBar(this, "No Running Reservations Found", Snackbar.LengthShort);
                }
            }
            else
            {
                if(!string.IsNullOrEmpty(message))
                    UIHelper.ShowSnackBar(this, message, Snackbar.LengthShort);
                else
                    UIHelper.ShowSnackBar(this, GetString(Resource.String.general_error_message), Snackbar.LengthShort);
            }
        }

        public void HandleMatchingReservationCheckChanged(int checkedRadioButtonId)
        {
            RadioButton radioBtn = this.FindViewById<RadioButton>(checkedRadioButtonId);
            string reservationCode = radioBtn.Tag.ToString();
            GetServicesForReservation(reservationCode);

            //Hide the Keyboard
            this.HideKeyboard();
        }

        public void HandleRequestedServices(Type type, List<IRequestModel> serviceModels)
        {
            //Verify that the Activity is Visible
            if (!UIHelper.IsActivityVisible(this))
                return;

            requestedServicesByTypeDictionary.TryAdd(type, serviceModels.ConvertAll(i => (IRequestModel)i));

            queriesListenersTypeDictionary.TryGetValue(type, out Tuple<Query, IValueEventListener> queriesListenersTuple);
            if (queriesListenersTuple?.Item2 != null)
                queriesListenersTuple.Item1?.RemoveEventListener(queriesListenersTuple.Item2);

            queriesListenersTypeDictionary.TryRemove(type, out _);

            if (requestedServicesByTypeDictionary.Keys.Count == Enum.GetNames(typeof(Enums.RoomServices)).Length + Enum.GetNames(typeof(Enums.HotelServices)).Length)
            {
                ICollection<Type> keys = requestedServicesByTypeDictionary.Keys;

                if (!keys.Any())
                    return;

                List<IRequestModel> allRequestedServices = new List<IRequestModel>();
                foreach (Type key in keys)
                {
                    requestedServicesByTypeDictionary.TryGetValue(key, out List<IRequestModel> requestedServicesByTypeList);

                    if (requestedServicesByTypeList == null || !requestedServicesByTypeList.Any())
                        continue;

                    //Include only the paid services
                    foreach (var requestedService in requestedServicesByTypeList)
                    {
                        if (requestedService is IPaidRequestModel paidRequestModel)
                        {
                            if (!string.IsNullOrEmpty(paidRequestModel.PaymentMethod))
                                allRequestedServices.Add(requestedService);
                        }
                    }
                }

                this.GetServicesProgressBar.Visibility = ViewStates.Gone;

                if (allRequestedServices.Any())
                {
                    allRequestedServices = allRequestedServices.OrderByDescending(s => DroidUtils.GetDateFromUnixTimeMilliseconds(s.RequestTime)).ToList();

                    this.RequestedServicesRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));
                    if (this.RequestedServicesRecycler.ItemDecorationCount == 0)
                    {
                        MarginItemDecoration itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
                        this.RequestedServicesRecycler.AddItemDecoration(itemDecoration);
                    }

                    if (this.RequestedServicesRecycler.GetAdapter() is RequestedServicesAdapter requestedServicesAdapter)
                    {
                        requestedServicesAdapter.SetModel(allRequestedServices);
                        requestedServicesAdapter.NotifyDataSetChanged();
                    }
                    else
                    {
                        RequestedServicesAdapter newAdapter = new RequestedServicesAdapter(allRequestedServices);
                        this.RequestedServicesRecycler.SetAdapter(newAdapter);
                        this.RequestedServicesRecycler.GetAdapter().NotifyDataSetChanged();
                    }
                }
                else
                {
                    UIHelper.ShowSnackBar(this, GetString(Resource.String.ZeroRequestedServices), Snackbar.LengthShort);
                }
            }
        }

        private void SetMatchingReservations(List<Reservation> reservations)
        {
            //https://stackoverflow.com/questions/19929295/creating-radiogroup-programmatically
            foreach (Reservation reservation in reservations)
            {
                var radioButton = new RadioButton(this.MatchingReservationsRadioGroup.Context);
                radioButton.Text = $"{reservation.EMail ?? reservation.ReservationCode} \n CheckIn:{reservation.CheckInDate.ToString("dd/MM/yyyy")} CheckOut: {reservation.CheckOutDate.ToString("dd/MM/yyyy")}";
                radioButton.Id = View.GenerateViewId();
                radioButton.Tag = reservation.ReservationCode;
                this.MatchingReservationsRadioGroup.AddView(radioButton);

                if (reservations.Count() == 1)
                    radioButton.Checked = true;
            }
        }

        private void ResetServicesResults()
        {
            ResetCheckOperations();
            ResetGetOperations();
        }

        private void ResetCheckOperations()
        {
            //Cancel any Check Operation
            this.CheckCurrentReservationsForRoomNumberCTS?.Cancel();
            this.CheckReservationsProgressBar.Visibility = ViewStates.Gone;

            //Empty the RadioGroup
            this.MatchingReservationsRadioGroup.RemoveAllViews();
        }

        private void ResetGetOperations()
        {
            //Cancel any Get Operation
            this.GetServicesForReservationCodeCTS?.Cancel();
            DisposeFirebaseListeners();

            this.GetServicesProgressBar.Visibility = ViewStates.Gone;

            //Empty the Recycler
            this.RequestedServicesRecycler.SetAdapter(new RequestedServicesAdapter(new List<IRequestModel>()));
            this.RequestedServicesRecycler.GetAdapter().NotifyDataSetChanged();

            //Clear the Dictionary
            requestedServicesByTypeDictionary.Clear();
        }

        private void GetServicesForReservation(string reservationCode)
        {
            //Clear any previous Results
            ResetGetOperations();

            //Show the Getting Services Reservation loader
            this.GetServicesProgressBar.Visibility = ViewStates.Visible;

            this.GetServicesForReservationCodeCTS = new CancellationTokenSource();

            //Hotel Services						
            GetRequestedServices<SunbedRequest>(reservationCode);
            GetRequestedServices<HotelShopRequest>(reservationCode);
            GetRequestedServices<EarlyCheckInRequest>(reservationCode);
            GetRequestedServices<LateCheckOutRequest>(reservationCode);
            GetRequestedServices<BaggageRequest>(reservationCode);
            GetRequestedServices<TransferRequest>(reservationCode);

            ////Room Services
            GetRequestedServices<ACOnDemandRequest>(reservationCode);
            GetRequestedServices<WineRequest>(reservationCode);
            GetRequestedServices<BreakfastRequest>(reservationCode);
            GetRequestedServices<DoNotDisturbRequest>(reservationCode);
            GetRequestedServices<MealRequest>(reservationCode);
            GetRequestedServices<AmenitiesRequest>(reservationCode);
        }

        public void DisposeSubscriptions()
        {
            this.CheckClickRegulator?.Dispose();
            this.CheckClickRegulator = null;
            this.MatchingReservationsRadioGroup.SetOnCheckedChangeListener(null);

            this.CheckButton.Click -= CheckButton_Click;

            DisposeFirebaseListeners();

            requestedServicesByTypeDictionary?.Clear();
        }

        protected override void OnStop()
        {
            DisposeSubscriptions();
            base.OnStop();
        }

        protected override void OnDestroy()
        {
            this.RequestedServicesRecycler?.GetAdapter()?.Dispose();
            this.RequestedServicesRecycler.SetAdapter(null);
            base.OnDestroy();
        }

        protected override void OnResume()
        {
            Init();
            base.OnResume();
        }

        private class MatchingReservationCheckChangedListener : Java.Lang.Object, RadioGroup.IOnCheckedChangeListener
        {
            private WeakReference<PaymentsMonitorActivity> weakActivity;

            public MatchingReservationCheckChangedListener(PaymentsMonitorActivity paymentsMonitorActivity)
            {
                this.weakActivity = new WeakReference<PaymentsMonitorActivity>(paymentsMonitorActivity);
            }

            public void OnCheckedChanged(RadioGroup group, int checkedId)
            {
                this.weakActivity.TryGetTarget(out PaymentsMonitorActivity activity);
                activity?.HandleMatchingReservationCheckChanged(checkedId);
            }
        }

        private async Task<Tuple<List<Reservation>, string>> CheckReservationsForRoomNumber(string roomNumber,CancellationTokenSource cts)
        {
            List<Reservation> reservations = null;
            string message = null;

            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

                string partnerToken = await SecureStorage.GetAsync("PartnerToken");
                httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);

                HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetCurrentReservationsForRoomNumberUrl(roomNumber),cts.Token);
                reservations = JsonConvert.DeserializeObject<List<Reservation>>(resultsResponse.Content.ReadAsStringAsync().Result, new JsonSerializerSettings { DateFormatString = "dd/MM/yyyy" });
            }
            catch (Exception ex)
            {
                //No internet connection
                if (ex.InnerException is Java.Net.UnknownHostException)
                {
                    message = this.GetString(Resource.String.no_internet_error);
                }
                else if(ex is TaskCanceledException || ex.InnerException is TaskCanceledException)
                {
                    message = "Operation Cancelled";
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

            return new Tuple<List<Reservation>, string>(reservations, message);
        }      

        private void GetRequestedServices<T>(string reservationCode) where T : IRequestModel
        {
            if (this.queriesListenersTypeDictionary == null)
                return;

            if (this.GetServicesForReservationCodeCTS.IsCancellationRequested)
                return;

            queriesListenersTypeDictionary.TryGetValue(typeof(T), out Tuple<Query, IValueEventListener> queryListenerTuple);

            if (queryListenerTuple?.Item2 != null)
            {
                queryListenerTuple?.Item1?.RemoveEventListener(queryListenerTuple.Item2);
                queryListenerTuple?.Item1?.Dispose();
            }

            queriesListenersTypeDictionary.TryRemove(typeof(T), out _);

            Query query = ServicesProvider.FirebaseClient.Instance
                    .GetReference(Utils.GetFirebaseCollectionName<T>())
                    .OrderByChild("ReservationCode").EqualTo(reservationCode);

            IValueEventListener listener = new FirebaseRequestEventListener(typeof(T), this);

            query.AddListenerForSingleValueEvent(listener);

            queriesListenersTypeDictionary.TryAdd(typeof(T), new Tuple<Query, IValueEventListener>(query, listener));
        }

        private void DisposeFirebaseListeners()
        {
            if (this.queriesListenersTypeDictionary == null)
                return;

            ICollection<Type> keys = queriesListenersTypeDictionary?.Keys;

            if (keys == null || !keys.Any())
                return;

            foreach (Type key in keys)
            {
                queriesListenersTypeDictionary.TryGetValue(key, out Tuple<Query, IValueEventListener> queriesListenersTuple);

                if (queriesListenersTuple?.Item2 != null)
                    queriesListenersTuple.Item1?.RemoveEventListener(queriesListenersTuple.Item2);
            }

            queriesListenersTypeDictionary?.Clear();
        }         
    }
}