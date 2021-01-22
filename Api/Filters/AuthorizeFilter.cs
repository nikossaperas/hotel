using System;
using Api.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Api.Interfaces;
using Framework.Common;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;

namespace Api.Filters
{
	public class AuthorizeAttribute : TypeFilterAttribute
	{
		public AuthorizeAttribute(Enums.Role role) : base(typeof(AuthorizeActionFilter))
		{
			Arguments = new object[] { role };
		}

		public AuthorizeAttribute(Enums.Role[] roles) : base(typeof(AuthorizeActionFilter))
		{
			Arguments = new object[] { roles };
		}
	}

	public class AuthorizeActionFilter : IAuthorizationFilter
	{
		private ILogger<AuthorizeActionFilter> Logger { get; set; }
		private IIdentityService IdentityService { get; set; }

		private Enums.Role[] Roles { get; set; }

		private ApiConfiguration ApiConfiguration { get; set; }

		public AuthorizeActionFilter(IOptionsSnapshot<ApiConfiguration> apiConfiguration, IIdentityService identityService, Enums.Role role, ILogger<AuthorizeActionFilter> logger)
		{
			ApiConfiguration = apiConfiguration.Value;
			IdentityService = identityService;
			Roles = new[] { role };
			Logger = logger;
		}

		public AuthorizeActionFilter(IOptionsSnapshot<ApiConfiguration> apiConfiguration, IIdentityService identityService, Enums.Role[] roles, ILogger<AuthorizeActionFilter> logger)
		{
			ApiConfiguration = apiConfiguration.Value;
			IdentityService = identityService;
			Roles = roles;
			Logger = logger;
		}

		public void OnAuthorization(AuthorizationFilterContext context)
		{
			try
			{
				if (this.Roles == null || !this.Roles.Any())
				{
					context.Result = new UnauthorizedResult();
					return;
				}

				Dictionary<string, string> headerDictionary = context.HttpContext.Request.Headers.ToDictionary(keyValuePair => keyValuePair.Key, keyValuePair => keyValuePair.Value.ToString(), StringComparer.InvariantCultureIgnoreCase);

				//if Authorization Attribute is used for a Mobile Client check for correct ServerAPI token 
				if (this.Roles.Length == 1 && this.Roles.FirstOrDefault() == Enums.Role.MobileClient)
				{
					if (!headerDictionary.ContainsKey("ServerAPIToken"))
					{
						context.Result = new UnauthorizedResult();
					}
					else
					{
						string apiToken = headerDictionary["ServerAPIToken"];
						if (string.IsNullOrEmpty(apiToken) || apiToken != ApiConfiguration.Settings.ApiSettings.ServerApiToken)
						{
							context.Result = new UnauthorizedResult();
						}
					}
				}
				//if Authorization Attribute is used for the Administration role, check for correct Administrator token
				else if (this.Roles.Length == 1 && this.Roles.FirstOrDefault() == Enums.Role.Administrator)
				{
					if (!headerDictionary.ContainsKey("ApiToken"))
					{
						context.Result = new UnauthorizedResult();
					}
					else
					{
						string apiToken = headerDictionary["ApiToken"];
						if (string.IsNullOrEmpty(apiToken) || apiToken != ApiConfiguration.Settings.ApiSettings.AdministrationToken)
						{
							context.Result = new UnauthorizedResult();
						}
					}
				}
				else if (this.Roles.Length == 1 && this.Roles.FirstOrDefault() == Enums.Role.PartnersAdministrator)
				{
					//Partner Administrator from Web
					if (context.HttpContext.Request.Cookies.ContainsKey("LogInId"))
					{
						string loginId = context.HttpContext.Request.Cookies["LogInId"];
						if (string.IsNullOrEmpty(loginId))
							context.Result = new UnauthorizedResult();

						bool isLoggedIn = IdentityService.VerifyLogIn(loginId);
						if (!isLoggedIn)
						{
							context.Result = new RedirectToRouteResult(
								new RouteValueDictionary(new { controller = "Reception", action = "LogIn" })
							);
						}
					}
					//Partner Administrator from Mobile 
					else if (headerDictionary.ContainsKey("PartnerToken"))
					{
						string partnerToken = headerDictionary["PartnerToken"];
						if (string.IsNullOrEmpty(partnerToken) || WebUtility.UrlDecode(partnerToken) != ApiConfiguration.Settings.ApiSettings.PartnerToken)
						{
							context.Result = new UnauthorizedResult();
						}
					}
					else
					{
						context.Result = new UnauthorizedResult();
					}
				}
				//if this.Roles is any subset of Chef/Driver/PartnersAdministrator, check for correct Partner token
				else if (!this.Roles.Except(new List<Enums.Role> { Enums.Role.Chef, Enums.Role.Driver, Enums.Role.PartnersAdministrator }).Any())
				{
					if (!headerDictionary.ContainsKey("PartnerToken"))
					{
						context.Result = new UnauthorizedResult();
					}
					else
					{
						string partnerToken = headerDictionary["PartnerToken"];
						if (string.IsNullOrEmpty(partnerToken) || WebUtility.UrlDecode(partnerToken) != ApiConfiguration.Settings.ApiSettings.PartnerToken)
						{
							context.Result = new UnauthorizedResult();
						}
					}
				}
				else
				{
					context.Result = new UnauthorizedResult();
				}
			}
			catch (Exception ex)
			{
				Logger.LogError(ex.Message);
				context.Result = new UnauthorizedResult();
			}
		}
	}
}
