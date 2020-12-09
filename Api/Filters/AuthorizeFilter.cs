using System;
using Api.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Framework.Common;
using Microsoft.Extensions.Logging;

namespace Api.Filters
{
	public class AuthorizeAttribute : TypeFilterAttribute
	{
		public AuthorizeAttribute(Enums.Role role) : base(typeof(AuthorizeActionFilter))
		{
			Arguments = new object[] { role };
		}
	}

	public class AuthorizeActionFilter : IAuthorizationFilter
	{
		private ILogger<AuthorizeActionFilter> Logger { get; set; }

		Enums.Role Role { get; set; }

		private ApiConfiguration ApiConfiguration { get; set; }

		public AuthorizeActionFilter(IOptionsSnapshot<ApiConfiguration> apiConfiguration, Enums.Role role, ILogger<AuthorizeActionFilter> logger)
		{
			ApiConfiguration = apiConfiguration.Value;
			Role = role;
			Logger = logger;
		}

		public void OnAuthorization(AuthorizationFilterContext context)
		{
			try
			{
				Dictionary<string, string> headerDictionary = context.HttpContext.Request.Headers.ToDictionary(keyValuePair => keyValuePair.Key, keyValuePair => keyValuePair.Value.ToString());

				switch (this.Role)
				{
					case Enums.Role.Administrator:
					{
						string apiToken = headerDictionary["ApiToken"];
						if (string.IsNullOrEmpty(apiToken) || apiToken != ApiConfiguration.Settings.ApiSettings.AdministrationToken)
						{
							context.Result = new UnauthorizedResult();
						}
						break;
					}
					case Enums.Role.PartnersAdministrator:
					{
						string partnerToken = headerDictionary["PartnerToken"];
						if (string.IsNullOrEmpty(partnerToken) || WebUtility.UrlDecode(partnerToken) != ApiConfiguration.Settings.ApiSettings.PartnerToken)
						{
							context.Result = new UnauthorizedResult();
						}
						break;
					}
					default:
					{
						context.Result = new UnauthorizedResult();
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Logger.LogError(ex.Message);
			}
		}
	}
}
