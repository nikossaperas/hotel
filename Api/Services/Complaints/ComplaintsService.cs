using Api.Configuration;
using Api.Interfaces;
using Framework.Models;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Dapper;
using System.Collections.Generic;
using Framework.Helpers;
using System.Linq;
using Framework.Common;

namespace Api.Services.Complaints
{
	public class ComplaintsService : IComplaintsService
	{
		private ApiConfiguration ApiConfiguration { get; set; }
		private IAzureNotificationsService AzureNotificationsService { get; set; }
		
		public ComplaintsService(IOptionsSnapshot<ApiConfiguration> configuration, IAzureNotificationsService azureNotificationsService)
		{
			this.ApiConfiguration = configuration.Value;
			this.AzureNotificationsService = azureNotificationsService;			
		}

		public async Task AddComplaint(Complaint complaint)
		{
			using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.OpenAsync();

				complaint.Created = Utils.GetCurrentLocalDateTime();

				string sqlStatement =
					@"INSERT INTO Complaints 
					(ReservationCode,InstallationId,RoomNumber,Message)
					VALUES (@ReservationCode,@InstallationId,@RoomNumber,@Message,@Created);";

				await connection.ExecuteAsync(sqlStatement, complaint);
			}
		}

		public async Task<IEnumerable<Complaint>> GetComplaints()
		{
			IEnumerable<Complaint> complaints = new List<Complaint>();

			using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.OpenAsync();

				string sqlStatement = @"Select * from Complaints";

				complaints = await connection.QueryAsync<Complaint>(sqlStatement);
			}

			return complaints.OrderBy(c => c.Created);
		}

        public async Task ReplyToComplaint(ComplaintResponse complaintResponse)
        {
			string installationId;
			using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
				await connection.OpenAsync();

				await connection.ExecuteAsync(@"Update Complaints " + "SET Reply = @Reply, RepliedAt = @RepliedAt" + " WHERE Id = @Id",
						new
						{
							@Id = complaintResponse.ComplaintId,
							@Reply = complaintResponse.Reply,
							@RepliedAt = Utils.GetCurrentLocalDateTime()
						}); ;

				Complaint complaint = (await connection.QueryAsync<Complaint>(@"Select * from Complaints Where Id = @Id", new { @Id = complaintResponse.ComplaintId })).FirstOrDefault();

				installationId = complaint.InstallationId;
			}
			
			//Send Notification to Customer
			string tag = installationId;
			await this.AzureNotificationsService.SendComplaintReplyNotification($"{Constants.HotelName} replied about your complaint.", tag);
		}
    }
}
