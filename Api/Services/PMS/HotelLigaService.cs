using Api.Interfaces;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Globalization;
using Quartz.Impl.Triggers;

namespace Api.Services.PMS
{
    public class HotelLigaService : IPMSService
    {
        //RESERVATION STATUSES
        //"id": 1,"title": "Tentative"
        //"id": 2,"title": "New (from channel)"
        //"id": 3,"title": "Confirmed"
        //"id": 4,"title": "Checked-in"
        //"Id": ?,"title": "Cancelled (from channel)"
        //"id": 7,"title": "Cancelled confirmed"
        //"id": 9,"title": "No show"

        private ILogger<HotelLigaService> Logger { get; set; }
        private IKeyGenerator KeyGenerator { get; set; }
        public HotelLigaService(IKeyGenerator keyGenerator, ILogger<HotelLigaService> logger)
        {
            this.Logger = logger;
            this.KeyGenerator = keyGenerator;
        }

        public async Task<List<Framework.Models.Reservation>> GetLatestReservations(string lastProcessedPMSReservationId)
        {
            try
            {
                string cookieValue = await LogIn();
                await Preperation(cookieValue);
                await PrepareSession(cookieValue);
                return await GetLatestReservations(cookieValue, lastProcessedPMSReservationId);
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        public async Task<List<Framework.Models.Reservation>> GetCheckedInReservations(List<string> PMSreservationIds)
        {
            List<Framework.Models.Reservation> results = new List<Framework.Models.Reservation>();

            try
            {
                string cookieValue = await LogIn();
                await Preperation(cookieValue);
                await PrepareSession(cookieValue);

                foreach (string PMSreservationId in PMSreservationIds)
                { 
                    try
                    {
                        bool isGroupReservation = await GetIsGroupReservation(cookieValue, int.Parse(PMSreservationId));
                        if (isGroupReservation)
                            continue;

                        GetExistingReservationDataResponse getExistingReservationDataResponse = await GetExistingReservationData(cookieValue, int.Parse(PMSreservationId));
                        GetWindowMetadataResponse getWindowMetadataResponse = await GetWindowMetadata(cookieValue);

                        Status reservationConfirmedStatus = getExistingReservationDataResponse.records.statuses.FirstOrDefault(s => s.title == "Checked-in");
                        if (reservationConfirmedStatus != null && getExistingReservationDataResponse.records.reservation.reservationStatusId == reservationConfirmedStatus.id)
                        {
                            Framework.Models.Reservation checkedInReservation = new Framework.Models.Reservation
                            {
                                ReservationCode = GetReservationCode(),
                                EMail = getExistingReservationDataResponse.records.customer.email.ToString(),
                                CheckInDate = ParseReservationDate(getExistingReservationDataResponse.records.reservation.dateFrom.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture)),
                                CheckOutDate = ParseReservationDate(getExistingReservationDataResponse.records.reservation.dateTo.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture)),
                                RoomNumber = getWindowMetadataResponse.records.rooms.FirstOrDefault(r => r.id == getExistingReservationDataResponse.records.reservation.roomId)?.title?.ToString().Split(' ').FirstOrDefault()?.Trim(),
                                PMSReservationId = PMSreservationId
                            };
                            results.Add(checkedInReservation);
                        }
                    }
                    catch(Exception ex)
                    {
                        this.Logger.LogError(ex, ex.Message);
                    }
                }

                return results;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        public async Task<List<Framework.Models.Reservation>> GetCancelledReservations(List<string> PMSreservationIds)
        {
            List<Framework.Models.Reservation> results = new List<Framework.Models.Reservation>();

            try
            {
                string cookieValue = await LogIn();
                await Preperation(cookieValue);
                await PrepareSession(cookieValue);

                foreach (string PMSreservationId in PMSreservationIds)
                {
                    GetExistingReservationDataResponse getExistingReservationDataResponse = await GetExistingReservationData(cookieValue, int.Parse(PMSreservationId));
                    GetWindowMetadataResponse getWindowMetadataResponse = await GetWindowMetadata(cookieValue);

                    Status reservationConfirmedStatus = getExistingReservationDataResponse.records.statuses.FirstOrDefault(s => s.title.StartsWith("Cancelled"));

                    if (reservationConfirmedStatus != null && getExistingReservationDataResponse.records.reservation.reservationStatusId == reservationConfirmedStatus.id)
                    {
                        Framework.Models.Reservation checkedInReservation = new Framework.Models.Reservation
                        {
                            ReservationCode = GetReservationCode(),
                            EMail = getExistingReservationDataResponse.records.customer.email.ToString(),
                            CheckInDate = ParseReservationDate(getExistingReservationDataResponse.records.reservation.dateFrom.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture)),
                            CheckOutDate = ParseReservationDate(getExistingReservationDataResponse.records.reservation.dateTo.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture)),
                            RoomNumber = getWindowMetadataResponse.records.rooms.FirstOrDefault(r => r.id == getExistingReservationDataResponse.records.reservation.roomId)?.title?.ToString().Split(' ').FirstOrDefault()?.Trim(),
                            PMSReservationId = PMSreservationId
                        };
                        results.Add(checkedInReservation);
                    }
                }

                return results;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }


        private async Task<string> LogIn()
        {
            string hotelLigaLogIn = "https://admin.hoteliga.com/User/Login";

            HttpClient httpClient = null;
            try
            {
                var cookiesContainer = new CookieContainer();
                httpClient = new HttpClient(new HttpClientHandler { CookieContainer = cookiesContainer });

                var formContent = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("username", "night"),
                    new KeyValuePair<string, string>("password", "Nancy12"),
                    new KeyValuePair<string, string>("domains", "Anatolia")
                });

                HttpResponseMessage response = await httpClient.PostAsync(hotelLigaLogIn, formContent);
                var stringContent = await response.Content.ReadAsStringAsync();
                IEnumerable<Cookie> responseCookies = cookiesContainer.GetCookies(new Uri(hotelLigaLogIn)).Cast<Cookie>();

                string cookieValue = String.Join(";", responseCookies.Select(c => $"{c.Name}={c.Value} "));

                return cookieValue;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
            finally
            {
                httpClient?.Dispose();
            }
        }

