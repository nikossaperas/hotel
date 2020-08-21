using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Microsoft.Extensions.Logging;

namespace Api.Services.HotelServices
{
	public class HotelServices : IHotelServices
	{
		private ILogger<HotelServices> Logger { get; set; }
		private IFirebaseAuthService FirebaseAuthService { get; set; }
		private IFirebaseRestClientService FirebaseRestClientService { get; set; }
		private ILocker Locker { get; set; }

		public HotelServices(ILocker locker, ILogger<HotelServices> logger, IFirebaseAuthService firebaseAuthService, IFirebaseRestClientService firebaseRestClientService)
		{
			this.Logger = logger;
			this.FirebaseAuthService = firebaseAuthService;
			this.FirebaseRestClientService = firebaseRestClientService;
			this.Locker = locker;
		}

		public async Task<bool> UpdateBasicServiceRequestStatus(string hotelServiceType, string requestKey, int newStatus, string partnerInstallationId, string userFirebaseToken)
		{
			bool firebaseAuthorized = await this.FirebaseAuthService.VerifyFirebaseAuthToken(userFirebaseToken);

			if (!firebaseAuthorized)
				throw new UnauthorizedAccessException();

			bool result = default;

			try
			{
				await (this.Locker.GetLockObject(requestKey)).WaitAsync();

				string collectionUrlPath;
				BasicServiceRequest currentModel;

				switch (hotelServiceType)
				{
					case nameof(AmenitiesRequest):
						{
							collectionUrlPath = Utils.GetFirebaseCollectionItemPath<AmenitiesRequest>(requestKey);

							currentModel = await this.FirebaseRestClientService.GetCollectionItem<AmenitiesRequest>(collectionUrlPath);

							this.Logger.LogInformation($"Update Status Request for {hotelServiceType} with key {requestKey} - current status {currentModel.Status} - new status {newStatus}");

							break;
						}
					case nameof(DoNotDisturbRequest):
					{
						collectionUrlPath = Utils.GetFirebaseCollectionItemPath<DoNotDisturbRequest>(requestKey);

						currentModel = await this.FirebaseRestClientService.GetCollectionItem<DoNotDisturbRequest>(collectionUrlPath);

						this.Logger.LogInformation($"Update Status Request for {hotelServiceType} with key {requestKey} - current status {currentModel.Status} - new status {newStatus}");

						break;
					}
					case nameof(EarlyCheckInRequest):
					{
						collectionUrlPath = Utils.GetFirebaseCollectionItemPath<EarlyCheckInRequest>(requestKey);

						currentModel = await this.FirebaseRestClientService.GetCollectionItem<EarlyCheckInRequest>(collectionUrlPath);

						this.Logger.LogInformation($"Update Status Request for {hotelServiceType} with key {requestKey} - current status {currentModel.Status} - new status {newStatus}");

						break;
					}
					case nameof(LateCheckOutRequest):
					{
						collectionUrlPath = Utils.GetFirebaseCollectionItemPath<LateCheckOutRequest>(requestKey);

						currentModel = await this.FirebaseRestClientService.GetCollectionItem<LateCheckOutRequest>(collectionUrlPath);

						this.Logger.LogInformation($"Update Status Request for {hotelServiceType} with key {requestKey} - current status {currentModel.Status} - new status {newStatus}");

						break;
					}
					default:
					{
						throw new InvalidOperationException();
					}
				}

				if (!ShouldUpdateBasicServiceRequest(newStatus, (int) currentModel.Status))
					return false;

				string jsonPatch = GetJsonPatchForBasicServiceRequest(newStatus.ToString(), partnerInstallationId, currentModel.InstallationId);

				result = await this.FirebaseRestClientService.UpdateCollectionItem(collectionUrlPath, jsonPatch);

				this.Logger.LogInformation($"Update Status Request for {hotelServiceType} with key {requestKey} - current status {currentModel.Status} - new status {newStatus} - Success: {result} ");
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}
			finally
			{
				this.Locker.ReleaseKey(requestKey);
			}

			return result;
		}

		private string GetJsonPatchForBasicServiceRequest(string newStatus,string partnerInstallationId,string installationId)
		{
			string jsonUpdatePart =
				"{" +
				$"\"Status\":{newStatus}"
				+ "," +
				$"\"PartnerInstallationId\":\"{partnerInstallationId}\""
				+ "," +
				$"\"InstallationId_Status\":\"{installationId}_{newStatus}\""
				+
				"}";

			return jsonUpdatePart;
		}

		private bool ShouldUpdateBasicServiceRequest(int newStatus, int currentStatus)
		{
			//From Received to Accepted 
			if (newStatus == (int)Enums.BasicServiceRequestsStatus.Accepted)
			{
				if (currentStatus == (int)Enums.BasicServiceRequestsStatus.Received)
				{
					//Do the update
					return true;
				}
				else
				{
					return false;
				}
			}
			//From Received to Declined
			else if (newStatus == (int)Enums.BasicServiceRequestsStatus.Declined)
			{
				if (currentStatus == (int)Enums.BasicServiceRequestsStatus.Received)
				{
					//Do the update
					return true;
				}
				else
				{
					return false;
				}
			}
			//Form Received to UserCanceled
			else if (newStatus == (int)Enums.BasicServiceRequestsStatus.UserCanceled)
			{
				if (currentStatus == (int)Enums.BasicServiceRequestsStatus.Received)
				{
					//Do the update
					return true;
				}
				else
				{
					return false;
				}
			}
			return false;
		}
	}
}
