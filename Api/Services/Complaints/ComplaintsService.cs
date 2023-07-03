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
using Microsoft.Extensions.Logging;
using Autofac.Features.Indexed;
using Framework.Interfaces;

namespace Api.Services.Complaints
{
    public class ComplaintsService : MultitenantServiceBase, IComplaintsService
    {
        private IAzureNotificationsService AzureNotificationsService { get; set; }
        private ILogger<ComplaintsService> Logger { get; set; }

        public ComplaintsService(ILogger<ComplaintsService> logger, IAzureNotificationsService azureNotificationsService, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
            this.AzureNotificationsService = azureNotificationsService;
            this.Logger = logger;
        }

        public async Task<bool> AddComplaint(Complaint complaint)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
                {
                    await connection.OpenAsync();

                    complaint.Created = Utils.GetCurrentLocalDateTime();
                    complaint.Status = ComplaintStatus.New.ToString();

                    string sqlStatement =
                        @"INSERT INTO Complaints 
					(ReservationCode,RoomNumber,InstallationId,Message,Status,Created)
					VALUES (@ReservationCode,@RoomNumber,@InstallationId,@Message,@Status,@Created);";

                    await connection.ExecuteAsync(sqlStatement, complaint);
                }

                return true;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                return false;
            }
        }

        public async Task<IEnumerable<Complaint>> GetComplaints()
        {
            try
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
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                return null;
            }
        }


        public async Task<Complaint> GetComplaint(int id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
                {
                    await connection.OpenAsync();

                    string sqlStatement = @"Select * from Complaints where Id=@Id";

                    return await connection.QueryFirstOrDefaultAsync<Complaint>(sqlStatement, new { @Id = id });
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                return null;
            }
        }

        public async Task<bool> RespondToComplaint(ComplaintResponse complaintResponse)
        {
            try
            {
                ComplaintStatus status = (ComplaintStatus)Enum.Parse(typeof(ComplaintStatus), complaintResponse.Status);

                switch (status)
                {
                    case ComplaintStatus.Ignored:
                        {
                            await IgnoreComplaint(complaintResponse);
                            break;
                        }
                    case ComplaintStatus.Replied:
                        {
                            await ReplyToComplaint(complaintResponse);
                            break;
                        }
                }

                return true;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                return false;
            }
        }

        private async Task ReplyToComplaint(ComplaintResponse complaintResponse)
        {
            string installationId;
            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                await connection.ExecuteAsync(@"Update Complaints " + "SET Reply = @Reply, Replied = @Replied, Status = @Status" + " WHERE Id = @Id",
                        new
                        {
                            @Id = complaintResponse.ComplaintId,
                            @Reply = complaintResponse.Reply,
                            @Replied = Utils.GetCurrentLocalDateTime(),
                            @Status = ComplaintStatus.Replied.ToString()
                        });

                Complaint complaint = (await connection.QueryAsync<Complaint>(@"Select * from Complaints Where Id = @Id", new { @Id = complaintResponse.ComplaintId })).FirstOrDefault();

                installationId = complaint.InstallationId;
            }

            //Send Notification to Customer
            string tag = installationId;
            await this.AzureNotificationsService.SendComplaintReplyNotification(complaintResponse.Reply, tag);
        }

        private async Task IgnoreComplaint(ComplaintResponse complaintResponse)
        {
            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                await connection.ExecuteAsync(@"Update Complaints " + "SET Status = @Status" + " WHERE Id = @Id",
                    new
                    {
                        @Id = complaintResponse.ComplaintId,
                        @Status = ComplaintStatus.Ignored.ToString()
                    }); ;
            }
        }
    }
}
