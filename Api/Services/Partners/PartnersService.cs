using Api.Configuration;
using Api.Interfaces;
using Framework.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Dapper;
using System.Linq;
using Api.Controllers;
using Framework.Common;
using Framework.Helpers;
using Framework.Interfaces;
using Framework.Models.Attributes;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using static Framework.Common.Enums;
using Framework.Models.Administration.ReceptionResponse;
using Autofac.Features.Indexed;

namespace Api.Services.Partners
{
	public class PartnersService : MultitenantServiceBase, IPartnersService
    {
		private ILogger<PartnersService> Logger { get; set; }
		private IIdentityService IdentityService { get; set; }
		private IFirebaseRestClientService FirebaseRestClientService { get; set; }
		private IAzureNotificationsService AzureNotificationService { get; set; }
		private IStringLocalizer<HotelController> Localizer { get; set; }
		private IHotelServicesConfigurationService HotelServicesConfigurationService { get; set; }

        public PartnersService(IHotelServicesConfigurationService hotelServicesConfigurationService, IStringLocalizer<HotelController> localizer, IFirebaseRestClientService firebaseRestClientService, IAzureNotificationsService azureNotificationService, ILogger<PartnersService> logger, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
			this.Logger = logger;
			this.FirebaseRestClientService = firebaseRestClientService;
			this.AzureNotificationService = azureNotificationService;
			this.Localizer = localizer;
			this.HotelServicesConfigurationService = hotelServicesConfigurationService;
            this.IdentityService = hotelServicesConfigurationService.GetIdentityService();
        }

