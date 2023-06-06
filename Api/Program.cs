using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Autofac.Extensions.DependencyInjection;
using NLog.Web;
using Microsoft.Extensions.Logging;
using NLog;
using System;
using NLog.Extensions.Logging;

namespace Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            Logger logger = NLogBuilder.ConfigureNLog("nlog.config").GetCurrentClassLogger();

            try
            {
                IHost webHost =
                    Host.CreateDefaultBuilder(args)
                    .UseServiceProviderFactory(new AutofacMultitenantServiceProviderFactory(Startup.ConfigureMultitenantContainer))
                    .ConfigureWebHostDefaults(webBuilder => { webBuilder.UseStartup<Startup>(); })
                    .ConfigureLogging(logging =>
                    {
                        logging.ClearProviders();
                        logging.AddNLog();
                    })
                    .Build();
                await webHost.RunAsync();
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Application is shutting down on Startup");
                throw;
            }
            finally
            {
                LogManager.Shutdown();
            }
        }
    }
}
