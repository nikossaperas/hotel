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
using static Framework.Common.Enums;
using System;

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
				complaint.Status = ComplaintStatus.New.ToString();

				string sqlStatement =
					@"INSERT INTO Complaints 
					(ReservationCode,RoomNumber,InstallationId,Message,@Status,@Created)
					VALUES (@ReservationCode,@RoomNumber,@InstallationId,@Message,@Status,@Created);";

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

		public async Task RespondToComplaint(ComplaintResponse complaintResponse)
		{
			ComplaintStatus status = (ComplaintStatus)Enum.Parse(typeof(ComplaintStatus), complaintResponse.Status);

			switch (status)
			{
				case ComplaintStatus.Ignored:
					{
						await ReplyToComplaint(complaintResponse);
						break;
					}
				case ComplaintStatus.Replied:
					{
						await IgnoreComplaint(complaintResponse);
						break;
					}
			}
		}

		private async Task ReplyToComplaint(ComplaintResponse complaintResponse)
		{
			string installationId;
			using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.OpenAsync();

				await connection.ExecuteAsync(@"Update Complaints " + "SET Reply = @Reply, RepliedAt = @RepliedAt, Status = @Staus" + " WHERE Id = @Id",
						new
						{
							@Id = complaintResponse.ComplaintId,
							@Reply = complaintResponse.Reply,
							@RepliedAt = Utils.GetCurrentLocalDateTime(),
							@Status = ComplaintStatus.Replied.ToString()
						}); ;

				Complaint complaint = (await connection.QueryAsync<Complaint>(@"Select * from Complaints Where Id = @Id", new { @Id = complaintResponse.ComplaintId })).FirstOrDefault();

				installationId = complaint.InstallationId;
			}

			//Send Notification to Customer
			string tag = installationId;
			await this.AzureNotificationsService.SendComplaintReplyNotification($"{Constants.HotelName} replied on your complaint.", tag);
		}

		private async Task IgnoreComplaint(ComplaintResponse complaintResponse)
		{
			using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.OpenAsync();

				await connection.ExecuteAsync(@"Update Complaints " + "SET Status = @Staus" + " WHERE Id = @Id",
					new
					{
						@Id = complaintResponse.ComplaintId,
						@Status = ComplaintStatus.Ignored.ToString()
					}); ;
			}
		}
	}
}
