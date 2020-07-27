using Api.Configuration;
using Api.Services.Notifications;
using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Api.Services.Weather
{
	public interface IWeatherService
	{
		Task NotifyForTodaysWeather();
	}

	public class WeatherService : IWeatherService
	{
		private static string[] ValidWindDirections = new[] { "n", "nnw", "w", "ssw", "s", "sse", "e", "nne" };
		private ApiConfiguration ApiConfiguration { get; set; }

		private ILogger<WeatherService> Logger { get; set; }

		private IAzureNotificationsService AzureNotificationsService { get; set; }

		public WeatherService(IAzureNotificationsService azureNotificationsService,IOptionsSnapshot<ApiConfiguration> applicationConfiguration, ILogger<WeatherService> logger)
		{
			ApiConfiguration = applicationConfiguration.Value;
			Logger = logger;
			AzureNotificationsService = azureNotificationsService;
		}

		public async Task NotifyForTodaysWeather()
		{
			try
			{
				string weatherLink = "https://freemeteo.gr/kairos/mukonos/oriaia-provlepsi/simera/?gid=257056&language=greek&country=greece";

				HtmlWeb web = new HtmlWeb();
				HtmlDocument document = web.Load(weatherLink);

				HtmlNode wrapperNode = document.DocumentNode.SelectSingleNode("//div[@class ='today table']");
				HtmlNode tablebody = wrapperNode?.SelectSingleNode("//table/tbody");
				HtmlNode windRow = tablebody.SelectNodes("tr")?.ElementAtOrDefault(4);//Fifth Row is the wind row
				HtmlNode WindTableCellForTwelveOClock = windRow?.SelectNodes("td")?.ElementAtOrDefault(3); //Third column is the wind for 12:00 o clock
				
				string bofor = WindTableCellForTwelveOClock?.InnerText?.Split('°').Last().Replace("Bf","").Trim();
				
				HtmlNode WindDirectionNode = WindTableCellForTwelveOClock?.SelectSingleNode("span");
				
				string windDirection = WindDirectionNode.Attributes.FirstOrDefault(a => a.Name == "class")?.Value?.Split(' ')?.LastOrDefault();

				if ((!int.TryParse(bofor, out int boforValue)) || boforValue == 0 || !ValidWindDirections.Contains(windDirection))
					return;

				string notifiactionMessage = NotifyForTadaysWeather(boforValue, windDirection);

				if (!string.IsNullOrEmpty(notifiactionMessage))
				{
					//Sending tag null to include everyone!
					await this.AzureNotificationsService.SendWeatherNotification(this.ApiConfiguration.Settings.NotificationResources.NotificationFrom,notifiactionMessage,null);
				}
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, ex.Message);
			}

			await Task.CompletedTask;
		}

		private string NotifyForTadaysWeather(int bofor, string windDirection)
		{
			switch (windDirection)
			{
				case "n":
					{
						return "Planing to go the beach? The wind is north today in Mykonos, the beaches suggested is Ornos and Xoulakia!";						
					}
				case "nnw":
					{
						return "Planing to go the beach? The wind is north today in Mykonos, the beaches suggested is Ornos and Xoulakia!";
					}
				case "w":
					{
						return "Planing to go the beach? The wind is west today in Mykonos, the beaches suggested is Ornos and Xoulakia!";
					}
				case "ssw":
					{
						return "Planing to go the beach? The wind is south today in Mykonos, the beaches suggested is Ornos and Xoulakia!";
					}
				case "s":
					{
						return "Planing to go the beach? The wind is south today in Mykonos, the beaches suggested is Ornos and Xoulakia!";
					}
				case "sse":
					{
						return "Planing to go the beach? The wind is south today in Mykonos, the beaches suggested is Ornos and Xoulakia!";
					}
				case "e":
					{
						return "Planing to go the beach? The wind is east today in Mykonos, the beaches suggested is Ornos and Xoulakia!";
					}
				case "nne":
					{
						return "Planing to go the beach? The wind is north today in Mykonos, the beaches suggested is Ornos and Xoulakia!";
					}
				default:
					{
						return null;
					}
			}			
		}
	}
}
