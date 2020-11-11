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
using AndroidX.RecyclerView.Widget;
using Framework.Common;
using Framework.Models;
using Google.Android.Material.FloatingActionButton;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Activities;
using Hotel.Droid.Adapters;
using Hotel.Droid.CustomViews;
using Hotel.Droid.Factories;
using Hotel.Droid.Helpers;
using Hotel.Droid.ViewHolders;
using Object = Java.Lang.Object;

namespace Hotel.Droid.Fragments
{
	public class MealRequestMonitorRequestsFragment : Android.Support.V4.App.Fragment
	{
		private RecyclerView MealRequestsItemsRecycler;
		private Query FirebaseMealRequestsQuery;
		private IChildEventListener FirebaseMealRequestsChildEventListener;
		private IValueEventListener FirebaseCountMealRequestsEventListener;
		private Android.Support.V4.App.DialogFragment MealRequestMonitorDialog;
		private TextView NoItemsTextView;
		private ProgressBar MealRequestsProgress;
		private bool IsInDetailsMode = false;
		private MarginItemDecoration itemDecoration;

		private FloatingActionButton DetailsFab { get; set; }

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
			this.IsInDetailsMode = !this.IsInDetailsMode;

			Init();

			this.DetailsFab.BackgroundTintList = this.IsInDetailsMode ?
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
					Stream beepStream = GetType().Assembly.GetManifestResourceStream("IlianthosHouses.Resources.beep.mp3");
					bool isSuccess = SimpleAudioPlayer.Load(beepStream);
				}
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}

			this.MealRequestsItemsRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.meal_requests_monitor_recyclerView);
			this.MealRequestsItemsRecycler.SetLayoutManager(new LinearLayoutManager(this.Activity, LinearLayoutManager.Vertical, false));

			if (this.itemDecoration != null)
				this.MealRequestsItemsRecycler.RemoveItemDecoration(this.itemDecoration);

			this.itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
			this.MealRequestsItemsRecycler.AddItemDecoration(itemDecoration);

			this.MealRequestsProgress = this.View.FindViewById<ProgressBar>(Resource.Id.meal_requests_monitor_progress);
			this.NoItemsTextView = this.View.FindViewById<TextView>(Resource.Id.meal_requests_monitor_no_items_text);

			this.DetailsFab = this.View.FindViewById<FloatingActionButton>(Resource.Id.meal_requests_monitor_details_fab);
			this.DetailsFab.SetOnClickListener(new DetailsFabClickListener(this));
			this.DetailsFab.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });

			//Show loader
			this.MealRequestsProgress.Visibility = ViewStates.Visible;

			this.MealRequestsItemsRecycler.SetAdapter(new MealRequestsMonitorItemsAdapter(new List<MealRequest>(), new MealRequestMonitorItemClickListener(this.MealRequestsItemsRecycler, this), this.IsInDetailsMode));

			//Connect to Firebase and get the models!
			if (FirebaseMealRequestsChildEventListener != null)
			{
				FirebaseMealRequestsQuery?.RemoveEventListener(FirebaseMealRequestsChildEventListener);
			}

			if (FirebaseCountMealRequestsEventListener != null)
			{
				FirebaseMealRequestsQuery?.RemoveEventListener(FirebaseCountMealRequestsEventListener);
			}

			if (FirebaseMealRequestsQuery == null)
			{
				FirebaseMealRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference("MealRequests").OrderByChild("RequestTime");
			}

			FirebaseMealRequestsChildEventListener = new FirebaseMealRequestChildEventListener(this);

			FirebaseMealRequestsQuery.AddChildEventListener(FirebaseMealRequestsChildEventListener);

			FirebaseCountMealRequestsEventListener = new FirebaseMealRequestCountEventListener(this);

			FirebaseMealRequestsQuery.AddListenerForSingleValueEvent(FirebaseCountMealRequestsEventListener);
		}

		public void HandleMealRequestAdded(MealRequest addedItem)
		{
			if (this.MealRequestsItemsRecycler.GetAdapter() is MealRequestsMonitorItemsAdapter mealRequestsMonitorAdapter)
			{
				if (this.IsInDetailsMode)
				{
					mealRequestsMonitorAdapter.InsertModelItemOnTop(addedItem);

					mealRequestsMonitorAdapter.NotifyItemInserted(0);

					this.MealRequestsItemsRecycler.SmoothScrollToPosition(0);
				}
				else
				{
					if (addedItem.Status == Enums.MealRequestStatus.Received ||
						addedItem.Status == Enums.MealRequestStatus.Accepted ||
						addedItem.Status == Enums.MealRequestStatus.Paid)
					{
						mealRequestsMonitorAdapter.InsertModelItemOnTop(addedItem);

						mealRequestsMonitorAdapter.NotifyItemInserted(0);

						this.MealRequestsItemsRecycler.SmoothScrollToPosition(0);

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
					this.NoItemsTextView.Visibility = ViewStates.Gone;
				}
			}
		}

		public void HandleMealRequestChanged(MealRequest updatedItem)
		{
			if (this.MealRequestsItemsRecycler.GetAdapter() is MealRequestsMonitorItemsAdapter mealRequestsMonitorAdapter)
			{
				MealRequest oldItem = mealRequestsMonitorAdapter?.GetModel().FirstOrDefault(m => m.Key == updatedItem.Key);

				if (this.IsInDetailsMode)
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
								updatedItem.Status == Enums.MealRequestStatus.DriverCanceled)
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
					this.NoItemsTextView.Visibility = ViewStates.Visible;
				}
			}
		}

		public void HandleMealRequestRemoved(string removedItemKey)
		{
			if (this.MealRequestsItemsRecycler.GetAdapter() is MealRequestsMonitorItemsAdapter mealRequestsMonitorAdapter)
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
					this.NoItemsTextView.Visibility = ViewStates.Visible;
				}
			}
		}

		public void HandleCountMealRequests(List<MealRequest> models)
		{
			int modelsCount = default(int);

			if (this.IsInDetailsMode)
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
				this.MealRequestsProgress.Visibility = ViewStates.Gone;

				//Show no items msg
				this.NoItemsTextView.Visibility = ViewStates.Visible;
			}
			else
			{
				//Hide the loader
				this.MealRequestsProgress.Visibility = ViewStates.Gone;

				//Hide no items msg
				this.NoItemsTextView.Visibility = ViewStates.Gone;
			}
		}

		public void HandleButtonAClick(string keyItemClicked, Enums.MealRequestStatus currentStatus)
		{
			if (currentStatus == Enums.MealRequestStatus.Received)
			{
				//Decline clicked
				UpdateMealRequestStatusTask updateStatusTask = new UpdateMealRequestStatusTask(this, keyItemClicked, Enums.MealRequestStatus.Declined);
				updateStatusTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
		}

		public void HandleButtonClickResponse(string key, bool failed)
		{
			MealRequestsMonitorItemsAdapter adapter = this.MealRequestsItemsRecycler.GetAdapter() as MealRequestsMonitorItemsAdapter;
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

					if (this.MealRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is MealRequestsMonitorItemViewHolder holder)
					{
						holder.ButtonA.Enabled = true;
						holder.ButtonB.Enabled = true;
						holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
						UIHelper.ShowSnackBar(this.Activity, "An error occured. Please try again", Snackbar.LengthLong);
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

					if (this.MealRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is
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
				UpdateMealRequestStatusTask updateStatusTask = new UpdateMealRequestStatusTask(this, key, (Enums.MealRequestStatus)newStatus);
				updateStatusTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
			else
			{
				MealRequestsMonitorItemsAdapter adapter = this.MealRequestsItemsRecycler.GetAdapter() as MealRequestsMonitorItemsAdapter;
				if (adapter == null)
					return;

				MealRequest mealRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
				if (mealRequestModelItem != null)
				{
					int itemIndex = adapter.GetModel().IndexOf(mealRequestModelItem);

					if (itemIndex == -1)
						return;

					if (this.MealRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is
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
			MealRequestsMonitorItemsAdapter mealRequestsMonitorAdapter = this.MealRequestsItemsRecycler.GetAdapter() as MealRequestsMonitorItemsAdapter;
			MealRequest modelItem = mealRequestsMonitorAdapter?.GetModel()?.FirstOrDefault(m => m.Key == keyItemClicked);
			if (modelItem != null)
			{
				this.MealRequestMonitorDialog?.Dismiss();
				this.MealRequestMonitorDialog = new BasketDialogFragment(modelItem);
				this.MealRequestMonitorDialog.Show(this.Activity.SupportFragmentManager, "basket_dialog");
			}
		}

		public void DisposeSubscriptions()
		{
			if (FirebaseMealRequestsChildEventListener != null)
			{
				FirebaseMealRequestsQuery?.RemoveEventListener(FirebaseMealRequestsChildEventListener);
			}

			FirebaseMealRequestsChildEventListener = null;

			if (FirebaseCountMealRequestsEventListener != null)
			{
				FirebaseMealRequestsQuery?.RemoveEventListener(FirebaseCountMealRequestsEventListener);
			}

			FirebaseCountMealRequestsEventListener = null;

			FirebaseMealRequestsQuery = null;

			this.MealRequestMonitorDialog?.Dismiss();
			this.MealRequestMonitorDialog = null;

			this.MealRequestsItemsRecycler?.SetLayoutManager(null);
			this.MealRequestsItemsRecycler?.SetAdapter(null);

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
					long requestTime = long.Parse(snapshot.Child("RequestTime").Value.ToString());
					string status = int.Parse(snapshot.Child("Status").Value.ToString()).ToString();
					bool haveOnRestaurant = bool.Parse(snapshot.Child("HaveOnRestaurant").Value.ToString());
					bool haveOnRoom = bool.Parse(snapshot.Child("HaveOnRoom").Value.ToString());
					string id = snapshot.Child("Id").Value.ToString();
					string installationId = snapshot.Child("InstallationId").Value.ToString();
					string notes = snapshot.Child("Notes").Value.ToString();
					string userIdentifier = snapshot.Child("UserIdentifier").Value.ToString();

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
					string reservationCode = snapshot.Child("ReservationCode").Value.ToString();
					string total = snapshot.Child("Total").Value.ToString();

					MealRequest mealRequest = MealRequestModelsFactory.FromFirebaseObject(status, snapshot.Key);
					mealRequest.Key = snapshot.Key;
					mealRequest.Id = id;
					mealRequest.HaveOnRestaurant = haveOnRestaurant;
					mealRequest.HaveOnRoom = haveOnRoom;
					mealRequest.InstallationId = installationId;
					mealRequest.RequestTime = requestTime;
					mealRequest.ReservationCode = reservationCode;
					mealRequest.Total = total;
					mealRequest.Notes = notes;
					mealRequest.UserIdentifier = userIdentifier;
					mealRequest.BasketItems = basketItems;

					mealRequestsMonitorFragment.HandleMealRequestAdded(mealRequest);
				}
			}

			public void OnChildChanged(DataSnapshot snapshot, string previousChildName)
			{
				this.weekMealRequestsMonitorFragment.TryGetTarget(out MealRequestMonitorRequestsFragment mealRequestsMonitorFragment);
				if (mealRequestsMonitorFragment != null && snapshot?.Value != null)
				{
					long requestTime = long.Parse(snapshot.Child("RequestTime").Value.ToString());
					string status = int.Parse(snapshot.Child("Status").Value.ToString()).ToString();
					bool haveOnRestaurant = bool.Parse(snapshot.Child("HaveOnRestaurant").Value.ToString());
					bool haveOnRoom = bool.Parse(snapshot.Child("HaveOnRoom").Value.ToString());
					string id = snapshot.Child("Id").Value.ToString();
					string installationId = snapshot.Child("InstallationId").Value.ToString();
					string notes = snapshot.Child("Notes").Value.ToString();
					string userIdentifier = snapshot.Child("UserIdentifier").Value.ToString();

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
					string reservationCode = snapshot.Child("ReservationCode").Value.ToString();
					string total = snapshot.Child("Total").Value.ToString();
					MealRequest mealRequest = MealRequestModelsFactory.FromFirebaseObject(status, snapshot.Key);
					mealRequest.Key = snapshot.Key;
					mealRequest.Id = id;
					mealRequest.HaveOnRestaurant = haveOnRestaurant;
					mealRequest.HaveOnRoom = haveOnRoom;
					mealRequest.InstallationId = installationId;
					mealRequest.RequestTime = requestTime;
					mealRequest.ReservationCode = reservationCode;
					mealRequest.Total = total;
					mealRequest.Notes = notes;
					mealRequest.UserIdentifier = userIdentifier;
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

		private class FirebaseMealRequestCountEventListener : Java.Lang.Object, IValueEventListener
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

		private class DetailsFabClickListener : Java.Lang.Object, View.IOnClickListener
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

		private class UpdateMealRequestStatusTask : AsyncTask
		{
			private WeakReference<MealRequestMonitorRequestsFragment> weakFragment;
			private Enums.MealRequestStatus newStatus;
			private string updateItemkey;
			private string resultResponse;

			public UpdateMealRequestStatusTask(MealRequestMonitorRequestsFragment fragment, string key, Enums.MealRequestStatus status)
			{
				this.weakFragment = new WeakReference<MealRequestMonitorRequestsFragment>(fragment);
				this.newStatus = status;
				this.updateItemkey = key;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

				Func<Task> addTokensToHeader = async () =>
				{
					string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
					httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

					string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
					httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);
				};

				addTokensToHeader().Wait();

				string installationId = HotelApplication.Instance.InstallationId;

				Task<HttpResponseMessage> updateStatusTask = httpClient.GetAsync($"https://www.IlianthosHouses.com/UpdateStatus/MealRequest/{this.updateItemkey}/{(int)this.newStatus}/{installationId}");

				Func<Task> updateStatus = async () =>
				{
					HttpResponseMessage response = await updateStatusTask;
					this.resultResponse = await response.Content.ReadAsStringAsync();
				};

				try
				{
					updateStatus().Wait();
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}
				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weakFragment.TryGetTarget(out MealRequestMonitorRequestsFragment fragment);
				fragment?.HandleButtonClickResponse(this.updateItemkey, string.IsNullOrEmpty(this.resultResponse));
			}
		}
	}

	public class MealRequestMonitorItemClickListener
	{
		private WeakReference<RecyclerView> mealRequestMonitorRecycler;
		private WeakReference<MealRequestMonitorRequestsFragment> mealRequestMonitorFragment;

		public MealRequestMonitorItemClickListener(RecyclerView recycler, MealRequestMonitorRequestsFragment fragment)
		{
			this.mealRequestMonitorRecycler = new WeakReference<RecyclerView>(recycler);
			this.mealRequestMonitorFragment = new WeakReference<MealRequestMonitorRequestsFragment>(fragment);
		}

		public void OnClick(View senderView, View itemView)
		{
			mealRequestMonitorRecycler.TryGetTarget(out RecyclerView recycler);
			mealRequestMonitorFragment.TryGetTarget(out MealRequestMonitorRequestsFragment fragment);

			if (recycler != null && fragment != null)
			{
				int itemPosition = recycler.GetChildAdapterPosition(itemView);
				MealRequestsMonitorItemsAdapter adapter = recycler.GetAdapter() as MealRequestsMonitorItemsAdapter;
				MealRequestsMonitorItemViewHolder holder = recycler.FindViewHolderForAdapterPosition(itemPosition) as MealRequestsMonitorItemViewHolder;

				if (adapter != null && holder != null)
				{
					MealRequest mealRequestModelItem = adapter.GetModel().ElementAt(itemPosition);

					//View Image Clicked
					if (senderView.Id == Resource.Id.meal_request_monitor_item_image)
					{
						fragment.HandleButtonViewClick(mealRequestModelItem.Key);
					}
					//Button A Clicked
					else if (senderView.Id == Resource.Id.meal_request_monitor_item_button_A)
					{
						holder.ButtonA.Enabled = false;
						holder.ButtonB.Enabled = false;
						holder.ErrorImage.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonA.Visibility = ViewStates.Visible;
						fragment.HandleButtonAClick(mealRequestModelItem.Key, mealRequestModelItem.Status);
					}
					//Button B Clicked
					else if (senderView.Id == Resource.Id.meal_request_monitor_item_button_B)
					{
						holder.ButtonA.Enabled = false;
						holder.ButtonB.Enabled = false;
						holder.ErrorImage.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonB.Visibility = ViewStates.Visible;
						fragment.HandleButtonBClick(mealRequestModelItem.Key, mealRequestModelItem.Status);
					}
				}
			}
		}
	}
}