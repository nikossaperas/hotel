using Api.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;
using Framework.Common;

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
		Enums.Role Role { get; set; }

		private ApiConfiguration ApiConfiguration { get; set; }

		public AuthorizeActionFilter(IOptionsSnapshot<ApiConfiguration> apiConfiguration, Enums.Role role)
		{
			ApiConfiguration = apiConfiguration.Value;
			Role = role;
		}

		public void OnAuthorization(AuthorizationFilterContext context)
		{
			Dictionary<string, string> HeaderDictionary = context.HttpContext.Request.Headers.ToDictionary(keyValuePair => keyValuePair.Key, keyValuePair => keyValuePair.Value.ToString());

			if (!HeaderDictionary.ContainsKey("ApiToken"))
			{
				context.Result = new UnauthorizedResult();
				return;
			}

			switch (this.Role)
			{
				case Enums.Role.Administrator:
				{
					string apiToken = HeaderDictionary["ApiToken"].ToString();
					if (string.IsNullOrEmpty(apiToken) || apiToken != ApiConfiguration.Settings.ApiSettings.AdministrationToken)
					{
						context.Result = new UnauthorizedResult();
					}
					break;
				}
				case Enums.Role.Partner:
				{
					string partnerToken = HeaderDictionary["PartnerToken"].ToString();
					if (string.IsNullOrEmpty(partnerToken) || partnerToken != ApiConfiguration.Settings.ApiSettings.PartnerToken)
					{
						context.Result = new UnauthorizedResult();
					}
					break;
				}
				default:
				{
					break;
				}
			}
		}
	}
}