		public async Task<Authorization> VerifyPartner(string email,string password, string installationId)
		{
			try
			{
				Partner partner = await GetPartner(email);

				if (partner == null)
					throw new UnauthorizedAccessException();

				ReceptionLogInResponse logInResult = await this.IdentityService.Login(email, password);

				if (!logInResult.Success)
					throw new UnauthorizedAccessException();

				if (string.IsNullOrEmpty(partner.InstallationId))
					await SetPartnersInstallationId(partner.UserId, installationId);
				else
					await UpdatePartnerInstallationId(partner.UserId, installationId);

				Authorization authorizationResponse = new Authorization
				{
					ServerAPIToken = this.ApiConfiguration.Settings.ApiSettings.ServerApiToken,
					PartnerToken = this.ApiConfiguration.Settings.ApiSettings.PartnerToken,
					FirebaseUserEmail = this.ApiConfiguration.Settings.FirebaseSettings.AuthEmail,
					FirebaseUserPassword = this.ApiConfiguration.Settings.FirebaseSettings.AuthPassword,
					Role = ((Enums.Role)partner.Role).ToString()
				};

				List<string> validPartnerRoles = new List<string>
				{
					Enums.Role.PartnersAdministrator.ToString(),
					Enums.Role.Chef.ToString(),
					Enums.Role.Driver.ToString()
				};

				if (!validPartnerRoles.Contains(authorizationResponse.Role))
				{
					if(authorizationResponse.Role == Enums.Role.Administrator.ToString())
					{
						authorizationResponse.Role = Enums.Role.PartnersAdministrator.ToString();
					}
					else
					{
                        throw new UnauthorizedAccessException();
                    }
				}

				return authorizationResponse;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		public async Task SendServiceRequestNotification<T>(string key) where T : IRequestModel
		{
			try
			{
				string collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<T>(this.HotelServicesConfigurationService.GetHotelConstants(),key);
				IRequestModel serviceRequest = await this.FirebaseRestClientService.GetCollectionItem<T>(collectionItemUrlPath);

				if (serviceRequest == null)
					throw new InvalidOperationException("Invalid Service Request object");

				Attribute attribute = Attribute.GetCustomAttributes(typeof(T)).FirstOrDefault(a => a is ServiceRequestRoleHandlerAttribute);

				if (!(attribute is ServiceRequestRoleHandlerAttribute serviceRequestRoleHandlerAttribute))
					return;

				Enums.Role[] roles = serviceRequestRoleHandlerAttribute.GetRoles();

				//Get all Partners in Role!
				List<IdentityUser> partnersInRole = new List<IdentityUser>();

				foreach (var role in roles)
				{
					List<IdentityUser> partners = await this.IdentityService.GetPartners(inRole: role);
					foreach (var partner in partners)
					{
						if (partnersInRole.All(x => x.Id != partner.Id))
						{
							partnersInRole.Add(partner);
						}
					}
				}

				foreach (var partner in partnersInRole)
				{
					Installation partnerInstallationId = await GetPartnersInstallationId(partner.Id);

					if (partnerInstallationId == null)
						continue;

					string message;

					if (typeof(T) == typeof(TransferRequest))
					{
						message = Localizer["New_Transfer_Request_Message"];
					}
					else if (typeof(T) == typeof(MealRequest))
					{
						message = Localizer["New_Meal_Request_Message"];
					}
					else if (typeof(T) == typeof(BreakfastRequest))
					{
						message = Localizer["New_Breakfast_Request_Message"];
					}
					else if (typeof(T) == typeof(WineRequest))
					{
						message = Localizer["New_Wine_Request_Message"];
					}
					else
					{
						message = "You have a new service request!";
					}

					await this.AzureNotificationService.SendNewServiceRequestNotification(message, partnerInstallationId.InstallationId);
				}

			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		public async Task SendServiceRequestNotification(string serviceType, string key)
		{
			if (this.ApiConfiguration.Settings.ApiSettings.PartnerNotificationsJobSettings.Enabled)
			{
				await StoreServiceRequestNotfication(serviceType, key);
			}
			else
			{
				switch (serviceType)
				{
					case nameof(Framework.Models.AmenitiesRequest):
						{
							await SendServiceRequestNotification<Framework.Models.AmenitiesRequest>(key);
							break;
						}
					case nameof(DoNotDisturbRequest):
						{
							await this.SendServiceRequestNotification<DoNotDisturbRequest>(key);
							break;
						}
					case nameof(EarlyCheckInRequest):
						{
							await SendServiceRequestNotification<EarlyCheckInRequest>(key);
							break;
						}
					case nameof(LateCheckOutRequest):
						{
							await SendServiceRequestNotification<LateCheckOutRequest>(key);
							break;
						}
					case nameof(BaggageRequest):
						{
							await SendServiceRequestNotification<BaggageRequest>(key);
							break;
						}
					default:
						{
							throw new InvalidOperationException();
						}
				}
			}
		}

		public async Task ProcessStoredPartnerNotifications()
		{
			try
			{	
				IEnumerable<PartnerNotification> unprocessedPartnerNotifications = await GetPartnerNotifications(PartnerNotificationProcessStatus.UnProcessed);

				await UpdateStatusOnPartnerNotifications(unprocessedPartnerNotifications.Select(x => x.Id), PartnerNotificationProcessStatus.Processing);

				//Get all Partners in PartnerAdministrator Role!
				List<IdentityUser> partnersInRole = new List<IdentityUser>();
				List<IdentityUser> partners = await this.IdentityService.GetPartners(inRole: Enums.Role.PartnersAdministrator);
				foreach (var partner in partners)
				{
					if (partnersInRole.All(x => x.Id != partner.Id))
					{
						partnersInRole.Add(partner);
					}
				}

				string message = $"You have {unprocessedPartnerNotifications.Count()} new service requests!"; ;

				foreach (var partner in partnersInRole)
				{
					Installation partnerInstallationId = await GetPartnersInstallationId(partner.Id);

					if (partnerInstallationId == null)
						continue;

					await this.AzureNotificationService.SendNewServiceRequestNotification(message, partnerInstallationId.InstallationId);
				}

				await UpdateStatusOnPartnerNotifications(unprocessedPartnerNotifications.Select(x=>x.Id),PartnerNotificationProcessStatus.Processed);

			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		private async Task StoreServiceRequestNotfication(string serviceType, string key)
		{
			try
			{
				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					await connection.OpenAsync();

					await connection.ExecuteAsync("insert into PartnerNotifications (ServiceType, Key, Status) " +
												  "values (@ServiceType,@Key,@Status) ",
						new
						{
							@ServiceType = serviceType,
							@Key = key,
							@Status = PartnerNotificationProcessStatus.UnProcessed.ToString()
						});
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		private async Task<IEnumerable<PartnerNotification>> GetPartnerNotifications(Enums.PartnerNotificationProcessStatus status)
		{
			try
			{
				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					await connection.OpenAsync();
					return await connection.QueryAsync<PartnerNotification>("select Id,ServiceType,Key,Status from PartnerNotifications where Status = @Status", new { @Status = status.ToString() });
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		private async Task UpdateStatusOnPartnerNotifications(IEnumerable<int> partnerNotifications, Enums.PartnerNotificationProcessStatus status)
		{
			try
			{
				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					await connection.OpenAsync();

					await connection.ExecuteAsync(@"Update PartnerNotifications " + "SET Status = @Status" + " WHERE Id in (@Id)",
							new
							{
								@Status = status,
								@Id = string.Join(",", partnerNotifications)
							});
				}
			}
			catch(Exception ex)
			{
				this.Logger.LogError(ex,ex.Message);
				throw;
			}
		}

		private async Task<Installation> GetPartnersInstallationId(string userId)
		{
			try
			{
				Installation userInstallation;

				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					userInstallation = await connection.QueryFirstOrDefaultAsync<Installation>("select top 1 * from InstallationIds where UserId = @UserId", new { @UserId = userId });
				}

				return userInstallation;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		private async Task SetPartnersInstallationId(string userId, string installationId)
		{
			try
			{
				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					await connection.ExecuteAsync("insert into InstallationIds (UserId, InstallationId) " +
												  "values (@UserId,@InstallationId) ",
						new
						{
							@InstallationId = installationId,
							@UserId = userId
						});
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		private async Task UpdatePartnerInstallationId(string userId, string installationId)
		{
			try
			{
				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					await connection.ExecuteAsync("Update InstallationIds " +
											  "SET InstallationId = @InstallationId " +
											  "WHERE UserId = @UserId",
					new
					{
						@InstallationId = installationId,
						@UserId = userId
					});
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		private async Task<Partner> GetPartner(string email)
		{
			try
			{
				IdentityUser user = await this.IdentityService.GetUser(email);

				if (user == null)
					return null;

				string role = await this.IdentityService.GetRoleForUser(user);

				InstallationIdEntry installationIdEntry;

				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					await connection.OpenAsync();

					string sqlStatement =
						@"Select * from InstallationIds
					         WHERE UserId = @UserId;";

					installationIdEntry = (await connection.QueryAsync<InstallationIdEntry>(sqlStatement, param: new { @UserId = user.Id })).FirstOrDefault();
				}

				return new Partner
				{
					Email = user.Email,
					UserId = user.Id,
					Role = string.IsNullOrEmpty(role) ? default(int) : (int)Enum.Parse(typeof(Enums.Role), role),
					InstallationId = installationIdEntry?.InstallationId
				};
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}
	}
}
