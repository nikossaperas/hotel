using Framework.Common;
using Framework.Interfaces;
using Framework.Models.Attributes;

namespace Framework.Models
{
	[ServiceRequestRoleHandler(new[] { Enums.Role.PartnersAdministrator })]
	public class BreakfastInBedRequest : BasicServiceRequest
	{
		public BreakfastInBedRequest()
		{

		}

		public BreakfastInBedRequest(BasicServiceRequest model) : base()
		{

		}
	}
}
