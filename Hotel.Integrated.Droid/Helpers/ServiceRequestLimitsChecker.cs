using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Firebase.Database;
using Framework.Common;
using Framework.Helpers;
using Framework.Interfaces;
using Framework.Models;
using Hotel.Integrated.Droid.Interfaces;
using Hotel.Integrated.Droid.Listeners;
using Hotel.Integrated.Droid.Services;
using Newtonsoft.Json;
using Xamarin.Essentials;

namespace Hotel.Integrated.Droid.Helpers
{
    public class ServiceRequestLimitsChecker
    {
        private ConcurrentDictionary<Type, Tuple<Query, IValueEventListener>> QueriesListenersTypeDictionary { get; set; }
        private string Service { get; set; }
        private string ReservationCode { get; set; }
        public int? ServiceRequestLimit { get; set; }

        private async Task Init(string service)
        {
            if (!string.IsNullOrEmpty(Service))
                return;

            Service = service;
            ReservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
            QueriesListenersTypeDictionary = new ConcurrentDictionary<Type, Tuple<Query, IValueEventListener>>();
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

        public void CountRequestedServices(IFirebaseRequestEventListener firebaseRequestEventListener)
        {
            //Room Services
            if (Service == Enums.RoomServices.ACOnDemand.ToString())
            {
                CountRequestedServices<ACOnDemandRequest>(ReservationCode, firebaseRequestEventListener);
            }
            else if (Service == Enums.RoomServices.Amenities.ToString())
            {
                CountRequestedServices<AmenitiesRequest>(ReservationCode, firebaseRequestEventListener);
            }
            else if (Service == Enums.RoomServices.Breakfast.ToString())
            {
                CountRequestedServices<BreakfastRequest>(ReservationCode, firebaseRequestEventListener);
            }
            else if (Service == Enums.RoomServices.DoNotDisturb.ToString())
            {
                CountRequestedServices<DoNotDisturbRequest>(ReservationCode, firebaseRequestEventListener);
            }
            else if (Service == Enums.RoomServices.Meal.ToString())
            {
                CountRequestedServices<MealRequest>(ReservationCode, firebaseRequestEventListener);
            }
            else if (Service == Enums.RoomServices.Wine.ToString())
            {
                CountRequestedServices<WineRequest>(ReservationCode, firebaseRequestEventListener);
            }

            //Hotel Services
            else if (Service == Enums.HotelServices.Baggage.ToString())
            {
                CountRequestedServices<BaggageRequest>(ReservationCode, firebaseRequestEventListener);
            }
            else if (Service == Enums.HotelServices.EarlyCheckIn.ToString())
            {
                CountRequestedServices<EarlyCheckInRequest>(ReservationCode, firebaseRequestEventListener);
            }
            else if (Service == Enums.HotelServices.LateCheckOut.ToString())
            {
                CountRequestedServices<LateCheckOutRequest>(ReservationCode, firebaseRequestEventListener);
            }           
            else if (Service == Enums.HotelServices.Sunbed.ToString())
            {
                CountRequestedServices<SunbedRequest>(ReservationCode, firebaseRequestEventListener);
            }
            else if (Service == Enums.HotelServices.Transfer.ToString())
            {
                CountRequestedServices<TransferRequest>(ReservationCode, firebaseRequestEventListener);
            }
            else if (Service == Enums.HotelServices.HotelShop.ToString())
            {
                CountRequestedServices<HotelShopRequest>(ReservationCode, firebaseRequestEventListener);
            }
        }

        public bool IsServiceRequestLimitReached(List<IRequestModel> serviceModels)
        {
            DateTime todaysDate = DroidUtils.GetCurrentLocalDateTime().Date;

            int existingServiceRequestsCount = serviceModels.Count(serviceRequestModel => DroidUtils.GetDateFromUnixTimeMilliseconds(serviceRequestModel.RequestTime).Date == todaysDate);

            if (existingServiceRequestsCount < this.ServiceRequestLimit)
                return false;
            else
                return true;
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

            QueriesListenersTypeDictionary?.Clear();
            QueriesListenersTypeDictionary = null;
        }

        private void CountRequestedServices<T>(string reservationCode, IFirebaseRequestEventListener firebaseRequestEventListener) where T : IRequestModel
        {
            RemoveEventListner<T>();

            Query query = ServicesProvider.FirebaseClient.Instance
                    .GetReference(Utils.GetFirebaseCollectionName<T>())
                    .OrderByChild("ReservationCode").EqualTo(reservationCode);

            IValueEventListener listener = new FirebaseRequestEventListener(typeof(T), firebaseRequestEventListener);

            query.AddListenerForSingleValueEvent(listener);

            QueriesListenersTypeDictionary.TryAdd(typeof(T), new Tuple<Query, IValueEventListener>(query, listener));
        }

        private void RemoveEventListner<T>() where T : IRequestModel
        {
            QueriesListenersTypeDictionary.TryGetValue(typeof(T), out Tuple<Query, IValueEventListener> queryListenerTuple);

            if (queryListenerTuple?.Item2 != null)
            {
                queryListenerTuple?.Item1?.RemoveEventListener(queryListenerTuple.Item2);
                queryListenerTuple?.Item1?.Dispose();
            }

            QueriesListenersTypeDictionary.TryRemove(typeof(T), out _);
        }
    }
}

