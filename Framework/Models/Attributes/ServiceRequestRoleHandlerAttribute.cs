using System;
using Framework.Common;

namespace Framework.Models.Attributes
{	
	[AttributeUsage(AttributeTargets.Class,AllowMultiple = false, Inherited = false)]
	public class ServiceRequestRoleHandlerAttribute : Attribute
	{
		private Enums.Role[] Roles { get; set; }

		public ServiceRequestRoleHandlerAttribute(Enums.Role[] roles)
		{
			this.Roles = roles;
		}

		public Enums.Role[] GetRoles()
		{
			return this.Roles;
		}
	}
}
