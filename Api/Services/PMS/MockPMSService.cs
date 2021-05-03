using Api.Configuration;
using Api.Interfaces;
using Framework.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Api.Services.PMS
{
	public class MockPMSService : IPMSService
	{
		private ILogger<MockPMSService> Logger { get; set; }
		private IKeyGenerator KeyGenerator { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }

		public MockPMSService(IOptionsSnapshot<ApiConfiguration> configuration, ILogger<MockPMSService> logger, IKeyGenerator keyGenerator)
		{
			this.Logger = logger;
			this.ApiConfiguration = configuration.Value;
			this.KeyGenerator = keyGenerator;
		}

		public async Task<List<Reservation>> GetReservations(DateTime datetime)
		{
			await Task.CompletedTask;
			DateTime checkInDate = DateTime.ParseExact(this.ApiConfiguration.Settings.MockPMSSettings.CheckInDate,"dd/MM/yyyy",CultureInfo.InvariantCulture); 
			DateTime checkOutDate = DateTime.ParseExact(this.ApiConfiguration.Settings.MockPMSSettings.CheckOutDate,"dd/MM/yyyy",CultureInfo.InvariantCulture);
			string email = this.ApiConfiguration.Settings.MockPMSSettings.Email;
			string roomNumber = this.ApiConfiguration.Settings.MockPMSSettings.RoomNumber;
			//Generate Reservation Code and Adding dash en every 6 chars								
			string	reservationCode = Regex.Replace(this.KeyGenerator.GetUniqueId(), ".{6}(?!$)", "$0-");
			return new List<Reservation> { new Reservation { CheckInDate = checkInDate,CheckOutDate = checkOutDate, EMail = email, RoomNumber = roomNumber,ReservationCode = reservationCode  } };
		}
	}
}
