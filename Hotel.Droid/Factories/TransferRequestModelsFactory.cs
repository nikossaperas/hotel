using System;
using System.Globalization;
using Android.Gms.Maps.Model;
using Firebase.Database;
using Framework.Common;
using Framework.Models;
using Hotel.Droid.Helpers;
using Java.Util;

namespace Hotel.Droid.Factories
{
	public static class TransferRequestModelsFactory
	{
		public static TransferRequest FromFirebaseObject(string status, string key)
		{
			TransferRequest model = new TransferRequest
			{
				Key = key,
				Status = (Enums.TransferRequestStatus)int.Parse(status)
			};
			return model;
		}
		
		public static TransferRequest FromSnapshot(DataSnapshot snapshot)
		{
			string destinationLat = snapshot.Child("DestinationLat").Value.ToString();
			string destinationLng = snapshot.Child("DestinationLng").Value.ToString();
			string id = snapshot.Child("Id").Value.ToString();
			string installationId = snapshot.Child("InstallationId").Value.ToString();
			string pickUpLat = snapshot.Child("PickUpLat").Value.ToString();
			string pickUpLng = snapshot.Child("PickUpLng").Value.ToString();
			long requestTime = long.Parse(snapshot.Child("RequestTime").Value.ToString());
			string status = snapshot.Child("Status").Value.ToString();
			string scheduleTime = snapshot.Child("ScheduleTime").Value.ToString();
			string reservationCode = snapshot.Child("ReservationCode").Value.ToString();
			string partnerInstallationId = snapshot.Child("PartnerInstallationId").Value.ToString();
			string pickupAddress = snapshot.Child("PickUpAddress").Value.ToString();
			string destinationAddress = snapshot.Child("DestinationAddress").Value.ToString();
			string total = snapshot.Child("Total").Value.ToString();
			string payment3DSecureRedirectUrl = snapshot.Child("Payment3DSecureRedirectUrl").Value.ToString();
			string userIdentifier = snapshot.Child("UserIdentifier").Value.ToString();
			string inProgressKey = snapshot.Child("InProgressKey").Value.ToString();
			string paymentMethod = snapshot.Child("PaymentMethod").Value.ToString();
			
			TransferRequest model = new TransferRequest
			{
				Id = id,
				InstallationId = installationId,
				PickUpLat = pickUpLat,
				PickUpLng = pickUpLng,
				DestinationLat = destinationLat,
				DestinationLng = destinationLng,
				RequestTime = requestTime,
				ScheduleTime = scheduleTime,
				ReservationCode = reservationCode,
				PartnerInstallationId = partnerInstallationId,
				PickUpAddress = pickupAddress,
				DestinationAddress = destinationAddress,
				Total = total,
				Status = (Enums.TransferRequestStatus)int.Parse(status),
				Payment3DSecureRedirectUrl = payment3DSecureRedirectUrl,
				UserIdentifier = userIdentifier,
				InProgressKey = inProgressKey,
				PaymentMethod = paymentMethod
			};

			model.Key = snapshot.Key;

			return model;
		}

		public static TransferRequest NewTransferRequest(string appcenterIntstalltionId, LatLng pickup, LatLng destination, string total, string pickUpAddress, string destinationAddress, DateTime? scheduleTime = null)
		{
			TransferRequest newTransferRequestModel = new TransferRequest
			{
				Id = Guid.NewGuid().ToString(),
				InstallationId = appcenterIntstalltionId,
				PickUpLat = pickup.Latitude.ToString(CultureInfo.InvariantCulture),
				PickUpLng = pickup.Longitude.ToString(CultureInfo.InvariantCulture),
				DestinationLat = destination.Latitude.ToString(CultureInfo.InvariantCulture),
				DestinationLng = destination.Longitude.ToString(CultureInfo.InvariantCulture),
				RequestTime = DroidUtils.GetCurrentUnixTimeInMilliseconds(),
				ScheduleTime = scheduleTime != null ? ((DateTime)scheduleTime).ToString("dd/MM/yyyy hh:mm:ss") : string.Empty,
				PartnerInstallationId = string.Empty,
				Total = total,
				PickUpAddress = pickUpAddress,
				DestinationAddress = destinationAddress,
				Status = (int)Enums.TransferRequestStatus.Received,
				Payment3DSecureRedirectUrl = string.Empty,
				UserIdentifier = string.Empty,
				InProgressKey = string.Empty,
				PaymentMethod = string.Empty
			};

			return newTransferRequestModel;
		}

		public static HashMap ToHashMap(TransferRequest model)
		{
			HashMap haspMapModel = new HashMap();
			haspMapModel.Put("Id", model.Id);
			haspMapModel.Put("InstallationId", model.InstallationId);
			haspMapModel.Put("PickUpLat", model.PickUpLat);
			haspMapModel.Put("PickUpLng", model.PickUpLng);
			haspMapModel.Put("DestinationLat", model.DestinationLat);
			haspMapModel.Put("DestinationLng", model.DestinationLng);
			haspMapModel.Put("RequestTime", model.RequestTime);
			haspMapModel.Put("Status", (int)model.Status);
			haspMapModel.Put("Total", model.Total);
			haspMapModel.Put("ScheduleTime", model.ScheduleTime);
			haspMapModel.Put("PartnerInstallationId", model.PartnerInstallationId);
			haspMapModel.Put("PickUpAddress", model.PickUpAddress);
			haspMapModel.Put("DestinationAddress", model.DestinationAddress);
			haspMapModel.Put("InstallationId_Status", $"{model.InstallationId}_{((int) model.Status).ToString()}");
			haspMapModel.Put("Payment3DSecureRedirectUrl", model.Payment3DSecureRedirectUrl);
			haspMapModel.Put("UserIdentifier", model.UserIdentifier);
			haspMapModel.Put("RoomNumber", model.RoomNumber);
			haspMapModel.Put("InProgressKey", model.InProgressKey);
			haspMapModel.Put("PaymentMethod", model.PaymentMethod);
			return haspMapModel;
		}
	}
}