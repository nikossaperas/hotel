using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.Fragment.App;
using AndroidX.RecyclerView.Widget;
using Firebase.Database;
using Hotel.Integrated.Droid.Adapters;
using Hotel.Integrated.Droid.CustomViews;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Listeners;
using Hotel.Integrated.Droid.Services;
using Xamarin.Essentials;
using Framework.Common;
using Framework.Helpers;
using Framework.Interfaces;
using Framework.Models;
using Hotel.Integrated.Droid.Activities;
using Hotel.Integrated.Droid.Interfaces;
using Resource = Hotel.Integrated.Droid.Resource;
using Fragment = AndroidX.Fragment.App.Fragment;
using DialogFragment = AndroidX.Fragment.App.DialogFragment;

namespace Hotel.Integrated.Droid.Fragments
{
	public class RequestedServicesFragment : Fragment, IFirebaseRequestEventListener
	{
		private TextView titleTextView;
		private ProgressBar progressBarLoading;
		private RecyclerView requestedServicesRecycler;
		private ConcurrentDictionary<Type, List<IRequestModel>> requestedServicesByTypeDictionary;
		private ConcurrentDictionary<Type, Tuple<Query, IValueEventListener>> queriesListenersTypeDictionary;
		private DialogFragment requestedServiceDetailsDialog;
		private string transferRequestModelKey;

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_requested_services, container, false);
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

