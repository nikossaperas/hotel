using System;
using Autofac.Multitenant;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Api.Helpers.Multitenant
{
    public class TenantIdentificationStrategy : ITenantIdentificationStrategy
    {
        private IHttpContextAccessor _httpcontextAccessor;
        private ILogger<TenantIdentificationStrategy> _logger;

        public TenantIdentificationStrategy(IHttpContextAccessor httpContextAccessor, ILogger<TenantIdentificationStrategy> logger)
        {
            _httpcontextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public bool TryIdentifyTenant(out object tenantName)
        {
            tenantName = null;

            try
            {
                string path = _httpcontextAccessor?.HttpContext?.Request?.Path;
                string hotelName = path?.ToString()?.Split("/")[1];
                tenantName = hotelName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }

            return tenantName != null;
        }
    }
}

