using System;
using System.Threading;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Helpers;
using Autofac;
using Autofac.Multitenant;
using Framework.Common;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Api.BackgroundServices
{
    public class TenantsBackgroundService : BackgroundService
    {
        private MultitenantContainer _multitenantContainer;
        
        public TenantsBackgroundService(MultitenantContainer multitenantContainer)
        {
            _multitenantContainer = multitenantContainer; 
        }

        protected override Task ExecuteAsync(CancellationToken cancellationToken)
        {
            //TODO: Loop all Tenants

            Tenant imperialHotelTenant = new Tenant { Name = Enums.Hotel.ImperialHotel.ToString() };

            if (!_multitenantContainer.TenantIsConfigured(imperialHotelTenant.Name))
                _multitenantContainer.ConfigureTenant(imperialHotelTenant.Name, BuildConfigurationActionBuilder(imperialHotelTenant));

            return Task.CompletedTask;
        }

        private Action<ContainerBuilder> BuildConfigurationActionBuilder(Tenant tenant)
        {
            ConfigurationActionBuilder configurationActionBuilder = new ConfigurationActionBuilder();
            configurationActionBuilder.Add((containerBuilder) => { containerBuilder.RegisterModule(new MultitenantApiModule(tenant)); });

            return configurationActionBuilder.Build();
        }
    }
}

