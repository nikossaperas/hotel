using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Api.Services.Quartz
{
    [DisallowConcurrentExecution]
    public class SmartRoomLogInSessionUpdateJob : IJob, IServiceDependentJob
    {
        public ILifetimeScope ChildLifeTimeScope { get; set; }

        public SmartRoomLogInSessionUpdateJob()
        {

        }
        public async Task Execute(IJobExecutionContext context)
        {
            ILogger<SmartRoomLogInSessionUpdateJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<SmartRoomLogInSessionUpdateJob>>();

            logger.LogInformation("SmartRoom LogInSession UpdateJob job triggered..");

            try
            {
                ISmartRoomService smartRoomService = this.ChildLifeTimeScope.Resolve<ISmartRoomService>();
                //TODO: This was to verify that a user on some room and with a session id(declared in config) is loged on the Broadlink device that was used to controll the aircondition. 
                //await smartRoomService.VerifyLoginSessions();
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

