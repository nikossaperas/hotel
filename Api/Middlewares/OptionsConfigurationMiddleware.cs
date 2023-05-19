using System.Net;
using System.Threading.Tasks;
using Api.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Api.Middlewares
{

    public static class OptionsConfigurationMiddlewareExtensions
    {
        public static IApplicationBuilder UseOptionsConfigurationMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<OptionsConfigurationMiddleware>();
        }
    }

    public class OptionsConfigurationMiddleware
    {
        private readonly RequestDelegate _next;
        
        public OptionsConfigurationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, IOptionsSnapshot<ApiConfiguration> apiConfiguration, IOptionsSnapshot<ImperialHotelSettings> imperialHotelSettings)
        {
            string urlPath = context.Request.Path.ToUriComponent().ToString();

            if(urlPath.Contains("ImperialHotel"))
                apiConfiguration.Value.Settings = imperialHotelSettings.Value;
            //TODO:Add the rest!

            await _next(context);
        }
    }
}