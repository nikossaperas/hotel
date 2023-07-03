using System;
using Autofac;
using Autofac.Core.Lifetime;
using Autofac.Multitenant;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    public class MultitenantControllerBase : Controller
    {
        public MultitenantControllerBase()
        {

        }

        public override ViewResult View(string viewName, object model)
        {
            object tenant;
            Startup.MultitenantContainer.TenantIdentificationStrategy.TryIdentifyTenant(out tenant);

            string hotelName = tenant?.ToString();

            if (string.IsNullOrEmpty(hotelName))
                throw new InvalidOperationException("Unspecified Tenant Name in Path");

            ViewBag.hotelName = hotelName;

            string tenantBasedPath;

            if (string.IsNullOrEmpty(viewName))
                tenantBasedPath = $"{(string)ViewBag.hotelName}/{base.ControllerContext.ActionDescriptor.ControllerName}";
            else
                tenantBasedPath = $"{(string)ViewBag.hotelName}/{viewName}";

            return base.View(tenantBasedPath, model);
        }
    }
}

