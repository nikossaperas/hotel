using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Services.Quartz;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Api
{
	public class Program
	{
		public static async Task Main(string[] args)
		{
			IHost webHost = CreateHostBuilder(args).Build();

			using (var scope = webHost.Services.CreateScope())
			{
				//Initialize Quartz Service
				IQuartzScheduleManager quartzScheduleManager = scope.ServiceProvider.GetService<IQuartzScheduleManager>();
				await quartzScheduleManager.Init();
			}

			await webHost.RunAsync();
		}

		public static IHostBuilder CreateHostBuilder(string[] args) =>
			Host.CreateDefaultBuilder(args)
				.ConfigureWebHostDefaults(webBuilder =>
				{
					webBuilder.UseStartup<Startup>();
				});
	}
}
