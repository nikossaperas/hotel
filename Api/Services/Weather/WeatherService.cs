using Api.Configuration;
using Api.Interfaces;
using Framework.Helpers;
using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Framework.Common;
using Autofac.Features.Indexed;
using Framework.Interfaces;

namespace Api.Services.Weather
{
	public class WeatherService : MultitenantServiceBase, IWeatherService
    {
		private static string[] ValidWindDirections = new[] { "n", "nnw","nw", "w", "ssw","sw" ,"s", "sse","se" ,"e", "nne","ne","ene" };
		
		private ILogger<WeatherService> Logger { get; set; }

		private IAzureNotificationsService AzureNotificationsService { get; set; }

		private INotificationsPersistenceService NotificationsService { get; set; }

		public WeatherService(IAzureNotificationsService azureNotificationsService, INotificationsPersistenceService notificationsService, ILogger<WeatherService> logger, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex)
			: base(constantsIndex, urlsIndex, settingsIndex)
        {
			Logger = logger;
			AzureNotificationsService = azureNotificationsService;
			NotificationsService = notificationsService;
		}

		public async Task NotifyForTodaysWeather()
		{
			try
			{
				bool isWeatherNotificationSentToday = await this.NotificationsService.NotificationExists(Utils.GetCurrentLocalDateTime().Date,Enums.NotificationType.Weather);
				if (isWeatherNotificationSentToday)
					return;

				string todayNotificationMessage = GetTodaysNotificationMessage("https://freemeteo.gr/kairos/mukonos/oriaia-provlepsi/simera/?gid=257056&language=greek&country=greece", out string windDirection);

				if (string.IsNullOrEmpty(todayNotificationMessage))
					return;

				string todayTemperature = GetTemperature("https://freemeteo.gr/kairos/mukonos/oriaia-provlepsi/simera/?gid=257056&language=greek&country=greece");
				string tomorrowsTemperature = GetTemperature("https://freemeteo.gr/kairos/mukonos/oriaia-provlepsi/aurio/?gid=257056&language=greek&country=greece");
				string dayTwoTemperature = GetNextDayTemperature("https://freemeteo.gr/kairos/mukonos/imerisia-provlepsi/day2/?gid=257056&language=greek&country=greece");
				string dayThreeTemperature = GetNextDayTemperature("https://freemeteo.gr/kairos/mukonos/imerisia-provlepsi/day3/?gid=257056&language=greek&country=greece");
				string dayFourTemperature = GetNextDayTemperature("https://freemeteo.gr/kairos/mukonos/imerisia-provlepsi/day4/?gid=257056&language=greek&country=greece");
				string dayFiveTemperature = GetNextDayTemperature("https://freemeteo.gr/kairos/mukonos/imerisia-provlepsi/day5/?gid=257056&language=greek&country=greece");

				List<string> weekTemperatures = new List<string> { todayTemperature, tomorrowsTemperature, dayTwoTemperature, dayThreeTemperature, dayFourTemperature, dayFiveTemperature };

				string weekTemperaturesString = string.Join('-', weekTemperatures);

				string notificationDate = Utils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy");

				string data = $"{weekTemperaturesString}${windDirection}${notificationDate}";

				await this.NotificationsService.SaveNotification(Utils.GetCurrentLocalDateTime().Date, Enums.NotificationType.Weather);

				//Sending tag null to include everyone!
				this.Logger.LogInformation($"Sending weather notification on {Utils.GetCurrentLocalDateTime():dd/MM/yyyy HH:mm} to everyone");

				await this.AzureNotificationsService.SendWeatherNotification(todayNotificationMessage, data, null);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, ex.Message);
			}

			await Task.CompletedTask;
		}