        private async Task<List<Framework.Models.Reservation>> GetLatestReservations(string cookieValue, string lastProcessedPMSReservationId)
        {
            List<Framework.Models.Reservation> latestReservations = new List<Framework.Models.Reservation>();

            for (int i = 0; i < int.MaxValue; i++) //For all pages
            {
                bool breakOnNextPage = false;

                GetReservationsResponse reservationsResponse = await GetReservationsBatch(cookieValue, i);

                if (!reservationsResponse.records.Any())
                    breakOnNextPage = true;
                else
                {
                    var orderedReservations = reservationsResponse.records.OrderBy(c => c.reservationId);

                    for (int j = 0; j <= orderedReservations.Count() - 1; j++)
                    {
                        Record pmsReservationRecord = orderedReservations.ElementAt(j);

                        if (pmsReservationRecord.reservationId <= int.Parse(lastProcessedPMSReservationId))
                        {
                            continue;
                        }
                        else
                        {
                            GetExistingReservationDataResponse getExistingReservationDataResponse = await GetExistingReservationData(cookieValue, pmsReservationRecord.reservationId);

                            string email = getExistingReservationDataResponse.records.customer.email.ToString();
                            Status reservationConfirmedStatus = getExistingReservationDataResponse.records.statuses.FirstOrDefault(s => s.title == "Confirmed");
                            Status reservationCheckedInStatus = getExistingReservationDataResponse.records.statuses.FirstOrDefault(s => s.title == "Checked-in");
                            Status reservationNewFromChannelInStatus = getExistingReservationDataResponse.records.statuses.FirstOrDefault(s => s.title == "New (from channel)");

                            //If no Email OR (not Confirmed and not Checked-In and not New From Channel)
                            if (string.IsNullOrEmpty(email) || (reservationConfirmedStatus == null && reservationCheckedInStatus == null && reservationNewFromChannelInStatus == null))
                                continue;

                            List<int> newReservationStatusIds = new List<int>();
                            if (reservationConfirmedStatus?.id != null)
                                newReservationStatusIds.Add((int)reservationConfirmedStatus?.id);
                            if (reservationCheckedInStatus?.id != null)
                                newReservationStatusIds.Add((int)reservationCheckedInStatus?.id);
                            if (reservationNewFromChannelInStatus?.id != null)
                                newReservationStatusIds.Add((int)reservationNewFromChannelInStatus?.id);

                            if (newReservationStatusIds.Contains(getExistingReservationDataResponse.records.reservation.reservationStatusId))
                            {
                                latestReservations.Add(new Framework.Models.Reservation
                                {
                                    ReservationCode = GetReservationCode(),
                                    EMail = email,
                                    CheckInDate = ParseReservationDate(getExistingReservationDataResponse.records.reservation.dateFrom.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture)),
                                    CheckOutDate = ParseReservationDate(getExistingReservationDataResponse.records.reservation.dateTo.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture)),
                                    RoomNumber = (default(int)).ToString(),
                                    PMSReservationId = pmsReservationRecord.reservationId.ToString()
                                });
                            }
                        }

                        //On the last iteration check if we need to move to the next page
                        if (j == (orderedReservations.Count() - 1))
                        {
                            if (orderedReservations.Select(r => r.reservationId).ToList().Contains(int.Parse(lastProcessedPMSReservationId)))
                            {
                                breakOnNextPage = true;
                                break;
                            }
                        }
                    }
                }

