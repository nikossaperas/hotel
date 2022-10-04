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
    public class MealRequestMonitorRequestsFragment : AbstractFragment
    {
        private RecyclerView mealRequestsItemsRecycler;
        private Query firebaseMealRequestsQuery;
        private IChildEventListener firebaseMealRequestsChildEventListener;
        private IValueEventListener firebaseCountMealRequestsEventListener;
        private DialogFragment mealRequestMonitorDialog;
        private TextView noItemsTextView;
        private ProgressBar mealRequestsProgress;
        private bool isInDetailsMode;
        private MarginItemDecoration itemDecoration;
        private FloatingActionButton detailsFab;
        private ISimpleAudioPlayer SimpleAudioPlayer;
        private long MonitorLoadTime;

        public MealRequestMonitorRequestsFragment()
        {
            // Required empty public constructor
            this.Arguments = new Bundle();
        }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.fragment_meal_requests_monitor_requests, container, false);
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

            this.mealRequestsItemsRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.meal_requests_monitor_recyclerView);
            this.mealRequestsProgress = this.View.FindViewById<ProgressBar>(Resource.Id.meal_requests_monitor_progress);
            this.noItemsTextView = this.View.FindViewById<TextView>(Resource.Id.meal_requests_monitor_no_items_text);
            this.detailsFab = this.View.FindViewById<FloatingActionButton>(Resource.Id.meal_requests_monitor_details_fab);

            if (this.mealRequestsItemsRecycler == null || this.mealRequestsProgress == null ||
                this.noItemsTextView == null || this.detailsFab == null)
                return;

            this.mealRequestsItemsRecycler.SetLayoutManager(new LinearLayoutManager(this.Activity, LinearLayoutManager.Vertical, false));

            if (this.itemDecoration != null)
                this.mealRequestsItemsRecycler.RemoveItemDecoration(this.itemDecoration);

            this.itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
            this.mealRequestsItemsRecycler.AddItemDecoration(itemDecoration);

            this.detailsFab.SetOnClickListener(new DetailsFabClickListener(this));
            this.detailsFab.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });

            //Show loader
            this.mealRequestsProgress.Visibility = ViewStates.Visible;

            this.mealRequestsItemsRecycler.SetAdapter(new MealRequestsMonitorItemsAdapter(new List<MealRequest>(), new MealRequestMonitorItemClickListener(this.mealRequestsItemsRecycler, this), this.isInDetailsMode));

            BindSubscriptions();
        }

        public void HandleMealRequestAdded(MealRequest addedItem)
        {
            if (this.mealRequestsItemsRecycler.GetAdapter() is MealRequestsMonitorItemsAdapter mealRequestsMonitorAdapter)
            {
                if (this.isInDetailsMode)
                {
                    mealRequestsMonitorAdapter.InsertModelItemOnTop(addedItem);

                    mealRequestsMonitorAdapter.NotifyItemInserted(0);

                    this.mealRequestsItemsRecycler.SmoothScrollToPosition(0);
                }
                else
                {
                    if (addedItem.Status == Enums.MealRequestStatus.Received ||
                        addedItem.Status == Enums.MealRequestStatus.Accepted ||
                        addedItem.Status == Enums.MealRequestStatus.Paid)
                    {
                        mealRequestsMonitorAdapter.InsertModelItemOnTop(addedItem);

                        mealRequestsMonitorAdapter.NotifyItemInserted(0);

                        this.mealRequestsItemsRecycler.SmoothScrollToPosition(0);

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

        public void HandleMealRequestChanged(MealRequest updatedItem)
        {
            if (this.mealRequestsItemsRecycler.GetAdapter() is MealRequestsMonitorItemsAdapter mealRequestsMonitorAdapter)
            {
                MealRequest oldItem = mealRequestsMonitorAdapter.GetModel().FirstOrDefault(m => m.Key == updatedItem.Key);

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
                            if (updatedItem.Status == Enums.MealRequestStatus.Completed ||
                                updatedItem.Status == Enums.MealRequestStatus.Declined ||
                                updatedItem.Status == Enums.MealRequestStatus.PaymentFailed ||
                                updatedItem.Status == Enums.MealRequestStatus.Pending ||
                                updatedItem.Status == Enums.MealRequestStatus.Unknown ||
                                updatedItem.Status == Enums.MealRequestStatus.UserCanceled ||
                                updatedItem.Status == Enums.MealRequestStatus.PartnerCanceled)
                            {
                                mealRequestsMonitorAdapter.RemoveModelItem(oldItemIndex);
                                mealRequestsMonitorAdapter.NotifyItemRemoved(oldItemIndex);
                            }
                            else if (updatedItem.Status == Enums.MealRequestStatus.Accepted ||
                                     updatedItem.Status == Enums.MealRequestStatus.Paid)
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

        public void HandleMealRequestRemoved(string removedItemKey)
        {
            if (this.mealRequestsItemsRecycler.GetAdapter() is MealRequestsMonitorItemsAdapter mealRequestsMonitorAdapter)
            {
                MealRequest oldItem = mealRequestsMonitorAdapter.GetModel().FirstOrDefault(m => m.Key == removedItemKey);

                if (oldItem != null)
                {
                    int oldItemIndex = mealRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
                    mealRequestsMonitorAdapter.RemoveModelItem(oldItemIndex);
                    mealRequestsMonitorAdapter.NotifyItemRemoved(oldItemIndex);
                }
                //Update UI if no items!
                if (mealRequestsMonitorAdapter.GetModel().Count == 0)
                {
                    //Show no items msg
                    this.noItemsTextView.Visibility = ViewStates.Visible;
                }
            }
        }

        public void HandleCountMealRequests(List<MealRequest> models)
        {
            int modelsCount = default(int);

            if (this.isInDetailsMode)
            {
                modelsCount = models.Count;
            }
            else
            {
                modelsCount = models.Count(model =>
                    model.Status == Enums.MealRequestStatus.Received ||
                    model.Status == Enums.MealRequestStatus.Accepted ||
                    model.Status == Enums.MealRequestStatus.Paid);
            }

            if (modelsCount == 0)
            {
                //Hide the loader				
                this.mealRequestsProgress.Visibility = ViewStates.Gone;

                //Show no items msg
                this.noItemsTextView.Visibility = ViewStates.Visible;
            }
            else
            {
                //Hide the loader
                this.mealRequestsProgress.Visibility = ViewStates.Gone;

                //Hide no items msg
                this.noItemsTextView.Visibility = ViewStates.Gone;
            }
        }

        public void HandleButtonAClick(string keyItemClicked, Enums.MealRequestStatus currentStatus)
        {
            if (currentStatus == Enums.MealRequestStatus.Received)
            {
                //Decline clicked
                Task.Run(async () =>
                {
                    Tuple<string, bool> result = await UpdateMealRequestStatus(keyItemClicked, Enums.MealRequestStatus.Declined);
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

            MealRequestsMonitorItemsAdapter adapter = this.mealRequestsItemsRecycler.GetAdapter() as MealRequestsMonitorItemsAdapter;
            if (adapter == null)
                return;

            if (failed)
            {
                MealRequest mealRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
                if (mealRequestModelItem != null)
                {
                    int itemIndex = adapter.GetModel().IndexOf(mealRequestModelItem);

                    if (itemIndex == -1)
                        return;

                    if (this.mealRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is MealRequestsMonitorItemViewHolder holder)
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
                MealRequest mealRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
                if (mealRequestModelItem != null)
                {
                    int itemIndex = adapter.GetModel().IndexOf(mealRequestModelItem);

                    if (itemIndex == -1)
                        return;

                    if (this.mealRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is
                        MealRequestsMonitorItemViewHolder holder)
                    {
                        holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
                        holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
                    }
                }
            }
        }

        public void HandleButtonBClick(string key, Enums.MealRequestStatus currentStatus)
        {
            Enums.MealRequestStatus? newStatus = null;
            if (currentStatus == Enums.MealRequestStatus.Received)
            {
                //Accept Clicked
                newStatus = Enums.MealRequestStatus.Accepted;
            }
            else if (currentStatus == Enums.MealRequestStatus.Paid)
            {
                newStatus = Enums.MealRequestStatus.Completed;
            }

            if (newStatus != null)
            {
                Task.Run(async () =>
                {
                    Tuple<string, bool> result = await UpdateMealRequestStatus(key, (Enums.MealRequestStatus)newStatus);
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        HandleButtonClickResponse(result.Item1, result.Item2);
                    });
                });
            }
            else
            {
                MealRequestsMonitorItemsAdapter adapter = this.mealRequestsItemsRecycler.GetAdapter() as MealRequestsMonitorItemsAdapter;
                if (adapter == null)
                    return;

                MealRequest mealRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
                if (mealRequestModelItem != null)
                {
                    int itemIndex = adapter.GetModel().IndexOf(mealRequestModelItem);

                    if (itemIndex == -1)
                        return;

                    if (this.mealRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is
                        MealRequestsMonitorItemViewHolder holder)
                    {
                        holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
                        holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
                    }
                }
            }
        }

        public void HandleButtonViewClick(string keyItemClicked)
        {
            MealRequestsMonitorItemsAdapter mealRequestsMonitorAdapter = this.mealRequestsItemsRecycler.GetAdapter() as MealRequestsMonitorItemsAdapter;
            MealRequest modelItem = mealRequestsMonitorAdapter?.GetModel()?.FirstOrDefault(m => m.Key == keyItemClicked);
            if (modelItem != null)
            {
                this.mealRequestMonitorDialog?.Dismiss();
                this.mealRequestMonitorDialog = new MealRequestDetailsDialogFragment(modelItem);
                this.mealRequestMonitorDialog.Show(this.Activity.SupportFragmentManager, "basket_dialog");
            }
        }

        private void BindSubscriptions()
        {
            if (firebaseMealRequestsChildEventListener != null)
                firebaseMealRequestsQuery?.RemoveEventListener(firebaseMealRequestsChildEventListener);

            if (firebaseCountMealRequestsEventListener != null)
                firebaseMealRequestsQuery?.RemoveEventListener(firebaseCountMealRequestsEventListener);

            if (firebaseMealRequestsQuery == null)
                firebaseMealRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.Meal)).OrderByChild("RequestTime");

            firebaseMealRequestsChildEventListener = new FirebaseMealRequestChildEventListener(this);

            firebaseMealRequestsQuery.AddChildEventListener(firebaseMealRequestsChildEventListener);

            firebaseCountMealRequestsEventListener = new FirebaseMealRequestCountEventListener(this);

            firebaseMealRequestsQuery.AddListenerForSingleValueEvent(firebaseCountMealRequestsEventListener);
        }

        public void DisposeSubscriptions()
        {
            if (firebaseMealRequestsChildEventListener != null)
                firebaseMealRequestsQuery?.RemoveEventListener(firebaseMealRequestsChildEventListener);

            firebaseMealRequestsChildEventListener = null;


            if (firebaseCountMealRequestsEventListener != null)
                firebaseMealRequestsQuery?.RemoveEventListener(firebaseCountMealRequestsEventListener);

            firebaseCountMealRequestsEventListener = null;

            firebaseMealRequestsQuery = null;

            this.mealRequestMonitorDialog?.Dismiss();
            this.mealRequestMonitorDialog = null;

            this.mealRequestsItemsRecycler?.GetAdapter()?.Dispose();
            this.mealRequestsItemsRecycler?.SetLayoutManager(null);
            this.mealRequestsItemsRecycler?.SetAdapter(null);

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

        private class FirebaseMealRequestChildEventListener : Java.Lang.Object, IChildEventListener
        {
            private WeakReference<MealRequestMonitorRequestsFragment> weekMealRequestsMonitorFragment;

            public FirebaseMealRequestChildEventListener(MealRequestMonitorRequestsFragment fragment)
            {
                this.weekMealRequestsMonitorFragment = new WeakReference<MealRequestMonitorRequestsFragment>(fragment);
            }

            public void OnCancelled(DatabaseError error)
            {

            }

            public void OnChildAdded(DataSnapshot snapshot, string previousChildName)
            {
                this.weekMealRequestsMonitorFragment.TryGetTarget(out MealRequestMonitorRequestsFragment mealRequestsMonitorFragment);
                if (mealRequestsMonitorFragment != null && snapshot?.Value != null)
                {
                    HashMap hashMap = snapshot.Child("BasketItems").Value.JavaCast<HashMap>();
                    Dictionary<string, MealRequestBasketItem> basketItems = new Dictionary<string, MealRequestBasketItem>();
                    foreach (object hashMapKey in hashMap.KeySet())
                    {
                        if (hashMapKey != null)
                        {
                            string key = hashMapKey.ToString();
                            Object basketItemObject = hashMap.Get(key);
                            HashMap basketItemHashMap = basketItemObject.JavaCast<HashMap>();
                            MealRequestBasketItem basketItem = new MealRequestBasketItem
                            {
                                Title = basketItemHashMap.Get("Title").ToString(),
                                Id = basketItemHashMap.Get("Id").ToString(),
                                Notes = basketItemHashMap.Get("Notes")?.ToString(),
                                Price = basketItemHashMap.Get("Price").ToString(),
                                Quantity = int.Parse(basketItemHashMap.Get("Quantity").ToString())
                            };

                            basketItems.Add(hashMapKey.ToString(), basketItem);
                        }
                    }

                    MealRequest mealRequest = MealRequestModelsFactory.FromSnapshot(snapshot);
                    mealRequest.BasketItems = basketItems;

                    mealRequestsMonitorFragment.HandleMealRequestAdded(mealRequest);
                }
            }

            public void OnChildChanged(DataSnapshot snapshot, string previousChildName)
            {
                this.weekMealRequestsMonitorFragment.TryGetTarget(out MealRequestMonitorRequestsFragment mealRequestsMonitorFragment);
                if (mealRequestsMonitorFragment != null && snapshot?.Value != null)
                {
                    HashMap hashMap = snapshot.Child("BasketItems").Value.JavaCast<HashMap>();
                    Dictionary<string, MealRequestBasketItem> basketItems = new Dictionary<string, MealRequestBasketItem>();
                    foreach (object hashMapKey in hashMap.KeySet())
                    {
                        if (hashMapKey != null)
                        {
                            string key = hashMapKey.ToString();
                            Object basketItemObject = hashMap.Get(key);
                            HashMap basketItemHashMap = basketItemObject.JavaCast<HashMap>();
                            MealRequestBasketItem basketItem = new MealRequestBasketItem
                            {
                                Title = basketItemHashMap.Get("Title").ToString(),
                                Id = basketItemHashMap.Get("Id").ToString(),
                                Notes = basketItemHashMap.Get("Notes")?.ToString(),
                                Price = basketItemHashMap.Get("Price").ToString(),
                                Quantity = int.Parse(basketItemHashMap.Get("Quantity").ToString())
                            };
                            basketItems.Add(hashMapKey.ToString(), basketItem);
                        }
                    }

                    MealRequest mealRequest = MealRequestModelsFactory.FromSnapshot(snapshot);

                    mealRequest.BasketItems = basketItems;

                    mealRequestsMonitorFragment.HandleMealRequestChanged(mealRequest);
                }
            }

            public void OnChildMoved(DataSnapshot snapshot, string previousChildName)
            {

            }

            public void OnChildRemoved(DataSnapshot snapshot)
            {
                this.weekMealRequestsMonitorFragment.TryGetTarget(out MealRequestMonitorRequestsFragment mealRequestsMonitorFragment);
                if (mealRequestsMonitorFragment != null && snapshot?.Value != null)
                {
                    string key = snapshot.Key;
                    mealRequestsMonitorFragment.HandleMealRequestRemoved(key);
                }
            }
        }

        private class FirebaseMealRequestCountEventListener : Object, IValueEventListener
        {
            private WeakReference<MealRequestMonitorRequestsFragment> weekMealRequestMonitorRequestsFragment;

            public FirebaseMealRequestCountEventListener(MealRequestMonitorRequestsFragment fragment)
            {
                this.weekMealRequestMonitorRequestsFragment = new WeakReference<MealRequestMonitorRequestsFragment>(fragment);
            }

            public void OnCancelled(DatabaseError error)
            {

            }

            public void OnDataChange(DataSnapshot snapshot)
            {
                this.weekMealRequestMonitorRequestsFragment.TryGetTarget(out MealRequestMonitorRequestsFragment fragment);
                if (fragment != null)
                {
                    List<MealRequest> mealRequestModels = new List<MealRequest>();
                    if (snapshot?.Value != null)
                    {
                        foreach (DataSnapshot childSnapshot in snapshot.Children.ToEnumerable())
                        {
                            string status = childSnapshot.Child("Status").Value.ToString();
                            MealRequest model = MealRequestModelsFactory.FromFirebaseObject(status, childSnapshot.Key);
                            mealRequestModels.Add(model);
                        }
                    }
                    fragment.HandleCountMealRequests(mealRequestModels);
                }
            }
        }

        private class DetailsFabClickListener : Object, View.IOnClickListener
        {
            private WeakReference<MealRequestMonitorRequestsFragment> weakFragment;

            public DetailsFabClickListener(MealRequestMonitorRequestsFragment fragment)
            {
                this.weakFragment = new WeakReference<MealRequestMonitorRequestsFragment>(fragment);
            }

            public void OnClick(View v)
            {
                this.weakFragment.TryGetTarget(out MealRequestMonitorRequestsFragment fragment);
                fragment?.HandleDetailsClick();
            }
        }

        private async Task<Tuple<string, bool>> UpdateMealRequestStatus(string updateItemkey, Enums.MealRequestStatus newStatus)
        {

            bool resultResponse;
            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

                string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
                httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);

                string installationId = HotelApplication.Instance.InstallationId;

                HttpResponseMessage response = await httpClient.GetAsync(Urls.GetMealRequestStatusUpdateUrl(updateItemkey, ((int)newStatus).ToString(), installationId)); ;
                resultResponse = response.IsSuccessStatusCode;

                return new Tuple<string, bool>(updateItemkey, !resultResponse);
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
            finally
            {
                httpClient?.Dispose();
            }
            return null;
        }
    }
}