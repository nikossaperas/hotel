using System;
using Android.Gms.Maps.Model;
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

		public static TransferRequest FromFirebaseObject(string id, string installationId, string pickUpLat, string pickUpLng, string destinationLat, string destinationLng, long requestTime, string scheduleTime, string reservationCode, string status, string pickupAddress, string destinationAddress, string cost, string partnerInstallationId, string userIdentifier, string payment3DSecureRedirectUrl = "")
		{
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
				Total = cost,
				Status = (Enums.TransferRequestStatus)int.Parse(status),
				Payment3DSecureRedirectUrl = payment3DSecureRedirectUrl,
				UserIdentifier = userIdentifier
			};
			return model;
		}

		public static TransferRequest NewTransferRequest(string appcenterIntstalltionId, LatLng pickup, LatLng destination, string total, string pickUpAddress, string destinationAddress, DateTime? scheduleTime = null)
		{
			TransferRequest newTransferRequestModel = new TransferRequest
			{
				Id = Guid.NewGuid().ToString(),
				InstallationId = appcenterIntstalltionId,
				PickUpLat = pickup.Latitude.ToString(),
				PickUpLng = pickup.Longitude.ToString(),
				DestinationLat = destination.Latitude.ToString(),
				DestinationLng = destination.Longitude.ToString(),
				RequestTime = DroidUtils.GetCurrentUnixTimeInMilliseconds(),
				ScheduleTime = scheduleTime != null ? ((DateTime)scheduleTime).ToString("dd/MM/yyyy hh:mm:ss") : string.Empty,
				ClientLocation = string.Empty,
				DriverLocation = string.Empty,
				PartnerInstallationId = string.Empty,
				Total = total,
				PickUpAddress = pickUpAddress,
				DestinationAddress = destinationAddress,
				Status = (int)Enums.TransferRequestStatus.Received,
				Payment3DSecureRedirectUrl = string.Empty,
				UserIdentifier = string.Empty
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
			haspMapModel.Put("DriverLocation", model.DriverLocation);
			haspMapModel.Put("ClientLocation", model.ClientLocation);
			haspMapModel.Put("ScheduleTime", model.ScheduleTime);
			haspMapModel.Put("PartnerInstallationId", model.PartnerInstallationId);
			haspMapModel.Put("PickUpAddress", model.PickUpAddress);
			haspMapModel.Put("DestinationAddress", model.DestinationAddress);
			haspMapModel.Put("InstallationId_Status", $"{model.InstallationId}_{((int) model.Status).ToString()}");
			haspMapModel.Put("Payment3DSecureRedirectUrl", model.Payment3DSecureRedirectUrl);
			haspMapModel.Put("UserIdentifier", model.UserIdentifier);
			haspMapModel.Put("RoomNumber", model.RoomNumber);
			haspMapModel.Put("InProgressKey", model.InProgressKey);
			return haspMapModel;
		}
	}
}