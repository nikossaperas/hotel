using System;
using Framework.Helpers;

namespace Framework.Interfaces
{
    public interface IUrls
    {
        IConstants Constants { get; set; }

        string GetHotelConfiguration();

        string GetBasicServiceStatusUpdateUrl(string serviceType, string updateItemKey, string newStatus, string partnerInstallationId = null);

        string GetTransferRequestStatusUpdateUrl(string updateItemKey, string newStatus, string partnerInstallationId = null);

        string GetMealRequestStatusUpdateUrl(string updateItemKey, string newStatus, string partnerInstallationId = null);

        string GetWineRequestStatusUpdateUrl(string updateItemKey, string newStatus, string partnerInstallationId = null);

        string GetBreakfastRequestStatusUpdateUrl(string updateItemKey, string newStatus, string partnerInstallationId = null);

        string GetChargeTheRoomUrl(string serviceType, string requestKey);

        string GetInfosUrl(string infoOptionType);

        string GetSendMealRequestNotificationToPartnerUrl(string key);

        string GetSendWineRequestNotificationToPartnerUrl(string key);

        string GetSubmitPaymentUrl(string requestKey, string requestType, string installationId, string paymentId);

        string GetThankYouUrl();

        string GetEventsUrl();

        string GetSendTransferRequestNotificationToPartnerUrl(string key);

        string GetSendBreakfastRequestNotificationToPartnerUrl(string key);

        string GetSendBasicServiceRequestNotificationToPartnerUrl(string serviceType, string key);

        string GetMapsRoutePointsUrl(string lat1, string lon1, string lat2, string lon2);

        string GetHouseImageUrl(string imageName, int quality, int width, int height);

        string GetThingsToDoImageUrl(string imageName);

        string GetWeatherNotificationImageUrl();

        string GetMealMenuUrl();

        string GetBreakfastMenuUrl();

        string GetHotelShopProductsUrl();

        string GetBarProductsUrl();

        string GetPostMealMenuUrl();

        string GetPostBreakfastMenuUrl();

        string GetPostBarMenuUrl();

        string GetPostBarMenuItemUrl();

        string GetPostBreakfastMenuItemUrl();

        string GetPostBreakfastCategoryPhotoUrl();

        string GetPostBreakfastMenuCategoriesUrl();

        string GetPostMealMenuItemUrl();

        string GetPostMealMenuCategoriesUrl();

        string GetInfoItemImageUrl(string imageName);

        string GetVerifyPartnerUrl(string partnerCode, string partnerPassword, string installationId);

        string GetVerifyReservationUrl(string reservationId, string installationId);

        string GetRoomNumberForReservationUrl(string reservationCode);

        string GetEventsImageUrl(string imageName);

        string GetBreakfastImageUrl(string imageName, int width, int height);

        string GetHotelShopProductImageUrl(string imageName, int width, int height);

        string GetBarProductImageUrl(string imageName, int width, int height);

        string GetMealImageUrl(string imageName, int width, int height);

        string GetEventUrl(string notificationId);

        string GetAzureNotificationHubUrl();

        string GetPostBreakfastRequestUrl();

        string GetPostSunbedRequestsUrl();

        string GetPostECheckInDataUrl();

        string GetHasCustomerECheckedInUrl(string reservationCode);

        string GetPostComplaintUrl();

        string GetAllComplaintsUrl();

        string GetPostRespondToCompaintUrl();

        string GetCreateReservationUrl();

        string GetCurrentReservationsForRoomNumberUrl(string roomNumber);

        string GetAllReservationsForRoomNumberUrl(string roomNumber);

        string GetEcheckInDocumentsUrl(string reservationCode);

        string GetDeleteECheckInData(string reservationCode);

        string GetSmartRoomTurnACOffUrl(string roomNumber);

        string GetSmartRoomTurnACOnUrl(string roomNumber, string temprature, string wind);

        string GetTransferRequestCostUrl();

        string GetGifImageUrl(string imageName, int width, int height);
    }
}

