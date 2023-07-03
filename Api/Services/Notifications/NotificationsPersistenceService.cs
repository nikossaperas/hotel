using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Interfaces;
using Autofac.Features.Indexed;
using Dapper;
using Framework.Common;
using Framework.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Api.Services.Notifications
{
    public class NotificationsPersistenceService : MultitenantServiceBase, INotificationsPersistenceService
    {
         
        private ILogger<NotificationsPersistenceService> Logger { get; set; }

        public NotificationsPersistenceService(ILogger<NotificationsPersistenceService> logger, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex)
            : base(constantsIndex, urlsIndex, settingsIndex)
        {
            this.Logger = logger;
        }

        public async Task<bool> NotificationExists(DateTime dateTime, Enums.NotificationType type)
        {
            try
            {
                int count;

                using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
                {
                    await connection.OpenAsync();

                    string sqlStatement =
                        @"Select Count(*) from Notifications
					WHERE Type = @Type AND Sent = @Sent;";

                    count = (connection.ExecuteScalar<int>(sqlStatement, param: new { @Type = type.ToString(), @Sent = dateTime }));

                }

                return count != default;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        public async Task SaveNotification(DateTime sentDate, Enums.NotificationType type)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
                {
                    await connection.OpenAsync();

                    string sqlStatement =
                        @"INSERT INTO Notifications 
					(Type,Sent)
					VALUES (@Type,@Sent);";

                    await connection.ExecuteAsync(sqlStatement, new { @Type = type.ToString(), @Sent = sentDate });
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        public async Task SaveClientNotification(string installationId, DateTime sentDate, Enums.NotificationType type)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
                {
                    await connection.OpenAsync();

                    string sqlStatement =
                        @"INSERT INTO ClientNotifications 
					(InstallationId,Type,Sent)
					VALUES (@InstallationId,@Type,@Sent);";

                    await connection.ExecuteAsync(sqlStatement, new { @InstallationId = installationId, @Type = type.ToString(), @Sent = sentDate });
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        public async Task<bool> ClientNotificationExists(string installationId, Enums.NotificationType type)
        {
            try
            {
                int count;

                using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
                {
                    await connection.OpenAsync();

                    string sqlStatement =
                        @"Select Count(*) from ClientNotifications	WHERE Type = @Type AND InstallationId = @InstallationId;";

                    count = (connection.ExecuteScalar<int>(sqlStatement, param: new { @Type = type.ToString(), @InstallationId = installationId }));

                }

                return count != default;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }
    }
}
