using System;
using System.Collections.Generic;
using System.Linq;
using Android.OS;
using Android.Views;
using Android.Widget;
using System.Net.Http;
using System.Threading.Tasks;
using Android.Runtime;
using Firebase.Database;
using Java.Util;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;
using Plugin.SimpleAudioPlayer;
using System.IO;
using AndroidX.Fragment.App;
using AndroidX.RecyclerView.Widget;
using Framework.Common;
using Framework.Models;
using Google.Android.Material.FloatingActionButton;
using Google.Android.Material.Snackbar;
using Hotel.Integrated.Droid.Adapters;
using Hotel.Integrated.Droid.CustomViews;
using Hotel.Integrated.Droid.Factories;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.ViewHolders;
using Object = Java.Lang.Object;
using Framework.Helpers;
using Hotel.Integrated.Droid.Listeners;
using Hotel.Integrated.Droid.Services;
using Resource = Hotel.Integrated.Droid.Resource;
using DialogFragment = AndroidX.Fragment.App.DialogFragment;

namespace Hotel.Integrated.Droid.Fragments
{
    public class BreakfastRequestMonitorRequestsFragment : AbstractFragment
    {
        private RecyclerView breakfastRequestsItemsRecycler;
        private Query firebaseBreakfastRequestsQuery;
        private IChildEventListener firebaseBreakfastRequestsChildEventListener;
        private IValueEventListener firebaseCountBreakfastRequestsEventListener;
        private DialogFragment breakfastRequestMonitorDialog;
        private TextView noItemsTextView;
        private ProgressBar breakfastRequestsProgress;
        private bool isInDetailsMode;
        private MarginItemDecoration itemDecoration;
        private FloatingActionButton detailsFab;
        private ISimpleAudioPlayer SimpleAudioPlayer;
        private long MonitorLoadTime;

