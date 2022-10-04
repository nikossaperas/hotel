using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Firebase.Database;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;
using Plugin.SimpleAudioPlayer;
using System.IO;
using AndroidX.RecyclerView.Widget;
using Framework.Common;
using Framework.Models;
using Google.Android.Material.FloatingActionButton;
using Google.Android.Material.Snackbar;
using Hotel.Integrated.Droid.Adapters;
using Hotel.Integrated.Droid.CustomViews;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.ViewHolders;
using Framework.Helpers;
using Hotel.Integrated.Droid.Services;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
    [Activity(Label = "Basic Service Requests Monitor", ParentActivity = typeof(AdministrationActivity), WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class BasicServiceRequestMonitorActivity : AbstractActivity
    {
        private string serviceName;
        private Enums.RoomServices? roomServices;
        private Enums.HotelServices? hotelServices;
        private RecyclerView basicServiceRequestsItemsRecycler;
        private Query firebaseBasicServiceRequestsQuery;
        private IChildEventListener firebaseBasicServiceRequestsChildEventListener;
        private IValueEventListener firebaseCountBasicServiceRequestsEventListener;
        private AndroidX.Fragment.App.DialogFragment basicServiceRequestMonitorDialog;
        private TextView noItemsTextView;
        private ProgressBar basicServiceRequestsProgress;
        private bool isInDetailsMode;
        private MarginItemDecoration itemDecoration;
        private FloatingActionButton DetailsFab { get; set; }
        private ISimpleAudioPlayer simpleAudioPlayer;
        private long monitorLoadTime;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_basic_service_request_monitor);

            //Keep Screen on
            Window?.AddFlags(WindowManagerFlags.KeepScreenOn);

            if (this.SupportActionBar != null)
            {
                this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
                this.SupportActionBar.SetDisplayShowHomeEnabled(true);
            }
        }

        private void Init()
        {
            try
            {
                monitorLoadTime = DroidUtils.GetCurrentUnixTimeInMilliseconds();

                if (simpleAudioPlayer == null)
                {
                    simpleAudioPlayer = CrossSimpleAudioPlayer.CreateSimpleAudioPlayer();
                    Stream beepStream = GetType().Assembly.GetManifestResourceStream("Hotel.Integrated.Droid.Resources.beep.mp3");
                    simpleAudioPlayer.Load(beepStream);
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }

            this.serviceName = this.Intent?.GetStringExtra("ServiceName");

            if (string.IsNullOrEmpty(this.serviceName))
                Finish();

            if (Enum.TryParse(typeof(Enums.RoomServices), this.serviceName, out object roomServices))
                this.roomServices = (Enums.RoomServices)roomServices;

            if (Enum.TryParse(typeof(Enums.HotelServices), this.serviceName, out object hotelServices))
                this.hotelServices = (Enums.HotelServices)hotelServices;

            SetPageTitle();

            this.basicServiceRequestsItemsRecycler = this.FindViewById<RecyclerView>(Resource.Id.basic_service_requests_monitor_recyclerView);
            this.DetailsFab = this.FindViewById<FloatingActionButton>(Resource.Id.basic_service_requests_monitor_details_fab);

            if (this.basicServiceRequestsItemsRecycler == null || this.DetailsFab == null)
                return;

            this.basicServiceRequestsItemsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

            if (this.itemDecoration != null)
                this.basicServiceRequestsItemsRecycler.RemoveItemDecoration(this.itemDecoration);

            this.itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
            this.basicServiceRequestsItemsRecycler.AddItemDecoration(itemDecoration);

            this.basicServiceRequestsProgress = this.FindViewById<ProgressBar>(Resource.Id.basic_service_requests_monitor_progress);
            this.noItemsTextView = this.FindViewById<TextView>(Resource.Id.basic_service_requests_monitor_no_items_text);

            this.DetailsFab.SetOnClickListener(new DetailsFabClickListener(this));
            this.DetailsFab.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });

            //Show loader
            this.basicServiceRequestsProgress.Visibility = ViewStates.Visible;

            this.basicServiceRequestsItemsRecycler.SetAdapter(new BasicServiceRequestsMonitorItemsAdapter(new List<BasicServiceRequest>(), new BasicServiceRequestMonitorItemClickListener(this.basicServiceRequestsItemsRecycler, this), this.isInDetailsMode, this.serviceName));

            //Connect to Firebase and get the models!
            if (firebaseBasicServiceRequestsChildEventListener != null)
            {
                firebaseBasicServiceRequestsQuery?.RemoveEventListener(firebaseBasicServiceRequestsChildEventListener);
            }

            if (firebaseCountBasicServiceRequestsEventListener != null)
            {
                firebaseBasicServiceRequestsQuery?.RemoveEventListener(firebaseCountBasicServiceRequestsEventListener);
            }

            if (firebaseBasicServiceRequestsQuery == null)
            {
                //TODO: Set the Query based on the Mode - On Details Mode you get everything on non details mode you get items with specific statuses
                firebaseBasicServiceRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(this.serviceName)).OrderByChild("RequestTime");
            }

            firebaseBasicServiceRequestsChildEventListener = new FirebaseBasicServiceRequestChildEventListener(this);

            firebaseBasicServiceRequestsQuery.AddChildEventListener(firebaseBasicServiceRequestsChildEventListener);

            firebaseCountBasicServiceRequestsEventListener = new FirebaseBasicServiceRequestCountEventListener(this);

            firebaseBasicServiceRequestsQuery.AddListenerForSingleValueEvent(firebaseCountBasicServiceRequestsEventListener);
        }

        private void SetPageTitle()
        {
            if (this.SupportActionBar == null)
                return;

            string pageTitle = string.Empty;
            if (this.roomServices != null)
            {
                pageTitle = DroidUtils.GetRoomServicePageTitle((Enums.RoomServices)this.roomServices);
            }
            else if (this.hotelServices != null)
            {
                pageTitle = DroidUtils.GetHotelServicePageTitle((Enums.HotelServices)this.hotelServices);
            }

            this.SupportActionBar.TitleFormatted = UIHelper.GetSpannableWithFontForString(this, pageTitle);
        }

        private void DisposeSubscriptions()
        {
            if (firebaseBasicServiceRequestsChildEventListener != null)
            {
                firebaseBasicServiceRequestsQuery?.RemoveEventListener(firebaseBasicServiceRequestsChildEventListener);
            }

            firebaseBasicServiceRequestsChildEventListener = null;

            if (firebaseCountBasicServiceRequestsEventListener != null)
            {
                firebaseBasicServiceRequestsQuery?.RemoveEventListener(firebaseCountBasicServiceRequestsEventListener);
            }

            firebaseCountBasicServiceRequestsEventListener = null;

            firebaseBasicServiceRequestsQuery = null;

            this.basicServiceRequestMonitorDialog?.Dismiss();
            this.basicServiceRequestMonitorDialog = null;

            this.basicServiceRequestsItemsRecycler?.GetAdapter()?.Dispose();
            this.basicServiceRequestsItemsRecycler?.SetLayoutManager(null);
            this.basicServiceRequestsItemsRecycler?.SetAdapter(null);

            this.simpleAudioPlayer?.Dispose();
            this.simpleAudioPlayer = null;

        }

        protected override void OnSaveInstanceState(Bundle outState)
        {
            SaveCurrentMode();
            base.OnSaveInstanceState(outState);
        }

        private void SaveCurrentMode()
        {
            Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
            existingExtras.PutString("ServiceName", this.serviceName);
            this.Intent?.PutExtras(existingExtras);
        }

        protected override void OnResume()
        {
            Init();
            base.OnResume();
        }

        protected override void OnStop()
        {
            DisposeSubscriptions();
            base.OnStop();
        }

        public void HandleDetailsClick()
        {
            this.isInDetailsMode = !this.isInDetailsMode;

            DisposeSubscriptions();

            Init();

            this.DetailsFab.BackgroundTintList = this.isInDetailsMode ?
                new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen }) :
                new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });
        }

        public void HandleCountBasicServiceRequests(List<BasicServiceRequest> models)
        {
            int modelsCount = this.isInDetailsMode ? models.Count : models.Count(model => model.Status == Enums.BasicServiceRequestsStatus.Received || model.Status == Enums.BasicServiceRequestsStatus.Keep);

            if (modelsCount == 0)
            {
                //Hide the loader				
                this.basicServiceRequestsProgress.Visibility = ViewStates.Gone;

                //Show no items msg
                this.noItemsTextView.Visibility = ViewStates.Visible;
            }
            else
            {
                //Hide the loader
                this.basicServiceRequestsProgress.Visibility = ViewStates.Gone;

                //Hide no items msg
                this.noItemsTextView.Visibility = ViewStates.Gone;
            }
        }

        public void HandleBasicServiceRequestAdded(BasicServiceRequest addedItem)
        {
            if (this.basicServiceRequestsItemsRecycler.GetAdapter() is BasicServiceRequestsMonitorItemsAdapter basicServiceRequestsMonitorAdapter)
            {
                if (this.isInDetailsMode)
                {
                    basicServiceRequestsMonitorAdapter.InsertModelItemOnTop(addedItem);

                    basicServiceRequestsMonitorAdapter.NotifyItemInserted(0);

                    this.basicServiceRequestsItemsRecycler.SmoothScrollToPosition(0);
                }
                else
                {
                    //When a request is added normally will have only Received Status
                    if (addedItem.Status == Enums.BasicServiceRequestsStatus.Received || addedItem.Status == Enums.BasicServiceRequestsStatus.Keep)
                    {
                        basicServiceRequestsMonitorAdapter.InsertModelItemOnTop(addedItem);

                        basicServiceRequestsMonitorAdapter.NotifyItemInserted(0);

                        this.basicServiceRequestsItemsRecycler.SmoothScrollToPosition(0);

                        if (addedItem.RequestTime > monitorLoadTime)
                        {
                            simpleAudioPlayer?.Play();
                        }
                    }
                }

                //Update UI if no items!
                if (basicServiceRequestsMonitorAdapter.GetModel().Count > 0)
                {
                    //Hide no items msg
                    this.noItemsTextView.Visibility = ViewStates.Gone;
                }
            }
        }

        public void HandleBasicServiceRequestChanged(BasicServiceRequest updatedItem)
        {
            if (this.basicServiceRequestsItemsRecycler.GetAdapter() is BasicServiceRequestsMonitorItemsAdapter basicServiceRequestsMonitorAdapter)
            {
                BasicServiceRequest oldItem = basicServiceRequestsMonitorAdapter.GetModel().FirstOrDefault(m => m.Key == updatedItem.Key);

                if (this.isInDetailsMode)
                {
                    int oldItemIndex = basicServiceRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
                    if (oldItemIndex != -1)
                    {
                        basicServiceRequestsMonitorAdapter.UpdateModelItem(oldItemIndex, updatedItem);
                        basicServiceRequestsMonitorAdapter.NotifyItemChanged(oldItemIndex);
                    }
                }
                else
                {
                    if (oldItem != null && oldItem.Status != updatedItem.Status)
                    {
                        int oldItemIndex = basicServiceRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
                        if (oldItemIndex != -1)
                        {
                            if (updatedItem.Status == Enums.BasicServiceRequestsStatus.Accepted ||
                                updatedItem.Status == Enums.BasicServiceRequestsStatus.Declined ||
                                updatedItem.Status == Enums.BasicServiceRequestsStatus.UserCanceled ||
                                updatedItem.Status == Enums.BasicServiceRequestsStatus.SystemCanceled)
                            {
                                basicServiceRequestsMonitorAdapter.RemoveModelItem(oldItemIndex);
                                basicServiceRequestsMonitorAdapter.NotifyItemRemoved(oldItemIndex);
                            }
                            else if (updatedItem.Status == Enums.BasicServiceRequestsStatus.Keep)
                            {
                                basicServiceRequestsMonitorAdapter.UpdateModelItem(oldItemIndex, updatedItem);
                                basicServiceRequestsMonitorAdapter.NotifyItemChanged(oldItemIndex);
                            }
                        }
                    }
                }

                //Update UI if no items!
                if (basicServiceRequestsMonitorAdapter.GetModel().Count == 0)
                {
                    //Show no items msg
                    this.noItemsTextView.Visibility = ViewStates.Visible;
                }
            }
        }

        public void HandleBasicServiceRequestRemoved(string removedItemKey)
        {
            if (this.basicServiceRequestsItemsRecycler.GetAdapter() is BasicServiceRequestsMonitorItemsAdapter basicServiceRequestsMonitorAdapter)
            {
                BasicServiceRequest oldItem = basicServiceRequestsMonitorAdapter.GetModel().FirstOrDefault(m => m.Key == removedItemKey);

                if (oldItem != null)
                {
                    int oldItemIndex = basicServiceRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
                    basicServiceRequestsMonitorAdapter.RemoveModelItem(oldItemIndex);
                    basicServiceRequestsMonitorAdapter.NotifyItemRemoved(oldItemIndex);
                }
                //Update UI if no items!
                if (basicServiceRequestsMonitorAdapter.GetModel().Count == 0)
                {
                    //Show no items msg
                    this.noItemsTextView.Visibility = ViewStates.Visible;
                }
            }
        }

        public void HandleButtonAClick(string keyItemClicked, Enums.BasicServiceRequestsStatus currentStatus)
        {
            if (currentStatus == Enums.BasicServiceRequestsStatus.Received || currentStatus == Enums.BasicServiceRequestsStatus.Keep)
            {
                //Decline clicked
                Task.Run(async () => {
                    Tuple<string, bool> result = await UpdateBasicServiceRequestStatus(this.serviceName, keyItemClicked, Enums.BasicServiceRequestsStatus.Declined);
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        HandleButtonClickResponse(result.Item1,result.Item2);
                    });
                });
            }
        }

        public void HandleButtonBClick(string key, Enums.BasicServiceRequestsStatus currentStatus)
        {
            Enums.BasicServiceRequestsStatus? newStatus = null;
            if (currentStatus == Enums.BasicServiceRequestsStatus.Received || currentStatus == Enums.BasicServiceRequestsStatus.Keep)
            {
                //Accept Clicked
                newStatus = Enums.BasicServiceRequestsStatus.Accepted;
            }

            if (newStatus != null)
            {
                Task.Run(async () => {
                    Tuple<string, bool> result = await UpdateBasicServiceRequestStatus(this.serviceName, key, (Enums.BasicServiceRequestsStatus)newStatus);
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        HandleButtonClickResponse(result.Item1, result.Item2);
                    });
                });                
            }
            else
            {
                BasicServiceRequestsMonitorItemsAdapter adapter = this.basicServiceRequestsItemsRecycler.GetAdapter() as BasicServiceRequestsMonitorItemsAdapter;
                if (adapter == null)
                    return;

                BasicServiceRequest basicServiceRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
                if (basicServiceRequestModelItem != null)
                {
                    int itemIndex = adapter.GetModel().IndexOf(basicServiceRequestModelItem);

                    if (itemIndex == -1)
                        return;

                    adapter.NotifyItemChanged(itemIndex);

                    if (this.basicServiceRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is
                        BasicServiceRequestsMonitorItemViewHolder holder)
                    {
                        holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
                        holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
                    }
                }
            }
        }

        public void HandleButtonCClick(string key)
        {
            Enums.BasicServiceRequestsStatus newStatus = Enums.BasicServiceRequestsStatus.SystemCanceled;

            Task.Run(async () => {
                Tuple<string, bool> result = await UpdateBasicServiceRequestStatus(this.serviceName, key, newStatus);
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    HandleButtonClickResponse(result.Item1, result.Item2);
                });
            });            
        }

        public void HandleButtonClickResponse(string key, bool failed)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            BasicServiceRequestsMonitorItemsAdapter adapter = this.basicServiceRequestsItemsRecycler.GetAdapter() as BasicServiceRequestsMonitorItemsAdapter;

            if (adapter == null)
                return;

            if (failed)
            {
                BasicServiceRequest basicServiceRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
                if (basicServiceRequestModelItem != null)
                {
                    int itemIndex = adapter.GetModel().IndexOf(basicServiceRequestModelItem);
                    if (this.basicServiceRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is BasicServiceRequestsMonitorItemViewHolder holder)
                    {
                        holder.ButtonA.Enabled = true;
                        holder.ButtonB.Enabled = true;
                        holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
                        holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
                        UIHelper.ShowSnackBar(this, this.GetString(Resource.String.general_error), Snackbar.LengthLong);
                    }
                }
            }
            else
            {
                BasicServiceRequest basicServiceRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
                if (basicServiceRequestModelItem != null)
                {
                    int itemIndex = adapter.GetModel().IndexOf(basicServiceRequestModelItem);

                    if (itemIndex == -1)
                        return;

                    if (this.basicServiceRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is
                        BasicServiceRequestsMonitorItemViewHolder holder)
                    {
                        holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
                        holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
                    }
                }
            }
        }

        public void HandleButtonViewClick(string keyItemClicked)
        {
            BasicServiceRequestsMonitorItemsAdapter basicServiceRequestsMonitorAdapter = this.basicServiceRequestsItemsRecycler.GetAdapter() as BasicServiceRequestsMonitorItemsAdapter;
            BasicServiceRequest modelItem = basicServiceRequestsMonitorAdapter?.GetModel()?.FirstOrDefault(m => m.Key == keyItemClicked);
            if (modelItem != null)
            {
                this.basicServiceRequestMonitorDialog?.Dismiss();
                this.basicServiceRequestMonitorDialog = new BasicServiceDialogFragment(modelItem);
                this.basicServiceRequestMonitorDialog.Show(this.SupportFragmentManager, "basic_service_dialog");
            }
        }

        private class FirebaseBasicServiceRequestChildEventListener : Java.Lang.Object, IChildEventListener
        {
            private WeakReference<BasicServiceRequestMonitorActivity> weekBasicServiceRequestMonitorActivity;


            public FirebaseBasicServiceRequestChildEventListener(BasicServiceRequestMonitorActivity activity)
            {
                this.weekBasicServiceRequestMonitorActivity = new WeakReference<BasicServiceRequestMonitorActivity>(activity);
            }

            public void OnCancelled(DatabaseError error)
            {

            }

            public void OnChildAdded(DataSnapshot snapshot, string previousChildName)
            {
                this.weekBasicServiceRequestMonitorActivity.TryGetTarget(out BasicServiceRequestMonitorActivity basicServiceRequestMonitorActivity);
                if (basicServiceRequestMonitorActivity != null && snapshot?.Value != null)
                {
                    long requestTime = long.Parse(snapshot.Child("RequestTime").Value.ToString());
                    string status = int.Parse(snapshot.Child("Status").Value.ToString()).ToString();
                    string id = snapshot.Child("Id").Value.ToString();
                    string installationId = snapshot.Child("InstallationId").Value.ToString();
                    string actionData = snapshot.Child("ActionData").Value.ToString();
                    string roomNumber = snapshot.Child("RoomNumber").Value.ToString();
                    string reservationCode = snapshot.Child("ReservationCode").Value.ToString();

                    BasicServiceRequest basicServiceRequest = BasicServiceRequest.Factory.FromFirebaseObject(status, snapshot.Key);

                    basicServiceRequest.Key = snapshot.Key;
                    basicServiceRequest.Id = id;
                    basicServiceRequest.InstallationId = installationId;
                    basicServiceRequest.RequestTime = requestTime;
                    basicServiceRequest.ReservationCode = reservationCode;
                    basicServiceRequest.ActionData = actionData;
                    basicServiceRequest.RoomNumber = roomNumber;

                    basicServiceRequestMonitorActivity.HandleBasicServiceRequestAdded(basicServiceRequest);
                }
            }

            public void OnChildChanged(DataSnapshot snapshot, string previousChildName)
            {
                this.weekBasicServiceRequestMonitorActivity.TryGetTarget(out BasicServiceRequestMonitorActivity basicServiceRequestMonitorActivity);
                if (basicServiceRequestMonitorActivity != null && snapshot?.Value != null)
                {
                    long requestTime = long.Parse(snapshot.Child("RequestTime").Value.ToString());
                    string status = int.Parse(snapshot.Child("Status").Value.ToString()).ToString();
                    string id = snapshot.Child("Id").Value.ToString();
                    string installationId = snapshot.Child("InstallationId").Value.ToString();
                    string actionData = snapshot.Child("ActionData").Value.ToString();
                    string roomNumber = snapshot.Child("RoomNumber").Value.ToString();
                    string reservationCode = snapshot.Child("ReservationCode").Value.ToString();

                    BasicServiceRequest basicServiceRequest = BasicServiceRequest.Factory.FromFirebaseObject(status, snapshot.Key);

                    basicServiceRequest.Key = snapshot.Key;
                    basicServiceRequest.Id = id;
                    basicServiceRequest.InstallationId = installationId;
                    basicServiceRequest.RequestTime = requestTime;
                    basicServiceRequest.ReservationCode = reservationCode;
                    basicServiceRequest.ActionData = actionData;
                    basicServiceRequest.RoomNumber = roomNumber;

                    basicServiceRequestMonitorActivity.HandleBasicServiceRequestChanged(basicServiceRequest);
                }
            }

            public void OnChildMoved(DataSnapshot snapshot, string previousChildName)
            {

            }

            public void OnChildRemoved(DataSnapshot snapshot)
            {
                this.weekBasicServiceRequestMonitorActivity.TryGetTarget(out BasicServiceRequestMonitorActivity basicServiceRequestMonitorActivity);
                if (basicServiceRequestMonitorActivity != null && snapshot?.Value != null)
                {
                    string key = snapshot.Key;
                    basicServiceRequestMonitorActivity.HandleBasicServiceRequestRemoved(key);
                }
            }
        }

        private class FirebaseBasicServiceRequestCountEventListener : Java.Lang.Object, IValueEventListener
        {
            private WeakReference<BasicServiceRequestMonitorActivity> weakBasicServiceRequestMonitorActivity;

            public FirebaseBasicServiceRequestCountEventListener(BasicServiceRequestMonitorActivity activity)
            {
                this.weakBasicServiceRequestMonitorActivity = new WeakReference<BasicServiceRequestMonitorActivity>(activity);
            }

            public void OnCancelled(DatabaseError error)
            {

            }

            public void OnDataChange(DataSnapshot snapshot)
            {
                this.weakBasicServiceRequestMonitorActivity.TryGetTarget(out BasicServiceRequestMonitorActivity activity);
                if (activity != null)
                {
                    List<BasicServiceRequest> basicRequestModels = new List<BasicServiceRequest>();
                    if (snapshot?.Value != null)
                    {
                        foreach (DataSnapshot childSnapshot in snapshot.Children.ToEnumerable())
                        {
                            string status = childSnapshot.Child("Status").Value.ToString();
                            BasicServiceRequest model = BasicServiceRequest.Factory.FromFirebaseObject(status, childSnapshot.Key);
                            basicRequestModels.Add(model);
                        }
                    }
                    activity.HandleCountBasicServiceRequests(basicRequestModels);
                }
            }
        }

        private class DetailsFabClickListener : Java.Lang.Object, View.IOnClickListener
        {
            private WeakReference<BasicServiceRequestMonitorActivity> weakActivity;

            public DetailsFabClickListener(BasicServiceRequestMonitorActivity activity)
            {
                this.weakActivity = new WeakReference<BasicServiceRequestMonitorActivity>(activity);
            }

            public void OnClick(View v)
            {
                this.weakActivity.TryGetTarget(out BasicServiceRequestMonitorActivity activity);
                activity?.HandleDetailsClick();
            }
        }

        private async Task<Tuple<string, bool>> UpdateBasicServiceRequestStatus(string serviceName, string updateItemkey, Enums.BasicServiceRequestsStatus newStatus)
        {
            bool resultResponse = false;

            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

                string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
                httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);

                string installationId = HotelApplication.Instance.InstallationId;

                HttpResponseMessage response = await httpClient.GetAsync(Urls.GetBasicServiceStatusUpdateUrl(Utils.GetServiceType(Utils.GetCollectionName(serviceName)), updateItemkey, ((int)newStatus).ToString(), installationId)); ;
                resultResponse = response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
            finally
            {
                httpClient?.Dispose();
            }

            return new Tuple<string, bool>(updateItemkey, !resultResponse);
        }      
    }

    public class BasicServiceRequestMonitorItemClickListener
    {
        private WeakReference<RecyclerView> weakBasicServiceRequestsMonitorRecycler;
        private WeakReference<BasicServiceRequestMonitorActivity> weakActivity;

        public BasicServiceRequestMonitorItemClickListener(RecyclerView recycler, BasicServiceRequestMonitorActivity activity)
        {
            this.weakBasicServiceRequestsMonitorRecycler = new WeakReference<RecyclerView>(recycler);
            this.weakActivity = new WeakReference<BasicServiceRequestMonitorActivity>(activity);
        }

        public void OnClick(View senderView, View itemView)
        {
            this.weakBasicServiceRequestsMonitorRecycler.TryGetTarget(out RecyclerView recycler);
            this.weakActivity.TryGetTarget(out BasicServiceRequestMonitorActivity activity);

            if (recycler != null && activity != null)
            {
                int itemPosition = recycler.GetChildAdapterPosition(itemView);
                BasicServiceRequestsMonitorItemsAdapter adapter = recycler.GetAdapter() as BasicServiceRequestsMonitorItemsAdapter;
                BasicServiceRequestsMonitorItemViewHolder holder = recycler.FindViewHolderForAdapterPosition(itemPosition) as BasicServiceRequestsMonitorItemViewHolder;

                if (adapter != null && holder != null)
                {
                    BasicServiceRequest mealRequestModelItem = adapter.GetModel().ElementAt(itemPosition);

                    //View Image Clicked
                    if (senderView.Id == Resource.Id.basic_service_request_monitor_item_image)
                    {
                        activity.HandleButtonViewClick(mealRequestModelItem.Key);
                    }
                    //Button A Clicked
                    else if (senderView.Id == Resource.Id.basic_service_request_monitor_item_button_A)
                    {
                        holder.ButtonA.Enabled = false;
                        holder.ButtonB.Enabled = false;
                        holder.ButtonC.Enabled = false;
                        holder.ProgressBarForButtonA.Visibility = ViewStates.Visible;
                        activity.HandleButtonAClick(mealRequestModelItem.Key, mealRequestModelItem.Status);
                    }
                    //Button B Clicked
                    else if (senderView.Id == Resource.Id.basic_service_request_monitor_item_button_B)
                    {
                        holder.ButtonA.Enabled = false;
                        holder.ButtonB.Enabled = false;
                        holder.ButtonC.Enabled = false;
                        holder.ProgressBarForButtonB.Visibility = ViewStates.Visible;
                        activity.HandleButtonBClick(mealRequestModelItem.Key, mealRequestModelItem.Status);
                    }
                    //Button C Clicked
                    else if (senderView.Id == Resource.Id.basic_service_request_monitor_item_button_C)
                    {
                        holder.ButtonA.Enabled = false;
                        holder.ButtonB.Enabled = false;
                        holder.ButtonC.Enabled = false;
                        holder.ProgressBarForButtonC.Visibility = ViewStates.Visible;
                        activity.HandleButtonCClick(mealRequestModelItem.Key);
                    }
                }
            }
        }
    }
}
