using System;
using System.Collections.Generic;
using System.Linq;
using Firebase.Database;
using Foundation;
using Hotel.iOS.Helpers;
using Xamarin.Essentials;
using Framework.Common;

namespace Hotel.iOS.Models
{
    public interface IRequestModel
    {
		string Key { get; set; }
		long RequestTime { get; set; }
	}

	public class TransferRequestModel : IRequestModel
	{
		public string Id { get; set; }

		public string Key { get; set; }

		public string InstallationId { get; set; }

		public string PickUpLat { get; set; }

		public string PickUpLng { get; set; }

		public string DestinationLat { get; set; }

		public string DestinationLng { get; set; }

		public long RequestTime { get; set; }

		public string ScheduleTime { get; set; }

		public string ClientLocation { get; set; }

		public string DriverLocation { get; set; }

		public string Total { get; set; }

		public string ReservationCode { get; set; }

		public string DriverInstallationId { get; set; }

		public string PickUpAddress { get; set; }

		public string DestinationAddress { get; set; }

        public string Payment3DSecureRedirectUrl { get; set; } = "";

		public string UserIdentifier { get; set; }

		public Enums.TransferRequestStatus Status { get; set; }
		
		public static class Factory
		{
			public static TransferRequestModel NewTransferRequest(string total,string userIdentifier, string appcenterIntstalltionId,string reservationCode, Location pickup, Location destination, string pickUpAddress, string destinationAddrress, DateTime? scheduleTime = null)
			{
				var newTransferRequestModel = new TransferRequestModel
				{
					Id = Guid.NewGuid().ToString(),
					InstallationId = appcenterIntstalltionId,
					PickUpLat = pickup.Latitude.ToString(),
					PickUpLng = pickup.Longitude.ToString(),
					DestinationLat = destination.Latitude.ToString(),
					DestinationLng = destination.Longitude.ToString(),
					RequestTime = Utils.GetCurrentUnixTimeInMilliseconds(),
					ScheduleTime = scheduleTime != null ? ((DateTime)scheduleTime).ToString("dd/MM/yyyy hh:mm:ss") : string.Empty,
					ClientLocation = string.Empty,
					DriverLocation = string.Empty,
					DriverInstallationId = string.Empty,
					ReservationCode = reservationCode,
					Total = total,
					PickUpAddress = pickUpAddress,
					DestinationAddress = destinationAddrress,
					Status = (int)Enums.TransferRequestStatus.Received,
					UserIdentifier = userIdentifier
				};

				return newTransferRequestModel;
			}

			public static NSMutableDictionary ToMutableDictionary(TransferRequestModel model)
			{
				NSMutableDictionary haspMapModel = new NSMutableDictionary();
				haspMapModel.Add((NSString)"Id",(NSString) model.Id);
				haspMapModel.Add((NSString)"InstallationId",(NSString)model.InstallationId);
				haspMapModel.Add((NSString)"PickUpLat",(NSString)model.PickUpLat);
				haspMapModel.Add((NSString)"PickUpLng", (NSString)model.PickUpLng);
				haspMapModel.Add((NSString)"DestinationLat", (NSString)model.DestinationLat);
				haspMapModel.Add((NSString)"DestinationLng", (NSString)model.DestinationLng);
				haspMapModel.Add((NSString)"RequestTime", (NSNumber) model.RequestTime);
				haspMapModel.Add((NSString)"ReservationCode", (NSString)model.ReservationCode);
				haspMapModel.Add((NSString)"Status", (NSNumber)(int)model.Status);
				haspMapModel.Add((NSString)"Total", (NSString)model.Total);
				haspMapModel.Add((NSString)"DriverLocation", (NSString)model.DriverLocation);
				haspMapModel.Add((NSString)"ClientLocation", (NSString)model.ClientLocation);
				haspMapModel.Add((NSString)"ScheduleTime", (NSString)model.ScheduleTime);
				haspMapModel.Add((NSString)"DriverInstallationId", (NSString)model.DriverInstallationId);
				haspMapModel.Add((NSString)"PickUpAddress", (NSString)model.PickUpAddress);
				haspMapModel.Add((NSString)"DestinationAddress", (NSString)model.DestinationAddress);
				haspMapModel.Add((NSString)"InstallationId_Status", (NSString)$"{model.InstallationId}_{((int) model.Status).ToString()}");
                haspMapModel.Add((NSString)"Payment3DSecureRedirectUrl", (NSString)model.Payment3DSecureRedirectUrl);
				haspMapModel.Add((NSString)"UserIdentifier", (NSString)model.UserIdentifier);
				return haspMapModel;
			}

			public static TransferRequestModel FromStatusAndKey(string status, string key)
			{
				var model = new TransferRequestModel
				{
					Key = key,
					Status = (Enums.TransferRequestStatus)int.Parse(status)
				};
				return model;
			}