        public BreakfastRequestMonitorRequestsFragment()
        {
            // Required empty public constructor
            this.Arguments = new Bundle();
        }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.fragment_breakfast_requests_monitor_requests, container, false);
        }

        public void HandleDetailsClick()
        {
            this.isInDetailsMode = !this.isInDetailsMode;

            DisposeSubscriptions();

            Init();

            this.detailsFab.BackgroundTintList = this.isInDetailsMode ?
                new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen }) :
                new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });
        }

        public void Init()
        {
            try
            {
                MonitorLoadTime = DroidUtils.GetCurrentUnixTimeInMilliseconds();

                if (SimpleAudioPlayer == null)
                {
                    SimpleAudioPlayer = CrossSimpleAudioPlayer.CreateSimpleAudioPlayer();
                    Stream beepStream = GetType().Assembly.GetManifestResourceStream("Hotel.Integrated.Droid.Resources.beep.mp3");
                    SimpleAudioPlayer.Load(beepStream);
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }

            this.breakfastRequestsItemsRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.breakfast_requests_monitor_recyclerView);
            this.breakfastRequestsProgress = this.View.FindViewById<ProgressBar>(Resource.Id.breakfast_requests_monitor_progress);
            this.noItemsTextView = this.View.FindViewById<TextView>(Resource.Id.breakfast_requests_monitor_no_items_text);
            this.detailsFab = this.View.FindViewById<FloatingActionButton>(Resource.Id.breakfast_requests_monitor_details_fab);

            if (this.breakfastRequestsItemsRecycler == null || this.breakfastRequestsProgress == null ||
                this.noItemsTextView == null || this.detailsFab == null)
                return;

            this.breakfastRequestsItemsRecycler.SetLayoutManager(new LinearLayoutManager(this.Activity, LinearLayoutManager.Vertical, false));

            if (this.itemDecoration != null)
                this.breakfastRequestsItemsRecycler.RemoveItemDecoration(this.itemDecoration);

            this.itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
            this.breakfastRequestsItemsRecycler.AddItemDecoration(itemDecoration);

            this.detailsFab.SetOnClickListener(new DetailsFabClickListener(this));
            this.detailsFab.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });

            //Show loader
            this.breakfastRequestsProgress.Visibility = ViewStates.Visible;

            this.breakfastRequestsItemsRecycler.SetAdapter(new BreakfastRequestsMonitorItemsAdapter(new List<BreakfastRequest>(), new BreakfastRequestMonitorItemClickListener(this.breakfastRequestsItemsRecycler, this), this.isInDetailsMode));

            BindSubscriptions();
        }

        public void HandleBreakfastRequestAdded(BreakfastRequest addedItem)
        {
            if (this.breakfastRequestsItemsRecycler.GetAdapter() is BreakfastRequestsMonitorItemsAdapter mealRequestsMonitorAdapter)
            {
                if (this.isInDetailsMode)
                {
                    mealRequestsMonitorAdapter.InsertModelItemOnTop(addedItem);

                    mealRequestsMonitorAdapter.NotifyItemInserted(0);

                    this.breakfastRequestsItemsRecycler.SmoothScrollToPosition(0);
                }
                else
                {
                    if (addedItem.Status == Enums.BasicServiceRequestsStatus.Received || addedItem.Status == Enums.BasicServiceRequestsStatus.Keep)
                    {
                        mealRequestsMonitorAdapter.InsertModelItemOnTop(addedItem);

                        mealRequestsMonitorAdapter.NotifyItemInserted(0);

                        this.breakfastRequestsItemsRecycler.SmoothScrollToPosition(0);

                        if (addedItem.RequestTime > MonitorLoadTime)
                        {
                            SimpleAudioPlayer?.Play();
                        }
                    }
                }

                //Update UI if no items!
                if (mealRequestsMonitorAdapter.GetModel().Count > 0)
                {
                    //Hide no items msg
                    this.noItemsTextView.Visibility = ViewStates.Gone;
                }
            }
        }

        public void HandleBreakfastRequestChanged(BreakfastRequest updatedItem)
        {
            if (this.breakfastRequestsItemsRecycler.GetAdapter() is BreakfastRequestsMonitorItemsAdapter mealRequestsMonitorAdapter)
            {
                BreakfastRequest oldItem = mealRequestsMonitorAdapter.GetModel().FirstOrDefault(m => m.Key == updatedItem.Key);

                if (this.isInDetailsMode)
                {
                    int oldItemIndex = mealRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
                    if (oldItemIndex != -1)
                    {
                        mealRequestsMonitorAdapter.NotifyItemChanged((int)oldItemIndex);
                    }
                }
                else
                {
                    if (oldItem != null && oldItem.Status != updatedItem.Status)
                    {
                        int oldItemIndex = mealRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
                        if (oldItemIndex != -1)
                        {
                            if (updatedItem.Status == Enums.BasicServiceRequestsStatus.Accepted ||
                                updatedItem.Status == Enums.BasicServiceRequestsStatus.Declined ||
                                updatedItem.Status == Enums.BasicServiceRequestsStatus.UserCanceled ||
                                updatedItem.Status == Enums.BasicServiceRequestsStatus.SystemCanceled)
                            {
                                mealRequestsMonitorAdapter.RemoveModelItem(oldItemIndex);
                                mealRequestsMonitorAdapter.NotifyItemRemoved(oldItemIndex);
                            }
                            else if (updatedItem.Status == Enums.BasicServiceRequestsStatus.Keep)
                            {
                                mealRequestsMonitorAdapter.UpdateModelItem(oldItemIndex, updatedItem);
                                mealRequestsMonitorAdapter.NotifyItemChanged(oldItemIndex);
                            }
                        }
                    }
                }

                //Update UI if no items!
                if (mealRequestsMonitorAdapter.GetModel().Count == 0)
                {
                    //Show no items msg
                    this.noItemsTextView.Visibility = ViewStates.Visible;
                }
            }
        }

        public void HandleBreakfastRequestRemoved(string removedItemKey)
        {
            if (this.breakfastRequestsItemsRecycler.GetAdapter() is BreakfastRequestsMonitorItemsAdapter breakfastRequestsMonitorAdapter)
            {
                BreakfastRequest oldItem = breakfastRequestsMonitorAdapter.GetModel().FirstOrDefault(m => m.Key == removedItemKey);

                if (oldItem != null)
                {
                    int oldItemIndex = breakfastRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
                    breakfastRequestsMonitorAdapter.RemoveModelItem(oldItemIndex);
                    breakfastRequestsMonitorAdapter.NotifyItemRemoved(oldItemIndex);
                }
                //Update UI if no items!
                if (breakfastRequestsMonitorAdapter.GetModel().Count == 0)
                {
                    //Show no items msg
                    this.noItemsTextView.Visibility = ViewStates.Visible;
                }
            }
        }

        public void HandleCountBreakfastRequests(List<BreakfastRequest> models)
        {
            int modelsCount = default(int);

            if (this.isInDetailsMode)
            {
                modelsCount = models.Count;
            }
            else
            {
                modelsCount = models.Count(model => model.Status == Enums.BasicServiceRequestsStatus.Received || model.Status == Enums.BasicServiceRequestsStatus.Keep);
            }

            if (modelsCount == 0)
            {
                //Hide the loader				
                this.breakfastRequestsProgress.Visibility = ViewStates.Gone;

                //Show no items msg
                this.noItemsTextView.Visibility = ViewStates.Visible;
            }
            else
            {
                //Hide the loader
                this.breakfastRequestsProgress.Visibility = ViewStates.Gone;

                //Hide no items msg
                this.noItemsTextView.Visibility = ViewStates.Gone;
            }
        }

        public void HandleButtonAClick(string keyItemClicked, Enums.BasicServiceRequestsStatus currentStatus)
        {
            if (currentStatus == Enums.BasicServiceRequestsStatus.Received || currentStatus == Enums.BasicServiceRequestsStatus.Keep)
            {
                //Decline clicked
                Task.Run(async () => {
                    Tuple<string, bool> result = await UpdateBreakfastRequestStatus(keyItemClicked, Enums.BasicServiceRequestsStatus.Declined);
                    await MainThread.InvokeOnMainThreadAsync(() => { HandleButtonClickResponse(result.Item1,result.Item2); });
                });              
            }
        }

        public void HandleButtonClickResponse(string key, bool failed)
        {
            if (!this.IsAdded)
                return;

            BreakfastRequestsMonitorItemsAdapter adapter = this.breakfastRequestsItemsRecycler.GetAdapter() as BreakfastRequestsMonitorItemsAdapter;
            if (adapter == null)
                return;

            if (failed)
            {
                BreakfastRequest breakfastRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
                if (breakfastRequestModelItem != null)
                {
                    int itemIndex = adapter.GetModel().IndexOf(breakfastRequestModelItem);

                    if (itemIndex == -1)
                        return;

                    if (this.breakfastRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is BreakfastRequestsMonitorItemViewHolder holder)
                    {
                        holder.ButtonA.Enabled = true;
                        holder.ButtonB.Enabled = true;
                        holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
                        holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
                        UIHelper.ShowSnackBar(this.Activity, GetString(Resource.String.general_error), Snackbar.LengthLong);
                    }
                }
            }
            else
            {
                BreakfastRequest breakfastRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
                if (breakfastRequestModelItem != null)
                {
                    int itemIndex = adapter.GetModel().IndexOf(breakfastRequestModelItem);

                    if (itemIndex == -1)
                        return;

                    if (this.breakfastRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is BreakfastRequestsMonitorItemViewHolder holder)
                    {
                        holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
                        holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
                    }
                }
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
                    Tuple<string, bool> result = await UpdateBreakfastRequestStatus(key, (Enums.BasicServiceRequestsStatus)newStatus);
                    await MainThread.InvokeOnMainThreadAsync(() => { HandleButtonClickResponse(result.Item1, result.Item2); });
                });
            }
            else
            {
                BreakfastRequestsMonitorItemsAdapter adapter = this.breakfastRequestsItemsRecycler.GetAdapter() as BreakfastRequestsMonitorItemsAdapter;
                if (adapter == null)
                    return;

                BreakfastRequest breakfastRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
                if (breakfastRequestModelItem != null)
                {
                    int itemIndex = adapter.GetModel().IndexOf(breakfastRequestModelItem);

                    if (itemIndex == -1)
                        return;

                    if (this.breakfastRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is BreakfastRequestsMonitorItemViewHolder holder)
                    {
                        holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
                        holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
                    }
                }
            }
        }

        public void HandleButtonViewClick(string keyItemClicked)
        {
            BreakfastRequestsMonitorItemsAdapter mealRequestsMonitorAdapter = this.breakfastRequestsItemsRecycler.GetAdapter() as BreakfastRequestsMonitorItemsAdapter;
            BreakfastRequest modelItem = mealRequestsMonitorAdapter?.GetModel()?.FirstOrDefault(m => m.Key == keyItemClicked);
            if (modelItem != null)
            {
                this.breakfastRequestMonitorDialog?.Dismiss();
                this.breakfastRequestMonitorDialog = new BreakfastRequestDetailsDialogFragment(modelItem);
                this.breakfastRequestMonitorDialog.Show(this.Activity.SupportFragmentManager, "basket_dialog");
            }
        }

        private void BindSubscriptions()
        {
            //Connect to Firebase and get the models!
            if (firebaseBreakfastRequestsChildEventListener != null)
                firebaseBreakfastRequestsQuery?.RemoveEventListener(firebaseBreakfastRequestsChildEventListener);


            if (firebaseCountBreakfastRequestsEventListener != null)
                firebaseBreakfastRequestsQuery?.RemoveEventListener(firebaseCountBreakfastRequestsEventListener);

            if (firebaseBreakfastRequestsQuery == null)
                firebaseBreakfastRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.Breakfast)).OrderByChild("RequestTime");

            firebaseBreakfastRequestsChildEventListener = new FirebaseBreakfastRequestChildEventListener(this);

            firebaseBreakfastRequestsQuery.AddChildEventListener(firebaseBreakfastRequestsChildEventListener);

            firebaseCountBreakfastRequestsEventListener = new FirebaseBreakfastRequestCountEventListener(this);

            firebaseBreakfastRequestsQuery.AddListenerForSingleValueEvent(firebaseCountBreakfastRequestsEventListener);
        }

        public void DisposeSubscriptions()
        {
            if (firebaseBreakfastRequestsChildEventListener != null)
            {
                firebaseBreakfastRequestsQuery?.RemoveEventListener(firebaseBreakfastRequestsChildEventListener);
            }

            firebaseBreakfastRequestsChildEventListener = null;

            if (firebaseCountBreakfastRequestsEventListener != null)
            {
                firebaseBreakfastRequestsQuery?.RemoveEventListener(firebaseCountBreakfastRequestsEventListener);
            }

            firebaseCountBreakfastRequestsEventListener = null;

            firebaseBreakfastRequestsQuery = null;

            this.breakfastRequestMonitorDialog?.Dismiss();
            this.breakfastRequestMonitorDialog = null;

            this.breakfastRequestsItemsRecycler?.GetAdapter()?.Dispose();
            this.breakfastRequestsItemsRecycler?.SetLayoutManager(null);
            this.breakfastRequestsItemsRecycler?.SetAdapter(null);

            this.SimpleAudioPlayer?.Dispose();
            this.SimpleAudioPlayer = null;
        }

        public override void OnResume()
        {
            Init();
            base.OnResume();
        }

        public override void OnStop()
        {
            DisposeSubscriptions();
            base.OnStop();
        }

        private class FirebaseBreakfastRequestChildEventListener : Java.Lang.Object, IChildEventListener
        {
            private WeakReference<BreakfastRequestMonitorRequestsFragment> weakBreakfastRequestsMonitorFragment;

            public FirebaseBreakfastRequestChildEventListener(BreakfastRequestMonitorRequestsFragment fragment)
            {
                this.weakBreakfastRequestsMonitorFragment = new WeakReference<BreakfastRequestMonitorRequestsFragment>(fragment);
            }

            public void OnCancelled(DatabaseError error)
            {

            }

            public void OnChildAdded(DataSnapshot snapshot, string previousChildName)
            {
                this.weakBreakfastRequestsMonitorFragment.TryGetTarget(out BreakfastRequestMonitorRequestsFragment breakfastRequestsMonitorFragment);
                if (breakfastRequestsMonitorFragment != null && snapshot?.Value != null)
                {
                    HashMap hashMap = snapshot.Child("BasketItems").Value.JavaCast<HashMap>();
                    Dictionary<string, BreakfastRequestBasketItem> basketItems = new Dictionary<string, BreakfastRequestBasketItem>();
                    foreach (object hashMapKey in hashMap.KeySet())
                    {
                        if (hashMapKey != null)
                        {
                            string key = hashMapKey.ToString();
                            Object basketItemObject = hashMap.Get(key);
                            HashMap basketItemHashMap = basketItemObject.JavaCast<HashMap>();
                            BreakfastRequestBasketItem basketItem = new BreakfastRequestBasketItem
                            {
                                Title = basketItemHashMap.Get("Title").ToString(),
                                Id = basketItemHashMap.Get("Id").ToString(),
                                Quantity = int.Parse(basketItemHashMap.Get("Quantity").ToString())
                            };

                            basketItems.Add(hashMapKey.ToString(), basketItem);
                        }
                    }

                    BreakfastRequest breakfastRequest = BreakfastRequestModelFactory.FromSnapshot(snapshot);
                    breakfastRequest.BasketItems = basketItems;

                    breakfastRequestsMonitorFragment.HandleBreakfastRequestAdded(breakfastRequest);
                }
            }

            public void OnChildChanged(DataSnapshot snapshot, string previousChildName)
            {
                this.weakBreakfastRequestsMonitorFragment.TryGetTarget(out BreakfastRequestMonitorRequestsFragment breakfastRequestsMonitorFragment);
                if (breakfastRequestsMonitorFragment != null && snapshot?.Value != null)
                {
                    HashMap hashMap = snapshot.Child("BasketItems").Value.JavaCast<HashMap>();
                    Dictionary<string, BreakfastRequestBasketItem> basketItems = new Dictionary<string, BreakfastRequestBasketItem>();
                    foreach (object hashMapKey in hashMap.KeySet())
                    {
                        if (hashMapKey != null)
                        {
                            string key = hashMapKey.ToString();
                            Object basketItemObject = hashMap.Get(key);
                            HashMap basketItemHashMap = basketItemObject.JavaCast<HashMap>();
                            BreakfastRequestBasketItem basketItem = new BreakfastRequestBasketItem
                            {
                                Title = basketItemHashMap.Get("Title").ToString(),
                                Id = basketItemHashMap.Get("Id").ToString(),
                                Quantity = int.Parse(basketItemHashMap.Get("Quantity").ToString())
                            };
                            basketItems.Add(hashMapKey.ToString(), basketItem);
                        }
                    }

                    BreakfastRequest breakfastRequest = BreakfastRequestModelFactory.FromSnapshot(snapshot);

                    breakfastRequest.BasketItems = basketItems;

                    breakfastRequestsMonitorFragment.HandleBreakfastRequestChanged(breakfastRequest);
                }
            }

            public void OnChildMoved(DataSnapshot snapshot, string previousChildName)
            {

            }

            public void OnChildRemoved(DataSnapshot snapshot)
            {
                this.weakBreakfastRequestsMonitorFragment.TryGetTarget(out BreakfastRequestMonitorRequestsFragment breakfastRequestsMonitorFragment);
                if (breakfastRequestsMonitorFragment != null && snapshot?.Value != null)
                {
                    string key = snapshot.Key;
                    breakfastRequestsMonitorFragment.HandleBreakfastRequestRemoved(key);
                }
            }
        }

        private class FirebaseBreakfastRequestCountEventListener : Object, IValueEventListener
        {
            private WeakReference<BreakfastRequestMonitorRequestsFragment> weekBreakfastRequestMonitorRequestsFragment;

            public FirebaseBreakfastRequestCountEventListener(BreakfastRequestMonitorRequestsFragment fragment)
            {
                this.weekBreakfastRequestMonitorRequestsFragment = new WeakReference<BreakfastRequestMonitorRequestsFragment>(fragment);
            }

            public void OnCancelled(DatabaseError error)
            {

            }

            public void OnDataChange(DataSnapshot snapshot)
            {
                this.weekBreakfastRequestMonitorRequestsFragment.TryGetTarget(out BreakfastRequestMonitorRequestsFragment fragment);
                if (fragment != null)
                {
                    List<BreakfastRequest> breakfastRequestModels = new List<BreakfastRequest>();
                    if (snapshot?.Value != null)
                    {
                        foreach (DataSnapshot childSnapshot in snapshot.Children.ToEnumerable())
                        {
                            string status = childSnapshot.Child("Status").Value.ToString();
                            BreakfastRequest model = BreakfastRequestModelFactory.FromStatusAndKey(status, childSnapshot.Key);
                            breakfastRequestModels.Add(model);
                        }
                    }
                    fragment.HandleCountBreakfastRequests(breakfastRequestModels);
                }
            }
        }

        private class DetailsFabClickListener : Object, View.IOnClickListener
        {
            private WeakReference<BreakfastRequestMonitorRequestsFragment> weakFragment;

            public DetailsFabClickListener(BreakfastRequestMonitorRequestsFragment fragment)
            {
                this.weakFragment = new WeakReference<BreakfastRequestMonitorRequestsFragment>(fragment);
            }

            public void OnClick(View v)
            {
                this.weakFragment.TryGetTarget(out BreakfastRequestMonitorRequestsFragment fragment);
                fragment?.HandleDetailsClick();
            }
        }

        private async Task<Tuple<string, bool>> UpdateBreakfastRequestStatus(string updateItemkey, Enums.BasicServiceRequestsStatus newStatus)
        {
            bool resultResponse = false;

            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

                string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
                httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);

                string installationId = HotelApplication.Instance.InstallationId;

                HttpResponseMessage response = await httpClient.GetAsync(Urls.GetBreakfastRequestStatusUpdateUrl(updateItemkey, ((int)newStatus).ToString(), installationId)); ;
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

            return new Tuple<string, bool>(updateItemkey,!resultResponse);
        }       
    }
}