		private string GetNextDayTemperature(string weatherLink)
		{
			HtmlWeb web = new HtmlWeb();
			HtmlDocument document = web.Load(weatherLink);

			HtmlNode wrapperNode = document.DocumentNode.SelectSingleNode("//div[@class ='today clearfix']");
			HtmlNode tempColumn = wrapperNode.SelectNodes("a")?.ElementAtOrDefault(2);//Second Row is the temperature row
			HtmlNode temperatureSpanForTwelveOClock = tempColumn?.SelectNodes("span")?.ElementAtOrDefault(2)?.SelectSingleNode("strong");

			string dayTwoTemperature = temperatureSpanForTwelveOClock?.InnerText.Replace("°C", "").Trim();

			return dayTwoTemperature;
		}

		private string GetTemperature(string weatherLink)
		{
			HtmlWeb web = new HtmlWeb();
			HtmlDocument document = web.Load(weatherLink);

			HtmlNode wrapperNode = document.DocumentNode.SelectSingleNode("//div[@class ='today table']");
			HtmlNode tablebody = wrapperNode?.SelectSingleNode("//table/tbody");
			HtmlNode windRow = tablebody?.SelectNodes("tr")?.ElementAtOrDefault(2);//Second Row is the temperature row
			HtmlNode temperatureTableCellForTwelveOClock = windRow?.SelectNodes("td")?.ElementAtOrDefault(3); //Third column is the wind for 12:00 o clock

			string temperature = temperatureTableCellForTwelveOClock?.InnerText?.Replace("°C", "").Trim();

			if (!int.TryParse(temperature, out int temperatureValue))
				return null;

			return temperatureValue.ToString();
		}

		private string GetTodaysNotificationMessage(string weatherLink, out string windDirection)
		{
			HtmlWeb web = new HtmlWeb();
			HtmlDocument document = web.Load(weatherLink);

			HtmlNode wrapperNode = document.DocumentNode.SelectSingleNode("//div[@class ='today table']");
			HtmlNode tablebody = wrapperNode?.SelectSingleNode("//table/tbody");
			HtmlNode windRow = tablebody?.SelectNodes("tr")?.ElementAtOrDefault(4);//Fifth Row is the wind row
			HtmlNode windTableCellForTwelveOClock = windRow?.SelectNodes("td")?.ElementAtOrDefault(3); //Third column is the wind for 12:00 o clock

			string bofor = windTableCellForTwelveOClock?.InnerText?.Split('°').Last().Replace("Bf", "").Trim();

			HtmlNode windDirectionNode = windTableCellForTwelveOClock?.SelectSingleNode("span");
			 
			windDirection = windDirectionNode?.Attributes?.FirstOrDefault(a => a.Name == "class")?.Value?.Split(' ')?.LastOrDefault();

			if ((!int.TryParse(bofor, out int boforValue)) || boforValue == 0 || !ValidWindDirections.Contains(windDirection))
				return null;

			return GetTodaysNotificationMessageBasedOnWind(windDirection);
		}

		private string GetTodaysNotificationMessageBasedOnWind(string windDirection)
		{
			string templateMessage = "Planing to go the beach? The wind is {0} today in Mykonos, allow us to suggest some beaches! ";

			switch (windDirection)
			{
				case "n":
					{
						return string.Format(templateMessage, "north");
					}
				case "nnw":
				{
					return string.Format(templateMessage, "north west");
				}
				case "nw":
				{
					return string.Format(templateMessage, "north west");
				}
				case "w":
					{
						return string.Format(templateMessage, "west");
					}
				case "ssw":
					{
						return string.Format(templateMessage, "south west");
					}
				case "sw":
				{
					return string.Format(templateMessage, "south west");
				}
				case "s":
					{
						return string.Format(templateMessage, "south");
					}
				case "sse":
					{
						return string.Format(templateMessage, "south east");
					}
				case "se":
				{
					return string.Format(templateMessage, "south east");
				}
				case "e":
					{
						return string.Format(templateMessage, "east");
					}
				case "nne":
					{
						return string.Format(templateMessage, "north east");
					}
				case "ne":
				{
					return string.Format(templateMessage, "north east");
				}
				case "ene":
				{
					return string.Format(templateMessage, "north east");
				}
				default:
					{
						return null;
					}
			}
		}
	}
}
