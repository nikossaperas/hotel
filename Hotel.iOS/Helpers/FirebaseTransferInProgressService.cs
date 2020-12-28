using System;
using System.Collections.Generic;
using System.Linq;
using Firebase.Database;
using Foundation;
using UIKit;
using Framework.Common;
using Framework.Models;

namespace Hotel.iOS.Helpers
{
	public class FirebaseTransferInProgressService
	{
		private DatabaseQuery FirebaseCheckForInstallationIdTransferRequestsQuery;
		private nuint? FirebaseInstallationIdTransferRequestsChildEventListener;

		private void DisposeSubscriptions()
		{
			if (FirebaseInstallationIdTransferRequestsChildEventListener != null)
			{
				FirebaseCheckForInstallationIdTransferRequestsQuery?.RemoveObserver((nuint)FirebaseInstallationIdTransferRequestsChildEventListener);
			}

			FirebaseCheckForInstallationIdTransferRequestsQuery = null;
			FirebaseInstallationIdTransferRequestsChildEventListener = null;
		}

		public void Init()
		{
            
			if (ServicesProvider.FirebaseClient.User == null)
			{
				return;
			}

			if (FirebaseInstallationIdTransferRequestsChildEventListener != null)
			{
				FirebaseCheckForInstallationIdTransferRequestsQuery?.RemoveObserver((nuint)FirebaseInstallationIdTransferRequestsChildEventListener);
			}

			if (FirebaseCheckForInstallationIdTransferRequestsQuery == null)
			{
				var installationId = (UIApplication.SharedApplication.Delegate as AppDelegate)?.InstallationId;

				FirebaseCheckForInstallationIdTransferRequestsQuery = ServicesProvider.FirebaseClient.Instance
					.GetReferenceFromUrl(Framework.Helpers.Utils.GetServiceRequestUrl<TransferRequest>())
					.GetQueryOrderedByChild("InstallationId")
					.GetQueryEqualToValue(new NSString(installationId));
			}

			FirebaseInstallationIdTransferRequestsChildEventListener = FirebaseCheckForInstallationIdTransferRequestsQuery.ObserveEvent(DataEventType.Value, snapshot =>
			{
				try
				{
					if (snapshot != null && snapshot.HasChildren)
					{
						var transferRequestModels = new List<bool>();
                   						
						var childrenDictionary = snapshot.ValueInExportFormat as NSDictionary;
						
                        foreach(NSObject key in childrenDictionary.Keys)
                        {							
							NSObject childObject;
							childrenDictionary.TryGetValue(key, out childObject);
                            if(childObject is NSDictionary childDictionary)
                            {								
							    NSObject StatusKeyObject = childDictionary.Keys.FirstOrDefault(k => k.ToString() == "Status");
                                if (StatusKeyObject != null)
                                {
									NSObject statusObject = null;
									childDictionary.TryGetValue(StatusKeyObject, out statusObject);

									string statusString = statusObject.ToString();

									if (statusObject != null && statusString == ((int)Enums.TransferRequestStatus.InProgress).ToString())
									{
										transferRequestModels.Add(true);
									}
                                    else
                                    {
										transferRequestModels.Add(false);
									}
								}                               
							}
                        }

						if (transferRequestModels.Any(x=>x==true))
						{
							HandleInstallationIdTransferRequests();
						}
					}
				}
				catch (Exception ex)
				{
					var errorParsingSnapshot = ex;
				}
			});
		}

		public void Stop()
		{
			DisposeSubscriptions();
		}

		public void HandleInstallationIdTransferRequests()
		{
			(UIApplication.SharedApplication.Delegate as AppDelegate)?.ShowMessageForInProgressTransferRequest();

			//Dispose any subscriptions after showing the message for the first time
			DisposeSubscriptions();
		}
	}
}