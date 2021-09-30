using Framework.Common;
using Framework.Interfaces;
using Framework.Models.Attributes;
using System.Collections.Generic;

namespace Framework.Models
{
	[ServiceRequestRoleHandler(new[] { Enums.Role.PartnersAdministrator,Enums.Role.Chef })]
	public class WineRequest : IRequestModel
	{
		public WineRequest()
		{

		}

		public string Key { get; set; }
		public string Id { get; set; }
		public string InstallationId { get; set; }
		public long RequestTime { get; set; }  
		public Dictionary<string, WineRequestBasketItem> BasketItems { get; set; }
		public Enums.WineRequestStatus Status { get; set; }		
		public string Total { get; set; }
		public string RoomNumber { get; set; }
		public string ReservationCode { get; set; }
		public string UserIdentifier { get; set; }
		public string Payment3DSecureRedirectUrl { get; set; } = "";
		public string PaymentMethod { get;set; }     
    }

	public class WineRequestBasketItem
	{
		public string Id { get; set; }
		public string Title { get; set; }
		public string Price { get; set; }
		public int Quantity { get; set; }	 
	}
}