			this.titleTextView = this.View.FindViewById<TextView>(Resource.Id.fragment_requested_services_title_textview);
			this.progressBarLoading = this.View.FindViewById<ProgressBar>(Resource.Id.fragment_requested_services_progressbar_loading);
			this.requestedServicesRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.fragment_requested_services_recyclerView);

			if (this.titleTextView == null || this.progressBarLoading == null || this.requestedServicesRecycler == null)
				return;

			if (requestedServicesRecycler.GetAdapter() == null)
				requestedServicesRecycler.SetAdapter(new RequestedServicesAdapter(new List<IRequestModel>()));

			requestedServicesRecycler.GetAdapter().NotifyDataSetChanged();

			BindSubscriptions();
			InitFlow();
		}

		private void BindSubscriptions()
		{

		}

		public void InitFlow()
		{
			Task.Run(async () =>
			{
				bool verifiedReservation = await ServicesProvider.Account.ValidReservation();
				MainThread.BeginInvokeOnMainThread(() =>
				{
					if (!this.IsAdded) return;

					if (!verifiedReservation)
					{
						titleTextView.Visibility = ViewStates.Visible;
						titleTextView.Text = GetString(Resource.String.NotLoggedInText);
						requestedServicesRecycler.Visibility = ViewStates.Gone;
						progressBarLoading.Visibility = ViewStates.Gone;
					}
					else
					{
						titleTextView.Visibility = ViewStates.Gone;
						titleTextView.Text = string.Empty;
						requestedServicesRecycler.Visibility = ViewStates.Gone;
						progressBarLoading.Visibility = ViewStates.Visible;
					}
				});

				if (verifiedReservation)
				{
					string reservationCode = await SecureStorage.GetAsync("ReservationCode");

					//Hotel Services						
					CheckForRequestedServices<SunbedRequest>(reservationCode);
					CheckForRequestedServices<HotelShopRequest>(reservationCode);
					CheckForRequestedServices<EarlyCheckInRequest>(reservationCode);
					CheckForRequestedServices<LateCheckOutRequest>(reservationCode);
					CheckForRequestedServices<BaggageRequest>(reservationCode);
					CheckForRequestedServices<TransferRequest>(reservationCode);

					////Room Services
					CheckForRequestedServices<ACOnDemandRequest>(reservationCode);
					CheckForRequestedServices<WineRequest>(reservationCode);
					CheckForRequestedServices<BreakfastRequest>(reservationCode);
					CheckForRequestedServices<DoNotDisturbRequest>(reservationCode);
					CheckForRequestedServices<MealRequest>(reservationCode);
					CheckForRequestedServices<AmenitiesRequest>(reservationCode);
				}
			});
		}

		public void HandleRequestedServices(Type type, List<IRequestModel> serviceModels)
		{
			//Verify that the Fragment is not destroyed after getting the response  
			if (!this.IsAdded) return;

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

					allRequestedServices.AddRange(requestedServicesByTypeList);
				}

				progressBarLoading.Visibility = ViewStates.Gone;
				if (allRequestedServices.Any())
				{
					allRequestedServices = allRequestedServices.OrderByDescending(s => DroidUtils.GetDateFromUnixTimeMilliseconds(s.RequestTime)).ToList();

					requestedServicesRecycler.Visibility = ViewStates.Visible;

					requestedServicesRecycler.SetLayoutManager(new LinearLayoutManager(this.Activity, LinearLayoutManager.Vertical, false));
					if (requestedServicesRecycler.ItemDecorationCount == 0)
					{
						MarginItemDecoration itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
						requestedServicesRecycler.AddItemDecoration(itemDecoration);
					}

					if (requestedServicesRecycler.GetAdapter() is RequestedServicesAdapter requestedServicesAdapter)
					{
						requestedServicesAdapter.SetModel(allRequestedServices);
						requestedServicesAdapter.SetItemClickListener(new RequestedServiceItemClickListener(requestedServicesRecycler, this));
						requestedServicesAdapter.NotifyDataSetChanged();
					}
					else
					{
						RequestedServicesAdapter newAdapter = new RequestedServicesAdapter(allRequestedServices);
						newAdapter.SetItemClickListener(new RequestedServiceItemClickListener(requestedServicesRecycler, this));
						this.requestedServicesRecycler.SetAdapter(newAdapter);
						this.requestedServicesRecycler.GetAdapter().NotifyDataSetChanged();
					}
				}
				else
				{
					titleTextView.Text = GetString(Resource.String.ZeroRequestedServices);
					titleTextView.Visibility = ViewStates.Visible;
					requestedServicesRecycler.Visibility = ViewStates.Gone;
				}
			}
		}

		private void CheckForRequestedServices<T>(string reservationCode) where T : IRequestModel
		{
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

		public override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public void DisposeSubscriptions()
		{
			ICollection<Type> keys = queriesListenersTypeDictionary?.Keys;

			if (keys == null || !keys.Any())
				return;

			foreach (Type key in keys)
			{
				queriesListenersTypeDictionary.TryGetValue(key, out Tuple<Query, IValueEventListener> queriesListenersTuple);

				if (queriesListenersTuple?.Item2 != null)
					queriesListenersTuple.Item1?.RemoveEventListener(queriesListenersTuple.Item2);
			}

			this.requestedServiceDetailsDialog?.Dismiss();

			queriesListenersTypeDictionary?.Clear();
			requestedServicesByTypeDictionary?.Clear();

			this.requestedServicesRecycler?.GetAdapter()?.Dispose();
			this.requestedServicesRecycler?.SetAdapter(null);
		}

		public override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		public void HandleButtonClick(View senderView, string keyItemClicked)
		{
			RequestedServicesAdapter mealRequestsMonitorAdapter = this.requestedServicesRecycler.GetAdapter() as RequestedServicesAdapter;
			IRequestModel modelItem = mealRequestsMonitorAdapter?.GetModel()?.FirstOrDefault(m => m.Key == keyItemClicked);
			if (modelItem != null)
			{
				if (modelItem is MealRequest mealRequestModel)
				{
					this.requestedServiceDetailsDialog?.Dismiss();
					this.requestedServiceDetailsDialog = new MealRequestDetailsDialogFragment(mealRequestModel);
					this.requestedServiceDetailsDialog.Show(this.Activity.SupportFragmentManager, "meal_request_basket_dialog");
				}
				else if (modelItem is BreakfastRequest breakfastRequestModel)
				{
					this.requestedServiceDetailsDialog?.Dismiss();
					this.requestedServiceDetailsDialog = new BreakfastRequestDetailsDialogFragment(breakfastRequestModel);
					this.requestedServiceDetailsDialog.Show(this.Activity.SupportFragmentManager, "breakfast_request_basket_dialog");
				}
				else if(modelItem is WineRequest wineRequestModel)
				{
					this.requestedServiceDetailsDialog?.Dismiss();
					this.requestedServiceDetailsDialog = new WineRequestDetailsDialogFragment(wineRequestModel);
					this.requestedServiceDetailsDialog.Show(this.Activity.SupportFragmentManager, "wine_request_basket_dialog");
				}
				else if (modelItem is TransferRequest transferRequestModel)
				{
					this.transferRequestModelKey = transferRequestModel.Key;

					if (senderView.Id == Resource.Id.requested_service_item_image || senderView.Id == Resource.Id.requested_service_clickable_constraint)
					{
						this.requestedServiceDetailsDialog?.Dismiss();
						this.requestedServiceDetailsDialog = new MapDialogFragment(transferRequestModel);
						this.requestedServiceDetailsDialog.Show(this.Activity.SupportFragmentManager, "transfer_request_dialog");
					}
					else if (senderView.Id == Resource.Id.requested_service_item_inprogress_button)
					{
						GoToTransferInProgressActivity(this.transferRequestModelKey, Enums.PaymentType.TransferRequest);
					}
				}
			}
		}

		private void GoToTransferInProgressActivity(string requestKey, string requestType)
		{
			//Navigate to the TransferRequestInProgress for the client
			Intent transferInProgressActivityIntent = new Intent(this.Context, typeof(TransferInProgressClientActivity));
			transferInProgressActivityIntent.PutExtra("RequestKey", requestKey);
			transferInProgressActivityIntent.PutExtra("RequestType", requestType);
			StartActivity(transferInProgressActivityIntent);
		}	
	}
}