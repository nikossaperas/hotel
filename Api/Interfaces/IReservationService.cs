using System.Collections.Generic;
using Framework.Models;
using System.Threading.Tasks;
using System;

namespace Api.Interfaces
{
	public interface IReservationService
	{
		Task<CreateReservationResponse> GetReservationCode(CreateReservationRequest reservationRequest);
		Task<Authorization> VerifyReservationCode(string reservationCode, string installationId);
		Task<string> GetRoomNumberForReservation(string reservationCode);
        Task<Reservation> GetReservation(string reservationCode);
		Task<IEnumerable<Reservation>> GetReservationsForCheckInDate(DateTime checkInDate);
		Task<IEnumerable<Reservation>> GetReservationsForCheckOutDate(DateTime checkOutDate);
		Task<IEnumerable<Reservation>> GetRunningReservations();
		Task<Dictionary<string, bool>> CreateReservations(List<Reservation> reservations, bool sendEmail = false);
		Task<IEnumerable<ClientInstallation>> GetInstallationsForReservationCode(string reservationCode);
		Task StoreECheckInKeyForReservation(string reservationCode, byte[] eCheckInIdentificationDocumentKey, byte[] eCheckInTermsOfServiceDocumentKey);
		Task<byte[]> GetIdentificationDocumentEncryptionKey(string reservationCode);
		Task<byte[]> GetTermsOfServiceEncryptionKey(string reservationCode);
		Task CreatePMSReservations();
		Task CompletePMSRoomNumberForCheckedInReservations();
		Task SendMailToPMSReservations();
		Task<IEnumerable<Reservation>> GetReservationsForEmail(string email);
		Task SendDailyQRCodeReservationMailToReception();
		Task<IEnumerable<Reservation>> GetCurrentReservationsForRoomNumber(string roomNumber);
		Task<IEnumerable<Reservation>> GetAllReservationsForRoomNumber(string roomNumber);
		Task DeleteClientECheckInKeys(string reservationCode);
		byte[] GetQRCodeForReservationInfoAsImage(string reservationCode);
		byte[] GetQRCodeForReservationInfoAsImageMini(string reservationCode, int imageIndex);
    }
}