                if (breakOnNextPage)
                    break;
            }

            return latestReservations;
        }

        private DateTime ParseReservationDate(string datestring)
        {
            try
            {
                return DateTime.ParseExact(datestring, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                this.Logger.LogError($"{nameof(HotelLigaService)} - {nameof(ParseReservationDate)} - {ex.Message}");
                throw;
            }
        }

        private string GetReservationCode()
        {
            //Adding dash en every 6 chars
            return Regex.Replace(this.KeyGenerator.GetUniqueId(), ".{6}(?!$)", "$0-");
        }

        private async Task Preperation(string cookieValue)
        {
            string hotelLigaPreperation = "https://admin.hoteliga.com/Preparation";

            HttpClientHandler handler = new HttpClientHandler() { UseCookies = false };
            HttpClient httpClient = null;
            try
            {
                httpClient = new HttpClient(handler) { BaseAddress = new Uri(hotelLigaPreperation) };
                var message = new HttpRequestMessage(HttpMethod.Get, new Uri(hotelLigaPreperation));
                message.Headers.Add("Cookie", cookieValue);
                HttpResponseMessage result = await httpClient.SendAsync(message);
                await result.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
            finally
            {
                httpClient?.Dispose();
            }
        }

        private async Task PrepareSession(string cookieValue)
        {
            string hotelLigaPrepereSession = "https://admin.hoteliga.com/Preparation/PrepareSession";

            HttpClientHandler handler = new HttpClientHandler() { UseCookies = false };
            HttpClient httpClient = null;
            try
            {
                httpClient = new HttpClient(handler) { BaseAddress = new Uri(hotelLigaPrepereSession) };
                var message = new HttpRequestMessage(HttpMethod.Get, new Uri(hotelLigaPrepereSession));
                message.Headers.Add("Cookie", cookieValue);
                HttpResponseMessage result = await httpClient.SendAsync(message);
                await result.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
            finally
            {
                httpClient?.Dispose();
            }
        }

        private async Task<GetReservationsResponse> GetReservationsBatch(string cookieValue, int startRecord)
        {
            string hotelLigaGetReservations = "https://admin5.hoteliga.com/Reservation/GetReservations";

            HttpClientHandler handler = new HttpClientHandler() { UseCookies = false };
            HttpClient httpClient = null;
            try
            {
                httpClient = new HttpClient(handler) { BaseAddress = new Uri(hotelLigaGetReservations) };

                var reservationsParameters = new ReservationsRetrievalParameters
                {
                    dateTypeId = -1,
                    nameFormat = 2,
                    startRecord = startRecord * 10,//Get pages of ten records
                    recordsPerPage = 10,
                    orderField = "reservationId",
                    orderDirection = 1,
                    isSystem = 0
                };

                HttpRequestMessage message = new HttpRequestMessage(HttpMethod.Post, new Uri(hotelLigaGetReservations));
                message.Headers.Add("Cookie", cookieValue);
                message.Content = new StringContent(JsonConvert.SerializeObject(reservationsParameters), Encoding.UTF8, "application/json");

                HttpResponseMessage result = await httpClient.SendAsync(message);
                string getReservationsJsonString = await result.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<GetReservationsResponse>(getReservationsJsonString);
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
            finally
            {
                httpClient?.Dispose();
            }
        }

        private async Task<GetExistingReservationDataResponse> GetExistingReservationData(string cookieValue, int pmsReservationId)
        {
            string hotelLigaReservationData = "https://admin5.hoteliga.com/Reservation/ReservationWindowMetadataExisting?reservationId=" + pmsReservationId;

            HttpClientHandler handler = new HttpClientHandler() { UseCookies = false };
            HttpClient httpClient = null;
            try
            {
                httpClient = new HttpClient(handler) { BaseAddress = new Uri(hotelLigaReservationData) };
                var message = new HttpRequestMessage(HttpMethod.Get, new Uri(hotelLigaReservationData));
                message.Headers.Add("Cookie", cookieValue);
                HttpResponseMessage result = await httpClient.SendAsync(message);
                string getExistingReservationDataResponseJsonString = await result.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<GetExistingReservationDataResponse>(getExistingReservationDataResponseJsonString);
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
            finally
            {
                httpClient?.Dispose();
            }
        }

        private async Task<GetWindowMetadataResponse> GetWindowMetadata(string cookieValue)
        {
            string hotelLigaWindowMetaData = "https://admin5.hoteliga.com/Reservation/ReservationWindowMetadata";

            HttpClientHandler handler = new HttpClientHandler() { UseCookies = false };
            HttpClient httpClient = null;
            try
            {
                httpClient = new HttpClient(handler) { BaseAddress = new Uri(hotelLigaWindowMetaData) };
                var message = new HttpRequestMessage(HttpMethod.Get, new Uri(hotelLigaWindowMetaData));
                message.Headers.Add("Cookie", cookieValue);
                HttpResponseMessage result = await httpClient.SendAsync(message);
                string getExistingReservationDataResponseJsonString = await result.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<GetWindowMetadataResponse>(getExistingReservationDataResponseJsonString);
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
            finally
            {
                httpClient?.Dispose();
            }
        }

        private async Task<bool> GetIsGroupReservation(string cookieValue, int pmsReservationId)
        {
            string hotelLigaGroupData = "https://admin5.hoteliga.com/Reservation/GetGroupedReservations2?id=" + pmsReservationId;

            HttpClientHandler handler = new HttpClientHandler() { UseCookies = false };
            HttpClient httpClient = null;
            try
            {
                httpClient = new HttpClient(handler) { BaseAddress = new Uri(hotelLigaGroupData) };
                var message = new HttpRequestMessage(HttpMethod.Get, new Uri(hotelLigaGroupData));
                message.Headers.Add("Cookie", cookieValue);
                HttpResponseMessage result = await httpClient.SendAsync(message);
                string getGroupReservationDataResponseJsonString = await result.Content.ReadAsStringAsync();
                GroupResponse groupeResponse = JsonConvert.DeserializeObject<GroupResponse>(getGroupReservationDataResponseJsonString);

                return groupeResponse.totalRecordsCount > 0;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
            finally
            {
                httpClient?.Dispose();
            }
        }
    }


    public class GroupRecord
    {
        public int id { get; set; }
        public DateTime dateFrom { get; set; }
        public DateTime dateTo { get; set; }
        public string roomTitle { get; set; }
        public double totalAgreedPrice { get; set; }
        public int moveCustomerToId { get; set; }
        public double totalPayments { get; set; }
        public double totalExtraCharges { get; set; }
        public double totalExtraTaxes { get; set; }
        public double totalExtraTaxesExtras { get; set; }
    }

    public class GroupResponse
    {
        public List<GroupRecord> records { get; set; }
        public int totalRecordsCount { get; set; }
        public int totalFilteredRecordsCount { get; set; }
        public int newId { get; set; }
        public bool isSuccess { get; set; }
        public string message { get; set; }
    }


    public class ReservationsRetrievalParameters
    {
        public int dateTypeId { get; set; }
        public int nameFormat { get; set; }
        public int startRecord { get; set; }
        public int recordsPerPage { get; set; }
        public string orderField { get; set; }
        public int orderDirection { get; set; }
        public int isSystem { get; set; }
    }

    public class Record
    {
        public int reservationId { get; set; }
        public DateTime dateFrom { get; set; }
        public DateTime dateTo { get; set; }
        public string lastName { get; set; }
        public string customerName { get; set; }
        public string bookingAgencyTitle { get; set; }
        public string bookingAgencyReferenceCode { get; set; }
        public string reservationStatusTitle { get; set; }
    }

    public class GetReservationsResponse
    {
        public List<Record> records { get; set; }
        public int totalRecordsCount { get; set; }
        public int totalFilteredRecordsCount { get; set; }
        public int newId { get; set; }
        public bool isSuccess { get; set; }
        public string message { get; set; }
    }

    public class Contract
    {
        public int bookingAgencyId { get; set; }
        public object bookingAgencyTitle { get; set; }
        public int channelId { get; set; }
        public object channelTitle { get; set; }
        public object contractTitle { get; set; }
        public object priceListTitle { get; set; }
        public int priceListType { get; set; }
        public object priceListCurrencyCode { get; set; }
        public int cooperationType { get; set; }
        public double commissionPercentage { get; set; }
        public int isEnabled { get; set; }
        public DateTime dateFrom { get; set; }
        public DateTime dateTo { get; set; }
        public int priceListId { get; set; }
        public object roomTypeIds { get; set; }
        public object hasRoomTypeIds { get; set; }
        public int id { get; set; }
        public string title { get; set; }
    }

    public class Contracts2
    {
        public int bookingAgencyId { get; set; }
        public object bookingAgencyTitle { get; set; }
        public int channelId { get; set; }
        public object channelTitle { get; set; }
        public object contractTitle { get; set; }
        public object priceListTitle { get; set; }
        public int priceListType { get; set; }
        public object priceListCurrencyCode { get; set; }
        public int cooperationType { get; set; }
        public double commissionPercentage { get; set; }
        public int isEnabled { get; set; }
        public DateTime dateFrom { get; set; }
        public DateTime dateTo { get; set; }
        public int priceListId { get; set; }
        public object roomTypeIds { get; set; }
        public object hasRoomTypeIds { get; set; }
        public int id { get; set; }
        public string title { get; set; }
    }

    public class Customer
    {
        public int id { get; set; }
        public string lastName { get; set; }
        public string lastName2 { get; set; }
        public string firstName { get; set; }
        public string phone { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
        public string countryId { get; set; }
        public int provinceId { get; set; }
        public string notes { get; set; }
        public string taxId { get; set; }
        public string taxIdAdditional { get; set; }
        public string branchCode { get; set; }
        public string billingAddress1 { get; set; }
        public string billingAddress2 { get; set; }
        public string billingCity { get; set; }
        public string billingZipCode { get; set; }
        public string occupation { get; set; }
        public int isSalesTaxExempt { get; set; }
        public int accountId { get; set; }
        public string externalSystemId { get; set; }
        public int needsExternalSync { get; set; }
        public object name { get; set; }
    }

    public class Options
    {
        public int showInactiveRooms { get; set; }
        public int populateNumAdultsByDefault { get; set; }
        public int defaultReservationStatusId { get; set; }
        public int noNumNightLimits { get; set; }
        public int adultsOnly { get; set; }
        public int useGuestOccupacion { get; set; }
        public int useGuestPlaceOfBirth { get; set; }
        public int useGuestResidenceLocation { get; set; }
        public int useGuestResidenceCountryId { get; set; }
        public int useGuestIdDocIssueCountryId { get; set; }
        public int useSecondLastNames { get; set; }
        public int useNewReservationWindow { get; set; }
        public int zeroNightsAllowed { get; set; }
        public int showPrimaryGuest { get; set; }
        public int showGesvi { get; set; }
        public int allowZeroExtras { get; set; }
        public int plannedCheckInCheckOutWindow { get; set; }
        public int useDestinationAndOriginPlace { get; set; }
        public int showMonitoringOfSecurityDeposit { get; set; }
        public int usePlannedPayments { get; set; }
        public int useRoomAutoAssignment { get; set; }
        public int keepCancelledReservationInGroup { get; set; }
        public int isMyDataEnabled { get; set; }
        public int isMyDataLiveUploadEnabled { get; set; }
        public int isMyDataNonCorrelatedTaxReceiptsEnabled { get; set; }
        public int allowNegativePayments { get; set; }
    }

    public class Records
    {
        public Options options { get; set; }
        public Reservation reservation { get; set; }
        public Customer customer { get; set; }
        public List<Status> statuses { get; set; }
        public List<object> groupedReservations { get; set; }
        public List<object> overbooking { get; set; }
        public List<object> assignedCustomerCategories { get; set; }
        public List<Contract> contracts { get; set; }
        public List<Contracts2> contracts2 { get; set; }
        public int showCC { get; set; }
        public int invoiceExtraTaxesSeparately { get; set; }
        public int reservationsIssueCreditInvoice { get; set; }
        public int reservationsDeleteInvoice { get; set; }
        public string checkinCheckoutTimes { get; set; }
        public bool hasAutomation { get; set; }
    }

    public class Reservation
    {
        public int id { get; set; }
        public DateTime dateFrom { get; set; }
        public DateTime dateTo { get; set; }
        public object checkIn { get; set; }
        public double plannedCheckInTimeFrom { get; set; }
        public double plannedCheckInTimeTo { get; set; }
        public object checkOut { get; set; }
        public double plannedCheckOutTimeFrom { get; set; }
        public double plannedCheckOutTimeTo { get; set; }
        public int roomTypeId { get; set; }
        public int originalRoomTypeId { get; set; }
        public object upgradeDate { get; set; }
        public int roomId { get; set; }
        public int customerId { get; set; }
        public double normalPrice { get; set; }
        public double agreedPrice { get; set; }
        public double totalAgreedPrice { get; set; }
        public double balance { get; set; }
        public string status { get; set; }
        public int reservationStatusId { get; set; }
        public string notes { get; set; }
        public string channelNotes { get; set; }
        public int isLocked { get; set; }
        public int numAdults { get; set; }
        public int numChildren { get; set; }
        public int numNights { get; set; }
        public string board { get; set; }
        public DateTime createDate { get; set; }
        public DateTime lastUpdate { get; set; }
        public string createUser { get; set; }
        public string updateUser { get; set; }
        public int bookingAgencyId { get; set; }
        public string bookingAgencyReferenceCode { get; set; }
        public int reservationSourceId { get; set; }
        public string groupId { get; set; }
        public int moveCustomerToId { get; set; }
        public double totalPayments { get; set; }
        public double totalNormalPrice { get; set; }
        public double totalNormalPriceCurrency { get; set; }
        public double totalAgreedPriceCurrency { get; set; }
        public double exchangeRate { get; set; }
        public string currencyCode { get; set; }
        public int isOverriden { get; set; }
        public int invoiceId { get; set; }
        public string invoiceNumber { get; set; }
        public int priceListId { get; set; }
        public double discount { get; set; }
        public DateTime actualReservationDate { get; set; }
        public object actualCancellationDate { get; set; }
        public double commission { get; set; }
        public double commissionBookingAgency { get; set; }
        public double cancellationFeeBookingAgency { get; set; }
        public object originalDateTo { get; set; }
        public object cancellationDate { get; set; }
        public int isChannelReservation { get; set; }
        public int isNonRefundable { get; set; }
        public double totalExtraCharges { get; set; }
        public double totalExtraTaxes { get; set; }
        public int cancellationReasonId { get; set; }
        public double preCancellationTotalAgreedPrice { get; set; }
        public int contractId { get; set; }
        public string conversationId { get; set; }
        public string creditCardToken { get; set; }
        public string creditCardRestToken { get; set; }
        public int creditCardViews { get; set; }
        public string promoCode { get; set; }
        public int ignoreHousekeeping { get; set; }
        public int taxReceiptId { get; set; }
        public string taxReceiptNumber { get; set; }
        public int isUpgradeRoomType { get; set; }
        public double cleaningFees { get; set; }
    }

    public class GetExistingReservationDataResponse
    {
        public Records records { get; set; }
        public int totalRecordsCount { get; set; }
        public int totalFilteredRecordsCount { get; set; }
        public int newId { get; set; }
        public bool isSuccess { get; set; }
        public string message { get; set; }
    }

    public class Status
    {
        public int id { get; set; }
        public string title { get; set; }
    }

    //GETWINDOWMETADATA Objects
    public class BasicHotelData
    {
        public object taxId { get; set; }
        public string titleDomestic { get; set; }
        public string titleInternational { get; set; }
        public string defaultCountryCode { get; set; }
        public object contactName { get; set; }
        public int sequenceNumber { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string website { get; set; }
        public string emailCopy { get; set; }
        public string fax { get; set; }
        public string mobile { get; set; }
        public double latitude { get; set; }
        public double longitude { get; set; }
        public string addressLine1Domestic { get; set; }
        public object addressLine2Domestic { get; set; }
        public string cityDomestic { get; set; }
        public string addressLine1International { get; set; }
        public object addressLine2International { get; set; }
        public string cityInternational { get; set; }
        public object tripAdvisorId { get; set; }
        public string postalCode { get; set; }
        public int provinceId { get; set; }
        public int resvTemplateId { get; set; }
        public string mainLanguageCode { get; set; }
        public string supportedLanguageCodes { get; set; }
        public object supportedCurrencyCodes { get; set; }
        public string dateFormat { get; set; }
        public string decimalSymbol { get; set; }
        public int decimalDigits { get; set; }
        public string digitGroupingSymbol { get; set; }
        public int currencyCodePositioning { get; set; }
        public string timeZoneId { get; set; }
        public string currencyCode { get; set; }
        public int priceListId { get; set; }
        public int overridePrices { get; set; }
        public int manualHousekeeping { get; set; }
        public object exportPoliceHotelId { get; set; }
        public object exportPoliceCountryId { get; set; }
        public object lastExportDateCo { get; set; }
        public object lastExportDateEs { get; set; }
        public object lastExportDatePt { get; set; }
        public string surfaceUnit { get; set; }
        public int nameFormat { get; set; }
        public object civitfunHotelId { get; set; }
        public int simplePosChargeId { get; set; }
        public object siteminderPropertyId { get; set; }
        public bool isAwsEmailVerified { get; set; }
        public int emailServer { get; set; }
    }

    public class Board
    {
        public string code { get; set; }
        public int isEnabled { get; set; }
        public int priority { get; set; }
        public string titleLocalized { get; set; }
        public int lastMeal { get; set; }
        public int isIncluded { get; set; }
        public object isEnabledString { get; set; }
        public int id { get; set; }
        public string title { get; set; }
    }

    public class BookingAgency
    {
        public int isEnabled { get; set; }
        public int allowOverride { get; set; }
        public int customerId { get; set; }
        public int channelNameId { get; set; }
        public object channelName { get; set; }
        public int cooperationType { get; set; }
        public string color { get; set; }
        public int isIconUploaded { get; set; }
        public int id { get; set; }
        public string title { get; set; }
    }

    public class WindowMetadataOptions
    {
        public int showInactiveRooms { get; set; }
        public int populateNumAdultsByDefault { get; set; }
        public int defaultReservationStatusId { get; set; }
        public int noNumNightLimits { get; set; }
        public int adultsOnly { get; set; }
        public int useGuestOccupacion { get; set; }
        public int useGuestPlaceOfBirth { get; set; }
        public int useGuestResidenceLocation { get; set; }
        public int useGuestResidenceCountryId { get; set; }
        public int useGuestIdDocIssueCountryId { get; set; }
        public int useSecondLastNames { get; set; }
        public int useNewReservationWindow { get; set; }
        public int zeroNightsAllowed { get; set; }
        public int showPrimaryGuest { get; set; }
        public int showGesvi { get; set; }
        public int allowZeroExtras { get; set; }
        public int plannedCheckInCheckOutWindow { get; set; }
        public int useDestinationAndOriginPlace { get; set; }
        public int showMonitoringOfSecurityDeposit { get; set; }
        public int usePlannedPayments { get; set; }
        public int useRoomAutoAssignment { get; set; }
        public int keepCancelledReservationInGroup { get; set; }
        public int isMyDataEnabled { get; set; }
        public int isMyDataLiveUploadEnabled { get; set; }
        public int isMyDataNonCorrelatedTaxReceiptsEnabled { get; set; }
        public int allowNegativePayments { get; set; }
    }

    public class WindowMetadataRecords
    {
        public WindowMetadataOptions options { get; set; }
        public List<BookingAgency> bookingAgencies { get; set; }
        public List<RoomType> roomTypes { get; set; }
        public List<Room> rooms { get; set; }
        public List<Board> board { get; set; }
        public List<ReservationSource> reservationSources { get; set; }
        public BasicHotelData basicHotelData { get; set; }
        public Translations translations { get; set; }
        public int hasPermission { get; set; }
        public string checkinCheckoutTimes { get; set; }
        public bool hasAutomation { get; set; }
    }

    public class ReservationSource
    {
        public int isBookingAgency { get; set; }
        public int id { get; set; }
        public string title { get; set; }
    }

    public class Room
    {
        public int id { get; set; }
        public string title { get; set; }
        public int roomGroupId { get; set; }
        public int roomTypeId { get; set; }
        public int priority { get; set; }
        public int numChildrenBase { get; set; }
        public int numAdultsBase { get; set; }
        public int numAdultsMax { get; set; }
        public int isSmokingAllowed { get; set; }
        public int floor { get; set; }
        public int isEnabled { get; set; }
        public int cleanStatus { get; set; }
        public DateTime? createDate { get; set; }
        public DateTime? lastUpdate { get; set; }
        public string createUser { get; set; }
        public string updateUser { get; set; }
        public object deactivationDate { get; set; }
        public int isSystem { get; set; }
        public string pair { get; set; }
        public string guid { get; set; }
        public int maxRooms { get; set; }
        public object roomGroupTitle { get; set; }
    }

    public class RoomType
    {
        public int id { get; set; }
        public string title { get; set; }
    }

    public class GetWindowMetadataResponse
    {
        public WindowMetadataRecords records { get; set; }
        public int totalRecordsCount { get; set; }
        public int totalFilteredRecordsCount { get; set; }
        public int newId { get; set; }
        public bool isSuccess { get; set; }
        public string message { get; set; }
    }

    public class Translations
    {
        public string status { get; set; }
        public string reservation_date { get; set; }
        public string non_refundable_price { get; set; }
        public string ref_abbr { get; set; }
        public string cancellation_fees { get; set; }
        public string help_disabled_from_to_dates { get; set; }
        public string save { get; set; }
        public string booking_agency { get; set; }
        public string error_overbookings_2 { get; set; }
        public string reservation_source_abbr { get; set; }
        public string nights { get; set; }
        public string room { get; set; }
        public string room_type { get; set; }
        public string adults { get; set; }
        public string children { get; set; }
        public string board { get; set; }
        public string normal_price { get; set; }
        public string agreed_price_abbr { get; set; }
        public string error_board { get; set; }
        public string close { get; set; }
        public string balance { get; set; }
        public string average_price { get; set; }
        public string night { get; set; }
        public string or { get; set; }
        public string discount { get; set; }
        public string notes { get; set; }
        public string customer { get; set; }
        public string new_customer { get; set; }
        public string not_available { get; set; }
        public string price_list { get; set; }
        public string success_saving_reservation { get; set; }
        public string error_room { get; set; }
        public string error_saving_reservation { get; set; }
        public string override_prices { get; set; }
        public string yes { get; set; }
        public string no { get; set; }
        public string user { get; set; }
        public string error_price_list_not_defined { get; set; }
        public string error_price_list_with_no_prices { get; set; }
        public string error_reservation_source { get; set; }
        public string error_num_nights { get; set; }
        public string error_existing_customer { get; set; }
        public string error_adults_children { get; set; }
        public string error_capacity { get; set; }
        public string not_enabled { get; set; }
        public string none { get; set; }
        public string error_status_cannot_be_saved { get; set; }
        public string please_wait { get; set; }
        public string error_use_of_cc_notes { get; set; }
        public string days { get; set; }
    }
}
