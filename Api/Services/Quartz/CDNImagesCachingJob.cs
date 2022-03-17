using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Api.Services.Quartz
{
	[DisallowConcurrentExecution]
	public class CDNImagesCachingJob : IJob, IServiceDependentJob
	{
		public ILifetimeScope ChildLifeTimeScope { get; set; }

		public CDNImagesCachingJob()
		{

		}

		public async Task Execute(IJobExecutionContext context)
		{
			ILogger<CDNImagesCachingJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<CDNImagesCachingJob>>();

			logger.LogInformation("CDN Images Caching job triggered..");

			try
			{
				IImageService reservationsService = this.ChildLifeTimeScope.Resolve<IImageService>();
				
				await reservationsService.CacheImages();

				logger.LogInformation("CDN Images Caching job ended..");
			}
			catch (Exception ex)
			{
				logger.LogError(ex, ex.Message);
			}
			finally
			{
				ChildLifeTimeScope.Dispose();
			}
		}
	}
}
