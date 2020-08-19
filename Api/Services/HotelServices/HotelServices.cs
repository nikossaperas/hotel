using System;
using System.Threading;
using System.Threading.Tasks;
using Api.Interfaces;
using Framework.Helpers;
using Framework.Models;
using Microsoft.Extensions.Logging;

namespace Api.Services.HotelServices
{
	public class HotelServices: IHotelServices
	{
		private ILogger<HotelServices> Logger { get; set; }
		private IFirebaseAuthService FirebaseAuthService { get; set; }
		private IFirebaseRestClientService FirebaseRestClientService { get; set; }
		private ILocker Locker { get; set; }

		public HotelServices(ILocker locker,ILogger<HotelServices> logger, IFirebaseAuthService firebaseAuthService, IFirebaseRestClientService firebaseRestClientService)
		{
			this.Logger = logger;
			this.FirebaseAuthService = firebaseAuthService;
			this.FirebaseRestClientService = firebaseRestClientService;
			this.Locker = locker;
		}

		public async Task<bool> UpdateServiceRequestStatus(string hotelServiceType, string requestKey, int newStatus,string partnerInstallationId,string userFirebaseToken)
		{
			bool firebaseAuthorized = await this.FirebaseAuthService.VerifyFirebaseAuthToken(userFirebaseToken);

			if (!firebaseAuthorized)
				throw new UnauthorizedAccessException();

			bool result = default;
			SemaphoreSlim lockObject = this.Locker.GetLockObject(requestKey);
			try
			{
				await lockObject.WaitAsync();

				string collectionUrlPath;
				
				switch (hotelServiceType)
				{
					case nameof(AmenitiesRequest):
					{
						collectionUrlPath = Utils.GetFirebaseCollectionItemPath<AmenitiesRequest>(requestKey);
						//TODO:Move on from here!
						string jsonPatch = "bla-bla";
						result =  await this.FirebaseRestClientService.UpdateCollectionItem(collectionUrlPath, jsonPatch);
						break;
					}
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex,ex.Message);
			}
			finally
			{
				this.Locker.ReleaseKey(requestKey);
				lockObject = null;
			}

			return result;
		}
	}
}
