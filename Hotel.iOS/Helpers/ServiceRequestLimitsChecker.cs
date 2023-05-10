using System;
using System.Collections.Concurrent;
using Firebase.Database;
using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.Common;
using Framework.Helpers;
using Framework.Interfaces;
using Framework.Models;
using Newtonsoft.Json;
using Hotel.iOS.Interfaces;
using Hotel.iOS.Services;
using Foundation;
using System.Linq;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel;

namespace Hotel.iOS.Helpers
{
    public class ServiceRequestLimitsChecker
    {
        private WeakReference<IFirebaseRequestEventListener> FirebaseRequestEventListenerWeakReference { get; set; }
        private ConcurrentDictionary<Type, DatabaseQuery> QueriesTypeDictionary { get; set; }
        private string Service { get; set; }
        private string ReservationCode { get; set; }
        public int? ServiceRequestLimit { get; set; }

        private async Task Init(string service)
        {
            if (!string.IsNullOrEmpty(Service))
                return;

            Service = service;
            ReservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
            QueriesTypeDictionary = new ConcurrentDictionary<Type, DatabaseQuery>();
        }

        public async Task<bool> ShouldLimitServiceRequests(string service)
        {
            await Init(service);

            string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());

            HotelConfiguration servicesConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString);

            servicesConfiguration.ServicesLimitsConfiguration.TryGetValue(Service, out int? serviceRequestLimit);

            ServiceRequestLimit = serviceRequestLimit;

