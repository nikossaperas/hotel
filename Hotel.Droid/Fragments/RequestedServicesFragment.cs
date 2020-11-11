using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Firebase.Database;
using Framework.Common;
using Framework.Helpers;
using Framework.Interfaces;
using Framework.Models;
using Hotel.Droid.Activities;
using Hotel.Droid.Adapters;
using Hotel.Droid.CustomViews;
using Hotel.Droid.Helpers;
using Hotel.Droid.ViewHolders;
using Java.Util;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;
using Object = Java.Lang.Object;

namespace Hotel.Droid.Fragments
{
	public class RequestedServicesFragment : Android.Support.V4.App.Fragment
	{
		private TextView titleTextView;
		private ProgressBar progressBarLoading;
		private RecyclerView requestedServicesRecycler;
		private ConcurrentDictionary<Type, List<IRequestModel>> RequestedServicesByTypeDictionary;
		private ConcurrentDictionary<Type, Tuple<Query, IValueEventListener>> QueriesListenersTypeDictionary;
		private MarginItemDecoration itemDecoration;
		private Android.Support.V4.App.DialogFragment RequestedServiceDetailsDialog;
		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_requested_services, container, false);
		}

		public void Init()
		{
			if (RequestedServicesByTypeDictionary == null)
			{
				RequestedServicesByTypeDictionary = new ConcurrentDictionary<Type, List<IRequestModel>>();
			}
			else
			{
				RequestedServicesByTypeDictionary.Clear();
			}

			if (QueriesListenersTypeDictionary == null)
			{
				QueriesListenersTypeDictionary = new ConcurrentDictionary<Type, Tuple<Query, IValueEventListener>>();
			}
			else
			{
				QueriesListenersTypeDictionary.Clear();
			}

			titleTextView = this.View.FindViewById<TextView>(Resource.Id.fragment_requested_services_title_textview);
			progressBarLoading = this.View.FindViewById<ProgressBar>(Resource.Id.fragment_requested_services_progressbar_loading);
			requestedServicesRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.fragment_requested_services_recyclerView);

			(requestedServicesRecycler.GetAdapter() as RequestedServicesAdapter)?.SetModel(new List<IRequestModel>());
			requestedServicesRecycler.GetAdapter()?.NotifyDataSetChanged();

			Task.Run(async () =>
			{
				bool verifiedReservation = await Account.ValidReservation();
				MainThread.BeginInvokeOnMainThread(() =>
				{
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
					CheckForRequestedServices<WineCoctailRequest>(reservationCode);
					CheckForRequestedServices<BreakfastInBedRequest>(reservationCode);
					CheckForRequestedServices<DoNotDisturbRequest>(reservationCode);
					CheckForRequestedServices<MealRequest>(reservationCode);
					CheckForRequestedServices<AmenitiesRequest>(reservationCode);
				}
			});
		}

		public void HandleRequestedServices(Type type, List<IRequestModel> serviceModels)
		{
			RequestedServicesByTypeDictionary.TryAdd(type, serviceModels.ConvertAll(i => (IRequestModel)i));

			QueriesListenersTypeDictionary.TryGetValue(type, out Tuple<Query, IValueEventListener> queriesListenersTuple);
			if (queriesListenersTuple?.Item2 != null)
				queriesListenersTuple.Item1?.RemoveEventListener(queriesListenersTuple.Item2);

			QueriesListenersTypeDictionary.TryRemove(type, out _);

			if (RequestedServicesByTypeDictionary.Keys.Count == System.Enum.GetNames(typeof(Enums.RoomServices)).Length + System.Enum.GetNames(typeof(Enums.HotelServices)).Length)
			{
				ICollection<Type> keys = RequestedServicesByTypeDictionary.Keys;

				if (!keys.Any())
					return;

				List<IRequestModel> allRequestedServices = new List<IRequestModel>();
				foreach (Type key in keys)
				{
					RequestedServicesByTypeDictionary.TryGetValue(key, out List<IRequestModel> requestedServicesByTypeList);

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
					if (itemDecoration != null)
						requestedServicesRecycler.RemoveItemDecoration(this.itemDecoration);

					itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
					requestedServicesRecycler.AddItemDecoration(itemDecoration);

					if (requestedServicesRecycler.GetAdapter() is RequestedServicesAdapter requestedServicesAdapter)
					{
						requestedServicesAdapter.SetModel(allRequestedServices);
						requestedServicesAdapter.SetRequestedServiceItemItemClickListener(new RequestedServiceItemClickListener(requestedServicesRecycler, this));
						requestedServicesAdapter.NotifyDataSetChanged();
					}
					else
					{
						RequestedServicesAdapter newAdapter = new RequestedServicesAdapter(allRequestedServices);
						newAdapter.SetRequestedServiceItemItemClickListener(new RequestedServiceItemClickListener(requestedServicesRecycler, this));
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
			QueriesListenersTypeDictionary.TryGetValue(typeof(T), out Tuple<Query, IValueEventListener> queryListenerTuple);

			if (queryListenerTuple?.Item2 != null)
			{
				queryListenerTuple?.Item1?.RemoveEventListener(queryListenerTuple.Item2);
				queryListenerTuple?.Item1?.Dispose();
			}

			QueriesListenersTypeDictionary.TryRemove(typeof(T), out _);

			Query query = ServicesProvider.FirebaseClient.Instance
					.GetReference(Utils.GetFirebaseCollectionName<T>())
					.OrderByChild("ReservationCode").EqualTo(reservationCode);

			IValueEventListener listener = new FirebaseRequestEventListener(typeof(T), this);

			query.AddListenerForSingleValueEvent(listener);

			QueriesListenersTypeDictionary.TryAdd(typeof(T), new Tuple<Query, IValueEventListener>(query, listener));
		}

		public override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public void DisposeSubscriptions()
		{
			ICollection<Type> keys = QueriesListenersTypeDictionary?.Keys;

			if (keys == null || !keys.Any())
				return;

			foreach (Type key in keys)
			{
				Tuple<Query, IValueEventListener> queriesListenersTuple;
				QueriesListenersTypeDictionary.TryGetValue(key, out queriesListenersTuple);

				if (queriesListenersTuple == null)
					continue;

				if (queriesListenersTuple.Item2 != null)
					queriesListenersTuple.Item1?.RemoveEventListener(queriesListenersTuple.Item2);
			}

			QueriesListenersTypeDictionary?.Clear();
			RequestedServicesByTypeDictionary?.Clear();
		}

		public override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		public void HandleButtonViewClick(string keyItemClicked)
		{
			RequestedServicesAdapter mealRequestsMonitorAdapter = this.requestedServicesRecycler.GetAdapter() as RequestedServicesAdapter;
			IRequestModel modelItem = mealRequestsMonitorAdapter?.GetModel()?.FirstOrDefault(m => m.Key == keyItemClicked);
			if (modelItem != null)
			{
				if (modelItem is MealRequest mealRequestModel)
				{
					this.RequestedServiceDetailsDialog?.Dismiss();
					this.RequestedServiceDetailsDialog = new BasketDialogFragment(mealRequestModel);
					this.RequestedServiceDetailsDialog.Show(this.Activity.SupportFragmentManager, "basket_dialog");
				}
				else if (modelItem is TransferRequest transferRequestModel)
				{
					this.RequestedServiceDetailsDialog?.Dismiss();
					this.RequestedServiceDetailsDialog = new MapDialogFragment(transferRequestModel);
					this.RequestedServiceDetailsDialog.Show(this.Activity.SupportFragmentManager, "transfer_request_dialog");
				}
			}
		}

		private class FirebaseRequestEventListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<RequestedServicesFragment> weakRequestedServicesFragment;
			private Type type;

			public FirebaseRequestEventListener(Type type, RequestedServicesFragment requestedServicesFragment)
			{
				this.weakRequestedServicesFragment = new WeakReference<RequestedServicesFragment>(requestedServicesFragment);
				this.type = type;
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakRequestedServicesFragment.TryGetTarget(out RequestedServicesFragment requestedServicesFragment);
				if (requestedServicesFragment != null)
				{
					Task.Run(() =>
					{
						List<IRequestModel> serviceRequestModels = new List<IRequestModel>();
						if (snapshot?.Value != null)
						{
							try
							{
								PropertyInfo[] objectProperties = type.GetProperties();

								foreach (DataSnapshot childSnapshot in snapshot.Children.ToEnumerable())
								{
									IRequestModel newModel = Activator.CreateInstance(type) as IRequestModel;

									foreach (PropertyInfo property in objectProperties)
									{
										Object propertyValue = childSnapshot.Child(property.Name)?.Value;

										object propertyValueTyped = null;
										if (propertyValue != null)
										{
											if (property.PropertyType.IsEnum)
											{
												propertyValueTyped = System.Enum.ToObject(property.PropertyType, int.Parse(propertyValue.ToString()));
											}
											else if (property.PropertyType.GetInterfaces().Where(i => i.IsGenericType)
												.Select(iType => iType.GetGenericTypeDefinition()).Contains(typeof(IDictionary<,>)))
											{

												Type dictionaryValueType = (property.PropertyType.GetGenericArguments())[1];

												IDictionary myDic = (IDictionary)Activator.CreateInstance(property.PropertyType);

												HashMap hashMap = propertyValue.JavaCast<HashMap>();

												foreach (object hashMapKey in hashMap.KeySet())
												{
													object dicValueModel = null;
													if (hashMapKey != null)
													{
														Object basketItemObject = hashMap.Get(hashMapKey.ToString());
														HashMap basketItemHashMap = basketItemObject.JavaCast<HashMap>();

														dicValueModel = Activator.CreateInstance(dictionaryValueType);

														foreach (PropertyInfo dicValueModelProperty in dictionaryValueType.GetProperties())
														{
															string hashMapValueType = basketItemHashMap.Get(dicValueModelProperty.Name)?.ToString();
															if (hashMapValueType != null)
															{
																object dicPropertyValueTyped = Convert.ChangeType(basketItemHashMap.Get(dicValueModelProperty.Name).ToString(), dicValueModelProperty.PropertyType);

																dicValueModelProperty.SetValue(dicValueModel, dicPropertyValueTyped, null);
															}
														}
													}

													if (dicValueModel != null)
													{
														myDic.Add(hashMapKey.ToString(), dicValueModel);
													}
												}

												propertyValueTyped = myDic;
											}
											else
											{
												propertyValueTyped = Convert.ChangeType(propertyValue.ToString(), property.PropertyType);
											}
										}

										property.SetValue(newModel, propertyValueTyped, null);
									}

									newModel.Key = childSnapshot.Key;

									serviceRequestModels.Add(newModel);
								}
							}
							catch (System.Exception ex)
							{
								Crashes.TrackError(ex);
							}
						}

						MainThread.BeginInvokeOnMainThread(() =>
						{
							requestedServicesFragment.HandleRequestedServices(type, serviceRequestModels);
						});

					});
				}
			}
		}
	}

	public class RequestedServiceItemClickListener
	{
		private WeakReference<RecyclerView> weakRequestedServicesRecycler;
		private WeakReference<RequestedServicesFragment> weakRequestedServicesFragment;

		public RequestedServiceItemClickListener(RecyclerView recycler, RequestedServicesFragment requestedServicesFragment)
		{
			this.weakRequestedServicesRecycler = new WeakReference<RecyclerView>(recycler);
			this.weakRequestedServicesFragment = new WeakReference<RequestedServicesFragment>(requestedServicesFragment);
		}

		public void OnClick(View senderView, View itemView)
		{
			weakRequestedServicesRecycler.TryGetTarget(out RecyclerView recycler);
			weakRequestedServicesFragment.TryGetTarget(out RequestedServicesFragment fragment);

			if (recycler != null && fragment != null)
			{
				int itemPosition = recycler.GetChildAdapterPosition(itemView);
				RequestedServicesAdapter adapter = recycler.GetAdapter() as RequestedServicesAdapter;
				RequestedServicesViewHolder holder = recycler.FindViewHolderForAdapterPosition(itemPosition) as RequestedServicesViewHolder;

				if (adapter != null && holder != null)
				{
					IRequestModel requestedServicesModelItem = adapter.GetModel().ElementAt(itemPosition);
					fragment.HandleButtonViewClick(requestedServicesModelItem.Key);
				}
			}
		}
	}
}