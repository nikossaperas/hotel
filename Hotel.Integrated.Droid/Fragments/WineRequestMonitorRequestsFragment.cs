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
    public class WineRequestMonitorRequestsFragment : AbstractFragment
    {
        private RecyclerView WineRequestsItemsRecycler;
        private Query firebaseWineRequestsQuery;
        private IChildEventListener firebaseWineRequestsChildEventListener;
        private IValueEventListener firebaseCountWineRequestsEventListener;
        private DialogFragment WineRequestMonitorDialog;
        private TextView noItemsTextView;
        private ProgressBar WineRequestsProgress;
        private bool isInDetailsMode;
        private MarginItemDecoration itemDecoration;
        private FloatingActionButton detailsFab;
        private ISimpleAudioPlayer SimpleAudioPlayer;
        private long MonitorLoadTime;

        public WineRequestMonitorRequestsFragment()
        {
            // Required empty public constructor
            this.Arguments = new Bundle();
        }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.fragment_wine_requests_monitor_requests, container, false);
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

            this.WineRequestsItemsRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.wine_requests_monitor_recyclerView);
            this.WineRequestsProgress = this.View.FindViewById<ProgressBar>(Resource.Id.wine_requests_monitor_progress);
            this.noItemsTextView = this.View.FindViewById<TextView>(Resource.Id.wine_requests_monitor_no_items_text);
            this.detailsFab = this.View.FindViewById<FloatingActionButton>(Resource.Id.wine_requests_monitor_details_fab);

            if (this.WineRequestsItemsRecycler == null || this.WineRequestsProgress == null ||
                this.noItemsTextView == null || this.detailsFab == null)
                return;

            this.WineRequestsItemsRecycler.SetLayoutManager(new LinearLayoutManager(this.Activity, LinearLayoutManager.Vertical, false));

            if (this.itemDecoration != null)
                this.WineRequestsItemsRecycler.RemoveItemDecoration(this.itemDecoration);

            this.itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
            this.WineRequestsItemsRecycler.AddItemDecoration(itemDecoration);

            this.detailsFab.SetOnClickListener(new DetailsFabClickListener(this));
            this.detailsFab.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });

            //Show loader
            this.WineRequestsProgress.Visibility = ViewStates.Visible;

            this.WineRequestsItemsRecycler.SetAdapter(new WineRequestsMonitorItemsAdapter(new List<WineRequest>(), new WineRequestMonitorItemClickListener(this.WineRequestsItemsRecycler, this), this.isInDetailsMode));

            BindSubscriptions();
        }

        private void BindSubscriptions()
        {
            //Connect to Firebase and get the models!
            if (firebaseWineRequestsChildEventListener != null)
                firebaseWineRequestsQuery?.RemoveEventListener(firebaseWineRequestsChildEventListener);

            if (firebaseCountWineRequestsEventListener != null)
                firebaseWineRequestsQuery?.RemoveEventListener(firebaseCountWineRequestsEventListener);

            if (firebaseWineRequestsQuery == null)
                firebaseWineRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.Wine)).OrderByChild("RequestTime");

            firebaseWineRequestsChildEventListener = new FirebaseWineRequestChildEventListener(this);

            firebaseWineRequestsQuery.AddChildEventListener(firebaseWineRequestsChildEventListener);

            firebaseCountWineRequestsEventListener = new FirebaseWineRequestCountEventListener(this);

            firebaseWineRequestsQuery.AddListenerForSingleValueEvent(firebaseCountWineRequestsEventListener);
        }

        public void HandleWineRequestAdded(WineRequest addedItem)
        {
            if (this.WineRequestsItemsRecycler.GetAdapter() is WineRequestsMonitorItemsAdapter mealRequestsMonitorAdapter)
            {
                if (this.isInDetailsMode)
                {
                    mealRequestsMonitorAdapter.InsertModelItemOnTop(addedItem);

                    mealRequestsMonitorAdapter.NotifyItemInserted(0);

                    this.WineRequestsItemsRecycler.SmoothScrollToPosition(0);
                }
                else
                {
                    if (addedItem.Status == Enums.WineRequestStatus.Received)
                    {
                        mealRequestsMonitorAdapter.InsertModelItemOnTop(addedItem);

                        mealRequestsMonitorAdapter.NotifyItemInserted(0);

                        this.WineRequestsItemsRecycler.SmoothScrollToPosition(0);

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

        public void HandleWineRequestChanged(WineRequest updatedItem)
        {
            if (this.WineRequestsItemsRecycler.GetAdapter() is WineRequestsMonitorItemsAdapter mealRequestsMonitorAdapter)
            {
                WineRequest oldItem = mealRequestsMonitorAdapter.GetModel().FirstOrDefault(m => m.Key == updatedItem.Key);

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
                            if (updatedItem.Status == Enums.WineRequestStatus.Accepted ||
                                updatedItem.Status == Enums.WineRequestStatus.Declined ||
                                updatedItem.Status == Enums.WineRequestStatus.UserCanceled ||
                                updatedItem.Status == Enums.WineRequestStatus.SystemCanceled)
                            {
                                mealRequestsMonitorAdapter.RemoveModelItem(oldItemIndex);
                                mealRequestsMonitorAdapter.NotifyItemRemoved(oldItemIndex);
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

        public void HandleWineRequestRemoved(string removedItemKey)
        {
            if (this.WineRequestsItemsRecycler.GetAdapter() is WineRequestsMonitorItemsAdapter WineRequestsMonitorAdapter)
            {
                WineRequest oldItem = WineRequestsMonitorAdapter.GetModel().FirstOrDefault(m => m.Key == removedItemKey);

                if (oldItem != null)
                {
                    int oldItemIndex = WineRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
                    WineRequestsMonitorAdapter.RemoveModelItem(oldItemIndex);
                    WineRequestsMonitorAdapter.NotifyItemRemoved(oldItemIndex);
                }
                //Update UI if no items!
                if (WineRequestsMonitorAdapter.GetModel().Count == 0)
                {
                    //Show no items msg
                    this.noItemsTextView.Visibility = ViewStates.Visible;
                }
            }
        }

        public void HandleCountWineRequests(List<WineRequest> models)
        {
            int modelsCount = default(int);

            if (this.isInDetailsMode)
            {
                modelsCount = models.Count;
            }
            else
            {
                modelsCount = models.Count(model => model.Status == Enums.WineRequestStatus.Received);
            }

            if (modelsCount == 0)
            {
                //Hide the loader				
                this.WineRequestsProgress.Visibility = ViewStates.Gone;

                //Show no items msg
                this.noItemsTextView.Visibility = ViewStates.Visible;
            }
            else
            {
                //Hide the loader
                this.WineRequestsProgress.Visibility = ViewStates.Gone;

                //Hide no items msg
                this.noItemsTextView.Visibility = ViewStates.Gone;
            }
        }

        public void HandleButtonAClick(string keyItemClicked, Enums.WineRequestStatus currentStatus)
        {
            if (currentStatus == Enums.WineRequestStatus.Received)
            {
                //Decline clicked
                Task.Run(async () =>
                {
                    Tuple<string, bool> result = await UpdateWineRequestStatus(keyItemClicked, Enums.WineRequestStatus.Declined);
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        HandleButtonClickResponse(result.Item1, result.Item2);
                    });
                });
            }
        }

        public void HandleButtonClickResponse(string key, bool failed)
        {
            if (!this.IsAdded)
                return;

            WineRequestsMonitorItemsAdapter adapter = this.WineRequestsItemsRecycler.GetAdapter() as WineRequestsMonitorItemsAdapter;
            if (adapter == null)
                return;

            if (failed)
            {
                WineRequest WineRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
                if (WineRequestModelItem != null)
                {
                    int itemIndex = adapter.GetModel().IndexOf(WineRequestModelItem);

                    if (itemIndex == -1)
                        return;

                    if (this.WineRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is WineRequestsMonitorItemViewHolder holder)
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
                WineRequest WineRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
                if (WineRequestModelItem != null)
                {
                    int itemIndex = adapter.GetModel().IndexOf(WineRequestModelItem);

                    if (itemIndex == -1)
                        return;

                    if (this.WineRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is WineRequestsMonitorItemViewHolder holder)
                    {
                        holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
                        holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
                    }
                }
            }
        }

        public void HandleButtonBClick(string key, Enums.WineRequestStatus currentStatus)
        {
            Enums.WineRequestStatus? newStatus = null;
            if (currentStatus == Enums.WineRequestStatus.Received)
            {
                //Accept Clicked
                newStatus = Enums.WineRequestStatus.Accepted;
            }

            if (newStatus != null)
            {
                Task.Run(async () =>
                {
                    Tuple<string, bool> result = await UpdateWineRequestStatus(key, (Enums.WineRequestStatus)newStatus);
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        HandleButtonClickResponse(result.Item1, result.Item2);
                    });
                });
            }
            else
            {
                WineRequestsMonitorItemsAdapter adapter = this.WineRequestsItemsRecycler.GetAdapter() as WineRequestsMonitorItemsAdapter;
                if (adapter == null)
                    return;

                WineRequest WineRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
                if (WineRequestModelItem != null)
                {
                    int itemIndex = adapter.GetModel().IndexOf(WineRequestModelItem);

                    if (itemIndex == -1)
                        return;

                    if (this.WineRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is WineRequestsMonitorItemViewHolder holder)
                    {
                        holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
                        holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
                    }
                }
            }
        }

        public void HandleButtonViewClick(string keyItemClicked)
        {
            WineRequestsMonitorItemsAdapter mealRequestsMonitorAdapter = this.WineRequestsItemsRecycler.GetAdapter() as WineRequestsMonitorItemsAdapter;
            WineRequest modelItem = mealRequestsMonitorAdapter?.GetModel()?.FirstOrDefault(m => m.Key == keyItemClicked);
            if (modelItem != null)
            {
                this.WineRequestMonitorDialog?.Dismiss();
                this.WineRequestMonitorDialog = new WineRequestDetailsDialogFragment(modelItem);
                this.WineRequestMonitorDialog.Show(this.Activity.SupportFragmentManager, "basket_dialog");
            }
        }

        public void DisposeSubscriptions()
        {
            if (firebaseWineRequestsChildEventListener != null)
            {
                firebaseWineRequestsQuery?.RemoveEventListener(firebaseWineRequestsChildEventListener);
            }

            firebaseWineRequestsChildEventListener = null;

            if (firebaseCountWineRequestsEventListener != null)
            {
                firebaseWineRequestsQuery?.RemoveEventListener(firebaseCountWineRequestsEventListener);
            }

            firebaseCountWineRequestsEventListener = null;

            firebaseWineRequestsQuery = null;

            this.WineRequestMonitorDialog?.Dismiss();
            this.WineRequestMonitorDialog = null;

            this.WineRequestsItemsRecycler?.GetAdapter()?.Dispose();
            this.WineRequestsItemsRecycler?.SetLayoutManager(null);
            this.WineRequestsItemsRecycler?.SetAdapter(null);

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

        private class FirebaseWineRequestChildEventListener : Java.Lang.Object, IChildEventListener
        {
            private WeakReference<WineRequestMonitorRequestsFragment> weakWineRequestsMonitorFragment;

            public FirebaseWineRequestChildEventListener(WineRequestMonitorRequestsFragment fragment)
            {
                this.weakWineRequestsMonitorFragment = new WeakReference<WineRequestMonitorRequestsFragment>(fragment);
            }

            public void OnCancelled(DatabaseError error)
            {

            }

            public void OnChildAdded(DataSnapshot snapshot, string previousChildName)
            {
                this.weakWineRequestsMonitorFragment.TryGetTarget(out WineRequestMonitorRequestsFragment WineRequestsMonitorFragment);
                if (WineRequestsMonitorFragment != null && snapshot?.Value != null)
                {
                    HashMap hashMap = snapshot.Child("BasketItems").Value.JavaCast<HashMap>();
                    Dictionary<string, WineRequestBasketItem> basketItems = new Dictionary<string, WineRequestBasketItem>();
                    foreach (object hashMapKey in hashMap.KeySet())
                    {
                        if (hashMapKey != null)
                        {
                            string key = hashMapKey.ToString();
                            Object basketItemObject = hashMap.Get(key);
                            HashMap basketItemHashMap = basketItemObject.JavaCast<HashMap>();
                            WineRequestBasketItem basketItem = new WineRequestBasketItem
                            {
                                Title = basketItemHashMap.Get("Title").ToString(),
                                Id = basketItemHashMap.Get("Id").ToString(),
                                Quantity = int.Parse(basketItemHashMap.Get("Quantity").ToString()),
                                Price = basketItemHashMap.Get("Price").ToString()
                            };

                            basketItems.Add(hashMapKey.ToString(), basketItem);
                        }
                    }

                    WineRequest WineRequest = WineRequestModelsFactory.FromSnapshot(snapshot);
                    WineRequest.BasketItems = basketItems;

                    WineRequestsMonitorFragment.HandleWineRequestAdded(WineRequest);
                }
            }

            public void OnChildChanged(DataSnapshot snapshot, string previousChildName)
            {
                this.weakWineRequestsMonitorFragment.TryGetTarget(out WineRequestMonitorRequestsFragment WineRequestsMonitorFragment);
                if (WineRequestsMonitorFragment != null && snapshot?.Value != null)
                {
                    HashMap hashMap = snapshot.Child("BasketItems").Value.JavaCast<HashMap>();
                    Dictionary<string, WineRequestBasketItem> basketItems = new Dictionary<string, WineRequestBasketItem>();
                    foreach (object hashMapKey in hashMap.KeySet())
                    {
                        if (hashMapKey != null)
                        {
                            string key = hashMapKey.ToString();
                            Object basketItemObject = hashMap.Get(key);
                            HashMap basketItemHashMap = basketItemObject.JavaCast<HashMap>();
                            WineRequestBasketItem basketItem = new WineRequestBasketItem
                            {
                                Title = basketItemHashMap.Get("Title").ToString(),
                                Id = basketItemHashMap.Get("Id").ToString(),
                                Quantity = int.Parse(basketItemHashMap.Get("Quantity").ToString())
                            };
                            basketItems.Add(hashMapKey.ToString(), basketItem);
                        }
                    }

                    WineRequest WineRequest = WineRequestModelsFactory.FromSnapshot(snapshot);

                    WineRequest.BasketItems = basketItems;

                    WineRequestsMonitorFragment.HandleWineRequestChanged(WineRequest);
                }
            }

            public void OnChildMoved(DataSnapshot snapshot, string previousChildName)
            {

            }

            public void OnChildRemoved(DataSnapshot snapshot)
            {
                this.weakWineRequestsMonitorFragment.TryGetTarget(out WineRequestMonitorRequestsFragment WineRequestsMonitorFragment);
                if (WineRequestsMonitorFragment != null && snapshot?.Value != null)
                {
                    string key = snapshot.Key;
                    WineRequestsMonitorFragment.HandleWineRequestRemoved(key);
                }
            }
        }

        private class FirebaseWineRequestCountEventListener : Object, IValueEventListener
        {
            private WeakReference<WineRequestMonitorRequestsFragment> weekWineRequestMonitorRequestsFragment;

            public FirebaseWineRequestCountEventListener(WineRequestMonitorRequestsFragment fragment)
            {
                this.weekWineRequestMonitorRequestsFragment = new WeakReference<WineRequestMonitorRequestsFragment>(fragment);
            }

            public void OnCancelled(DatabaseError error)
            {

            }

            public void OnDataChange(DataSnapshot snapshot)
            {
                this.weekWineRequestMonitorRequestsFragment.TryGetTarget(out WineRequestMonitorRequestsFragment fragment);
                if (fragment != null)
                {
                    List<WineRequest> WineRequestModels = new List<WineRequest>();
                    if (snapshot?.Value != null)
                    {
                        foreach (DataSnapshot childSnapshot in snapshot.Children.ToEnumerable())
                        {
                            string status = childSnapshot.Child("Status").Value.ToString();
                            WineRequest model = WineRequestModelsFactory.FromStatusAndKey(status, childSnapshot.Key);
                            WineRequestModels.Add(model);
                        }
                    }
                    fragment.HandleCountWineRequests(WineRequestModels);
                }
            }
        }

        private class DetailsFabClickListener : Object, View.IOnClickListener
        {
            private WeakReference<WineRequestMonitorRequestsFragment> weakFragment;

            public DetailsFabClickListener(WineRequestMonitorRequestsFragment fragment)
            {
                this.weakFragment = new WeakReference<WineRequestMonitorRequestsFragment>(fragment);
            }

            public void OnClick(View v)
            {
                this.weakFragment.TryGetTarget(out WineRequestMonitorRequestsFragment fragment);
                fragment?.HandleDetailsClick();
            }
        }

        private async Task<Tuple<string, bool>> UpdateWineRequestStatus(string updateItemkey, Enums.WineRequestStatus newStatus)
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

                HttpResponseMessage response = await httpClient.GetAsync(Urls.GetWineRequestStatusUpdateUrl(updateItemkey, ((int)newStatus).ToString(), installationId)); ;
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
}