			public static TransferRequestModel FromFirebaseObject(DataSnapshot snapShot)
			{
                //Multiple Transfer Requests snapshot (parsing the first one only)
                if(snapShot.Key == "TransferRequests")
                {
					var childrenDictionary = snapShot.ValueInExportFormat as NSDictionary;

					if (childrenDictionary == null || childrenDictionary.Keys.FirstOrDefault() == null)
						return null;

					Func<NSDictionary, string, string> GetStringValue = (NSDictionary dictionary, string propoertyName) =>
					{
						NSObject keyObject = dictionary.Keys.FirstOrDefault(k => k.ToString() == propoertyName);
						if (keyObject == null)
							return null;

						NSObject nsObject = null;
						dictionary.TryGetValue(keyObject, out nsObject);

						return nsObject?.ToString();

					};

					var transferRequestModel = new TransferRequestModel();

					childrenDictionary.TryGetValue(childrenDictionary.Keys.First(), out NSObject childObject);
					if (childObject is NSDictionary childDictionary)
					{
						transferRequestModel.Key = childrenDictionary.Keys.First().ToString();
						transferRequestModel.Id = GetStringValue(childDictionary, "Id");
						transferRequestModel.InstallationId = GetStringValue(childDictionary, "InstallationId");
						transferRequestModel.PickUpLat = GetStringValue(childDictionary, "PickUpLat");
						transferRequestModel.PickUpLng = GetStringValue(childDictionary, "PickUpLng");
						transferRequestModel.DestinationLat = GetStringValue(childDictionary, "DestinationLat");
						transferRequestModel.DestinationLng = GetStringValue(childDictionary, "DestinationLng");
						transferRequestModel.ReservationCode = GetStringValue(childDictionary, "ReservationCode");						

						if (long.TryParse(GetStringValue(childDictionary, "RequestTime"), out long requestTime))
							transferRequestModel.RequestTime = requestTime;

						if (int.TryParse(GetStringValue(childDictionary, "Status"), out int status))
							transferRequestModel.Status = (Enums.TransferRequestStatus)status;

						transferRequestModel.Total = GetStringValue(childDictionary, "Total");
						transferRequestModel.DriverLocation = GetStringValue(childDictionary, "DriverLocation");
						transferRequestModel.ClientLocation = GetStringValue(childDictionary, "ClientLocation");
						transferRequestModel.ScheduleTime = GetStringValue(childDictionary, "ScheduleTime");
						transferRequestModel.DriverInstallationId = GetStringValue(childDictionary, "DriverInstallationId");
						transferRequestModel.PickUpAddress = GetStringValue(childDictionary, "PickUpAddress");
						transferRequestModel.DestinationAddress = GetStringValue(childDictionary, "DestinationAddress");
						transferRequestModel.Payment3DSecureRedirectUrl = GetStringValue(childDictionary, "Payment3DSecureRedirectUrl");
						transferRequestModel.UserIdentifier = GetStringValue(childDictionary, "UserIdentifier");
					}
					else
					{
						return null;
					}

					return transferRequestModel;
				}
                //Single Transfer Request snapshot
                else
                {
					var childrenDictionary = snapShot.ValueInExportFormat as NSDictionary;

					if (childrenDictionary == null)
						return null;

					var transferRequestModel = new TransferRequestModel();

					transferRequestModel.Key = snapShot.Key;
					transferRequestModel.Id = childrenDictionary.ContainsKey(new NSString("Id"))?childrenDictionary["Id"].ToString():null;

					transferRequestModel.InstallationId = childrenDictionary.ContainsKey(new NSString("InstallationId")) ? childrenDictionary["InstallationId"].ToString() : null; 
					transferRequestModel.PickUpLat = childrenDictionary.ContainsKey(new NSString("PickUpLat")) ? childrenDictionary["PickUpLat"].ToString() : null;
					transferRequestModel.PickUpLng = childrenDictionary.ContainsKey(new NSString("PickUpLng")) ? childrenDictionary["PickUpLng"].ToString() : null;
					transferRequestModel.DestinationLat = childrenDictionary.ContainsKey(new NSString("DestinationLat")) ? childrenDictionary["DestinationLat"].ToString() : null;
					transferRequestModel.DestinationLng = childrenDictionary.ContainsKey(new NSString("DestinationLng")) ? childrenDictionary["DestinationLng"].ToString() : null;
					transferRequestModel.ReservationCode = childrenDictionary.ContainsKey(new NSString("ReservationCode")) ? childrenDictionary["ReservationCode"].ToString() : null;


					if (childrenDictionary.ContainsKey(new NSString("RequestTime")) && long.TryParse(childrenDictionary["RequestTime"]?.ToString(), out long requestTime))
                    {
						transferRequestModel.RequestTime = requestTime;
                    }

					if (childrenDictionary.ContainsKey(new NSString("Status")) && int.TryParse(childrenDictionary["Status"]?.ToString(), out int status))
					{
						transferRequestModel.Status = (Enums.TransferRequestStatus)status;
					}

					transferRequestModel.Total = childrenDictionary.ContainsKey(new NSString("Total")) ? childrenDictionary["Total"].ToString() : null;
					transferRequestModel.DriverLocation = childrenDictionary.ContainsKey(new NSString("DriverLocation")) ? childrenDictionary["DriverLocation"].ToString() : null;
					transferRequestModel.ClientLocation = childrenDictionary.ContainsKey(new NSString("ClientLocation")) ? childrenDictionary["ClientLocation"].ToString() : null;
					transferRequestModel.ScheduleTime = childrenDictionary.ContainsKey(new NSString("ScheduleTime")) ? childrenDictionary["ScheduleTime"].ToString() : null;
					transferRequestModel.DriverInstallationId = childrenDictionary.ContainsKey(new NSString("DriverInstallationId")) ? childrenDictionary["DriverInstallationId"].ToString() : null;
					transferRequestModel.PickUpAddress = childrenDictionary.ContainsKey(new NSString("PickUpAddress")) ? childrenDictionary["PickUpAddress"].ToString() : null;
					transferRequestModel.DestinationAddress = childrenDictionary.ContainsKey(new NSString("DestinationAddress")) ? childrenDictionary["DestinationAddress"].ToString() : null;
                    transferRequestModel.Payment3DSecureRedirectUrl = childrenDictionary.ContainsKey(new NSString("Payment3DSecureRedirectUrl")) ? childrenDictionary["Payment3DSecureRedirectUrl"].ToString() : null;
					transferRequestModel.UserIdentifier = childrenDictionary.ContainsKey(new NSString("UserIdentifier")) ? childrenDictionary["UserIdentifier"].ToString() : null;
					return transferRequestModel;
				}				
			}

