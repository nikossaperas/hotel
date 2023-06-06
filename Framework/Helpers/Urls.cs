using Framework.Common;
using Framework.Interfaces;
using Framework.Models;
using IdGen;
using System;
using static Framework.Common.Enums;

namespace Framework.Helpers
{
    public class ImperialHotelUrls : IUrls
    {
        public IConstants Constants { get; set; }

        public string GetHotelConfiguration()
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/HotelConfiguration/GetConfiguration");
        }

        public string GetBasicServiceStatusUpdateUrl(string serviceType, string updateItemKey, string newStatus, string partnerInstallationId = null)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/UpdateStatus/BasicService/{serviceType}/{updateItemKey}/{newStatus}/{partnerInstallationId ?? "NaN"}");
        }

        public string GetTransferRequestStatusUpdateUrl(string updateItemKey, string newStatus, string partnerInstallationId = null)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/UpdateStatus/TransferRequest/{updateItemKey}/{newStatus}/{partnerInstallationId ?? "NaN"}");
        }

        public string GetMealRequestStatusUpdateUrl(string updateItemKey, string newStatus, string partnerInstallationId = null)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/UpdateStatus/MealRequest/{updateItemKey}/{newStatus}/{partnerInstallationId ?? "NaN"}");
        }

        public string GetWineRequestStatusUpdateUrl(string updateItemKey, string newStatus, string partnerInstallationId = null)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/UpdateStatus/WineRequest/{updateItemKey}/{newStatus}/{partnerInstallationId ?? "NaN"}");
        }

        public string GetBreakfastRequestStatusUpdateUrl(string updateItemKey, string newStatus, string partnerInstallationId = null)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/UpdateStatus/BreakfastRequest/{updateItemKey}/{newStatus}/{partnerInstallationId ?? "NaN"}");
        }

        public string GetChargeTheRoomUrl(string serviceType, string requestKey)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/ChargeTheRoom/{requestKey}/{serviceType}");
        }

        public string GetInfosUrl(string infoOptionType)
        {
            return $"https://{Constants.ApplicationDomain}/InfoItems/{infoOptionType}?type=json" + $"&uniqueId={UrlsKeyGenrator.GetUniqueId()}";
        }

        public string GetSendMealRequestNotificationToPartnerUrl(string key)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/Notifications/SendMealRequestNotificationToPartners/{key}");
        }

        public string GetSendWineRequestNotificationToPartnerUrl(string key)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/Notifications/SendWineRequestNotificationToPartners/{key}");
        }

        public string GetSubmitPaymentUrl(string requestKey, string requestType, string installationId, string paymentId)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/Checkouts/SubmitPayment/{requestKey}/{requestType}/{installationId}/{paymentId}");
        }

        public string GetThankYouUrl()
        {
            return $"https://{Constants.ApplicationDomain}/Message/Thank%20you";
        }

        public string GetEventsUrl()
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/Events/All");
        }

        public string GetSendTransferRequestNotificationToPartnerUrl(string key)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/Notifications/SendTransferRequestNotificationToPartners/{key}");
        }

        public string GetSendBreakfastRequestNotificationToPartnerUrl(string key)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/Notifications/SendBreakfastRequestNotificationToPartners/{key}");
        }

        public string GetSendBasicServiceRequestNotificationToPartnerUrl(string serviceType, string key)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/Notifications/SendBasicServiceRequestToPartners/{serviceType}/{key}");
        }

        public string GetMapsRoutePointsUrl(string lat1, string lon1, string lat2, string lon2)
        {
            return "https://maps.googleapis.com/maps/api/directions/json?origin=" + lat1 + "," + lon1 + "&destination=" + lat2 + "," + lon2 + "&sensor=false&units=metric" + "&key=AIzaSyC-2eHkzTsaLlv8NN5GAOJKon375onGJg8";
        }

        public string GetHouseImageUrl(string imageName, int quality, int width, int height)
        {
            width = ImageDimensionRounder.RoundWidth(width);
            height = ImageDimensionRounder.RoundHeight(height);

            width = ImageDimensionRounder.GetWidth(width, height);
            height = ImageDimensionRounder.GetHeight(width, height);

            return $"https://{Constants.ApplicationDomain}/HouseImages/{imageName}/{quality}/{width}/{height}";
        }

        public string GetThingsToDoImageUrl(string imageName)
        {
            return $"https://{Constants.ApplicationDomain}/ThingsToDoItemsImages/{imageName}";
        }

        public string GetWeatherNotificationImageUrl()
        {
            return $"https://{Constants.ApplicationDomain}/Images/General/PlatformSelector_Small.jpg";
        }

        public string GetMealMenuUrl()
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/GetMealMenu");
        }

        public string GetBreakfastMenuUrl()
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/GetBreakfastMenu");
        }

        public string GetHotelShopProductsUrl()
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/GetHotelShopProducts");
        }

        public string GetBarProductsUrl()
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/GetBarProducts");
        }

        public string GetPostMealMenuUrl()
        {
            return $"https://{Constants.ApplicationDomain}/PostMealMenu";
        }

        public string GetPostBreakfastMenuUrl()
        {
            return $"https://{Constants.ApplicationDomain}/PostBreakfastMenu";
        }

        public string GetPostBarMenuUrl()
        {
            return $"https://{Constants.ApplicationDomain}/PostBarMenu";
        }

        public string GetPostBarMenuItemUrl()
        {
            return $"https://{Constants.ApplicationDomain}/AddBarMenuItem";
        }

        public string GetPostBreakfastMenuItemUrl()
        {
            return $"https://{Constants.ApplicationDomain}/AddBreakfastMenuItem";
        }

        public string GetPostBreakfastCategoryPhotoUrl()
        {
            return $"https://{Constants.ApplicationDomain}/AddBreakfastCategoryPhoto";
        }

        public string GetPostBreakfastMenuCategoriesUrl()
        {
            return $"https://{Constants.ApplicationDomain}/UpdateBreakfastMenuCategories";
        }

        public string GetPostMealMenuItemUrl()
        {
            return $"https://{Constants.ApplicationDomain}/AddMealMenuItem";
        }

        public string GetPostMealMenuCategoriesUrl()
        {
            return $"https://{Constants.ApplicationDomain}/UpdateMealMenuCategories";
        }

        public string GetInfoItemImageUrl(string imageName)
        {
            return $"https://{Constants.ApplicationDomain}/InfoItemsImages/{imageName}";
        }

        public string GetVerifyPartnerUrl(string partnerCode, string partnerPassword, string installationId)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/VerifyPartner/{partnerCode}/{partnerPassword}/{installationId}");
        }

        public string GetVerifyReservationUrl(string reservationId, string installationId)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/Reservations/VerifyReservation/{reservationId}/{installationId}");
        }

        public string GetRoomNumberForReservationUrl(string reservationCode)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/Reservations/GetRoomNumberForReservation/{reservationCode}");
        }

        public string GetEventsImageUrl(string imageName)
        {
            return $"https://{Constants.ApplicationDomain}/EventsImages/{imageName}";
        }

        public string GetBreakfastImageUrl(string imageName, int width, int height)
        {
            width = ImageDimensionRounder.RoundWidth(width);
            height = ImageDimensionRounder.RoundHeight(height);

            width = ImageDimensionRounder.GetWidth(width, height);
            height = ImageDimensionRounder.GetHeight(width, height);

            return $"https://{Constants.ApplicationDomain}/BreakfastImages/{imageName}/{width}/{height}";
        }

        public string GetHotelShopProductImageUrl(string imageName, int width, int height)
        {
            width = ImageDimensionRounder.RoundWidth(width);
            height = ImageDimensionRounder.RoundHeight(height);

            width = ImageDimensionRounder.GetWidth(width, height);
            height = ImageDimensionRounder.GetHeight(width, height);

            return $"https://{Constants.ApplicationDomain}/HotelShopProductImages/{imageName}/{width}/{height}";
        }

        public string GetBarProductImageUrl(string imageName, int width, int height)
        {
            width = ImageDimensionRounder.RoundWidth(width);
            height = ImageDimensionRounder.RoundHeight(height);

            width = ImageDimensionRounder.GetWidth(width, height);
            height = ImageDimensionRounder.GetHeight(width, height);

            return $"https://{Constants.ApplicationDomain}/BarProductImages/{imageName}/{width}/{height}";
        }

        public string GetMealImageUrl(string imageName, int width, int height)
        {
            width = ImageDimensionRounder.RoundWidth(width);
            height = ImageDimensionRounder.RoundHeight(height);

            width = ImageDimensionRounder.GetWidth(width, height);
            height = ImageDimensionRounder.GetHeight(width, height);

            return $"https://{Constants.ApplicationDomain}/MealImages/{imageName}/{width}/{height}";
        }

        public string GetEventUrl(string notificationId)
        {
            return AppendUniqueIdInQueryString($"http://{Constants.ApplicationDomain}/Events/{notificationId}");
        }

        public string GetAzureNotificationHubUrl()
        {
            return "Endpoint=sb://rthotel.servicebus.windows.net/;SharedAccessKeyName=DefaultListenSharedAccessSignature;SharedAccessKey=2ZveGFaCSyo19jdnssibr5h4ox/reVFJ3Cy6FDmsQyo=";
        }

        public string GetPostBreakfastRequestUrl()
        {
            return $"https://{Constants.ApplicationDomain}/SubmitBreakfastRequest";
        }

        public string GetPostSunbedRequestsUrl()
        {
            return $"https://{Constants.ApplicationDomain}/SubmitSunbedRequests";
        }

        public string GetPostECheckInDataUrl()
        {
            return $"https://{Constants.ApplicationDomain}/StoreECheckInData";
        }

        public string GetHasCustomerECheckedInUrl(string reservationCode)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/HasCustomerECheckedIn/{reservationCode}");
        }

        public string GetPostComplaintUrl()
        {
            return $"https://{Constants.ApplicationDomain}/NewComplaint";
        }

        public string GetAllComplaintsUrl()
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/Complaints/All");
        }

        public string GetPostRespondToCompaintUrl()
        {
            return $"https://{Constants.ApplicationDomain}/RespondToComplaint";
        }

        public string GetCreateReservationUrl()
        {
            return $"https://{Constants.ApplicationDomain}/Reservations/GetQRCode";
        }

        public string GetCurrentReservationsForRoomNumberUrl(string roomNumber)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/Reservations/GetCurrentReservationsForRoomNumber/{roomNumber}");
        }

        public string GetAllReservationsForRoomNumberUrl(string roomNumber)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/Reservations/GetAllReservationsForRoomNumber/{roomNumber}");
        }

        public string GetEcheckInDocumentsUrl(string reservationCode)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/GetECheckInData/{reservationCode}");
        }

        public string GetDeleteECheckInData(string reservationCode)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/DeleteECheckInData/{reservationCode}");
        }

        public string GetSmartRoomTurnACOffUrl(string roomNumber)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/SmartRoom/AC/Off/{roomNumber}");
        }

        public string GetSmartRoomTurnACOnUrl(string roomNumber, string temprature, string wind)
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/SmartRoom/AC/On/{roomNumber}/{temprature}/{wind}");
        }

        public string GetTransferRequestCostUrl()
        {
            return AppendUniqueIdInQueryString($"https://{Constants.ApplicationDomain}/HotelServicesCostEvaluation/GetTransferRequestCost");
        }

        public string GetGifImageUrl(string imageName, int width, int height)
        {
            return $"https://{Constants.ApplicationDomain}/GifImages/{imageName}/{width}/{height}";
        }

        private string AppendUniqueIdInQueryString(string url)
        {
            var randomId = UrlsKeyGenrator.GetUniqueId();
            return url + $"?uniqueId={randomId}";
        }
    }

    public static class UrlsKeyGenrator
    {
        private static IdGenerator Generator { get; set; }

        public static string GetUniqueId()
        {
            Init();
            return Generator.CreateId().ToString();
        }

        private static void Init()
        {
            if (Generator != null)
                return;

            int generatorid = 0;
            try
            {
                string executingAssemblyLocation = System.Reflection.Assembly.GetExecutingAssembly()?.Location;
                if (executingAssemblyLocation == null)
                    generatorid = 0;
                else if (executingAssemblyLocation.IndexOf("Hotel.Droid", 0, StringComparison.InvariantCultureIgnoreCase) != -1)
                {
                    generatorid = 1;
                }
                else if (executingAssemblyLocation.IndexOf("Hotel.iOS", 0, StringComparison.InvariantCultureIgnoreCase) != -1)
                {
                    generatorid = 2;
                }
            }
            catch (Exception)
            {

            }
            Generator = new IdGenerator(generatorid);
        }
    }

    public static class ImageDimensionRounder
    {
        public static int RoundWidth(int width)
        {
            if (width == 0)
                return 0;
            else if (width < (int)ImageWidthRoundedDimensions.W256)
                return (int)ImageWidthRoundedDimensions.W256;
            else if ((int)ImageWidthRoundedDimensions.W256 <= width && width < (int)ImageWidthRoundedDimensions.W460)
                return (int)ImageWidthRoundedDimensions.W460;
            else if ((int)ImageWidthRoundedDimensions.W460 <= width && width < (int)ImageWidthRoundedDimensions.W640)
                return (int)ImageWidthRoundedDimensions.W640;
            else if ((int)ImageWidthRoundedDimensions.W640 <= width && width < (int)ImageWidthRoundedDimensions.W800)
                return (int)ImageWidthRoundedDimensions.W800;
            else if ((int)ImageWidthRoundedDimensions.W800 <= width && width < (int)ImageWidthRoundedDimensions.W1080)
                return (int)ImageWidthRoundedDimensions.W1080;
            else if ((int)ImageWidthRoundedDimensions.W1080 <= width && width < (int)ImageWidthRoundedDimensions.W1280)
                return (int)ImageWidthRoundedDimensions.W1280;
            else if ((int)ImageWidthRoundedDimensions.W1280 <= width && width < (int)ImageWidthRoundedDimensions.W1400)
                return (int)ImageWidthRoundedDimensions.W1400;
            else if ((int)ImageWidthRoundedDimensions.W1400 <= width && width < (int)ImageWidthRoundedDimensions.W1600)
                return (int)ImageWidthRoundedDimensions.W1600;
            else //width >= 1600
                return (int)ImageWidthRoundedDimensions.W1600;
        }

        public static int RoundHeight(int height)
        {
            if (height == 0)
                return 0;
            else if (height < (int)ImageHeightRoundedDimensions.H100)
                return (int)ImageHeightRoundedDimensions.H100;
            else if ((int)ImageHeightRoundedDimensions.H100 <= height && height < (int)ImageHeightRoundedDimensions.H200)
                return (int)ImageHeightRoundedDimensions.H200;
            else if ((int)ImageHeightRoundedDimensions.H200 <= height && height < (int)ImageHeightRoundedDimensions.H400)
                return (int)ImageHeightRoundedDimensions.H400;
            else if ((int)ImageHeightRoundedDimensions.H400 <= height && height < (int)ImageHeightRoundedDimensions.H600)
                return (int)ImageHeightRoundedDimensions.H600;
            else if ((int)ImageHeightRoundedDimensions.H600 <= height && height < (int)ImageHeightRoundedDimensions.H800)
                return (int)ImageHeightRoundedDimensions.H800;
            else if ((int)ImageHeightRoundedDimensions.H800 <= height && height < (int)ImageHeightRoundedDimensions.H1024)
                return (int)ImageHeightRoundedDimensions.H1024;
            else if ((int)ImageHeightRoundedDimensions.H1024 <= height && height < (int)ImageHeightRoundedDimensions.H1200)
                return (int)ImageHeightRoundedDimensions.H1200;
            else if ((int)ImageHeightRoundedDimensions.H1200 <= height && height < (int)ImageHeightRoundedDimensions.H1400)
                return (int)ImageHeightRoundedDimensions.H1400;
            else //height >= 1400
                return (int)ImageHeightRoundedDimensions.H1400;
        }

        public static int GetWidth(int width, int height)
        {
            if (width >= height)
                return width;
            else
                return 0;
        }

        public static int GetHeight(int width, int height)
        {
            if (height > width)
                return height;
            else
                return 0;
        }
    }
}
