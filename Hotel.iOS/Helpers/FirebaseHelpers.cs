using Firebase.Database;
using System.Collections.Generic; 
using System.Linq;
using UIKit; 
using Framework.Models;
using Framework.Interfaces;
using Hotel.iOS.Factories; 

namespace Hotel.iOS.Helpers
{
	public class FirebaseHelpers
	{
        public static List<IRequestModel> GetRequestedServicesModel<T>(DataSnapshot snapShot) where T : IRequestModel
        {
            var serviceRequestModels = new List<IRequestModel>();

            if (snapShot == null)
                return serviceRequestModels;

            if (typeof(T) == typeof(TransferRequest))
            {
                serviceRequestModels.AddRange(TransferRequestModelsFactory.FromFirebaseObjects(snapShot));
            }
            else if (typeof(T) == typeof(MealRequest))
            {
                serviceRequestModels.AddRange(MealRequestModelsFactory.FromFirebaseObjects(snapShot));
            }
            else if (typeof(T) == typeof(SunbedRequest))
            {
                serviceRequestModels.AddRange(SunbedRequestModelsFactory.FromFirebaseObjects(snapShot));
            }
            else if (typeof(T) == typeof(HotelShopRequest))
            {
                var basicServiceRequests = BasicServiceRequestModelsFactory.FromFirebaseObjects(snapShot);

                List<HotelShopRequest> typedBasicServiceRequests = basicServiceRequests.Select(r => new HotelShopRequest(r)).ToList();

                serviceRequestModels.AddRange(typedBasicServiceRequests);
            }
            else if (typeof(T) == typeof(EarlyCheckInRequest))
            {
                var basicServiceRequests = BasicServiceRequestModelsFactory.FromFirebaseObjects(snapShot);

                List<EarlyCheckInRequest> typedBasicServiceRequests = basicServiceRequests.Select(r => new EarlyCheckInRequest(r)).ToList();

                serviceRequestModels.AddRange(typedBasicServiceRequests);
            }
            else if (typeof(T) == typeof(LateCheckOutRequest))
            {
                var basicServiceRequests = BasicServiceRequestModelsFactory.FromFirebaseObjects(snapShot);

                List<LateCheckOutRequest> typedBasicServiceRequests = basicServiceRequests.Select(r => new LateCheckOutRequest(r)).ToList();

                serviceRequestModels.AddRange(typedBasicServiceRequests);
            }
            else if (typeof(T) == typeof(BaggageRequest))
            {
                var basicServiceRequests = BasicServiceRequestModelsFactory.FromFirebaseObjects(snapShot);

                List<BaggageRequest> typedBasicServiceRequests = basicServiceRequests.Select(r => new BaggageRequest(r)).ToList();

                serviceRequestModels.AddRange(typedBasicServiceRequests);
            }
            else if (typeof(T) == typeof(ACOnDemandRequest))
            {
                var basicServiceRequests = BasicServiceRequestModelsFactory.FromFirebaseObjects(snapShot);

                List<ACOnDemandRequest> typedBasicServiceRequests = basicServiceRequests.Select(r => new ACOnDemandRequest(r)).ToList();

                serviceRequestModels.AddRange(typedBasicServiceRequests);
            }
            else if (typeof(T) == typeof(WineRequest))
            {
                serviceRequestModels.AddRange(WineRequestModelsFactory.FromFirebaseObjects(snapShot));
            }
            else if (typeof(T) == typeof(BreakfastRequest))
            {
                serviceRequestModels.AddRange(BreakfastRequestModelFactory.FromFirebaseObjects(snapShot));
            }
            else if (typeof(T) == typeof(DoNotDisturbRequest))
            {
                var basicServiceRequests = BasicServiceRequestModelsFactory.FromFirebaseObjects(snapShot);

                List<DoNotDisturbRequest> typedBasicServiceRequests = basicServiceRequests.Select(r => new DoNotDisturbRequest(r)).ToList();

                serviceRequestModels.AddRange(typedBasicServiceRequests);
            }
            else if (typeof(T) == typeof(AmenitiesRequest))
            {
                var basicServiceRequests = BasicServiceRequestModelsFactory.FromFirebaseObjects(snapShot);

                List<AmenitiesRequest> typedBasicServiceRequests = basicServiceRequests.Select(r => new AmenitiesRequest(r)).ToList();

                serviceRequestModels.AddRange(typedBasicServiceRequests);
            }

            return serviceRequestModels;
        }
    }
}

