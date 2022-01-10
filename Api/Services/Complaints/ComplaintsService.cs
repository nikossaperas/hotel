using Api.Configuration;
using Api.Interfaces;
using Framework.Models;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Dapper;
using System.Collections.Generic;

namespace Api.Services.Complaints
{
	public class ComplaintsService : IComplaintsService
	{
		private ApiConfiguration ApiConfiguration { get; set; }

		public ComplaintsService(IOptionsSnapshot<ApiConfiguration> configuration)
		{
			this.ApiConfiguration = configuration.Value;
		}

		public async Task AddComplaint(Complaint complaint)
		{
			using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.OpenAsync();

				string sqlStatement =
					@"INSERT INTO Complaints 
					(ReservationCode,RoomNumber,Message)
					VALUES (@ReservationCode,@RoomNumber,@Message);";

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

			return complaints;
		}
	}
}