            return ServiceRequestLimit != null;
        }

        public bool IsServiceRequestLimitReached(List<IRequestModel> serviceModels)
        {
            DateTime todaysDate = iOSUtils.GetCurrentLocalDateTime().Date;

            int existingServiceRequestsCount = serviceModels.Count(serviceRequestModel => iOSUtils.GetDateFromUnixTimeMilliseconds(serviceRequestModel.RequestTime).Date == todaysDate);

            if (existingServiceRequestsCount < this.ServiceRequestLimit)
                return false;
            else
                return true;
        }

        public void CountRequestedServices(IFirebaseRequestEventListener firebaseRequestEventListener)
        {
            if (this.FirebaseRequestEventListenerWeakReference == null)
                FirebaseRequestEventListenerWeakReference = new WeakReference<IFirebaseRequestEventListener>(firebaseRequestEventListener);

            //Room Services
            if (Service == Enums.RoomServices.ACOnDemand.ToString())
            {
                CountRequestedServices<ACOnDemandRequest>(ReservationCode);
            }
            else if (Service == Enums.RoomServices.Amenities.ToString())
            {
                CountRequestedServices<AmenitiesRequest>(ReservationCode);
            }
            else if (Service == Enums.RoomServices.Breakfast.ToString())
            {
                CountRequestedServices<BreakfastRequest>(ReservationCode);
            }
            else if (Service == Enums.RoomServices.DoNotDisturb.ToString())
            {
                CountRequestedServices<DoNotDisturbRequest>(ReservationCode);
            }
            else if (Service == Enums.RoomServices.Meal.ToString())
            {
                CountRequestedServices<MealRequest>(ReservationCode);
            }
            else if (Service == Enums.RoomServices.Wine.ToString())
            {
                CountRequestedServices<WineRequest>(ReservationCode);
            }

            //Hotel Services
            else if (Service == Enums.HotelServices.Baggage.ToString())
            {
                CountRequestedServices<BaggageRequest>(ReservationCode);
            }
            else if (Service == Enums.HotelServices.EarlyCheckIn.ToString())
            {
                CountRequestedServices<EarlyCheckInRequest>(ReservationCode);
            }
            else if (Service == Enums.HotelServices.LateCheckOut.ToString())
            {
                CountRequestedServices<LateCheckOutRequest>(ReservationCode);
            }
            else if (Service == Enums.HotelServices.Sunbed.ToString())
            {
                CountRequestedServices<SunbedRequest>(ReservationCode);
            }
            else if (Service == Enums.HotelServices.Transfer.ToString())
            {
                CountRequestedServices<TransferRequest>(ReservationCode);
            }
            else if (Service == Enums.HotelServices.HotelShop.ToString())
            {
                CountRequestedServices<HotelShopRequest>(ReservationCode);
            }
        }

        public void Dispose()
        {
            Service = null;
            ReservationCode = null;
            ServiceRequestLimit = null;

            //Room Services
            if (Service == Enums.RoomServices.ACOnDemand.ToString())
            {
                RemoveEventListner<ACOnDemandRequest>();
            }
            else if (Service == Enums.RoomServices.Amenities.ToString())
            {
                RemoveEventListner<AmenitiesRequest>();
            }
            else if (Service == Enums.RoomServices.Breakfast.ToString())
            {
                RemoveEventListner<BreakfastRequest>();
            }
            else if (Service == Enums.RoomServices.DoNotDisturb.ToString())
            {
                RemoveEventListner<DoNotDisturbRequest>();
            }
            else if (Service == Enums.RoomServices.Meal.ToString())
            {
                RemoveEventListner<MealRequest>();
            }
            else if (Service == Enums.RoomServices.Wine.ToString())
            {
                RemoveEventListner<WineRequest>();
            }

            //Hotel Services
            else if (Service == Enums.HotelServices.Baggage.ToString())
            {
                RemoveEventListner<BaggageRequest>();
            }
            else if (Service == Enums.HotelServices.EarlyCheckIn.ToString())
            {
                RemoveEventListner<EarlyCheckInRequest>();
            }
            else if (Service == Enums.HotelServices.LateCheckOut.ToString())
            {
                RemoveEventListner<LateCheckOutRequest>();
            }
            else if (Service == Enums.HotelServices.Sunbed.ToString())
            {
                RemoveEventListner<SunbedRequest>();
            }
            else if (Service == Enums.HotelServices.Transfer.ToString())
            {
                RemoveEventListner<TransferRequest>();
            }
            else if (Service == Enums.HotelServices.HotelShop.ToString())
            {
                RemoveEventListner<HotelShopRequest>();
            }

            QueriesTypeDictionary?.Clear();
            QueriesTypeDictionary = null;

            FirebaseRequestEventListenerWeakReference?.SetTarget(null);
            FirebaseRequestEventListenerWeakReference = null;
        }

        private void CountRequestedServices<T>(string reservationCode) where T : IRequestModel
        {
            RemoveEventListner<T>();

            string serviceRequestUrl = Utils.GetServiceRequestUrl<T>();

            DatabaseQuery newDatabaseQuery =
                ServicesProvider.FirebaseClient.Instance
                    .GetReferenceFromUrl(serviceRequestUrl)
                    .GetQueryOrderedByChild("ReservationCode").GetQueryEqualToValue(new NSString(reservationCode));

            QueriesTypeDictionary.TryAdd(typeof(T), newDatabaseQuery);

            newDatabaseQuery.ObserveSingleEvent(DataEventType.Value, (snapshot) =>
            {
                List<IRequestModel> requestedServicesForType = new List<IRequestModel>();

                if (snapshot != null && snapshot.HasChildren)
                {
                    requestedServicesForType.AddRange(FirebaseHelpers.GetRequestedServicesModel<T>(snapshot));
                }
                
                QueriesTypeDictionary.TryGetValue(typeof(T), out var query);
                if (query != null)
                {
                    query.RemoveAllObservers();
                    query = null;
                }
                QueriesTypeDictionary.TryRemove(typeof(T), out _);

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    this.FirebaseRequestEventListenerWeakReference.TryGetTarget(out IFirebaseRequestEventListener firebaseRequestEventListener);
                    firebaseRequestEventListener?.HandleRequestedServices(typeof(T),requestedServicesForType);
                });
            });
        }

        private void RemoveEventListner<T>() where T : IRequestModel
        {
            QueriesTypeDictionary.TryGetValue(typeof(T), out var databaseQuery);

            if (databaseQuery != null)
            {
                databaseQuery.RemoveAllObservers();
                databaseQuery.Dispose();
                databaseQuery = null;
            }

            QueriesTypeDictionary.TryRemove(typeof(T), out _);
        }
    }
}

