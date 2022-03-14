using Api.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Api.HostedServices
{
	public class ImagesCacheHostedService : BackgroundService
	{
		private ILogger<ImagesCacheHostedService> Logger { get;set; }
		private IImageService ImageService { get; set; }

		public ImagesCacheHostedService(ILogger<ImagesCacheHostedService> logger,IImageService imageService)
		{
			this.Logger = logger;
			this.ImageService = imageService;
		}

		protected override Task ExecuteAsync(CancellationToken stoppingToken)
		{
			try
			{
				this.ImageService.CacheImages();
			}
			catch(Exception ex)
			{
				this.Logger.LogError(ex,ex.Message);
			}
			return Task.CompletedTask;
		}

		public override Task StopAsync(CancellationToken cancellationToken)
		{
			this.Logger.LogInformation("StopAsync ....ImagesCacheHostedService");
			return base.StopAsync(cancellationToken);
		}

		public override Task StartAsync(CancellationToken cancellationToken)
		{
			this.Logger.LogInformation("StartAsync ....ImagesCacheHostedService");
			return base.StartAsync(cancellationToken);
		}
	}
}
