using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Api.Interfaces;
using Autofac.Features.Indexed;
using Framework.Common;
using Framework.Interfaces;

namespace Api.Services.ViewRender
{
	public class ViewRenderService : MultitenantServiceBase, IViewRenderService
    {
		private IRazorViewEngine RazorViewEngine;
		private ILogger<ViewRenderService> Logger { get; set; }
		private IServiceProvider ServiceProvider { get; set; }

		public ViewRenderService(IRazorViewEngine razorViewEngine, IServiceProvider serviceProvider, ILogger<ViewRenderService> logger, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
			this.RazorViewEngine = razorViewEngine;
			this.ServiceProvider = serviceProvider;
			this.Logger = logger;
		}

		public async Task<string> RenderToStringAsync(string viewName, object model)
		{
			try
			{
				DefaultHttpContext httpContext = new DefaultHttpContext { RequestServices = this.ServiceProvider };

				ActionContext actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());

				using (StringWriter sw = new StringWriter())
				{
					ViewEngineResult viewResult = RazorViewEngine.FindView(actionContext, viewName, false);

					if (viewResult.View == null)
						throw new ArgumentNullException($"{viewName} does not match any available view");

					var viewDictionary = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
					{
						Model = model
					};
					var viewContext = new ViewContext(actionContext, viewResult.View, viewDictionary, new TempDataDictionary(httpContext, new ViewRendererTempDataProvider()), sw, new HtmlHelperOptions());
					viewContext.RouteData = httpContext.GetRouteData();

					await viewResult.View.RenderAsync(viewContext);
					return sw.ToString();
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				return null;
			}
		}

		private class ViewRendererTempDataProvider : ITempDataProvider
		{
			public IDictionary<string, object> LoadTempData(HttpContext context)
			{
				return new Dictionary<string, object>();
			}

			public void SaveTempData(HttpContext context, IDictionary<string, object> values)
			{

			}
		}
	}
}
