using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac;
using Framework.Models;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Api.Services.Quartz
{

    [DisallowConcurrentExecution]
    public class InProgressRequestsReconciliationJob : IJob, IServiceDependentJob
    {
        public ILifetimeScope ChildLifeTimeScope { get; set; }

        public InProgressRequestsReconciliationJob()
        {

        }

        public async Task Execute(IJobExecutionContext context)
        {
            ILogger<InProgressRequestsReconciliationJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<InProgressRequestsReconciliationJob>>();

            try
            {
                IHotelServices firebaseClientService = this.ChildLifeTimeScope.Resolve<IHotelServices>();

                List<Task> tasks = new List<Task>
                {
                    firebaseClientService.ReconcilePendingServiceRequests<TransferRequest>(),
                };

                await Task.WhenAll(tasks);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
            }
            finally
            {
                this.ChildLifeTimeScope.Dispose();
            }
        }
    }
}
