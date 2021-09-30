using System;
using Framework.Common;
using Framework.Models;
using Hotel.Droid.Helpers;
using Java.Util;

namespace Hotel.Droid.Factories
{
	public static class BasicServiceRequestModelsFactory
	{
		public static HashMap ToHashMap(BasicServiceRequest model)
		{
			HashMap haspMapModel = new HashMap();
			haspMapModel.Put("Id", model.Id);
			haspMapModel.Put("InstallationId", model.InstallationId);
			haspMapModel.Put("RequestTime", model.RequestTime);
			haspMapModel.Put("Status", (int)model.Status);
			haspMapModel.Put("ActionData", model.ActionData);
			haspMapModel.Put("InstallationId_Status", $"{model.InstallationId}_{((int)model.Status)}");
			haspMapModel.Put("UserIdentifier", model.UserIdentifier);
			haspMapModel.Put("ReservationCode", model.ReservationCode);
			haspMapModel.Put("RoomNumber", model.RoomNumber);

			return haspMapModel;
		}

		public static BasicServiceRequest NewServiceRequest(string appcenterInstallationId, string reservationCode, string roomNumber, string userIdentifier, string actionData)
		{
			BasicServiceRequest serviceRequest = new BasicServiceRequest
			{
				Id = Guid.NewGuid().ToString(),
				InstallationId = appcenterInstallationId,
				ReservationCode = reservationCode,
				RequestTime = DroidUtils.GetCurrentUnixTimeInMilliseconds(),
				RoomNumber = roomNumber,
				UserIdentifier = userIdentifier,
				ActionData = actionData
			};

			return serviceRequest;
		}

		public static BasicServiceRequest FromStatusAndKey(string status, string key)
		{
			BasicServiceRequest serviceRequestModel = new BasicServiceRequest
			{
				Key = key,
				Status = (Enums.BasicServiceRequestsStatus)int.Parse(status)
			};
			return serviceRequestModel;
		}
	}
}