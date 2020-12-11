using System;
using Framework.Common;

namespace Framework.Models.Attributes
{	
	[AttributeUsage(AttributeTargets.Class,AllowMultiple = false, Inherited = false)]
	public class ServiceRequestRoleHandlerAttribute : Attribute
	{
		private Enums.Role Role { get; set; }

		public ServiceRequestRoleHandlerAttribute(Enums.Role role)
		{
			this.Role = role;
		}

		public Enums.Role GetRole()
		{
			return this.Role;
		}
	}
}