			public static List<TransferRequestModel> FromFirebaseObjects(DataSnapshot snapShot)
            {
				List<TransferRequestModel> transferRequestModels = new List<TransferRequestModel>();

				//Multiple Transfer Requests snapshot
				if (snapShot.Key == "TransferRequests")
				{
					var childrenDictionary = snapShot.ValueInExportFormat as NSDictionary;

					if (childrenDictionary == null || childrenDictionary.Keys.FirstOrDefault() == null)
						return null;

					Func<NSDictionary, string, string> GetStringValue = (NSDictionary dictionary, string propoertyName) =>
					{
						NSObject keyObject = dictionary.Keys.FirstOrDefault(k => k.ToString() == propoertyName);
						if (keyObject == null)
							return null;

						NSObject nsObject = null;
						dictionary.TryGetValue(keyObject, out nsObject);

						return nsObject?.ToString();

					};
					

                    foreach (var key in childrenDictionary.Keys)
                    {
						TransferRequestModel transferRequestModel = null;

						childrenDictionary.TryGetValue(key, out NSObject childObject);

						if (childObject is NSDictionary childDictionary)
						{
							transferRequestModel = new TransferRequestModel();

							transferRequestModel.Key = childrenDictionary.Keys.First().ToString();
							transferRequestModel.Id = GetStringValue(childDictionary, "Id");
							transferRequestModel.InstallationId = GetStringValue(childDictionary, "InstallationId");
							transferRequestModel.PickUpLat = GetStringValue(childDictionary, "PickUpLat");
							transferRequestModel.PickUpLng = GetStringValue(childDictionary, "PickUpLng");
							transferRequestModel.DestinationLat = GetStringValue(childDictionary, "DestinationLat");
							transferRequestModel.DestinationLng = GetStringValue(childDictionary, "DestinationLng");
							transferRequestModel.ReservationCode = GetStringValue(childDictionary, "ReservationCode");

							if (long.TryParse(GetStringValue(childDictionary, "RequestTime"), out long requestTime))
								transferRequestModel.RequestTime = requestTime;

							if (int.TryParse(GetStringValue(childDictionary, "Status"), out int status))
								transferRequestModel.Status = (Enums.TransferRequestStatus)status;

							transferRequestModel.Total = GetStringValue(childDictionary, "Total");
							transferRequestModel.DriverLocation = GetStringValue(childDictionary, "DriverLocation");
							transferRequestModel.ClientLocation = GetStringValue(childDictionary, "ClientLocation");
							transferRequestModel.ScheduleTime = GetStringValue(childDictionary, "ScheduleTime");
							transferRequestModel.DriverInstallationId = GetStringValue(childDictionary, "DriverInstallationId");
							transferRequestModel.PickUpAddress = GetStringValue(childDictionary, "PickUpAddress");
							transferRequestModel.DestinationAddress = GetStringValue(childDictionary, "DestinationAddress");
							transferRequestModel.Payment3DSecureRedirectUrl = GetStringValue(childDictionary, "Payment3DSecureRedirectUrl");
							transferRequestModel.UserIdentifier = GetStringValue(childDictionary, "UserIdentifier");
						}

						if(transferRequestModel!=null)
							transferRequestModels.Add(transferRequestModel);

					}
				}

				return transferRequestModels;
			}
		}
	}
}