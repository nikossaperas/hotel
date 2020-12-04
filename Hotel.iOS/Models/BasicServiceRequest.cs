using System;
using Firebase.Database;
using Foundation;
using Hotel.iOS.Helpers;
using System.Collections.Generic;
using System.Linq;
using Framework.Common;

namespace Hotel.iOS.Models
{
    public class BasicServiceRequest : IRequestModel
    {
        public string Key { get; set; }
        public string Id { get; set; }
        public string InstallationId { get; set; }
        public long RequestTime { get; set; }
        public string UserIdentifier { get; set; }
        public string ReservationCode { get; set; }
        public string ActionData { get; set; }
        public int RoomNumber { get; set; }
        public Enums.BasicServiceRequestsStatus Status { get; set; }

        public static class Factory
        {
            public static BasicServiceRequest FromStatusAndKey(string status, string key)
            {
                var servcieRequestModel = new BasicServiceRequest
                {
                    Key = key,
                    Status = (Enums.BasicServiceRequestsStatus)int.Parse(status)                    
                };
                return servcieRequestModel;
            }

            public static BasicServiceRequest NewServiceRequest(string appcenterInstallationId, string reservationCode,int roomNumber,string userIdentifier,string actionData)
            {
                var serviceRequest = new BasicServiceRequest
                {
                    Id = Guid.NewGuid().ToString(),
                    InstallationId = appcenterInstallationId,
                    ReservationCode = reservationCode,
                    RequestTime = Utils.GetCurrentUnixTimeInMilliseconds(),
                    UserIdentifier = userIdentifier,
                    ActionData = actionData,
                    RoomNumber = roomNumber
                };

                return serviceRequest;
            }

            public static NSMutableDictionary ToMutableDictionary(BasicServiceRequest model)
            {
                NSMutableDictionary haspMapModel = new NSMutableDictionary();
                haspMapModel.Add((NSString)"Id", (NSString)model.Id);
                haspMapModel.Add((NSString)"InstallationId", (NSString)model.InstallationId);
                haspMapModel.Add((NSString)"RequestTime", (NSNumber)model.RequestTime);
                haspMapModel.Add((NSString)"Status", (NSNumber)(int)model.Status);              
                haspMapModel.Add((NSString)"ReservationCode", (NSString)model.ReservationCode);
                haspMapModel.Add((NSString)"InstallationId_Status", (NSString)$"{model.InstallationId}_{((int)model.Status).ToString()}");                
                haspMapModel.Add((NSString)"UserIdentifier", (NSString)model.UserIdentifier);
                haspMapModel.Add((NSString)"ActionData", (NSString)model.ActionData);

                return haspMapModel;
            }

            public static BasicServiceRequest FromFirebaseObject(DataSnapshot snapShot)
            {
                var childrenDictionary = snapShot.ValueInExportFormat as NSDictionary;

                if (childrenDictionary == null)
                    return null;

                var BasicServiceRequest = new BasicServiceRequest();

                BasicServiceRequest.Key = snapShot.Key;
                BasicServiceRequest.Id = childrenDictionary.ContainsKey(new NSString("Id")) ? childrenDictionary["Id"].ToString() : null;
                BasicServiceRequest.ActionData = childrenDictionary.ContainsKey(new NSString("ActionData")) ? childrenDictionary["ActionData"].ToString() : null;
                BasicServiceRequest.InstallationId = childrenDictionary.ContainsKey(new NSString("InstallationId")) ? childrenDictionary["InstallationId"].ToString() : null;
                BasicServiceRequest.ReservationCode = childrenDictionary.ContainsKey(new NSString("ReservationCode")) ? childrenDictionary["ReservationCode"].ToString() : null;

                if (childrenDictionary.ContainsKey(new NSString("RequestTime")) && long.TryParse(childrenDictionary["RequestTime"]?.ToString(), out long requestTime))
                {
                    BasicServiceRequest.RequestTime = requestTime;
                }

                if (childrenDictionary.ContainsKey(new NSString("Status")) && int.TryParse(childrenDictionary["Status"]?.ToString(), out int status))
                {
                    BasicServiceRequest.Status = (Enums.BasicServiceRequestsStatus)status;
                }

                BasicServiceRequest.UserIdentifier = childrenDictionary.ContainsKey(new NSString("UserIdentifier")) ? childrenDictionary["UserIdentifier"].ToString() : null;
                 
                return BasicServiceRequest;
            }

            public static List<BasicServiceRequest> FromFirebaseObjects(DataSnapshot snapShot)
            {
                List<BasicServiceRequest> basicServiceRequestModels = new List<BasicServiceRequest>();

                var childrenDictionary = snapShot.ValueInExportFormat as NSDictionary;

                if (childrenDictionary == null || childrenDictionary.Keys.FirstOrDefault() == null)
                    return null;

                Func<NSDictionary, string, string> GetStringValue = (NSDictionary dictionary, string propoertyName) =>
                {
                    NSObject keyObject = dictionary.Keys.FirstOrDefault(k => k.ToString() == propoertyName);
                    if (keyObject == null)
                        return null;

                    NSObject nsStringObject = null;
                    dictionary.TryGetValue(keyObject, out nsStringObject);

                    return nsStringObject?.ToString();
                };


                BasicServiceRequest basicServiceRequestModel = null;

                foreach (var key in childrenDictionary.Keys)
                {
                    childrenDictionary.TryGetValue(key, out NSObject childObject);

                    if (childObject is NSDictionary childDictionary)
                    {
                        basicServiceRequestModel = new BasicServiceRequest();
                        basicServiceRequestModel.Key = childrenDictionary.Keys.First().ToString();
                        basicServiceRequestModel.Id = GetStringValue(childDictionary, "Id");
                        basicServiceRequestModel.ActionData = GetStringValue(childDictionary, "ActionData");
                        basicServiceRequestModel.InstallationId = GetStringValue(childDictionary, "InstallationId");
                        basicServiceRequestModel.ReservationCode = GetStringValue(childDictionary, "ReservationCode");
                        basicServiceRequestModel.RequestTime = long.Parse(GetStringValue(childDictionary, "RequestTime"));
                        basicServiceRequestModel.Status = (Enums.BasicServiceRequestsStatus)int.Parse(GetStringValue(childDictionary, "Status"));
                        basicServiceRequestModel.UserIdentifier = GetStringValue(childDictionary, "UserIdentifier");
                    }

                    if (basicServiceRequestModel != null)
                    {
                        basicServiceRequestModels.Add(basicServiceRequestModel);
                    }
                }

                return basicServiceRequestModels;
            }           
        }
    }
}
