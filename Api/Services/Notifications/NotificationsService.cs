using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Helpers;
using Api.Interfaces;
using Dapper;
using Framework.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Api.Services.Notifications
{
	public class NotificationsService : INotificationsService
	{
		private ApiConfiguration ApiConfiguration { get; set; }

		public NotificationsService()
		{
			using (var scope = AppDependencyResolver.Current.GetScope())
			{
				this.ApiConfiguration = (scope.ServiceProvider.GetService<IOptionsSnapshot<ApiConfiguration>>()).Value;
			}
		}

		public async Task<bool> NotificationExists(DateTime dateTime, Enums.NotificationType type)
		{
			int count = default;

			using (var connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.OpenAsync();

				string sqlStatement =
					@"Select Count(*) from Notifications
					WHERE Type = @Type AND Sent = @Sent;";

				count = (connection.ExecuteScalar<int>(sqlStatement, param: new { @Type = type.ToString(), @Sent = dateTime }));

			}

			return count != default;
		}

		public async Task SaveNotification(DateTime sentDate, Enums.NotificationType type)
		{
			using (var connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.OpenAsync();

				string sqlStatement =
					@"INSERT INTO Notifications 
					(Type,Sent)
					VALUES (@Type,@Sent);";

				await connection.ExecuteAsync(sqlStatement, new { @Type = type.ToString(), @Sent = sentDate });
			}
		}
	}
}
