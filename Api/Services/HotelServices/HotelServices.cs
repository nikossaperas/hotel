using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Controllers;
using Api.Helpers.Concurrency;
using Api.Interfaces;
using Autofac.Features.Indexed;
using Framework.Common;
using Framework.Helpers;
using Framework.Interfaces;
using Framework.Models;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Api.Services.HotelServices
{
    public class HotelServices : MultitenantServiceBase, IHotelServices
    {
        private ILogger<HotelServices> Logger { get; set; }
        private IFirebaseAuthService FirebaseAuthService { get; set; }
        private IFirebaseRestClientService FirebaseRestClientService { get; set; }
        private IAzureNotificationsService AzureNotificationsService { get; set; }
        private IThreadSafetyGuard<string, ServiceRequestUpdate> ThreadSafetyGuard { get; set; }
        private IStringLocalizer<HotelController> Localizer { get; set; }
        private IHotelServicesConfigurationService HotelServicesConfigurationService { get; set; }

        public HotelServices(IHotelServicesConfigurationService hotelServicesConfigurationService, IStringLocalizer<HotelController> localizer, IAzureNotificationsService azureNotificationsService, IThreadSafetyGuard<string, ServiceRequestUpdate> threadSafetyGuard, ILogger<HotelServices> logger, IFirebaseAuthService firebaseAuthService, IFirebaseRestClientService firebaseRestClientService, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
            this.Logger = logger;
            this.FirebaseAuthService = firebaseAuthService;
            this.FirebaseRestClientService = firebaseRestClientService;
            this.ThreadSafetyGuard = threadSafetyGuard;
            this.AzureNotificationsService = azureNotificationsService;
            this.Localizer = localizer;
            this.HotelServicesConfigurationService = hotelServicesConfigurationService;
        }

        public async Task ClearServiceRequests<T>() where T : IRequestModel
        {
            try
            {
                List<T> entries = await this.FirebaseRestClientService.GetCollectionItems<T>(Utils.GetFirebaseCollectionPath<T>(this.HotelServicesConfigurationService.GetHotelConstants()));

                //Remove all service requests that made two days before
                List<T> entriesForRemoval = entries.Where(m => (Utils.GetCurrentLocalDateTime() - Utils.GetDateFromUnixTimeMilliseconds(m.RequestTime)).TotalHours >= 48).ToList();

                if (entriesForRemoval.Any())
                {
                    List<Task> tasks = new List<Task>();
                    tasks.AddRange(entriesForRemoval.Select(modelForRemoval => { return this.FirebaseRestClientService.DeleteCollectionItem<T>(modelForRemoval); }));

                    Task entriesRemovalTasks = Task.WhenAll(tasks);

                    try
                    {
                        await entriesRemovalTasks;
                    }
                    catch (Exception)
                    {
                        entriesRemovalTasks.Exception.InnerExceptions.ToList().ForEach(e => this.Logger.LogError(e, e.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }
        }

        public async Task ReconcilePendingServiceRequests<T>() where T : IRequestModel
        {
            try
            {
                List<T> inprogressServiceRequests = await GetServiceRequestsFromPropertyValue<T>("Status", ((int)Enums.TransferRequestStatus.InProgress).ToString());

                //Remove all service requests that made one day before
                List<T> entriesForRemoval = inprogressServiceRequests.Where(m => (Utils.GetCurrentLocalDateTime() - Utils.GetDateFromUnixTimeMilliseconds(m.RequestTime)).TotalHours >= 24).ToList();

                if (entriesForRemoval.Any())
                {
                    List<Task> tasks = new List<Task>();
                    tasks.AddRange(entriesForRemoval.Select(modelForRemoval =>
                    {
                        return UpdateServiceRequestStatus(typeof(T).Name, modelForRemoval.Key, (int)Enums.TransferRequestStatus.SystemCanceled, "NaN", userFirebaseToken: null, veifyFirebaseToken: false);
                    }));

                    Task entriesRemovalTasks = Task.WhenAll(tasks);

                    try
                    {
                        await entriesRemovalTasks;
                    }
                    catch (Exception)
                    {
                        entriesRemovalTasks.Exception.InnerExceptions.ToList().ForEach(e => this.Logger.LogError(e, e.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }
        }

        public async Task AutoDeclineBasicServiceRequests()
        {
            

            List<string> basicServices = new List<string> {
                Enums.HotelServices.EarlyCheckIn.ToString(),
                Enums.HotelServices.LateCheckOut.ToString(),
                Enums.RoomServices.DoNotDisturb.ToString(),
                Enums.HotelServices.Baggage.ToString(),
                Enums.RoomServices.ACOnDemand.ToString(),
                Enums.RoomServices.Amenities.ToString()
            };

            foreach (string basicService in basicServices)
            {
                string hotelServiceType = $"{basicService}Request";

                var methodInfo = typeof(HotelServices).GetMethod(nameof(GetServiceRequestsFromPropertyValue));
                var genericMethodInfo = methodInfo.MakeGenericMethod(Type.GetType($"Framework.Models.{basicService}Request,Framework"));

                dynamic awaitableReceivedRequests = genericMethodInfo.Invoke(this, new object[] { "Status", "0" });
                List<BasicServiceRequest> receivedRequests = new List<BasicServiceRequest>();
                receivedRequests = JsonConvert.DeserializeObject<List<BasicServiceRequest>>(JsonConvert.SerializeObject(await awaitableReceivedRequests)) ?? new List<BasicServiceRequest>();

                dynamic awaitablePendingRequests = genericMethodInfo.Invoke(this, new object[] { "Status", "1" });
                List<BasicServiceRequest> pendingRequests = new List<BasicServiceRequest>();
                pendingRequests = JsonConvert.DeserializeObject<List<BasicServiceRequest>>(JsonConvert.SerializeObject(await awaitablePendingRequests)) ?? new List<BasicServiceRequest>();

                List<BasicServiceRequest> requests = receivedRequests.Concat(pendingRequests).ToList();

                foreach (IRequestModel request in requests)
                {
                    DateTime requestDate = Utils.GetDateFromUnixTimeMilliseconds(request.RequestTime);
                    DateTime currentDate = Utils.GetCurrentLocalDateTime();

                    int requestMadebBeforeMinutes = this.GetApiConfiguration().Settings.ApiSettings.AutoDeclineServiceRequestsJobSettings.RequestMadeBeforeMinutes;
                    if (requestDate.Date == currentDate.Date && (currentDate - requestDate).TotalMinutes>=requestMadebBeforeMinutes)
                    {
                        await UpdateBasicServiceRequestStatus(hotelServiceType, request.Key, (int)Enums.BasicServiceRequestsStatus.Declined, "NaN", null, false);
                    }
                }
            }
        }

        public async Task AutoDeclineServiceRequests()
        {
            DateTime currentDate = Utils.GetCurrentLocalDateTime();
            int requestMadebBeforeMinutes = this.GetApiConfiguration().Settings.ApiSettings.AutoDeclineServiceRequestsJobSettings.RequestMadeBeforeMinutes;

            List<string> services = new List<string> {                
                Enums.RoomServices.Meal.ToString(),
                Enums.RoomServices.Wine.ToString(),
                Enums.RoomServices.Breakfast.ToString()
            };

            //Transfer Requests
            List<TransferRequest> receivedTransferRequests = await GetServiceRequestsFromPropertyValue<TransferRequest>("Status", "0");
            foreach (IRequestModel request in receivedTransferRequests)
            {
                DateTime requestDate = Utils.GetDateFromUnixTimeMilliseconds(request.RequestTime);
                if (requestDate.Date == currentDate.Date && (currentDate - requestDate).TotalMinutes >= requestMadebBeforeMinutes)
                {
                    await UpdateServiceRequestStatus(nameof(TransferRequest), request.Key, (int)Enums.TransferRequestStatus.Declined, "NaN", null, false);
                }
            }

            //Meal Requests
            List<MealRequest> receivedMealRequests = await GetServiceRequestsFromPropertyValue<MealRequest>("Status", "0");
            foreach (IRequestModel request in receivedMealRequests)
            {
                DateTime requestDate = Utils.GetDateFromUnixTimeMilliseconds(request.RequestTime);
                if (requestDate.Date == currentDate.Date && (currentDate - requestDate).TotalMinutes >= requestMadebBeforeMinutes)
                {
                    await UpdateServiceRequestStatus(nameof(MealRequest), request.Key, (int)Enums.MealRequestStatus.Declined, "NaN", null, false);
                }
            }

            //Wine Requests
            List<WineRequest> receivedWineRequests = await GetServiceRequestsFromPropertyValue<WineRequest>("Status", "0");
            foreach (IRequestModel request in receivedWineRequests)
            {
                DateTime requestDate = Utils.GetDateFromUnixTimeMilliseconds(request.RequestTime);
                if (requestDate.Date == currentDate.Date && (currentDate - requestDate).TotalMinutes >= requestMadebBeforeMinutes)
                {
                    await UpdateServiceRequestStatus(nameof(WineRequest), request.Key, (int)Enums.WineRequestStatus.Declined, "NaN", null, false);
                }
            }

            //Breakfast Requests
            List<BreakfastRequest> receivedBreakfastRequests = await GetServiceRequestsFromPropertyValue<BreakfastRequest>("Status", "0");
            foreach (IRequestModel request in receivedBreakfastRequests)
            {
                DateTime requestDate = Utils.GetDateFromUnixTimeMilliseconds(request.RequestTime);
                if (requestDate.Date == currentDate.Date && (currentDate - requestDate).TotalMinutes >= requestMadebBeforeMinutes)
                {
                    await UpdateServiceRequestStatus(nameof(BreakfastRequest), request.Key, (int)Enums.BasicServiceRequestsStatus.Declined, "NaN", null, false);
                }
            }
        }

        public async Task<bool> UpdateBasicServiceRequestStatus(string hotelServiceType, string requestKey, int newStatus, string partnerInstallationId, string userFirebaseToken, bool veifyFirebaseToken = true)
        {
            if (veifyFirebaseToken)
            {
                bool firebaseAuthorized = await this.FirebaseAuthService.VerifyFirebaseAuthToken(userFirebaseToken);

                if (!firebaseAuthorized)
                    throw new UnauthorizedAccessException();
            }

            bool result = default;

            try
            {
                using IDisposable access = await this.ThreadSafetyGuard.Admit(new ServiceRequestUpdate { RequestKey = requestKey });
                {
                    string collectionItemUrlPath;
                    BasicServiceRequest currentModel;

                    switch (hotelServiceType)
                    {
                        case nameof(AmenitiesRequest):
                            {
                                collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<AmenitiesRequest>(this.HotelServicesConfigurationService.GetHotelConstants(),requestKey);

                                currentModel = await this.FirebaseRestClientService.GetCollectionItem<AmenitiesRequest>(collectionItemUrlPath);

                                this.Logger.LogInformation($"Update Status Request for {hotelServiceType} with key {requestKey} - current status {currentModel.Status} - new status {(Enums.BasicServiceRequestsStatus)newStatus}");

                                break;
                            }
                        case nameof(DoNotDisturbRequest):
                            {
                                collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<DoNotDisturbRequest>(this.HotelServicesConfigurationService.GetHotelConstants(),requestKey);

                                currentModel = await this.FirebaseRestClientService.GetCollectionItem<DoNotDisturbRequest>(collectionItemUrlPath);

                                this.Logger.LogInformation($"Update Status Request for {hotelServiceType} with key {requestKey} - current status {currentModel.Status} - new status {(Enums.BasicServiceRequestsStatus)newStatus}");

                                break;
                            }
                        case nameof(EarlyCheckInRequest):
                            {
                                collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<EarlyCheckInRequest>(this.HotelServicesConfigurationService.GetHotelConstants(),requestKey);

                                currentModel = await this.FirebaseRestClientService.GetCollectionItem<EarlyCheckInRequest>(collectionItemUrlPath);

                                this.Logger.LogInformation($"Update Status Request for {hotelServiceType} with key {requestKey} - current status {currentModel.Status} - new status {(Enums.BasicServiceRequestsStatus)newStatus}");

                                break;
                            }
                        case nameof(LateCheckOutRequest):
                            {
                                collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<LateCheckOutRequest>(this.HotelServicesConfigurationService.GetHotelConstants(),requestKey);

                                currentModel = await this.FirebaseRestClientService.GetCollectionItem<LateCheckOutRequest>(collectionItemUrlPath);

                                this.Logger.LogInformation($"Update Status Request for {hotelServiceType} with key {requestKey} - current status {currentModel.Status} - new status {(Enums.BasicServiceRequestsStatus)newStatus}");

                                break;
                            }
                        case nameof(BaggageRequest):
                            {
                                collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<BaggageRequest>(this.HotelServicesConfigurationService.GetHotelConstants(),requestKey);

                                currentModel = await this.FirebaseRestClientService.GetCollectionItem<BaggageRequest>(collectionItemUrlPath);

                                this.Logger.LogInformation($"Update Status Request for {hotelServiceType} with key {requestKey} - current status {currentModel.Status} - new status {(Enums.BasicServiceRequestsStatus)newStatus}");

                                break;
                            }
                        default:
                            {
                                throw new InvalidOperationException("Invalid Hotel Service Type Name");
                            }
                    }

                    if (!ShouldUpdateBasicServiceRequest(newStatus, (int)currentModel.Status))
                        return false;

                    string jsonPatch = GetJsonPatchForStatusUpdate(currentModel.InstallationId, newStatus, partnerInstallationId);

                    result = await this.FirebaseRestClientService.UpdateCollectionItem(collectionItemUrlPath, jsonPatch);

                    if (result && ShouldSendNotificationForBasicServiceRequest(newStatus, (int)currentModel.Status))
                    {
                        _ = Task.Run(async () =>
                        {
                            string message;
                            if (newStatus == (int)Enums.BasicServiceRequestsStatus.Accepted)
                            {
                                message = this.Localizer["ServiceRequestAcceptedNotificationMessage"];
                            }
                            else if (newStatus == (int)Enums.BasicServiceRequestsStatus.Declined)
                            {
                                message = this.Localizer["ServiceRequestDeclinedNotificationMessage"];
                            }
                            else
                            {
                                return;
                            }

                            string statusString = newStatus == (int)Enums.BasicServiceRequestsStatus.Accepted ? Enums.BasicServiceRequestsStatus.Accepted.ToString() : Enums.BasicServiceRequestsStatus.Declined.ToString();
                            string data = $"{requestKey}${hotelServiceType}${statusString}";

                            string tag = currentModel.InstallationId;

                            this.Logger.LogInformation($"Sending Hotel Services Notification to tag {tag} with data {data} and message {message}");

                            await this.AzureNotificationsService.SendStatusUpdateServiceRequestNotification(message, data, tag);

                        });
                    }

                    this.Logger.LogInformation($"Update Status Request for {hotelServiceType} with key {requestKey} - current status {currentModel.Status} - new status {(Enums.BasicServiceRequestsStatus)newStatus} - Success: {result} ");
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }

            return result;
        }

        public async Task<bool> UpdateServiceRequestStatus(string hotelServiceType, string requestKey, int newStatus, string partnerInstallationId, string userFirebaseToken, bool veifyFirebaseToken = true)
        {
            if (veifyFirebaseToken)
            {
                bool firebaseAuthorized = await this.FirebaseAuthService.VerifyFirebaseAuthToken(userFirebaseToken);

                if (!firebaseAuthorized)
                    throw new UnauthorizedAccessException();

            }

            bool result = default;

            try
            {
                using IDisposable access = await this.ThreadSafetyGuard.Admit(new ServiceRequestUpdate { RequestKey = requestKey });
                {
                    string collectionItemUrlPath;
                    IRequestModel currentModel;
                    int currentStatus;
                    string installationId;
                    string jsonPatch;

                    switch (hotelServiceType)
                    {
                        case nameof(MealRequest):
                            {
                                collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<MealRequest>(this.HotelServicesConfigurationService.GetHotelConstants(),requestKey);
                                currentModel = await this.FirebaseRestClientService.GetCollectionItem<MealRequest>(collectionItemUrlPath);
                                currentStatus = (int)((MealRequest)currentModel).Status;
                                installationId = ((MealRequest)currentModel).InstallationId;
                                this.Logger.LogInformation($"Update Status Request for {hotelServiceType} with key {requestKey} - current status {((MealRequest)currentModel).Status} - new status {(Enums.MealRequestStatus)newStatus}");

                                if (!ShouldUpdateMealRequestStatus(newStatus, currentStatus))
                                {
                                    return false;
                                }

                                this.Logger.LogInformation($"Updating Status Request for {hotelServiceType} with key {requestKey} - current status {((MealRequest)currentModel).Status} - new status {(Enums.MealRequestStatus)newStatus}");
                                jsonPatch = GetJsonPatchForStatusUpdate(installationId, newStatus, partnerInstallationId);

                                break;
                            }
                        case nameof(BreakfastRequest):
                            {
                                collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<BreakfastRequest>(this.HotelServicesConfigurationService.GetHotelConstants(),requestKey);
                                currentModel = await this.FirebaseRestClientService.GetCollectionItem<BreakfastRequest>(collectionItemUrlPath);
                                currentStatus = (int)((BreakfastRequest)currentModel).Status;
                                installationId = ((BreakfastRequest)currentModel).InstallationId;
                                this.Logger.LogInformation($"Update Status Request for {hotelServiceType} with key {requestKey} - current status {((BreakfastRequest)currentModel).Status} - new status {(Enums.BasicServiceRequestsStatus)newStatus}");

                                if (!ShouldUpdateBreakfastRequestStatus(newStatus, currentStatus))
                                {
                                    return false;
                                }

                                this.Logger.LogInformation($"Updating Status Request for {hotelServiceType} with key {requestKey} - current status {((BreakfastRequest)currentModel).Status} - new status {(Enums.BasicServiceRequestsStatus)newStatus}");
                                jsonPatch = GetJsonPatchForStatusUpdate(installationId, newStatus, partnerInstallationId);

                                break;
                            }
                        case nameof(WineRequest):
                            {
                                collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<WineRequest>(this.HotelServicesConfigurationService.GetHotelConstants(),requestKey);
                                currentModel = await this.FirebaseRestClientService.GetCollectionItem<WineRequest>(collectionItemUrlPath);
                                currentStatus = (int)((WineRequest)currentModel).Status;
                                installationId = ((WineRequest)currentModel).InstallationId;
                                this.Logger.LogInformation($"Update Status Request for {hotelServiceType} with key {requestKey} - current status {((WineRequest)currentModel).Status} - new status {(Enums.WineRequestStatus)newStatus}");

                                if (!ShouldUpdateWineRequestStatus(newStatus, currentStatus))
                                {
                                    return false;
                                }

                                this.Logger.LogInformation($"Updating Status Request for {hotelServiceType} with key {requestKey} - current status {((WineRequest)currentModel).Status} - new status {(Enums.WineRequestStatus)newStatus}");
                                jsonPatch = GetJsonPatchForStatusUpdate(installationId, newStatus, partnerInstallationId);

                                break;
                            }
                        case nameof(TransferRequest):
                            {
                                collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<TransferRequest>(this.HotelServicesConfigurationService.GetHotelConstants(),requestKey);
                                currentModel = await this.FirebaseRestClientService.GetCollectionItem<TransferRequest>(collectionItemUrlPath);
                                currentStatus = (int)((TransferRequest)currentModel).Status;
                                installationId = ((TransferRequest)currentModel).InstallationId;
                                this.Logger.LogInformation($"Update Status Request for {hotelServiceType} with key {requestKey} - current status {((TransferRequest)currentModel).Status} - new status {(Enums.TransferRequestStatus)newStatus}");

                                if (!ShouldUpdateTransferRequestStatus(newStatus, currentStatus))
                                {
                                    return false;
                                }

                                this.Logger.LogInformation($"Updating Status Request for {hotelServiceType} with key {requestKey} - current status {((TransferRequest)currentModel).Status} - new status {(Enums.TransferRequestStatus)newStatus}");
                                jsonPatch = GetJsonPatchForStatusUpdate(installationId, newStatus, partnerInstallationId);

                                break;
                            }
                        default:
                            {
                                throw new InvalidOperationException();
                            }
                    }

                    result = await this.FirebaseRestClientService.UpdateCollectionItem(collectionItemUrlPath, jsonPatch);

                    switch (hotelServiceType)
                    {
                        case nameof(MealRequest):
                            {
                                this.Logger.LogInformation($"Updated Status Result for {hotelServiceType} with key {requestKey} - current status {(Enums.MealRequestStatus)currentStatus} - new status {(Enums.MealRequestStatus)newStatus} - Success: {result} ");
                                break;
                            }
                        case nameof(BreakfastRequest):
                            {
                                this.Logger.LogInformation($"Updated Status Result for {hotelServiceType} with key {requestKey} - current status {(Enums.BasicServiceRequestsStatus)currentStatus} - new status {(Enums.BasicServiceRequestsStatus)newStatus} - Success: {result} ");
                                break;
                            }
                        case nameof(WineRequest):
                            {
                                this.Logger.LogInformation($"Updated Status Result for {hotelServiceType} with key {requestKey} - current status {(Enums.WineRequestStatus)currentStatus} - new status {(Enums.WineRequestStatus)newStatus} - Success: {result} ");
                                break;
                            }
                        case nameof(TransferRequest):
                            {
                                this.Logger.LogInformation($"Updated Status Result for {hotelServiceType} with key {requestKey} - current status {(Enums.TransferRequestStatus)currentStatus} - new status {(Enums.TransferRequestStatus)newStatus} - Success: {result} ");
                                break;
                            }
                    }

                    //Send notification only for Breakfast Request 
                    if (result && hotelServiceType == nameof(BreakfastRequest) && ShouldSendNotificationForBreakfastServiceRequest(newStatus, currentStatus))
                    {
                        _ = Task.Run(async () =>
                        {
                            string message;
                            if (newStatus == (int)Enums.BasicServiceRequestsStatus.Accepted)
                            {
                                message = this.Localizer["ServiceRequestAcceptedNotificationMessage"];
                            }
                            else if (newStatus == (int)Enums.BasicServiceRequestsStatus.Declined)
                            {
                                message = this.Localizer["ServiceRequestDeclinedNotificationMessage"];
                            }
                            else
                            {
                                return;
                            }

                            string statusString = newStatus == (int)Enums.BasicServiceRequestsStatus.Accepted ? Enums.BasicServiceRequestsStatus.Accepted.ToString() : Enums.BasicServiceRequestsStatus.Declined.ToString();
                            string data = $"{requestKey}${hotelServiceType}${statusString}";

                            string tag = installationId;

                            this.Logger.LogInformation($"Sending Hotel Services Notification to tag {tag} with data {data} and message {message}");

                            await this.AzureNotificationsService.SendStatusUpdateServiceRequestNotification(message, data, tag);

                        });
                    }
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }

            return result;
        }

        public async Task<bool> ChargeTheRoom(string requestKey, string requestType, string userFirebaseToken)
        {
            try
            {
                this.Logger.LogInformation("Charging the Room for request with key:" + requestKey);

                bool firebaseAuthorized = await this.FirebaseAuthService.VerifyFirebaseAuthToken(userFirebaseToken);

                if (!firebaseAuthorized)
                    throw new UnauthorizedAccessException();

                string collectionItemUrlPath;
                string installationId;
                int newStatus;
                switch (requestType)
                {
                    case nameof(MealRequest):
                        {
                            collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<MealRequest>(this.HotelServicesConfigurationService.GetHotelConstants(),requestKey);
                            MealRequest currentModel = await this.FirebaseRestClientService.GetCollectionItem<MealRequest>(collectionItemUrlPath);
                            installationId = currentModel.InstallationId;
                            newStatus = (int)Enums.MealRequestStatus.Paid;
                            break;
                        }
                    case nameof(WineRequest):
                        {
                            collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<WineRequest>(this.HotelServicesConfigurationService.GetHotelConstants(),requestKey);
                            WineRequest currentModel = await this.FirebaseRestClientService.GetCollectionItem<WineRequest>(collectionItemUrlPath);
                            installationId = currentModel.InstallationId;
                            newStatus = (int)Enums.MealRequestStatus.Paid;
                            break;
                        }
                    case nameof(TransferRequest):
                        {
                            collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<TransferRequest>(this.HotelServicesConfigurationService.GetHotelConstants(),requestKey);
                            TransferRequest currentModel = await this.FirebaseRestClientService.GetCollectionItem<TransferRequest>(collectionItemUrlPath);
                            installationId = currentModel.InstallationId;
                            newStatus = (int)Enums.TransferRequestStatus.Paid;
                            break;
                        }
                    default:
                        {
                            throw new InvalidOperationException();
                        }
                }

                string jsonUpdatedPaymentInfoPatch = "{" +
                                                            $"\"Status\":{newStatus}"
                                                            + "," +
                                                            $"\"InstallationId_Status\":\"{installationId}_{newStatus}\""
                                                            + "," +
                                                            $"\"PaymentMethod\":\"{Enums.PaymentMethods.ChargeTheRoom}\""
                                                      + "}";

                return await this.FirebaseRestClientService.UpdateCollectionItem(collectionItemUrlPath, jsonUpdatedPaymentInfoPatch);
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                return false;
            }
        }

        public async Task<List<T>> GetServiceRequestsFromPropertyValue<T>(string filterProperty, string filterValue) where T : IRequestModel
        {
            List<T> results = null;
            try
            {
                string collectionItemUrlPath = Utils.GetFirebaseCollectionItemWithFilterPath<T>(this.HotelServicesConfigurationService.GetHotelConstants(),filterProperty, filterValue);
                results = await this.FirebaseRestClientService.GetCollectionItems<T>(collectionItemUrlPath);
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }

            return results ?? new List<T>();
        }

        public async Task<List<T>> GetRequestsForRoomNumber<T>(string roomNumber) where T : IRequestModel
        {
            try
            {
                return await GetServiceRequestsFromPropertyValue<T>("RoomNumber", roomNumber);
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }

            return null;
        }

        public async Task<IRequestModel> GetLatestAcceptedBaggageRequest(string roomNumber)
        {
            List<BaggageRequest> baggageRequests = await GetRequestsForRoomNumber<BaggageRequest>(roomNumber);

            if (baggageRequests == null || !baggageRequests.Any())
                return null;

            BaggageRequest latestAcceptedBaggageRequest = baggageRequests.Where(request => request.Status == Enums.BasicServiceRequestsStatus.Accepted).OrderByDescending(r => Utils.GetDateFromUnixTimeMilliseconds(r.RequestTime)).FirstOrDefault();

            return latestAcceptedBaggageRequest;
        }

        public async Task<string> CreateInProgressRequest<T>(T requestModel) where T : IRequestModel
        {
            string result = null;
            try
            {
                string collectionItemUrlPath = Utils.GetFirebaseCollectionPath<T>(this.HotelServicesConfigurationService.GetHotelConstants());

                if (requestModel is IOptionalPropertiesSerializationModel optionalPropertiesSerializationModel)
                    optionalPropertiesSerializationModel.SkipBasicPropertiesSerialization = true;

                string jsonString = JsonConvert.SerializeObject(requestModel);

                result = await this.FirebaseRestClientService.CreateCollectionItem<T>(collectionItemUrlPath, jsonString);
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }

            return result;
        }

        public async Task<bool> UpdateInProgressRequest<T>(T requestModel) where T : IRequestModel
        {
            try
            {
                string collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<T>(this.HotelServicesConfigurationService.GetHotelConstants(),requestModel.Key);

                if (requestModel is IOptionalPropertiesSerializationModel optionalPropertiesSerializationModel)
                    optionalPropertiesSerializationModel.SkipBasicPropertiesSerialization = true;

                string jsonString = JsonConvert.SerializeObject(requestModel);

                return await this.FirebaseRestClientService.UpdateCollectionItem(collectionItemUrlPath, jsonString);
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        public async Task<bool> DeleteCollection<T>() where T : IRequestModel
        {
            try
            {
                return await this.FirebaseRestClientService.DeleteCollection<T>();
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                return false;
            }
        }

        private bool ShouldUpdateMealRequestStatus(int newStatus, int currentStatus)
        {
            //From Received to Accepted 
            if (newStatus == (int)Enums.MealRequestStatus.Accepted)
            {
                if (currentStatus == (int)Enums.MealRequestStatus.Received)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            //From Received to Declined
            else if (newStatus == (int)Enums.MealRequestStatus.Declined)
            {
                if (currentStatus == (int)Enums.MealRequestStatus.Received)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if (newStatus == (int)Enums.MealRequestStatus.UserCanceled)
            {
                //From Paid to UserCanceled
                if (currentStatus == (int)Enums.MealRequestStatus.Paid)
                {
                    //Do the update
                    return true;
                }
                //From Received to User Canceled
                else if (currentStatus == (int)Enums.MealRequestStatus.Received)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if (newStatus == (int)Enums.MealRequestStatus.Completed)
            {
                //From Paid to Completed
                if (currentStatus == (int)Enums.MealRequestStatus.Paid)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }

            return false;
        }

        private bool ShouldUpdateWineRequestStatus(int newStatus, int currentStatus)
        {
            //From Received to Accepted 
            if (newStatus == (int)Enums.WineRequestStatus.Accepted)
            {
                if (currentStatus == (int)Enums.WineRequestStatus.Received)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            //From Received to Declined
            else if (newStatus == (int)Enums.WineRequestStatus.Declined)
            {
                if (currentStatus == (int)Enums.WineRequestStatus.Received)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if (newStatus == (int)Enums.WineRequestStatus.UserCanceled)
            {
                //From Paid to UserCanceled
                if (currentStatus == (int)Enums.WineRequestStatus.Paid)
                {
                    return false;
                }
                //From Received to User Canceled
                else if (currentStatus == (int)Enums.WineRequestStatus.Received)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if (newStatus == (int)Enums.WineRequestStatus.Completed)
            {
                //From Paid to Completed
                if (currentStatus == (int)Enums.WineRequestStatus.Paid)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }

            return false;
        }

        private bool ShouldUpdateBreakfastRequestStatus(int newStatus, int currentStatus)
        {
            //From Received or Keep to Accepted 
            if (newStatus == (int)Enums.BasicServiceRequestsStatus.Accepted)
            {
                if (currentStatus == (int)Enums.BasicServiceRequestsStatus.Received || currentStatus == (int)Enums.BasicServiceRequestsStatus.Keep)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            //From Received to Keep
            else if (newStatus == (int)Enums.BasicServiceRequestsStatus.Keep)
            {
                if (currentStatus == (int)Enums.BasicServiceRequestsStatus.Received)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            //From Received or Keep to Declined
            else if (newStatus == (int)Enums.BasicServiceRequestsStatus.Declined)
            {
                if (currentStatus == (int)Enums.BasicServiceRequestsStatus.Received || currentStatus == (int)Enums.BasicServiceRequestsStatus.Keep)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            //From Received or Keep to User Canceled
            else if (newStatus == (int)Enums.BasicServiceRequestsStatus.UserCanceled)
            {
                //From Received to User Canceled
                if (currentStatus == (int)Enums.BasicServiceRequestsStatus.Received || currentStatus == (int)Enums.BasicServiceRequestsStatus.Keep)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            //From Any Status to SystemCanceled
            else if (newStatus == (int)Enums.BasicServiceRequestsStatus.SystemCanceled)
            {
                //Do the update
                return true;
            }

            return false;
        }

        private bool ShouldUpdateTransferRequestStatus(int newStatus, int currentStatus)
        {
            //From Received to Accepted 
            if (newStatus == (int)Enums.TransferRequestStatus.Accepted)
            {
                if (currentStatus == (int)Enums.TransferRequestStatus.Received)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            //From Received to Declined
            else if (newStatus == (int)Enums.TransferRequestStatus.Declined)
            {
                if (currentStatus == (int)Enums.TransferRequestStatus.Received)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            //From Paid to InProgress
            else if (newStatus == (int)Enums.TransferRequestStatus.InProgress)
            {
                if (currentStatus == (int)Enums.TransferRequestStatus.Paid)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            //From Paid to Pending
            else if (newStatus == (int)Enums.TransferRequestStatus.Pending)
            {
                if (currentStatus == (int)Enums.TransferRequestStatus.Paid)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            //From InProgress to DriverCanceled
            else if (newStatus == (int)Enums.TransferRequestStatus.DriverCanceled)
            {
                if (currentStatus == (int)Enums.TransferRequestStatus.InProgress)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if (newStatus == (int)Enums.TransferRequestStatus.UserCanceled)
            {
                //From Received to UserCanceled
                if (currentStatus == (int)Enums.TransferRequestStatus.Received)
                {
                    //Do the update
                    return true;
                }
                //From InProgress to UserCanceled
                else if (currentStatus == (int)Enums.TransferRequestStatus.InProgress)
                {
                    //Do the update
                    return true;
                }
                //From Paid to UserCanceled
                else if (currentStatus == (int)Enums.TransferRequestStatus.Paid)
                {
                    return false;
                }
                else
                {
                    return false;
                }
            }
            //From InProgress to Completed
            else if (newStatus == (int)Enums.TransferRequestStatus.Completed)
            {
                if (currentStatus == (int)Enums.TransferRequestStatus.InProgress)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            //From any Status to System Canceled
            else if (newStatus == (int)Enums.TransferRequestStatus.SystemCanceled)
            {
                return true;
            }

            return false;
        }

        private bool ShouldUpdateBasicServiceRequest(int newStatus, int currentStatus)
        {
            //From Received or Keep to Accepted 
            if (newStatus == (int)Enums.BasicServiceRequestsStatus.Accepted)
            {
                if (currentStatus == (int)Enums.BasicServiceRequestsStatus.Received || currentStatus == (int)Enums.BasicServiceRequestsStatus.Keep)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            //From Received or Keep to Declined
            else if (newStatus == (int)Enums.BasicServiceRequestsStatus.Declined)
            {
                if (currentStatus == (int)Enums.BasicServiceRequestsStatus.Received || currentStatus == (int)Enums.BasicServiceRequestsStatus.Keep)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            //From Received to Keep 
            else if (newStatus == (int)Enums.BasicServiceRequestsStatus.Keep)
            {
                if (currentStatus == (int)Enums.BasicServiceRequestsStatus.Received)
                {
                    //Do the update
                    return true;
                }
                else
                {
                    return false;
                }
            }
            //Form any Status other than Keep to UserCanceled
            else if (newStatus == (int)Enums.BasicServiceRequestsStatus.UserCanceled)
            {
                //if current Status is Keep/SystemCanceled/UserCanceled, do not update
                if (currentStatus == (int)Enums.BasicServiceRequestsStatus.Keep ||
                    currentStatus == (int)Enums.BasicServiceRequestsStatus.SystemCanceled ||
                    currentStatus == (int)Enums.BasicServiceRequestsStatus.UserCanceled)
                {
                    return false;
                }
                //Any other
                else
                {
                    return true;
                }
            }
            //From any Status to System Canceled
            else if (newStatus == (int)Enums.BasicServiceRequestsStatus.SystemCanceled)
            {
                return true;
            }
            return false;
        }

        private bool ShouldSendNotificationForBasicServiceRequest(int newStatus, int currentStatus)
        {
            //From Received or Keep to Accepted 
            if (newStatus == (int)Enums.BasicServiceRequestsStatus.Accepted)
            {
                if (currentStatus == (int)Enums.BasicServiceRequestsStatus.Keep)
                {
                    //Send Notification
                    return true;
                }
                else
                {
                    return false;
                }
            }
            //From Received or Keep to Declined
            else if (newStatus == (int)Enums.BasicServiceRequestsStatus.Declined)
            {
                if (currentStatus == (int)Enums.BasicServiceRequestsStatus.Keep)
                {
                    //Send Notification
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        private bool ShouldSendNotificationForBreakfastServiceRequest(int newStatus, int currentStatus)
        {
            //From Keep to Accepted 
            if (newStatus == (int)Enums.BasicServiceRequestsStatus.Accepted)
            {
                if (currentStatus == (int)Enums.BasicServiceRequestsStatus.Keep)
                {
                    //Send Notification
                    return true;
                }
                else
                {
                    return false;
                }
            }
            //From Keep to Declined
            else if (newStatus == (int)Enums.BasicServiceRequestsStatus.Declined)
            {
                if (currentStatus == (int)Enums.BasicServiceRequestsStatus.Keep)
                {
                    //Send Notification
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        private string GetJsonPatchForStatusUpdate(string installationId, int newStatus, string partnerInstallationId)
        {
            string jsonUpdatePart;

            if (string.Equals(partnerInstallationId, "NaN", StringComparison.OrdinalIgnoreCase))
            {
                jsonUpdatePart = "{" +
                                 $"\"Status\":{newStatus}"
                                 + "," +
                                 $"\"InstallationId_Status\":\"{installationId}_{newStatus}\""
                                 +
                                 "}";
            }
            else
            {
                jsonUpdatePart = "{" +
                                 $"\"Status\":{newStatus}"
                                 + "," +
                                 $"\"PartnerInstallationId\":\"{partnerInstallationId}\""
                                 + "," +
                                 $"\"InstallationId_Status\":\"{installationId}_{newStatus}\""
                                 +
                                 "}";

            }

            return jsonUpdatePart;
        }
    }
}
